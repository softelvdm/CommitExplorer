using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CommitExplorer.Git {

    internal enum PullMode { FastForward, Merge, Rebase }
    internal enum ResetMode { Soft, Mixed, Hard }

    internal sealed partial class Repository {

        private readonly SemaphoreSlim oneAtATime = new SemaphoreSlim(1, 1);

        private Task<GitResult> ChangeAsync(params string[] arguments) {
            return ChangeAsync(arguments, null, null, CancellationToken.None);
        }

        private async Task<GitResult> ChangeAsync(IEnumerable<string> arguments, byte[] input, IProgress<string> progress, CancellationToken cancel) {
            await oneAtATime.WaitAsync(cancel).ConfigureAwait(false);
            try {
                GitResult result = await git.RunAsync(arguments, input, progress, cancel).ConfigureAwait(false);
                if (!result.Succeeded)
                    throw new GitException(result.Message);
                return result;
            } finally {
                oneAtATime.Release();
            }
        }

        // The paths go through the standard input, because a command line can't hold many of them.
        private Task<GitResult> ChangeFilesAsync(IEnumerable<string> paths, params string[] arguments) {
            byte[] input = Encoding.UTF8.GetBytes(string.Join("\0", paths));
            return ChangeAsync(new[] { "--literal-pathspecs" }.Concat(arguments).Concat(new[] { "--pathspec-from-file=-", "--pathspec-file-nul" }), input, null, CancellationToken.None);
        }

        internal string FullPath(string path) {
            return Path.Combine(Folder, path.Replace('/', '\\'));
        }

        // Staging

        internal async Task StageAsync(IReadOnlyCollection<WorkingFile> files) {
            if (files.Count > 0)
                await ChangeFilesAsync(files.Select(f => f.Path), "add", "--all").ConfigureAwait(false);
        }

        // Without paths this command would also end a merge that isn't committed yet.
        internal async Task UnstageAsync(IReadOnlyCollection<WorkingFile> files) {
            if (files.Count > 0)
                await ChangeFilesAsync(files.SelectMany(f => f.OldPath != null ? new[] { f.Path, f.OldPath } : new[] { f.Path }), "reset", "--quiet").ConfigureAwait(false);
        }

        internal Task StageHunkAsync(FileDiff unstaged, DiffHunk hunk) {
            return ApplyAsync(unstaged.MakePatch(new[] { hunk }, false), "--cached");
        }

        internal Task UnstageHunkAsync(FileDiff staged, DiffHunk hunk) {
            return ApplyAsync(staged.MakePatch(new[] { hunk }, true), "--cached", "--reverse");
        }

        internal Task DiscardLinesAsync(FileDiff unstaged, IEnumerable<DiffLine> lines) {
            return ApplyAsync(unstaged.MakePatch(lines), "--reverse");
        }

        private Task ApplyAsync(byte[] patch, params string[] options) {
            return ChangeAsync(new[] { "apply", "--whitespace=nowarn", "--no-ignore-whitespace" }.Concat(options).Concat(new[] { "-" }), patch, null, CancellationToken.None);
        }

        // The recycler takes each file as it is now, before Git brings back the staged or committed version.
        internal async Task DiscardAsync(IReadOnlyCollection<WorkingFile> files, Action<string> recycle) {
            List<WorkingFile> discarded = files.Where(CanDiscard).ToList();
            foreach (WorkingFile file in discarded) {
                string path = FullPath(file.Path);
                if (File.Exists(path))
                    recycle(path);
            }
            List<string> tracked = discarded.Where(f => !f.IsUntracked).Select(f => f.Path).ToList();
            if (tracked.Count > 0)
                await ChangeFilesAsync(tracked, "restore", "--worktree").ConfigureAwait(false);
        }

        internal static bool CanDiscard(WorkingFile file) {
            return file.HasUnstaged && !file.IsConflict && !file.IsSubmodule;
        }

        internal bool HasConflictMarkers(WorkingFile file) {
            try {
                string[] lines = File.ReadAllLines(FullPath(file.Path), Encoding.Latin1);
                return lines.Any(l => l.StartsWith("<<<<<<< ", StringComparison.Ordinal)) && lines.Any(l => l.StartsWith(">>>>>>> ", StringComparison.Ordinal));
            } catch (IOException) {
                return false;
            }
        }

        // Commits

        internal Task CommitAsync(string message, bool amend) {
            List<string> arguments = new List<string> { "commit", "--file=-", "--cleanup=whitespace" };
            if (amend)
                arguments.Add("--amend");
            return ChangeAsync(arguments, Encoding.UTF8.GetBytes(message), null, CancellationToken.None);
        }

        internal Task ResetAsync(string hash, ResetMode mode) {
            return ChangeAsync("reset", "--quiet", "--" + mode.ToString().ToLowerInvariant(), hash, "--");
        }

        // Branches

        internal Task<bool> IsBranchNameAsync(string name) => IsNameAsync("refs/heads/", name);
        internal Task<bool> IsTagNameAsync(string name) => IsNameAsync("refs/tags/", name);

        private async Task<bool> IsNameAsync(string kind, string name) {
            return name.Length > 0 && !name.StartsWith('-') && (await git.RunAsync("check-ref-format", kind + name).ConfigureAwait(false)).Succeeded;
        }

        internal Task CreateBranchAsync(string name, string start, bool switchTo) {
            return switchTo ? ChangeAsync("switch", "--no-track", "--create", name, start) : ChangeAsync("branch", "--no-track", name, start);
        }

        internal Task SwitchAsync(Reference branch) {
            if (branch.Kind == ReferenceKind.RemoteBranch)
                return ChangeAsync("switch", "--track", "--create", branch.NameOnRemote, branch.Name);
            return ChangeAsync("switch", "--no-guess", branch.Name);
        }

        internal Task SwitchToCommitAsync(string hash) {
            return ChangeAsync("switch", "--detach", hash);
        }

        internal Task RenameBranchAsync(string name, string newName) {
            // to Windows, names that differ only in case are the same file
            bool sameFile = string.Equals(name, newName, StringComparison.OrdinalIgnoreCase);
            return sameFile ? ChangeAsync("branch", "--move", "--force", name, newName) : ChangeAsync("branch", "--move", name, newName);
        }

        internal Task DeleteBranchAsync(string name) {
            return ChangeAsync("branch", "--delete", "--force", name);
        }

        // Deletes the branch on the remote only while it still is at the commit the user was shown.
        internal Task DeleteRemoteBranchAsync(Reference branch, IProgress<string> progress, CancellationToken cancel) {
            string name = "refs/heads/" + branch.NameOnRemote;
            return ChangeAsync(new[] { "push", "--progress", "--force-with-lease=" + name + ":" + branch.Hash, branch.Remote, ":" + name }, null, progress, cancel);
        }

        // Counts the commits that nothing leads to once these branches and tags are gone.
        internal async Task<int> CountOnlyOnAsync(params Reference[] references) {
            List<string> arguments = new List<string> { "rev-list", "--count" };
            arguments.AddRange(references.Select(r => r.FullName));
            arguments.Add("--not");
            foreach ((ReferenceKind kind, string all) in new[] { (ReferenceKind.Branch, "--branches"), (ReferenceKind.RemoteBranch, "--remotes"), (ReferenceKind.Tag, "--tags") }) {
                arguments.AddRange(references.Where(r => r.Kind == kind).Select(r => "--exclude=" + r.Name));
                arguments.Add(all);
            }
            // fails before the first commit
            if ((await git.RunAsync("rev-parse", "--verify", "--quiet", "HEAD").ConfigureAwait(false)).Succeeded)
                arguments.Add("HEAD");
            arguments.Add("--");
            return int.Parse((await ReadAsync(CancellationToken.None, arguments.ToArray()).ConfigureAwait(false)).Line);
        }

        // Tags

        // A tag with a message is an annotated one, which has an author and a date of its own.
        internal Task CreateTagAsync(string name, string hash, string message) {
            if (message.Length == 0)
                return ChangeAsync("tag", "--no-sign", name, hash);
            return ChangeAsync(new[] { "tag", "--annotate", "--cleanup=whitespace", "--file=-", name, hash }, Encoding.UTF8.GetBytes(message), null, CancellationToken.None);
        }

        internal Task DeleteTagAsync(string name) {
            return ChangeAsync("tag", "--delete", name);
        }

        internal Task PushTagAsync(string name, string remote, IProgress<string> progress, CancellationToken cancel) {
            return ChangeAsync(PushCommand().Concat(new[] { remote, "refs/tags/" + name }), null, progress, cancel);
        }

        internal async Task DeleteRemoteTagAsync(string name, string remote, IProgress<string> progress, CancellationToken cancel) {
            // Git fails for a tag the remote doesn't have
            if ((await ReadAsync(cancel, "ls-remote", "--tags", remote, "refs/tags/" + name).ConfigureAwait(false)).Line.Length > 0)
                await ChangeAsync(new[] { "push", "--progress", remote, ":refs/tags/" + name }, null, progress, cancel).ConfigureAwait(false);
        }

        // Merging, and the changes of single commits

        // Returns how many commits only the current branch has, and how many only the other one has.
        internal async Task<(int Ours, int Theirs)> CompareWithHeadAsync(string hash) {
            string[] counts = (await ReadAsync(CancellationToken.None, "rev-list", "--left-right", "--count", "HEAD..." + hash, "--").ConfigureAwait(false)).Line.Split('\t');
            return (int.Parse(counts[0]), int.Parse(counts[1]));
        }

        internal async Task<bool> IsInHeadAsync(string hash) {
            return (await git.RunAsync("merge-base", "--is-ancestor", hash, "HEAD").ConfigureAwait(false)).Succeeded;
        }

        internal Task FastForwardAsync(Reference to) {
            return ChangeAsync("merge", "--ff-only", to.FullName);
        }

        internal Task MergeAsync(Reference from, string message) {
            return ChangeAsync("merge", "--no-ff", "-m", message, from.FullName);
        }

        internal Task CherryPickAsync(Commit commit) => RepeatAsync(commit, "cherry-pick");

        internal Task RevertAsync(Commit commit) => RepeatAsync(commit, "revert", "--no-edit");

        // The changes of a merge are the ones it brought into its first parent.
        private async Task RepeatAsync(Commit commit, params string[] command) {
            IEnumerable<string> arguments = commit.Parents.Length > 1 ? command.Concat(new[] { "--mainline", "1" }) : command;
            try {
                await ChangeAsync(arguments.Append(commit.Hash).ToArray()).ConfigureAwait(false);
            } catch (GitException) {
                // Git stops when nothing is left to commit
                WorkingState state = await LoadWorkingStateAsync().ConfigureAwait(false);
                bool isEmpty = state.Files.All(f => f.IsUntracked) && (state.Operation.Exists || await IsInHeadAsync(commit.Hash).ConfigureAwait(false));
                if (!isEmpty)
                    throw;
                if (state.Operation.Exists)
                    await SkipAsync(state.Operation).ConfigureAwait(false);
                throw new GitException(command[0] == "revert" ? "The changes of this commit are already undone." : "The branch already has the changes of this commit.");
            }
        }

        // Rebase, and going on after Git stopped

        // With several branches in a stack, the ones below the current branch are moved to the new commits as well, or stay where they are.
        internal Task RebaseAsync(string onto, bool? moveBranchesBelow = null) {
            return moveBranchesBelow == null ? ChangeAsync("rebase", onto) : ChangeAsync("rebase", moveBranchesBelow.Value ? "--update-refs" : "--no-update-refs", onto);
        }

        // Returns the full names of the branches at commits of the current one, itself included, or only of those at commits that a
        // rebase onto another branch replaces.
        internal async Task<HashSet<string>> LoadBranchesBelowAsync(string onto = null) {
            List<string> arguments = new List<string> { "for-each-ref", "--format=%(refname)", "--merged=HEAD" };
            if (onto != null)
                arguments.Add("--no-merged=" + onto);
            arguments.Add("refs/heads");
            return Lines((await ReadAsync(CancellationToken.None, arguments.ToArray()).ConfigureAwait(false)).Text).ToHashSet();
        }

        internal Task ContinueAsync(PendingOperation operation) {
            return operation.Kind == OperationKind.Merge ? ChangeAsync("commit", "--no-edit") : ChangeAsync(CommandOf(operation), "--continue");
        }

        internal Task SkipAsync(PendingOperation operation) {
            return ChangeAsync(CommandOf(operation), "--skip");
        }

        internal Task AbortAsync(PendingOperation operation) {
            return ChangeAsync(CommandOf(operation), "--abort");
        }

        private static string CommandOf(PendingOperation operation) {
            return operation.Kind switch {
                OperationKind.Rebase => "rebase",
                OperationKind.Merge => "merge",
                OperationKind.CherryPick => "cherry-pick",
                OperationKind.Revert => "revert",
                _ => throw new InvalidOperationException(),
            };
        }

        // Stashes

        internal Task CreateStashAsync(string message) {
            return message.Length > 0 ? ChangeAsync("stash", "push", "--include-untracked", "--message", message) : ChangeAsync("stash", "push", "--include-untracked");
        }

        internal Task ApplyStashAsync(Stash stash) {
            return ChangeAsync("stash", "apply", stash.Hash);
        }

        internal async Task PopStashAsync(Stash stash) {
            await ChangeAsync("stash", "pop", await FindStashAsync(stash).ConfigureAwait(false)).ConfigureAwait(false);
        }

        internal async Task DropStashAsync(Stash stash) {
            await ChangeAsync("stash", "drop", await FindStashAsync(stash).ConfigureAwait(false)).ConfigureAwait(false);
        }

        // Another program may have added or removed stashes since the list was read, which changes their numbers.
        private async Task<string> FindStashAsync(Stash stash) {
            GitResult list = await ReadAsync(CancellationToken.None, "stash", "list", "--format=%H").ConfigureAwait(false);
            int index = Lines(list.Text).ToList().IndexOf(stash.Hash);
            if (index < 0)
                throw new GitException("The stash \"" + stash.Description + "\" no longer exists.");
            return "stash@{" + index + "}";
        }

        // Remotes

        internal Task FetchAsync(IProgress<string> progress, CancellationToken cancel) {
            return ChangeAsync(new[] { "fetch", "--all", "--progress" }, null, progress, cancel);
        }

        internal Task PullAsync(PullMode mode, IProgress<string> progress, CancellationToken cancel) {
            string[] options = mode switch {
                PullMode.Merge => new[] { "--no-rebase", "--ff" },
                PullMode.Rebase => new[] { "--rebase" },
                _ => new[] { "--no-rebase", "--ff-only" },
            };
            // UpdateSubmodulesAsync does that better
            return ChangeAsync(new[] { "pull", "--progress", "--recurse-submodules=no" }.Concat(options), null, progress, cancel);
        }

        internal async Task PushAsync(Reference branch, string remote, string remoteReference, bool setUpstream, IProgress<string> progress, CancellationToken cancel) {
            List<string> arguments = PushCommand();
            if (setUpstream)
                arguments.Add("--set-upstream");
            arguments.Add(remote);
            arguments.Add(branch.FullName + ":" + remoteReference);
            try {
                await ChangeAsync(arguments, null, progress, cancel).ConfigureAwait(false);
            } catch (GitException e) when (e.Message.Contains("(fetch first)") || e.Message.Contains("(non-fast-forward)")) {
                throw new GitException(NameOn(remote, remoteReference) + " has commits you don't have yet. Pull first, then push again.");
            }
        }

        private static string NameOn(string remote, string remoteReference) => remote + "/" + remoteReference.Replace("refs/heads/", "");

        // With submodules, Git refuses to push commits that name one no remote of the submodule has.
        private List<string> PushCommand() {
            List<string> arguments = new List<string> { "push", "--progress" };
            if (HasSubmodules)
                arguments.Add("--recurse-submodules=check");
            return arguments;
        }

        // Replaces the branch on the remote only while it still is at the commit the user was shown.
        internal async Task ForcePushAsync(Reference branch, string expectedHash, IProgress<string> progress, CancellationToken cancel) {
            try {
                await ForcePushAsync(new[] { (branch, expectedHash) }, progress, cancel).ConfigureAwait(false);
            } catch (GitException e) when (e.Message.Contains("(stale info)")) {
                throw new GitException("Someone pushed to " + NameOn(branch.UpstreamRemote, branch.UpstreamReference) + " in the meantime. Fetch, and look at the new commits before you force push again.");
            }
        }

        // Whether the local branch once was at this commit or above it, so that the commits it doesn't have now were replaced and aren't
        // somebody else's.
        internal async Task<bool> HasHadAsync(Reference branch, string hash) {
            List<string> positions = Lines((await ReadAsync(CancellationToken.None, "log", "--walk-reflogs", "--max-count=200", "--format=%H", branch.FullName, "--").ConfigureAwait(false)).Text).Distinct().ToList();
            return positions.Count > 0 && (await ReadAsync(CancellationToken.None, new[] { "rev-list", "--max-count=1", hash, "--not" }.Concat(positions).Append("--").ToArray()).ConfigureAwait(false)).Line.Length == 0;
        }

        // A branch that is rejected doesn't keep the others back.
        internal async Task ForcePushAsync(IEnumerable<(Reference Branch, string ExpectedHash)> branches, IProgress<string> progress, CancellationToken cancel) {
            foreach (var remote in branches.GroupBy(b => b.Branch.UpstreamRemote)) {
                List<string> arguments = PushCommand();
                arguments.AddRange(remote.Select(b => "--force-with-lease=" + b.Branch.UpstreamReference + ":" + b.ExpectedHash));
                arguments.Add(remote.Key);
                arguments.AddRange(remote.Select(b => b.Branch.FullName + ":" + b.Branch.UpstreamReference));
                await ChangeAsync(arguments, null, progress, cancel).ConfigureAwait(false);
            }
        }
    }
}
