using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace CommitExplorer.Git {

    // What a repository holds; its submodules are in Submodules.cs and the commands that change it in RepositoryActions.cs.
    internal sealed partial class Repository {

        internal const int MostCommits = 100000;
        private const char FieldSeparator = '\x1f';
        private const string LogFormat = "%H%x1f%P%x1f%aN%x1f%aE%x1f%ad%x1f%s";
        private const string ReferenceFormat = "%(refname)%1f%(objectname)%1f%(*objectname)%1f%(upstream:short)%1f%(upstream:track,nobracket)%1f%(HEAD)%1f%(symref)%1f%(upstream:remotename)%1f%(upstream:remoteref)";

        private readonly GitRunner git;
        private readonly string gitFolder;
        // another one for a second working folder of the same repository
        private readonly string commonFolder;
        private string emptyTree;

        internal string Folder => git.Folder;
        internal string Name => Path.GetFileName(Folder.TrimEnd('\\'));

        private Repository(string folder, string gitFolder, string commonFolder) {
            git = new GitRunner(folder);
            this.gitFolder = gitFolder;
            this.commonFolder = commonFolder;
        }

        internal static async Task<Repository> OpenAsync(string folder) {
            if (!Directory.Exists(folder))
                throw new GitException("The folder " + folder + " doesn't exist.");
            GitResult result = await new GitRunner(folder).RunAsync("rev-parse", "--path-format=absolute", "--show-toplevel", "--git-dir", "--git-common-dir").ConfigureAwait(false);
            if (!result.Succeeded)
                throw new GitException(result.Message);
            string[] lines = result.Line.Split('\n');
            return new Repository(Path.GetFullPath(lines[0]), Path.GetFullPath(lines[1]), Path.GetFullPath(lines[2]));
        }

        private async Task<GitResult> ReadAsync(CancellationToken cancel, params string[] arguments) {
            GitResult result = await git.RunAsync(new[] { "--no-optional-locks" }.Concat(arguments), null, null, cancel).ConfigureAwait(false);
            if (!result.Succeeded)
                throw new GitException(result.Message);
            return result;
        }

        // Noticing changes

        internal RepositoryWatcher Watch(Action<IReadOnlyCollection<string>> changed) {
            return new RepositoryWatcher(Folder, new[] { gitFolder, commonFolder }, changed);
        }

        // Whether Git ignores all of these files, as it does with what a build writes, so that nothing it reports has changed.
        internal async Task<bool> AreIgnoredAsync(IEnumerable<string> files, IEnumerable<string> submoduleFolders) {
            List<string> folders = submoduleFolders.Append(Folder).Select(f => f.TrimEnd('\\') + "\\").OrderByDescending(f => f.Length).ToList();
            foreach (IGrouping<string, string> group in files.GroupBy(f => folders.FirstOrDefault(r => f.StartsWith(r, StringComparison.OrdinalIgnoreCase)))) {
                if (group.Key == null)
                    return false;
                HashSet<string> names = group.Select(f => f.Substring(group.Key.Length).Replace('\\', '/')).ToHashSet();
                GitResult ignored = await new GitRunner(group.Key).RunAsync(new[] { "check-ignore", "--stdin", "-z" }, Encoding.UTF8.GetBytes(string.Join("\0", names)), null, CancellationToken.None).ConfigureAwait(false);
                if (!names.SetEquals(Records(ignored)))
                    return false;
            }
            return true;
        }

        // References and history

        // Returns the previous state itself while no reference changed, since reading a long history takes a while.
        internal async Task<RepositoryState> LoadAsync(RepositoryState previous = null, CancellationToken cancel = default) {
            Task<GitResult> head = git.RunAsync(new[] { "rev-parse", "--verify", "--quiet", "HEAD" }, null, null, cancel);
            Task<GitResult> branch = git.RunAsync(new[] { "symbolic-ref", "--quiet", "HEAD" }, null, null, cancel);
            Task<GitResult> references = ReadAsync(cancel, "for-each-ref", "--format=" + ReferenceFormat, "refs/heads", "refs/remotes", "refs/tags");
            Task<GitResult> remotes = ReadAsync(cancel, "remote");
            Task<GitResult> stashes = ReadAsync(cancel, "stash", "list", "-z", "--date=raw", "--format=%H%x1f%cd%x1f%gs");
            string headHash = (await head.ConfigureAwait(false)).Line;
            List<string> remoteNames = Lines((await remotes.ConfigureAwait(false)).Text).ToList();
            string headBranch = (await branch.ConfigureAwait(false)).Line;
            string fingerprint = string.Join("\0", headHash, headBranch, (await references.ConfigureAwait(false)).Text, (await remotes.ConfigureAwait(false)).Text, (await stashes.ConfigureAwait(false)).Text);
            if (previous != null && previous.Fingerprint == fingerprint)
                return previous;
            List<Commit> commits = headHash.Length > 0 || references.Result.Output.Length > 0 ? await LoadCommitsAsync(headHash, cancel).ConfigureAwait(false) : new List<Commit>();
            return new RepositoryState {
                Fingerprint = fingerprint,
                Commits = commits,
                References = Lines(references.Result.Text).Select(l => ReadReference(l, remoteNames)).Where(r => r != null).ToList(),
                Stashes = Records(stashes.Result).Select(ReadStash).ToList(),
                Remotes = remoteNames,
                HeadBranch = headBranch.Length > 0 ? headBranch.Substring("refs/heads/".Length) : null,
                HeadHash = headHash.Length > 0 ? headHash : null,
                Truncated = commits.Count == MostCommits,
            };
        }

        private async Task<List<Commit>> LoadCommitsAsync(string headHash, CancellationToken cancel) {
            List<string> arguments = new List<string> { "log", "-z", "--date-order", "--date=raw", "--encoding=UTF-8", "--no-notes", "--max-count=" + MostCommits, "--format=" + LogFormat, "--branches", "--remotes", "--tags" };
            if (headHash.Length > 0)
                arguments.Add("HEAD");
            arguments.Add("--");
            GitResult log = await ReadAsync(cancel, arguments.ToArray()).ConfigureAwait(false);
            return Records(log).Select(ReadCommit).ToList();
        }

        private static IEnumerable<string> Lines(string text) {
            return text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.TrimEnd('\r'));
        }

        private static string[] Records(GitResult result) {
            return result.Text.Split('\0', StringSplitOptions.RemoveEmptyEntries);
        }

        private static Commit ReadCommit(string record) {
            string[] fields = record.Split(FieldSeparator, 6);
            return new Commit {
                Hash = fields[0].TrimStart('\n'),
                Parents = fields[1].Split(' ', StringSplitOptions.RemoveEmptyEntries),
                Author = string.Intern(fields[2]),
                Email = string.Intern(fields[3]),
                Date = ReadDate(fields[4]),
                Subject = fields[5],
            };
        }

        // the seconds since 1970 and the time zone, such as 1735689600 -0500
        private static DateTimeOffset ReadDate(string raw) {
            string[] parts = raw.Split(' ');
            if (!long.TryParse(parts[0], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long seconds))
                return DateTimeOffset.UnixEpoch;
            seconds = Math.Clamp(seconds, DateTimeOffset.MinValue.ToUnixTimeSeconds() + 86400, DateTimeOffset.MaxValue.ToUnixTimeSeconds() - 86400);
            int zone = parts.Length > 1 && int.TryParse(parts[1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value) ? value : 0;
            int minutes = Math.Clamp(zone / 100 * 60 + zone % 100, -14 * 60, 14 * 60);
            return DateTimeOffset.FromUnixTimeSeconds(seconds).ToOffset(TimeSpan.FromMinutes(minutes));
        }

        private static Reference ReadReference(string line, List<string> remotes) {
            string[] fields = line.Split(FieldSeparator);
            // refs/remotes/origin/HEAD only names another reference
            if (fields[6].Length > 0)
                return null;
            ReferenceKind kind = fields[0].StartsWith("refs/heads/", StringComparison.Ordinal) ? ReferenceKind.Branch : fields[0].StartsWith("refs/tags/", StringComparison.Ordinal) ? ReferenceKind.Tag : ReferenceKind.RemoteBranch;
            string name = fields[0].Substring(fields[0].IndexOf('/', 5) + 1);
            return new Reference {
                Kind = kind,
                FullName = fields[0],
                Name = name,
                Hash = fields[2].Length > 0 ? fields[2] : fields[1],
                Upstream = fields[3],
                UpstreamGone = fields[4] == "gone",
                UpstreamRemote = fields[7],
                UpstreamReference = fields[8],
                Ahead = CountIn(fields[4], "ahead "),
                Behind = CountIn(fields[4], "behind "),
                IsCurrent = fields[5] == "*",
                Remote = kind == ReferenceKind.RemoteBranch ? remotes.Where(r => name.StartsWith(r + "/", StringComparison.Ordinal)).OrderByDescending(r => r.Length).FirstOrDefault() ?? "" : "",
            };
        }

        private static int CountIn(string track, string word) {
            Match match = Regex.Match(track, word + @"(\d+)");
            return match.Success ? int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) : 0;
        }

        private static Stash ReadStash(string record, int index) {
            string[] fields = record.Split(FieldSeparator, 3);
            return new Stash { Hash = fields[0].TrimStart('\n'), Index = index, Date = ReadDate(fields[1]), Description = fields[2] };
        }

        // Looks at the whole message; the loaded commits hold only its first line.
        internal async Task<HashSet<string>> SearchMessagesAsync(string text, CancellationToken cancel) {
            GitResult log = await ReadAsync(cancel, "log", "--branches", "--remotes", "--tags", "HEAD", "--regexp-ignore-case", "--fixed-strings", "--encoding=UTF-8", "--grep=" + text, "--format=%H", "--").ConfigureAwait(false);
            return Lines(log.Text).ToHashSet();
        }

        // Commits

        private async Task<string> EmptyTreeAsync() {
            if (emptyTree == null)
                emptyTree = (await git.RunAsync("hash-object", "-t", "tree", "--stdin").ConfigureAwait(false)).Line;
            return emptyTree;
        }

        // A merge is compared with its first parent, the branch it was merged into.
        private async Task<string> BaseOfAsync(string[] parents) {
            return parents.Length > 0 ? parents[0] : await EmptyTreeAsync().ConfigureAwait(false);
        }

        internal async Task<CommitDetails> LoadDetailsAsync(string hash, CancellationToken cancel = default) {
            GitResult result = await ReadAsync(cancel, "show", "--no-patch", "--no-notes", "--date=raw", "--encoding=UTF-8", "--format=%P%x1f%aN%x1f%aE%x1f%ad%x1f%cN%x1f%cd%x1f%B", hash, "--").ConfigureAwait(false);
            string[] fields = result.Text.Split(FieldSeparator, 7);
            string[] parents = fields[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            GitResult files = await ReadAsync(cancel, "diff-tree", "-r", "-M", "-z", "--raw", "--numstat", await BaseOfAsync(parents).ConfigureAwait(false), hash, "--").ConfigureAwait(false);
            return new CommitDetails {
                Hash = hash,
                Parents = parents,
                Author = fields[1],
                AuthorEmail = fields[2],
                AuthorDate = ReadDate(fields[3]),
                Committer = fields[4],
                CommitDate = ReadDate(fields[5]),
                Message = fields[6].Trim(),
                Files = ReadChanges(files.Text),
            };
        }

        // Git lists all files with their status first, then all of them again with their line counts.
        private static List<FileChange> ReadChanges(string text) {
            string[] fields = text.Split('\0');
            Dictionary<string, (char Status, string OldPath)> changes = new Dictionary<string, (char, string)>();
            List<FileChange> files = new List<FileChange>();
            for (int i = 0; i < fields.Length && fields[i].Length > 0;) {
                if (fields[i][0] == ':') {
                    char status = fields[i].Split(' ')[4][0];
                    bool renamed = status == 'R' || status == 'C';
                    changes[fields[renamed ? i + 2 : i + 1]] = (status, renamed ? fields[i + 1] : null);
                    i += renamed ? 3 : 2;
                } else {
                    string[] counts = fields[i].Split('\t', 3);
                    bool renamed = counts[2].Length == 0;
                    string path = renamed ? fields[i + 2] : counts[2];
                    changes.TryGetValue(path, out (char Status, string OldPath) change);
                    files.Add(new FileChange {
                        Path = path, OldPath = change.OldPath, Status = change.Status == 0 ? 'M' : change.Status,
                        Added = counts[0] == "-" ? -1 : int.Parse(counts[0], CultureInfo.InvariantCulture),
                        Deleted = counts[1] == "-" ? -1 : int.Parse(counts[1], CultureInfo.InvariantCulture),
                    });
                    i += renamed ? 3 : 1;
                }
            }
            return files;
        }

        // Changes that aren't committed

        internal async Task<WorkingState> LoadWorkingStateAsync(CancellationToken cancel = default) {
            GitResult status = await ReadAsync(cancel, "status", "--porcelain=v2", "-z", "--untracked-files=all", "--find-renames").ConfigureAwait(false);
            List<WorkingFile> files = ReadWorkingFiles(status);
            files.Sort((a, b) => string.Compare(a.Path, b.Path, StringComparison.CurrentCultureIgnoreCase));
            return new WorkingState { Files = files, Operation = FindPendingOperation(), PreparedMessage = ReadPreparedMessage() };
        }

        private static List<WorkingFile> ReadWorkingFiles(GitResult status) {
            string[] fields = status.Text.Split('\0');
            List<WorkingFile> files = new List<WorkingFile>();
            for (int i = 0; i < fields.Length; ++i) {
                string field = fields[i];
                if (field.Length == 0)
                    continue;
                switch (field[0]) {
                    case '1':
                        files.Add(ReadWorkingFile(field.Split(' ', 9), null));
                        break;
                    case '2':
                        files.Add(ReadWorkingFile(field.Split(' ', 10), fields[++i]));
                        break;
                    case 'u':
                        files.Add(new WorkingFile { Path = field.Split(' ', 11)[10], IsConflict = true });
                        break;
                    case '?':
                        files.Add(new WorkingFile { Path = field.Substring(2), IsUntracked = true });
                        break;
                }
            }
            return files;
        }

        private static WorkingFile ReadWorkingFile(string[] fields, string oldPath) {
            return new WorkingFile { Path = fields[fields.Length - 1], OldPath = oldPath, IndexStatus = fields[1][0], FolderStatus = fields[1][1], IsSubmodule = fields[2][0] == 'S' };
        }

        private PendingOperation FindPendingOperation() {
            string rebase = Path.Combine(gitFolder, "rebase-merge");
            if (Directory.Exists(rebase))
                return PendingRebase(rebase, "msgnum", "end");
            string apply = Path.Combine(gitFolder, "rebase-apply");
            if (Directory.Exists(apply))
                return PendingRebase(apply, "next", "last");
            if (File.Exists(Path.Combine(gitFolder, "MERGE_HEAD")))
                return new PendingOperation { Kind = OperationKind.Merge };
            if (File.Exists(Path.Combine(gitFolder, "CHERRY_PICK_HEAD")))
                return new PendingOperation { Kind = OperationKind.CherryPick };
            if (File.Exists(Path.Combine(gitFolder, "REVERT_HEAD")))
                return new PendingOperation { Kind = OperationKind.Revert };
            return PendingOperation.None;
        }

        private string ReadPreparedMessage() {
            return string.Join("\n", ReadStateFile(gitFolder, "MERGE_MSG").Split('\n').Where(l => !l.StartsWith('#'))).Trim();
        }

        private static PendingOperation PendingRebase(string folder, string stepFile, string lastFile) {
            string branch = ReadStateFile(folder, "head-name");
            int.TryParse(ReadStateFile(folder, stepFile), NumberStyles.None, CultureInfo.InvariantCulture, out int step);
            int.TryParse(ReadStateFile(folder, lastFile), NumberStyles.None, CultureInfo.InvariantCulture, out int steps);
            return new PendingOperation { Kind = OperationKind.Rebase, Step = step, Steps = steps, Branch = branch.StartsWith("refs/heads/", StringComparison.Ordinal) ? branch.Substring("refs/heads/".Length) : "" };
        }

        private static string ReadStateFile(string folder, string name) {
            try {
                return File.ReadAllText(Path.Combine(folder, name)).Trim();
            } catch (IOException) {
                return "";
            }
        }

        // Diffs

        private static readonly string[] diffOptions = { "--no-ext-diff", "--no-color", "--submodule=short", "--patch", "-M", "-U3", "--inter-hunk-context=0" };

        internal async Task<FileDiff> LoadDiffAsync(CommitDetails commit, FileChange file, CancellationToken cancel = default) {
            string[] revisions = { await BaseOfAsync(commit.Parents).ConfigureAwait(false), commit.Hash };
            return await DiffAsync(revisions, file.Path, file.OldPath, false, cancel).ConfigureAwait(false);
        }

        internal Task<FileDiff> LoadStagedDiffAsync(WorkingFile file, CancellationToken cancel = default) {
            return DiffAsync(new[] { "--cached" }, file.Path, file.OldPath, file.IsSubmodule, cancel);
        }

        internal async Task<FileDiff> LoadUnstagedDiffAsync(WorkingFile file, CancellationToken cancel = default) {
            if (file.IsConflict)
                return await DiffAsync(new[] { "--ours" }, file.Path, null, true, cancel).ConfigureAwait(false);
            if (!file.IsUntracked)
                return await DiffAsync(Array.Empty<string>(), file.Path, null, file.IsSubmodule, cancel).ConfigureAwait(false);
            // this form of the command ends with 1 when the files differ
            GitResult result = await git.RunAsync(new[] { "diff" }.Concat(diffOptions).Concat(new[] { "--no-index", "--", "/dev/null", file.Path }), null, null, cancel).ConfigureAwait(false);
            if (result.ExitCode > 1)
                throw new GitException(result.Message);
            return FileDiff.Parse(result.Output);
        }

        private async Task<FileDiff> DiffAsync(string[] source, string path, string oldPath, bool wholeFile, CancellationToken cancel) {
            List<string> arguments = new List<string> { "--literal-pathspecs", "diff" };
            arguments.AddRange(diffOptions);
            arguments.AddRange(source);
            arguments.Add("--");
            arguments.Add(path);
            if (oldPath != null)
                arguments.Add(oldPath);
            return FileDiff.Parse((await ReadAsync(cancel, arguments.ToArray()).ConfigureAwait(false)).Output, wholeFile);
        }
    }
}
