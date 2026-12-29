using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;

namespace CommitExplorer.Git {

    // Notices changes in the files of a repository and in Git's own folders. It collects what comes in quick succession, such as the
    // files of a branch that is switched to, and reports it once, on the thread it was made on.
    internal sealed class RepositoryWatcher : IDisposable {

        private const int Quiet = 400;
        private const int LongestWait = 2500;
        private const int MostPaths = 2000;

        // Objects are written long before a branch leads to them, and the rest changes nothing the program shows.
        private static readonly Regex unimportant = new Regex(@"(^|\\)(objects\\([0-9a-f]{2}|pack|info)(\\|$)|lfs\\|fsmonitor--daemon|(FETCH_HEAD|COMMIT_EDITMSG|gitk\.cache)$|logs\\(HEAD$|refs\\(heads|remotes)\\))|\.lock$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private readonly string[] gitFolders;
        private readonly Action<IReadOnlyCollection<string>> changed;
        private readonly SynchronizationContext context = SynchronizationContext.Current;
        private readonly List<FileSystemWatcher> watchers = new List<FileSystemWatcher>();
        private readonly Timer timer;
        private readonly object gate = new object();
        private readonly HashSet<string> paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        // more than the files in the list
        private bool everything;
        private long firstChange;
        private bool disposed;

        // The action gets the files that changed, or null when it can be anything.
        internal RepositoryWatcher(string folder, IEnumerable<string> gitFolders, Action<IReadOnlyCollection<string>> changed) {
            this.gitFolders = gitFolders.Select(WithSeparator).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            this.changed = changed;
            timer = new Timer(_ => Report());
            Watch(folder);
            // the one of a submodule or a second working folder is elsewhere
            foreach (string gitFolder in this.gitFolders.Where(g => !g.StartsWith(WithSeparator(folder), StringComparison.OrdinalIgnoreCase)))
                Watch(gitFolder);
        }

        // Whether it still gets every change; a folder that was deleted or a network that is gone ends that.
        internal bool IsWorking { get; private set; } = true;

        private static string WithSeparator(string folder) => folder.TrimEnd('\\') + "\\";

        private void Watch(string folder) {
            FileSystemWatcher watcher = new FileSystemWatcher(folder) { IncludeSubdirectories = true, InternalBufferSize = 65536, NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite | NotifyFilters.Size };
            // a folder changes with every file in it, which is reported as well
            watcher.Changed += (s, e) => Add(e.FullPath, !Directory.Exists(e.FullPath));
            watcher.Created += (s, e) => Add(e.FullPath, true);
            watcher.Deleted += (s, e) => Add(e.FullPath, true);
            watcher.Renamed += (s, e) => {
                Add(e.OldFullPath, true);
                Add(e.FullPath, true);
            };
            watcher.Error += (s, e) => {
                if (e.GetException() is not InternalBufferOverflowException)
                    IsWorking = false;
                Add(null, true);
            };
            watchers.Add(watcher);
            watcher.EnableRaisingEvents = true;
        }

        private void Add(string path, bool matters) {
            if (!matters)
                return;
            string gitPath = path == null ? null : PathInGitFolder(path);
            if (gitPath != null && (gitPath.Length == 0 || unimportant.IsMatch(gitPath)))
                return;
            lock (gate) {
                if (disposed)
                    return;
                if (paths.Count == 0 && !everything)
                    firstChange = Environment.TickCount64;
                if (path == null || gitPath != null || paths.Count >= MostPaths)
                    everything = true;
                else
                    paths.Add(path);
                timer.Change(Math.Clamp(LongestWait - (Environment.TickCount64 - firstChange), 0, Quiet), Timeout.Infinite);
            }
        }

        // Returns null for a file of the working folder.
        private string PathInGitFolder(string path) {
            string folder = gitFolders.FirstOrDefault(g => path.StartsWith(g, StringComparison.OrdinalIgnoreCase));
            if (folder != null)
                return path.Substring(folder.Length);
            // the folder itself, or the one of a repository inside this one
            const string inside = "\\.git\\";
            int at = (path + "\\").IndexOf(inside, StringComparison.OrdinalIgnoreCase);
            return at < 0 ? null : (path + "\\").Substring(at + inside.Length).TrimEnd('\\');
        }

        // Reports the same changes again after a while, for when they came at a bad moment.
        internal void Postpone(IReadOnlyCollection<string> postponed) {
            lock (gate) {
                if (disposed)
                    return;
                firstChange = Environment.TickCount64;
                everything |= postponed == null;
                paths.UnionWith(postponed ?? Array.Empty<string>());
                timer.Change(Quiet, Timeout.Infinite);
            }
        }

        private void Report() {
            IReadOnlyCollection<string> reported;
            lock (gate) {
                if (disposed || paths.Count == 0 && !everything)
                    return;
                reported = everything ? null : paths.ToArray();
                paths.Clear();
                everything = false;
            }
            void Tell(object state) {
                if (!disposed)
                    changed(reported);
            }
            if (context == null)
                Tell(null);
            else
                context.Post(Tell, null);
        }

        public void Dispose() {
            lock (gate)
                disposed = true;
            timer.Dispose();
            watchers.ForEach(w => w.Dispose());
        }
    }
}
