using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CommitExplorer.Git {

    // A repository inside another one.
    internal sealed record Submodule {
        // in the repository it belongs to
        internal string LocalPath { get; init; }
        // in the outermost repository
        internal string Path { get; init; }
        internal string Folder { get; init; }
        // how many submodules it is inside of
        internal int Depth { get; init; }
        internal bool IsCheckedOut { get; init; }
        // why Git can't read it, or an empty string
        internal string Problem { get; init; } = "";
        // null while a commit instead of a branch is checked out
        internal string Branch { get; init; }
        internal string HeadHash { get; init; }
        // the commit the repository around it uses
        internal string UsedHash { get; init; }
        internal bool IsAtUsedCommit => HeadHash == UsedHash;
        internal int Ahead { get; init; }
        internal int Behind { get; init; }
        // commits up to the one the repository around it uses, or -1 when the submodule hasn't fetched that one yet
        internal int Missing { get; init; }
        internal bool NeedsPull => Behind > 0 || Missing != 0;
        // files that aren't committed, and how many of them are staged
        internal int Changed { get; init; }
        internal int Staged { get; init; }
    }

    // What has to be known to push the branch that is checked out.
    internal sealed class PushState {
        // null while a commit instead of a branch is checked out
        internal Reference Branch { get; init; }
        internal List<string> Remotes { get; init; }
        // commits that aren't on any remote
        internal int Unpublished { get; init; }
    }

    internal sealed partial class Repository {

        internal bool HasSubmodules => File.Exists(Path.Combine(Folder, ".gitmodules"));

        // Each submodule is followed by the ones inside of it.
        internal Task<List<Submodule>> LoadSubmodulesAsync(CancellationToken cancel = default) {
            return LoadSubmodulesAsync(git, "", 0, cancel);
        }

        private static async Task<List<Submodule>> LoadSubmodulesAsync(GitRunner git, string above, int depth, CancellationToken cancel) {
            if (!File.Exists(Path.Combine(git.Folder, ".gitmodules")))
                return new List<Submodule>();
            GitResult names = await git.RunAsync(new[] { "config", "--file", ".gitmodules", "-z", "--get-regexp", @"^submodule\..*\.path$" }, null, null, cancel).ConfigureAwait(false);
            string[] named = Records(names).Select(r => r.Substring(r.IndexOf('\n') + 1)).ToArray();
            if (named.Length == 0)
                return new List<Submodule>();
            // the file may still name submodules that aren't there any more
            GitResult entries = await git.RunAsync(new[] { "--literal-pathspecs", "ls-files", "--stage", "-z", "--" }.Concat(named), null, null, cancel).ConfigureAwait(false);
            // each one is like "160000 <hash> 0<tab>path", and a conflict has several for the same path
            var used = Records(entries).Where(r => r.StartsWith("160000 ", StringComparison.Ordinal)).Select(r => (Path: r.Substring(r.IndexOf('\t') + 1), Hash: r.Split(' ')[1])).DistinctBy(e => e.Path).OrderBy(e => e.Path, StringComparer.CurrentCultureIgnoreCase);
            List<Submodule>[] all = await Task.WhenAll(used.Select(e => LoadSubmoduleAsync(git.Folder, above, e.Path, e.Hash, depth, cancel))).ConfigureAwait(false);
            return all.SelectMany(s => s).ToList();
        }

        private static async Task<List<Submodule>> LoadSubmoduleAsync(string parent, string above, string path, string usedHash, int depth, CancellationToken cancel) {
            Submodule submodule = new Submodule { LocalPath = path, Path = above + path, Folder = Path.GetFullPath(Path.Combine(parent, path)), Depth = depth, UsedHash = usedHash };
            // in a folder without it, Git would take the repository around it
            if (!Path.Exists(Path.Combine(submodule.Folder, ".git")))
                return new List<Submodule> { submodule };
            GitRunner git = new GitRunner(submodule.Folder);
            Task<List<Submodule>> nested = LoadSubmodulesAsync(git, submodule.Path + "/", depth + 1, cancel);
            GitResult status = await git.RunAsync(new[] { "--no-optional-locks", "status", "--porcelain=v2", "--branch", "-z", "--untracked-files=all", "--ignore-submodules=dirty" }, null, null, cancel).ConfigureAwait(false);
            List<WorkingFile> files = status.Succeeded ? ReadWorkingFiles(status) : new List<WorkingFile>();
            string branch = HeaderOf(status, "branch.head");
            string distance = HeaderOf(status, "branch.ab");
            string head = HeaderOf(status, "branch.oid");
            int missing = 0;
            if (status.Succeeded && head != usedHash) {
                GitResult count = await git.RunAsync(new[] { "rev-list", "--count", "HEAD.." + usedHash, "--" }, null, null, cancel).ConfigureAwait(false);
                missing = count.Succeeded ? int.Parse(count.Line, CultureInfo.InvariantCulture) : -1;
            }
            submodule = submodule with {
                IsCheckedOut = true,
                Problem = status.Succeeded ? "" : status.Message,
                Branch = branch == "(detached)" || branch.Length == 0 ? null : branch,
                HeadHash = head,
                Ahead = CountIn(distance, @"\+"),
                Behind = CountIn(distance, "-"),
                Missing = missing,
                Changed = files.Count,
                Staged = files.Count(f => f.HasStaged),
            };
            return (await nested.ConfigureAwait(false)).Prepend(submodule).ToList();
        }

        private static string HeaderOf(GitResult status, string name) {
            string start = "# " + name + " ";
            return Records(status).FirstOrDefault(r => r.StartsWith(start, StringComparison.Ordinal))?.Substring(start.Length) ?? "";
        }

        // Fetches all submodules, a few at a time. One that fails doesn't keep the others back.
        internal async Task FetchSubmodulesAsync(IProgress<string> progress, CancellationToken cancel) {
            using SemaphoreSlim few = new SemaphoreSlim(4);
            string[] problems = await Task.WhenAll((await LoadSubmodulesAsync(cancel).ConfigureAwait(false)).Where(s => s.IsCheckedOut).Select(async submodule => {
                await few.WaitAsync(cancel).ConfigureAwait(false);
                try {
                    progress?.Report(submodule.Path);
                    GitResult result = await new GitRunner(submodule.Folder).RunAsync(new[] { "fetch", "--all", "--recurse-submodules=no" }, null, null, cancel).ConfigureAwait(false);
                    return result.Succeeded ? null : submodule.Path + ": " + result.Message;
                } finally {
                    few.Release();
                }
            })).ConfigureAwait(false);
            if (problems.Any(p => p != null))
                throw new GitException(string.Join("\n\n", problems.Where(p => p != null)));
        }

        // Moves the submodules to the commits this repository uses, after a pull has changed those. As they were before the pull, they tell
        // which ones are new and are fetched for the first time, and which ones were left out on purpose. One that can't be moved doesn't
        // keep the others back.
        internal async Task UpdateSubmodulesAsync(IReadOnlyList<Submodule> before, IProgress<string> progress, CancellationToken cancel) {
            List<string> problems = new List<string>();
            await UpdateSubmodulesAsync(git, "", 0, before, problems, progress, cancel).ConfigureAwait(false);
            if (problems.Count > 0)
                throw new GitException(string.Join("\n\n", problems));
        }

        private static async Task UpdateSubmodulesAsync(GitRunner git, string above, int depth, IReadOnlyList<Submodule> before, List<string> problems, IProgress<string> progress, CancellationToken cancel) {
            foreach (Submodule submodule in (await LoadSubmodulesAsync(git, above, depth, cancel).ConfigureAwait(false)).Where(s => s.Depth == depth)) {
                Submodule old = before.FirstOrDefault(s => s.Path == submodule.Path);
                if (!submodule.IsCheckedOut && old != null)
                    continue;
                IProgress<string> named = progress == null ? null : new PrefixedProgress(progress, submodule.Path + ": ");
                try {
                    if (submodule.IsCheckedOut) {
                        await MoveToUsedCommitAsync(submodule, old != null && old.IsAtUsedCommit, named, cancel).ConfigureAwait(false);
                        // only now it names the commits of the ones inside of it
                        await UpdateSubmodulesAsync(new GitRunner(submodule.Folder), submodule.Path + "/", depth + 1, before, problems, progress, cancel).ConfigureAwait(false);
                    } else {
                        GitResult added = await git.RunAsync(new[] { "--literal-pathspecs", "submodule", "update", "--init", "--recursive", "--progress", "--", submodule.LocalPath }, null, named, cancel).ConfigureAwait(false);
                        if (!added.Succeeded)
                            throw new GitException(ReasonOf(added));
                    }
                } catch (GitException e) {
                    problems.Add(submodule.Path + ": " + e.Message);
                }
            }
        }

        // Unlike git submodule update, this keeps the branch when it only has to move forward, and leaves commits alone that the submodule
        // has in addition.
        private static async Task MoveToUsedCommitAsync(Submodule submodule, bool followed, IProgress<string> progress, CancellationToken cancel) {
            if (submodule.Problem.Length > 0)
                throw new GitException(submodule.Problem);
            if (submodule.IsAtUsedCommit)
                return;
            GitRunner git = new GitRunner(submodule.Folder);
            async Task<bool> SucceedsAsync(params string[] arguments) => (await git.RunAsync(arguments, null, null, cancel).ConfigureAwait(false)).Succeeded;
            Task<bool> HasUsedCommitAsync() => SucceedsAsync("cat-file", "-e", submodule.UsedHash + "^{commit}");
            if (!await HasUsedCommitAsync().ConfigureAwait(false)) {
                GitResult fetch = await git.RunAsync(new[] { "fetch", "--all", "--progress", "--recurse-submodules=no" }, null, progress, cancel).ConfigureAwait(false);
                if (!fetch.Succeeded)
                    throw new GitException(ReasonOf(fetch));
                if (!await HasUsedCommitAsync().ConfigureAwait(false))
                    throw new GitException("Commit " + submodule.UsedHash.Substring(0, 8) + " isn't on the server. It may not have been pushed yet.");
            }
            bool forward = await SucceedsAsync("merge-base", "--is-ancestor", "HEAD", submodule.UsedHash).ConfigureAwait(false);
            if (!forward && !followed) {
                if (await SucceedsAsync("merge-base", "--is-ancestor", submodule.UsedHash, "HEAD").ConfigureAwait(false))
                    return;
                throw new GitException((submodule.Branch ?? "The checked-out commit") + " and commit " + submodule.UsedHash.Substring(0, 8) + ", which the parent repository uses, have diverged. Open the submodule to merge or rebase.");
            }
            GitResult move = await git.RunAsync(forward ? new[] { "merge", "--ff-only", "--quiet", submodule.UsedHash } : new[] { "checkout", "--quiet", "--detach", submodule.UsedHash }, null, null, cancel).ConfigureAwait(false);
            if (!move.Succeeded)
                throw new GitException(move.Message);
        }

        private sealed class PrefixedProgress : IProgress<string> {

            private readonly IProgress<string> target;
            private readonly string prefix;

            internal PrefixedProgress(IProgress<string> target, string prefix) {
                this.target = target;
                this.prefix = prefix;
            }

            public void Report(string value) {
                target.Report(prefix + value);
            }
        }

        internal async Task<PushState> LoadPushStateAsync(CancellationToken cancel) {
            List<string> remotes = Lines((await ReadAsync(cancel, "remote").ConfigureAwait(false)).Text).ToList();
            GitResult branches = await ReadAsync(cancel, "for-each-ref", "--format=" + ReferenceFormat, "refs/heads").ConfigureAwait(false);
            // fails before the first commit
            GitResult unpublished = await git.RunAsync(new[] { "rev-list", "--count", "HEAD", "--not", "--remotes", "--" }, null, null, cancel).ConfigureAwait(false);
            return new PushState {
                Branch = Lines(branches.Text).Select(l => ReadReference(l, remotes)).FirstOrDefault(r => r.IsCurrent),
                Remotes = remotes,
                Unpublished = unpublished.Succeeded ? int.Parse(unpublished.Line, CultureInfo.InvariantCulture) : 0,
            };
        }
    }
}
