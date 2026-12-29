using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CommitExplorer.Controls;
using CommitExplorer.Dialogs;
using CommitExplorer.Git;
using Softelvdm.SftTabsNET;

namespace CommitExplorer.Views {

    // Everything about one repository and what the user can do with it.
    internal partial class RepositoryView : ScaledView {

        private Task refreshing = Task.CompletedTask;
        private bool refreshAgain;
        private CancellationTokenSource network;
        private RepositoryWatcher watcher;

        internal Repository Repository { get; }
        internal RepositoryState State { get; private set; }
        internal WorkingState Working { get; private set; }
        internal IReadOnlyList<Submodule> Submodules { get; private set; } = Array.Empty<Submodule>();

        // what is going on, or an empty string
        internal string Activity { get; private set; } = "";
        internal bool IsNetworkBusy => network != null;

        internal event EventHandler StatusChanged;
        // the folder of a submodule that should be opened
        internal event EventHandler<string> OpenRequested;

        internal RepositoryView(Repository repository) {
            Repository = repository;
            InitializeComponent();
            branches.View = history.View = changes.View = banner.View = this;
            Disposed += (s, e) => {
                network?.Cancel();
                watcher?.Dispose();
            };
        }

        internal BranchTree Branches => branches;
        internal HistoryPage History => history;
        internal ChangesPage Changes => changes;
        internal StatisticsPage Statistics => statistics;
        internal OperationBanner Banner => banner;
        internal SftTabs Pages => pages;

        // Reading the repository

        internal Task RefreshAsync() {
            if (refreshing.IsCompleted)
                refreshing = ReadAsync();
            else
                refreshAgain = true;
            return refreshing;
        }

        private void KeepWatching() {
            if (watcher != null && watcher.IsWorking)
                return;
            watcher?.Dispose();
            watcher = null;
            try {
                watcher = Repository.Watch(Repository_Changed);
            } catch (Exception e) when (e is IOException || e is ArgumentException || e is Win32Exception) {
                // the repository is still read whenever the window becomes active
            }
        }

        private async void Repository_Changed(IReadOnlyCollection<string> files) {
            // a tab or a window that isn't seen reads the repository when it is
            if (!Visible || FindForm()?.WindowState == FormWindowState.Minimized)
                return;
            if (Activity.Length > 0 || !refreshing.IsCompleted || IsUserBusy) {
                watcher.Postpone(files);
                return;
            }
            bool ignored = files != null && await Repository.AreIgnoredAsync(files, Submodules.Where(s => s.IsCheckedOut).Select(s => s.Folder));
            if (!ignored && !IsDisposed)
                await RefreshAsync();
        }

        // Lists that change while a menu, a dialog or the mouse is used on them would do something else than the user sees.
        private bool IsUserBusy => MouseButtons != MouseButtons.None || !FindForm().CanFocus || new[] { branches.Menu, history.Menu, history.Details.Diff.Menu, changes.Menu, changes.Diff.Menu }.Any(m => m.Visible);

        private async Task ReadAsync() {
            KeepWatching();
            do {
                refreshAgain = false;
                try {
                    Task<RepositoryState> state = Repository.LoadAsync(State);
                    Task<List<Submodule>> submodules = Repository.LoadSubmodulesAsync();
                    WorkingState working = await Repository.LoadWorkingStateAsync();
                    RepositoryState loaded = await state;
                    Submodules = await submodules;
                    if (IsDisposed)
                        return;
                    ShowRepository(loaded, working);
                } catch (Exception e) when (e is GitException || e is IOException || e is Win32Exception || e is UnauthorizedAccessException) {
                    if (IsDisposed)
                        return;
                    banner.ShowProblem("The repository couldn't be loaded: " + e.Message);
                }
            } while (refreshAgain);
        }

        private void ShowRepository(RepositoryState state, WorkingState working) {
            State = state;
            Working = working;
            branches.Show(state, Submodules);
            history.Show(state, working);
            changes.Show(state, working);
            changesPage.Tab.Text = working.Files.Count == 0 ? "&Changes" : "&Changes (" + working.Files.Count.ToString("N0") + ")";
            banner.Show(working);
            ShowStatistics();
            StatusChanged?.Invoke(this, EventArgs.Empty);
        }

        private void Pages_Switched(object sender, TabSwitchedEventArgs e) {
            ShowStatistics();
        }

        // The charts are made when somebody looks at them.
        private void ShowStatistics() {
            if (State != null && pages.SelectedTab == statisticsPage.Tab)
                statistics.Show(State);
        }

        // Moving around

        internal void ShowCommit(string hash) {
            history.ShowCommit(hash);
        }

        internal void ShowHistory() {
            pages.SelectedTab = historyPage.Tab;
        }

        // gives the keyboard to the list or chart of the selected page
        internal void FocusPage() {
            Control target = pages.SelectedTab == historyPage.Tab ? history.Commits : pages.SelectedTab == changesPage.Tab ? changes.Files : statistics.OverTime;
            target.Focus();
        }

        internal void ShowChanges() {
            pages.SelectedTab = changesPage.Tab;
            FocusPage();
        }

        internal void ShowStatisticsPage() {
            pages.SelectedTab = statisticsPage.Tab;
        }

        // Changing the repository

        private void SetActivity(string text) {
            Activity = text;
            StatusChanged?.Invoke(this, EventArgs.Empty);
        }

        // Returns whether the action succeeded. A rebase or merge that stops is no error: the banner says how to go on.
        internal async Task<bool> RunAsync(string description, Func<Task> action) {
            bool wasStopped = Working != null && Working.Operation.Exists;
            string problem = null;
            SetActivity(description + "\u2026");
            try {
                await action();
            } catch (OperationCanceledException) {
                problem = "";
            } catch (Exception e) when (e is GitException || e is IOException || e is Win32Exception || e is UnauthorizedAccessException) {
                problem = e.Message;
            }
            if (IsDisposed)
                return false;
            await RefreshAsync();
            SetActivity("");
            if (string.IsNullOrEmpty(problem))
                return problem == null;
            bool stopped = Working != null && Working.Operation.Exists && Working.ConflictCount > 0;
            if (stopped)
                ShowChanges();
            if (!stopped || wasStopped && Working.ConflictCount == 0)
                Prompts.Error(this, description + " failed", problem);
            return false;
        }

        // Runs what talks to a server. It can be canceled, and only one runs at a time.
        private async Task<bool> RunNetworkAsync(string description, Func<IProgress<string>, CancellationToken, Task> action) {
            if (network != null)
                return false;
            using CancellationTokenSource source = network = new CancellationTokenSource();
            Progress<string> progress = new Progress<string>(line => {
                if (network == source)
                    SetActivity(description + ": " + line);
            });
            try {
                return await RunAsync(description, () => action(progress, source.Token));
            } finally {
                network = null;
                StatusChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        internal void CancelNetwork() {
            network?.Cancel();
        }

        // What the user can do

        internal string CurrentName => State.HeadBranch ?? "HEAD";
        internal static string Short(string hash) => hash.Substring(0, Math.Min(8, hash.Length));
        internal static string Count(int number, string noun) => number == 1 ? "1 " + noun : number.ToString("N0") + " " + noun + "s";
        // files Git knows that differ from the last commit (most commands refuse to run over them)
        private bool HasTrackedChanges => Working.Files.Any(f => !f.IsUntracked);

        internal static string Escape(string text) => text.Replace("&", "&&");

        // whether the current branch can be rebased onto the commit or reset to it
        internal bool CanCommit => State.HeadHash != null && !Working.Operation.Exists;
        internal bool CanMoveTo(string hash) => CanCommit && hash != State.HeadHash;

        // Branches

        internal async Task CreateBranchAsync(string start, string startName) {
            using InputForm form = new InputForm("Create Branch", "Branch name (based on " + startName + ")", "Create", "&Switch to the new branch") { Option = true };
            if (form.Ask(this, text => ValidateBranchNameAsync(text, null)) != DialogResult.OK)
                return;
            string name = form.Input.Trim();
            bool switchTo = form.Option;
            await RunAsync("Creating the branch", () => Repository.CreateBranchAsync(name, start, switchTo));
        }

        internal Task CreateBranchAsync() {
            Commit selected = pages.SelectedTab == historyPage.Tab ? history.Selected : null;
            string hash = selected?.Hash ?? State.HeadHash;
            if (hash == null) {
                Prompts.Information(this, "There are no commits yet", "Create a commit before you create a branch.");
                return Task.CompletedTask;
            }
            Reference at = State.References.Where(r => r.Hash == hash).OrderBy(r => !r.IsCurrent).ThenBy(r => r.Kind).FirstOrDefault();
            return CreateBranchAsync(hash, at?.Name ?? "commit " + Short(hash));
        }

        // A branch that is renamed can get a name that differs only in case.
        private async Task<string> ValidateBranchNameAsync(string text, Reference renamed) {
            string name = text.Trim();
            if (name.Length == 0)
                return "Enter a branch name.";
            if (State.References.Any(r => r.Kind == ReferenceKind.Branch && r.FullName != renamed?.FullName && string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase)))
                return "A branch with this name already exists.";
            return await Repository.IsBranchNameAsync(name) ? null : "This isn't a valid branch name.";
        }

        internal Task SwitchToAsync(Reference reference) {
            if (reference.Kind == ReferenceKind.Tag)
                return SwitchToCommitAsync(reference.Hash);
            // a remote branch that has a local branch already
            Reference local = reference.Kind == ReferenceKind.RemoteBranch ? State.References.FirstOrDefault(r => r.Kind == ReferenceKind.Branch && r.Name == reference.NameOnRemote) : null;
            if (local != null && local.IsCurrent)
                return Task.CompletedTask;
            Reference target = local ?? reference;
            return RunAsync("Switching to " + target.Name, () => Repository.SwitchAsync(target));
        }

        internal Task SwitchToCommitAsync(string hash) {
            if (!Prompts.Confirm(this, "Switch to commit " + Short(hash) + "?", "This detaches HEAD. New commits won't be on any branch unless you create one.", "&Switch"))
                return Task.CompletedTask;
            return RunAsync("Switching to " + Short(hash), () => Repository.SwitchToCommitAsync(hash));
        }

        internal async Task RenameBranchAsync(Reference branch) {
            using InputForm form = new InputForm("Rename Branch", "New name for " + branch.Name, "Rename", null) { Input = branch.Name };
            if (form.Ask(this, text => ValidateBranchNameAsync(text, branch)) != DialogResult.OK)
                return;
            string name = form.Input.Trim();
            if (name != branch.Name)
                await RunAsync("Renaming the branch", () => Repository.RenameBranchAsync(branch.Name, name));
        }

        // Deleting branches and tags

        internal Task DeleteAsync(Reference reference) {
            if (reference.IsCurrent)
                return Task.CompletedTask;
            return reference.Kind switch {
                ReferenceKind.Branch => RunNetworkAsync("Deleting the branch", (progress, cancel) => DeleteBranchAsync(reference, progress, cancel)),
                ReferenceKind.RemoteBranch => RunNetworkAsync("Deleting the branch", (progress, cancel) => DeleteRemoteBranchAsync(reference, progress, cancel)),
                _ => RunNetworkAsync("Deleting the tag", (progress, cancel) => DeleteTagAsync(reference, progress, cancel)),
            };
        }

        private static string LostCommits(int count) {
            return count == 0 ? "No commits will be lost." : Count(count, "commit") + (count == 1 ? " isn't" : " aren't") + " on any other branch or tag and will be lost.";
        }

        private static string Restore(Reference reference, string kind) => "To restore it later, create a " + kind + " at " + reference.Hash.Substring(0, 12) + ".";

        private async Task DeleteBranchAsync(Reference branch, IProgress<string> progress, CancellationToken cancel) {
            string heading = "Delete branch " + branch.Name + "?";
            string lost = LostCommits(await Repository.CountOnlyOnAsync(branch));
            // a branch that follows one with another name, such as a new one of origin/main, leaves that one alone
            Reference upstream = State.FindUpstream(branch);
            if (upstream == null || upstream.NameOnRemote != branch.Name) {
                if (!Prompts.Confirm(this, heading, lost + "\n\n" + Restore(branch, "branch"), "&Delete"))
                    throw new OperationCanceledException();
            } else {
                string lostWithRemote = LostCommits(await Repository.CountOnlyOnAsync(branch, upstream));
                int choice = Prompts.Choose(this, heading, Restore(branch, "branch"),
                    ("Delete &local branch only", lost), ("&Also delete " + Escape(upstream.Name), lostWithRemote));
                if (choice < 0)
                    throw new OperationCanceledException();
                if (choice == 1)
                    await Repository.DeleteRemoteBranchAsync(upstream, progress, cancel);
            }
            await Repository.DeleteBranchAsync(branch.Name);
        }

        private async Task DeleteRemoteBranchAsync(Reference branch, IProgress<string> progress, CancellationToken cancel) {
            string text = "This deletes the branch on " + branch.Remote + " for everyone. " + LostCommits(await Repository.CountOnlyOnAsync(branch));
            if (!Prompts.Confirm(this, "Delete " + branch.Name + "?", text, "&Delete"))
                throw new OperationCanceledException();
            await Repository.DeleteRemoteBranchAsync(branch, progress, cancel);
        }

        private async Task DeleteTagAsync(Reference tag, IProgress<string> progress, CancellationToken cancel) {
            string heading = "Delete tag " + tag.Name + "?";
            int count = await Repository.CountOnlyOnAsync(tag);
            string text = (count > 0 ? LostCommits(count) + "\n\n" : "") + Restore(tag, "tag");
            int choice = 0;
            if (State.Remotes.Count > 0)
                choice = Prompts.Choose(this, heading, text, State.Remotes.Select(r => ("Also delete it on " + Escape(r), "Removes the tag for everyone.")).Prepend(("Delete &local tag only", "The tag stays on the remote if it was pushed.")).ToArray());
            else if (!Prompts.Confirm(this, heading, text, "&Delete"))
                choice = -1;
            if (choice < 0)
                throw new OperationCanceledException();
            if (choice > 0)
                await Repository.DeleteRemoteTagAsync(tag.Name, State.Remotes[choice - 1], progress, cancel);
            await Repository.DeleteTagAsync(tag.Name);
        }

        // Tags

        internal async Task CreateTagAsync(string hash, string startName) {
            string remote = State.Remotes.Contains(State.CurrentBranch?.UpstreamRemote) ? State.CurrentBranch.UpstreamRemote : State.Remotes.FirstOrDefault();
            using InputForm form = new InputForm("Create Tag", "Tag name (on " + startName + ")", "Create", remote == null ? null : "&Push to " + Escape(remote), "Message (optional)");
            if (form.Ask(this, ValidateTagNameAsync) != DialogResult.OK)
                return;
            string name = form.Input.Trim();
            string message = form.Details.Trim();
            bool push = remote != null && form.Option;
            if (await RunAsync("Creating the tag", () => Repository.CreateTagAsync(name, hash, message)) && push)
                await PushTagAsync(name, remote);
        }

        private async Task<string> ValidateTagNameAsync(string text) {
            string name = text.Trim();
            if (name.Length == 0)
                return "Enter a tag name.";
            if (State.References.Any(r => r.Kind == ReferenceKind.Tag && string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase)))
                return "A tag with this name already exists.";
            return await Repository.IsTagNameAsync(name) ? null : "This isn't a valid tag name.";
        }

        internal Task PushTagAsync(Reference tag) {
            if (!HasRemote())
                return Task.CompletedTask;
            string remote = ChooseRemote(State.Remotes, tag.Name, "", "");
            return remote == null ? Task.CompletedTask : PushTagAsync(tag.Name, remote);
        }

        private Task PushTagAsync(string name, string remote) {
            return RunNetworkAsync("Pushing the tag", (progress, cancel) => Repository.PushTagAsync(name, remote, progress, cancel));
        }

        // Merge, cherry-pick and revert

        internal Task MergeAsync(Reference from) {
            if (!CanRewrite("merge"))
                return Task.CompletedTask;
            return RunAsync("Merging", async () => {
                (int ours, int theirs) = await Repository.CompareWithHeadAsync(from.Hash);
                if (theirs == 0) {
                    Prompts.Information(this, "Nothing to merge", CurrentName + " already contains all commits of " + from.Name + ".");
                    return;
                }
                string heading = "Merge " + from.Name + " into " + CurrentName + "?";
                string message = "Merge " + from.Description + (State.HeadBranch is null or "main" or "master" ? "" : " into " + State.HeadBranch);
                if (ours > 0) {
                    if (!Prompts.Confirm(this, heading, "This creates a merge commit with " + Count(theirs, "commit") + " from " + from.Name + "." + WayBack(), "&Merge"))
                        throw new OperationCanceledException();
                    await Repository.MergeAsync(from, message);
                    return;
                }
                int choice = Prompts.Choose(this, heading, CurrentName + " can be fast-forwarded by " + Count(theirs, "commit") + "." + WayBack(),
                    ("&Fast-forward", "Move " + CurrentName + " to " + from.Name + " without a merge commit."), ("Create a &merge commit", "Keep the merged commits visible as a separate line in the history."));
                if (choice < 0)
                    throw new OperationCanceledException();
                await (choice == 0 ? Repository.FastForwardAsync(from) : Repository.MergeAsync(from, message));
            });
        }

        internal Task CherryPickAsync(Commit commit) {
            if (!CanRewrite("cherry-pick"))
                return Task.CompletedTask;
            return RunAsync("Cherry-picking", async () => {
                if (await Repository.IsInHeadAsync(commit.Hash)) {
                    Prompts.Information(this, "Nothing to cherry-pick", CurrentName + " already contains this commit.");
                    return;
                }
                string text = commit.Subject + "\n\n" + (commit.Parents.Length > 1 ? "This is a merge commit. All changes it merged" : "Its changes") + " will be applied to " + CurrentName + " as a new commit.";
                if (!Prompts.Confirm(this, "Cherry-pick commit " + Short(commit.Hash) + " onto " + CurrentName + "?", text + WayBack(), "&Cherry-Pick"))
                    throw new OperationCanceledException();
                await Repository.CherryPickAsync(commit);
            });
        }

        internal Task RevertAsync(Commit commit) {
            if (!CanRewrite("revert a commit"))
                return Task.CompletedTask;
            return RunAsync("Reverting", async () => {
                if (!await Repository.IsInHeadAsync(commit.Hash)) {
                    Prompts.Information(this, "Nothing to revert", CurrentName + " doesn't contain this commit.");
                    return;
                }
                string text = commit.Subject + "\n\n" + (commit.Parents.Length > 1 ? "This is a merge commit. A new commit will undo all changes it merged." : "A new commit will undo its changes.");
                if (!Prompts.Confirm(this, "Revert commit " + Short(commit.Hash) + "?", text + WayBack(), "&Revert"))
                    throw new OperationCanceledException();
                await Repository.RevertAsync(commit);
            });
        }

        // Rebase and reset

        private bool CanRewrite(string action) {
            if (!HasTrackedChanges)
                return true;
            Prompts.Information(this, "You have uncommitted changes", "Commit or stash them before you " + action + ".");
            return false;
        }

        internal Task RebaseAsync(string onto, string name) {
            if (!CanRewrite("rebase"))
                return Task.CompletedTask;
            return RunAsync("Rebasing", async () => {
                HashSet<string> below = await Repository.LoadBranchesBelowAsync(onto);
                List<Reference> stack = TopDown(below).Where(r => !r.IsCurrent).ToList();
                string heading = "Rebase " + CurrentName + " onto " + name + "?";
                string text = "The commits of " + CurrentName + " that aren't on " + name + " will be replayed on top of it and get new hashes. " + PushedWarning();
                if (stack.Count == 0) {
                    if (!Prompts.Confirm(this, heading, text + WayBack(), "&Rebase"))
                        throw new OperationCanceledException();
                    await Repository.RebaseAsync(onto);
                    return;
                }
                string others = Enumerate(stack.Select(r => r.Name).ToList());
                string places = string.Join("\n", stack.Select(r => (r.Name, r.Hash)).Prepend((CurrentName, State.HeadHash)).Select(b => b.Item1 + ": " + b.Item2.Substring(0, 12)));
                int choice = Prompts.Choose(this, heading, text + "\n\nTo undo this later, reset the branches to these commits:\n" + places,
                    ("Rebase the &whole stack", "Also moves " + others + " to the new commits."), ("Rebase &only " + Escape(CurrentName), "Leaves " + others + " on the old commits."));
                if (choice < 0)
                    throw new OperationCanceledException();
                await Repository.RebaseAsync(onto, choice == 0);
            });
        }

        private IEnumerable<Reference> TopDown(HashSet<string> names) => State.References.Where(r => names.Contains(r.FullName)).OrderBy(r => State.Commits.FindIndex(c => c.Hash == r.Hash));

        private static string Enumerate(List<string> names) {
            return names.Count == 1 ? names[0] : string.Join(", ", names.SkipLast(1)) + " and " + names[^1];
        }

        private string PushedWarning() {
            Reference branch = State.CurrentBranch;
            return branch == null || branch.Upstream.Length == 0 || branch.UpstreamGone ? "" : "If any of these commits are already on " + branch.UpstreamRemote + ", you'll need to force push. ";
        }

        private string WayBack() {
            return "\n\nTo undo this later, reset " + CurrentName + " to " + State.HeadHash.Substring(0, 12) + ".";
        }

        internal Task ResetAsync(string hash, string name) {
            int choice = Prompts.Choose(this, "Reset " + CurrentName + " to " + name + "?", "Later commits will be removed from " + CurrentName + ". " + PushedWarning() + WayBack(),
                ("&Mixed", "Keep all changes, but unstage them."),
                ("&Soft", "Keep all changes. The ones from the removed commits stay staged."),
                ("&Hard", "Discard all changes, including uncommitted ones."));
            if (choice < 0)
                return Task.CompletedTask;
            ResetMode mode = choice == 0 ? ResetMode.Mixed : choice == 1 ? ResetMode.Soft : ResetMode.Hard;
            int lost = Working.Files.Count(f => !f.IsUntracked);
            if (mode == ResetMode.Hard && lost > 0 && !Prompts.Confirm(this, "Discard uncommitted changes in " + Count(lost, "file") + "?", "This can't be undone.", "&Discard"))
                return Task.CompletedTask;
            return RunAsync("Resetting", () => Repository.ResetAsync(hash, mode));
        }

        internal Task ContinueAsync() => RunAsync("Continuing", () => Repository.ContinueAsync(Working.Operation));

        internal Task SkipAsync() {
            if (!Prompts.Confirm(this, "Skip this commit?", "Its changes won't be included in the branch.", "&Skip"))
                return Task.CompletedTask;
            return RunAsync("Skipping", () => Repository.SkipAsync(Working.Operation));
        }

        internal Task AbortAsync() {
            string name = OperationBanner.NameOf(Working.Operation.Kind);
            if (!Prompts.Confirm(this, "Abort the " + name + "?", "Your branch and files will be restored to their state before the " + name + ". Any conflicts you've resolved will be lost.", "&Abort"))
                return Task.CompletedTask;
            return RunAsync("Aborting", () => Repository.AbortAsync(Working.Operation));
        }

        // Stashes

        internal async Task CreateStashAsync() {
            if (Working.Files.Count == 0) {
                Prompts.Information(this, "Nothing to stash", "You have no uncommitted changes.");
                return;
            }
            if (State.HeadHash == null) {
                Prompts.Information(this, "There are no commits yet", "Create a commit before you stash changes.");
                return;
            }
            using InputForm form = new InputForm("Stash Changes", "Message (optional)", "Stash", null);
            if (form.Ask(this, null) != DialogResult.OK)
                return;
            string message = form.Input.Trim();
            await RunAsync("Stashing", () => Repository.CreateStashAsync(message));
        }

        internal Task ApplyStashAsync(Stash stash) => RunAsync("Applying the stash", () => Repository.ApplyStashAsync(stash));

        internal Task PopStashAsync(Stash stash) => RunAsync("Applying the stash", () => Repository.PopStashAsync(stash));

        internal Task DropStashAsync(Stash stash) {
            if (!Prompts.Confirm(this, "Delete this stash?", stash.Description + "\n\nIts changes will be lost.", "&Delete"))
                return Task.CompletedTask;
            return RunAsync("Deleting the stash", () => Repository.DropStashAsync(stash));
        }

        // Remotes

        private bool HasRemote() {
            if (State.Remotes.Count > 0)
                return true;
            Prompts.Information(this, "This repository has no remote", "To add one, run git remote add origin followed by its URL.");
            return false;
        }

        internal Task FetchAsync() {
            if (!HasRemote())
                return Task.CompletedTask;
            return RunNetworkAsync("Fetching", async (progress, cancel) => {
                await Repository.FetchAsync(progress, cancel);
                await Repository.FetchSubmodulesAsync(progress, cancel);
            });
        }

        internal async Task PullAsync() {
            if (!HasRemote())
                return;
            string name = State.CurrentBranch?.Name;
            if (name == null || State.CurrentBranch.Upstream.Length == 0) {
                Prompts.Information(this, "Nothing to pull", name == null ? "No branch is checked out." : name + " has no upstream branch yet. Push it to create one.");
                return;
            }
            if (!await RunNetworkAsync("Fetching", Repository.FetchAsync))
                return;
            Reference branch = State.CurrentBranch;
            if (branch == null || branch.Name != name || branch.UpstreamGone)
                return;
            IReadOnlyList<Submodule> before = Submodules;
            if (branch.Behind > 0 && !await PullAsync(branch))
                return;
            if (!Working.Operation.Exists && Submodules.Any(s => !s.IsAtUsedCommit))
                await RunNetworkAsync("Updating submodules", (progress, cancel) => Repository.UpdateSubmodulesAsync(before, progress, cancel));
        }

        private async Task<bool> PullAsync(Reference branch) {
            PullMode mode = PullMode.FastForward;
            if (branch.Ahead > 0) {
                int choice = Prompts.Choose(this, branch.Name + " and " + branch.Upstream + " have diverged", "You have " + Count(branch.Ahead, "commit") + " to push and " + Count(branch.Behind, "commit") + " to pull.",
                    ("&Merge", "Create a merge commit."),
                    ("&Rebase", "Replay your commits on top of " + branch.Upstream + ". They get new hashes, and the history stays linear."));
                if (choice < 0)
                    return false;
                mode = choice == 0 ? PullMode.Merge : PullMode.Rebase;
            }
            return await RunNetworkAsync("Pulling", (progress, cancel) => Repository.PullAsync(mode, progress, cancel));
        }

        internal Task PushAsync() {
            if (State.CurrentBranch != null)
                return PushAsync(State.CurrentBranch);
            Prompts.Information(this, "Nothing to push", State.HeadHash == null ? "There are no commits yet." : "No branch is checked out. Create one first.");
            return Task.CompletedTask;
        }

        internal Task PushAsync(Reference branch) {
            if (!HasRemote())
                return Task.CompletedTask;
            if (branch.Upstream.Length == 0 || branch.UpstreamGone)
                return PushNewAsync(branch);
            if (branch.Behind > 0) {
                Prompts.Information(this, branch.Name + " is " + Count(branch.Behind, "commit") + " behind " + branch.Upstream, (branch.IsCurrent ? "Pull first" : "Switch to " + branch.Name + " and pull first") + ". If you rewrote these commits on purpose, for example by rebasing or amending, use Force Push.");
                return Task.CompletedTask;
            }
            return RunPushAsync(branch, "Pushing", (progress, cancel) => Repository.PushAsync(branch, branch.UpstreamRemote, branch.UpstreamReference, false, progress, cancel));
        }

        private Task PushNewAsync(Reference branch) {
            string remote = ChooseRemote(State.Remotes, branch.Name, "", "The branch has no upstream yet.");
            return remote == null ? Task.CompletedTask : RunPushAsync(branch, "Pushing", (progress, cancel) => Repository.PushAsync(branch, remote, branch.FullName, true, progress, cancel));
        }

        // Returns null if the user cancels.
        private string ChooseRemote(List<string> remotes, string name, string submodule, string text) {
            if (remotes.Count == 1)
                return remotes[0];
            int choice = Prompts.Choose(this, "Push " + name + submodule + " to which remote?", text, remotes.Select(r => (Escape(r), "Pushes to " + r + "/" + name + ".")).ToArray());
            return choice < 0 ? null : remotes[choice];
        }

        // Pushing the branch that is checked out takes its submodules along.
        private Task RunPushAsync(Reference branch, string description, Func<IProgress<string>, CancellationToken, Task> push) {
            return RunNetworkAsync(description, async (progress, cancel) => {
                if (branch.IsCurrent)
                    await PushSubmodulesAsync(progress, cancel);
                await push(progress, cancel);
            });
        }

        // Everything is checked and asked before the first push. The innermost submodules go first, so that a server never gets a commit
        // that names one it doesn't have.
        private async Task PushSubmodulesAsync(IProgress<string> progress, CancellationToken cancel) {
            List<Submodule> submodules = (await Repository.LoadSubmodulesAsync(cancel)).Where(s => s.IsCheckedOut).ToList();
            if (submodules.FirstOrDefault(s => s.Problem.Length > 0) is Submodule unreadable)
                throw new GitException("The submodule " + unreadable.Path + " couldn't be read: " + unreadable.Problem);
            List<Submodule> changed = submodules.Where(s => s.Changed > 0).ToList();
            if (changed.Count > 0 && !ConfirmPushWithout(changed))
                throw new OperationCanceledException();
            List<(string Path, Func<IProgress<string>, Task> Push)> pushes = new List<(string, Func<IProgress<string>, Task>)>();
            foreach (Submodule submodule in Enumerable.Reverse(submodules)) {
                if (await PlanPushAsync(submodule, cancel) is Func<IProgress<string>, Task> push)
                    pushes.Add((submodule.Path, push));
            }
            foreach ((string path, Func<IProgress<string>, Task> push) in pushes) {
                try {
                    await push(new Progress<string>(line => progress.Report(path + ": " + line)));
                } catch (GitException e) {
                    throw new GitException(path + ": " + e.Message);
                }
            }
        }

        private bool ConfirmPushWithout(List<Submodule> changed) {
            const int most = 12;
            static string Describe(Submodule s) => Count(s.Changed, "changed file") + (s.Staged == 0 ? "" : s.Staged == s.Changed ? ", staged" : ", " + s.Staged.ToString("N0") + " staged");
            string heading = changed.Count == 1 ? changed[0].Path + " has uncommitted changes" : changed.Count + " submodules have uncommitted changes";
            string text = changed.Count == 1 ? Describe(changed[0])
                : string.Join("\n", changed.Take(most).Select(s => s.Path + ": " + Describe(s))) + (changed.Count > most ? "\nand " + (changed.Count - most) + " more" : "");
            return Prompts.Confirm(this, heading, text + "\n\nThese changes won't be pushed. Continue anyway?", "&Continue");
        }

        // Returns null if the server has everything already.
        private async Task<Func<IProgress<string>, Task>> PlanPushAsync(Submodule submodule, CancellationToken cancel) {
            Repository repository = await Repository.OpenAsync(submodule.Folder);
            PushState push = await repository.LoadPushStateAsync(cancel);
            Reference branch = push.Branch;
            // like Git, takes a submodule without a remote as one that isn't published
            if (push.Remotes.Count == 0)
                return null;
            if (branch == null) {
                if (push.Unpublished > 0)
                    throw new GitException("The submodule " + submodule.Path + " has " + Count(push.Unpublished, "unpushed commit") + ", but no branch is checked out. Open the submodule and create a branch first.");
                return null;
            }
            if (branch.Upstream.Length == 0 || branch.UpstreamGone) {
                if (push.Unpublished == 0)
                    return null;
                string remote = ChooseRemote(push.Remotes, branch.Name, " (" + submodule.Path + ")", "The branch has no upstream yet.") ?? throw new OperationCanceledException();
                return progress => repository.PushAsync(branch, remote, branch.FullName, true, progress, cancel);
            }
            if (branch.Ahead == 0)
                return null;
            if (branch.Behind > 0)
                throw new GitException("The submodule " + submodule.Path + " is " + Count(branch.Behind, "commit") + " behind " + branch.Upstream + ". Open the submodule and pull first.");
            return progress => repository.PushAsync(branch, branch.UpstreamRemote, branch.UpstreamReference, false, progress, cancel);
        }

        internal Task ForcePushAsync() {
            Reference branch = State.CurrentBranch;
            if (branch == null || branch.Upstream.Length == 0 || branch.UpstreamGone) {
                Prompts.Information(this, "Nothing to force push", "The current branch has no upstream yet. Use Push instead.");
                return Task.CompletedTask;
            }
            return ForcePushAsync(branch);
        }

        internal Task ForcePushAsync(Reference branch) {
            Reference upstream = State.FindUpstream(branch);
            if (upstream == null)
                return Task.CompletedTask;
            string text = (branch.Behind == 0 ? "No commits on " + branch.Upstream + " will be lost." : Count(branch.Behind, "commit") + " on " + branch.Upstream + " " + (branch.Behind == 1 ? "isn't" : "aren't") + " in your branch and will be removed. This affects everyone who has already pulled " + (branch.Behind == 1 ? "it" : "them") + ".")
                + "\n\n" + branch.Upstream + " is currently at " + upstream.Hash.Substring(0, 12) + ". The force push will be rejected if anyone pushes to it first.";
            if (!Prompts.Confirm(this, "Force push " + branch.Name + " to " + branch.Upstream + "?", text, "&Force Push"))
                return Task.CompletedTask;
            return RunPushAsync(branch, "Force pushing", (progress, cancel) => Repository.ForcePushAsync(branch, upstream.Hash, progress, cancel));
        }

        internal bool MayHaveStack => State.HeadBranch != null && State.References.Any(r => r.Kind == ReferenceKind.Branch && !r.IsCurrent && HasDiverged(r));
        private static bool HasDiverged(Reference branch) => branch.Ahead > 0 && branch.Behind > 0;

        // Pushes the current branch and the ones below it whose commits on the server were replaced, as by a rebase of the whole stack.
        // A branch that diverged because somebody else pushed to it, such as the one the stack is based on, is left out.
        internal Task ForcePushStackAsync() {
            return RunNetworkAsync("Force pushing", async (progress, cancel) => {
                HashSet<string> below = await Repository.LoadBranchesBelowAsync();
                List<(Reference Branch, string Hash)> stack = new List<(Reference, string)>();
                List<string> leftOut = new List<string>();
                foreach (Reference branch in TopDown(below).Where(HasDiverged)) {
                    string upstream = State.FindUpstream(branch)?.Hash;
                    if (upstream != null && await Repository.HasHadAsync(branch, upstream))
                        stack.Add((branch, upstream));
                    else
                        leftOut.Add(branch.Name);
                }
                string note = leftOut.Count == 0 ? "" : "\n\nNot included: " + Enumerate(leftOut) + ". The server has commits you haven't pulled yet.";
                if (stack.Count == 0) {
                    Prompts.Information(this, "Nothing to force push", "No branch of this stack was rewritten since it was pushed." + note);
                    return;
                }
                string heading = "Force push " + (stack.Count == 1 ? stack[0].Branch.Name : stack.Count + " branches") + "?";
                string text = "Commits that will be removed on the server:\n" + string.Join("\n", stack.Select(b => b.Branch.Upstream + ": " + Count(b.Branch.Behind, "commit")))
                    + "\n\nThis affects everyone who has already pulled them. If anyone pushes to one of these branches first, that branch will be rejected." + note;
                if (!Prompts.Confirm(this, heading, text, "&Force Push"))
                    throw new OperationCanceledException();
                await PushSubmodulesAsync(progress, cancel);
                await Repository.ForcePushAsync(stack, progress, cancel);
            });
        }

        // Files and submodules

        internal void OpenSubmodule(Submodule submodule) {
            if (submodule.IsCheckedOut)
                OpenRequested?.Invoke(this, submodule.Folder);
            else
                Prompts.Information(this, "The submodule " + submodule.Path + " isn't checked out", "Run git submodule update --init to check it out.");
        }

        internal void OpenFile(WorkingFile file) {
            Submodule submodule = Submodules.FirstOrDefault(s => s.Depth == 0 && s.LocalPath == file.Path);
            if (submodule != null) {
                OpenSubmodule(submodule);
                return;
            }
            Start(new ProcessStartInfo(Repository.FullPath(file.Path)) { UseShellExecute = true });
        }

        internal void ShowInFolder(WorkingFile file) {
            string path = Repository.FullPath(file.Path);
            Start(File.Exists(path) ? new ProcessStartInfo("explorer.exe", "/select,\"" + path + "\"") : new ProcessStartInfo(Repository.Folder) { UseShellExecute = true });
        }

        private void Start(ProcessStartInfo start) {
            try {
                Process.Start(start)?.Dispose();
            } catch (Win32Exception e) {
                Prompts.Error(this, "The file couldn't be opened", e.Message);
            }
        }
    }
}
