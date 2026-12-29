using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CommitExplorer.Controls;
using CommitExplorer.Git;
using Softelvdm.Controls;
using Softelvdm.SftDateNET;
using Softelvdm.SftTreeNET;
using SftBox = Softelvdm.SftBoxNET.SftBox;

namespace CommitExplorer.Views {

    // The commits with their graph, filters above them and the details of the selected commit below.
    internal partial class HistoryPage : ScaledView {

        private const int GraphColumn = 0, SubjectColumn = 1, AuthorColumn = 2, DateColumn = 3, HashColumn = 4;
        private const int MostLanes = 14;

        private RepositoryState state;
        private int changedFiles;
        private Dictionary<string, ItemClass> items = new Dictionary<string, ItemClass>();
        private bool filling;
        private string messageText = "";
        private HashSet<string> messageMatches;
        private CancellationTokenSource searching;

        private RepositoryView view;

        public HistoryPage() {
            InitializeComponent();
            Theme.ColorSelection(commits);
            Disposed += (s, e) => searching?.Cancel();
        }

        internal RepositoryView View { get => view; set => view = details.View = value; }
        internal SftTree Commits => commits;
        internal CommitView Details => details;
        internal TextBox Search => search.Box;
        internal SftBox Author => author;
        internal SftDate Dates => dates;
        internal ContextMenuStrip Menu => menu;
        internal string Found => found.Text;

        // Filters

        private void Search_TextChanged(object sender, EventArgs e) {
            searchTimer.Stop();
            searchTimer.Start();
        }

        private void SearchTimer_Tick(object sender, EventArgs e) {
            searchTimer.Stop();
            SearchAsync().Forget();
        }

        private void Author_SelectedItemChanged(object sender, EventArgs e) {
            Refill();
        }

        private void Author_EditTextChanged(object sender, EventArgs e) {
            if (author.Text.Length == 0)
                Refill();
        }

        private void Dates_RangeChanged(object sender, EventArgs e) {
            Refill();
        }

        private void Commits_SizeChanged(object sender, EventArgs e) {
            FitColumns();
        }

        // the description gets the room the other columns leave
        private void FitColumns() {
            int others = Enumerable.Range(0, commits.Columns.Count).Where(i => i != SubjectColumn).Sum(i => commits.Columns[i].Width);
            commits.Columns[SubjectColumn].Width = Math.Max(200, commits.ColumnRoom() - others);
        }

        protected override void OnThemeChanged() {
            Refill();
        }

        // Contents

        internal void Show(RepositoryState shown, WorkingState working) {
            int changed = working.Files.Count;
            if (state == shown && changedFiles == changed)
                return;
            bool sameRows = state == shown && (changedFiles > 0) == (changed > 0);
            bool sameCommits = state == shown;
            state = shown;
            changedFiles = changed;
            if (sameRows) {
                UpdateWorkingRow();
                return;
            }
            if (!sameCommits)
                FillAuthors();
            (messageText.Length > 0 && !sameCommits ? SearchAsync() : RefillAsync()).Forget();
        }

        private Task RefillAsync() {
            Refill();
            return Task.CompletedTask;
        }

        private void FillAuthors() {
            string selected = SelectedAuthor;
            filling = true;
            author.Items.Clear();
            foreach (IGrouping<string, Commit> group in state.Commits.GroupBy(c => c.Author).OrderBy(g => g.Key, StringComparer.CurrentCultureIgnoreCase)) {
                Softelvdm.SftBoxNET.ItemClass item = author.Items.Add(group.Key);
                if (group.Key == selected)
                    author.SelectedItem = item;
            }
            filling = false;
        }

        private string SelectedAuthor => author.Text.Length == 0 ? null : author.SelectedItem?.Cells[0].Text;
        private bool IsFiltered => messageText.Length > 0 || SelectedAuthor != null || dates.RangeStart != null || dates.RangeEnd != null;
        private string WorkingText => changedFiles == 1 ? "Uncommitted changes in 1 file" : "Uncommitted changes in " + changedFiles.ToString("N0") + " files";

        private bool Matches(Commit commit) {
            if (SelectedAuthor is string name && commit.Author != name)
                return false;
            if (dates.RangeStart is DateTime start && commit.Date.LocalDateTime.Date < start.Date)
                return false;
            if (dates.RangeEnd is DateTime end && commit.Date.LocalDateTime.Date > end.Date)
                return false;
            return messageText.Length == 0 || commit.Hash.StartsWith(messageText, StringComparison.OrdinalIgnoreCase)
                || commit.Subject.Contains(messageText, StringComparison.CurrentCultureIgnoreCase) || commit.Author.Contains(messageText, StringComparison.CurrentCultureIgnoreCase)
                || commit.Email.Contains(messageText, StringComparison.OrdinalIgnoreCase) || messageMatches != null && messageMatches.Contains(commit.Hash);
        }

        private void Refill() {
            if (state == null || filling)
                return;
            string selected = SelectedHash;
            bool workingSelected = commits.SelectedItem?.TagObject is Commit c && c.IsWorkingFolder;
            // a list that shows its first row goes on showing it, so that new commits and uncommitted changes are seen
            string top = commits.TopItem?.VisibleIndex > 0 ? (commits.TopItem.TagObject as Commit)?.Hash : null;
            bool filtered = IsFiltered;
            List<Commit> shown = filtered ? state.Commits.Where(Matches).ToList() : state.Commits;
            if (!filtered) {
                if (changedFiles > 0)
                    shown = shown.Prepend(new Commit { Subject = WorkingText, Parents = state.HeadHash == null ? Array.Empty<string>() : new[] { state.HeadHash } }).ToList();
                GraphLayout.Apply(shown);
            }

            ILookup<string, Reference> labels = state.References.ToLookup(r => r.Hash);
            filling = true;
            commits.Initializing = true;
            commits.ItemCollection.Clear();
            commits.ItemCollection.Capacity = shown.Count;
            items = new Dictionary<string, ItemClass>(shown.Count);
            foreach (Commit commit in shown)
                AddCommit(commit, labels, filtered);
            int lanes = filtered || shown.Count == 0 ? 1 : Math.Min(MostLanes, shown.Max(s => s.Graph.LaneCount));
            commits.Columns[GraphColumn].Width = Math.Max(52, lanes * GraphPart.LaneWidth + 8);
            commits.Initializing = false;
            FitColumns();
            filling = false;

            found.Text = filtered ? shown.Count == 1 ? "1 commit" : shown.Count.ToString("N0") + " commits" : state.Truncated ? "Showing the latest " + state.Commits.Count.ToString("N0") + " commits" : "";
            RestoreSelection(selected, workingSelected, top);
        }

        private void RestoreSelection(string selected, bool workingSelected, string top) {
            if (top != null && items.TryGetValue(top, out ItemClass topItem))
                commits.TopItem = topItem;
            ItemClass item = null;
            if (selected != null)
                items.TryGetValue(selected, out item);
            else if (workingSelected)
                item = commits.FirstItem;
            if (item == null)
                item = state.HeadHash != null && items.TryGetValue(state.HeadHash, out ItemClass head) ? head : commits.FirstItem;
            commits.SelectOnly(item);
            if (item == null)
                details.ShowNothing(state.Commits.Count == 0 ? "There are no commits yet." : "No commits match the filters.");
            else if (SelectedHash != selected || details.IsEmpty)
                ShowSelected();
        }

        private void AddCommit(Commit commit, ILookup<string, Reference> labels, bool filtered) {
            ItemClass item = commits.ItemCollection.Add();
            item.TagObject = commit;
            item.Cells[GraphColumn].Parts.Add(new GraphPart(commits, commit, commit.Hash != null && commit.Hash == state.HeadHash, filtered));
            CellClass subject = item.Cells[SubjectColumn];
            if (commit.IsWorkingFolder) {
                subject.Parts.Add(new TextPartClass(commit.Subject) { TextStyle = LineStyleEnum.NoWrap, Font = Fonts.Italic });
                return;
            }
            items[commit.Hash] = item;
            foreach (Reference reference in labels[commit.Hash].OrderBy(r => !r.IsCurrent).ThenBy(r => r.Kind))
                subject.Parts.Add(new LabelPart(commits, KindOf(reference), reference.Name));
            subject.Parts.Add(new TextPartClass(commit.Subject) { TextStyle = LineStyleEnum.NoWrap });
            item.Cells[AuthorColumn].Text = commit.Author;
            item.Cells[DateColumn].Text = commit.Date.LocalDateTime.ToString("g");
            item.Cells[HashColumn].Text = commit.ShortHash;
        }

        private static LabelKind KindOf(Reference reference) {
            return reference.Kind switch {
                ReferenceKind.Tag => LabelKind.Tag,
                ReferenceKind.RemoteBranch => LabelKind.RemoteBranch,
                _ => reference.IsCurrent ? LabelKind.Current : LabelKind.Branch,
            };
        }

        private void UpdateWorkingRow() {
            ItemClass first = commits.FirstItem;
            if (first?.TagObject is Commit commit && commit.IsWorkingFolder) {
                ((TextPartClass)first.Cells[SubjectColumn].Parts[0]).Text = WorkingText;
                if (first.Selected)
                    ShowSelected();
            }
        }

        // Searching

        private void Search_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Enter) {
                e.SuppressKeyPress = true;
                searchTimer.Stop();
                SearchAsync().Forget();
            } else if (e.KeyCode == Keys.Escape && Search.TextLength > 0) {
                e.SuppressKeyPress = true;
                Search.Clear();
            } else if (e.KeyCode == Keys.Down) {
                e.SuppressKeyPress = true;
                commits.Focus();
            }
        }

        // The list holds the first line of each message only, so Git searches the rest of them.
        internal async Task SearchAsync() {
            searching?.Cancel();
            CancellationTokenSource current = searching = new CancellationTokenSource();
            string text = Search.Text.Trim();
            HashSet<string> matches = null;
            try {
                if (text.Length > 0 && state != null && state.Commits.Count > 0)
                    matches = await view.Repository.SearchMessagesAsync(text, current.Token);
            } catch (OperationCanceledException) {
                return;
            } catch (GitException) {
                // what the list shows is searched anyway
            }
            if (current != searching || IsDisposed)
                return;
            messageText = text;
            messageMatches = matches;
            Refill();
        }

        internal void FocusSearch() {
            Search.Focus();
            Search.SelectAll();
        }

        // The selected commit

        internal Commit Selected => commits.SelectedItem?.TagObject as Commit;
        private string SelectedHash => Selected?.Hash;

        internal void ShowCommit(string hash) {
            if (!items.ContainsKey(hash) && IsFiltered && state.Commits.Any(c => c.Hash == hash))
                ClearFilters();
            if (!items.TryGetValue(hash, out ItemClass item))
                return;
            commits.SelectOnly(item);
            item.ScrollIntoView();
        }

        private void ClearFilters() {
            filling = true;
            Search.Clear();
            searchTimer.Stop();
            messageText = "";
            messageMatches = null;
            author.SelectedItem = null;
            author.Text = "";
            dates.RangeStart = dates.RangeEnd = null;
            filling = false;
            Refill();
        }

        private void Commits_SelectionChanged(object sender, EventArgs e) {
            if (!filling)
                ShowSelected();
        }

        private void ShowSelected() {
            Commit commit = Selected;
            if (commit == null)
                return;
            if (commit.IsWorkingFolder)
                details.ShowNothing(WorkingText + ". Go to the Changes page to view them.");
            else
                details.ShowCommit(commit);
        }

        private void Commits_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyData == Keys.Enter) {
                e.SuppressKeyPress = true;
                OpenItem(commits.FocusItem);
            } else if (e.KeyData == (Keys.Control | Keys.C) && SelectedHash != null) {
                e.SuppressKeyPress = true;
                Clipboard.SetText(SelectedHash);
            }
        }

        private void Commits_ItemClick(object sender, ItemClickEventArgs e) {
            commits.SelectOnRightClick(e);
        }

        private void Commits_ItemDoubleClick(object sender, ItemClickEventArgs e) {
            OpenItem(e.Item);
        }

        private void OpenItem(ItemClass item) {
            if (item?.TagObject is Commit commit && commit.IsWorkingFolder)
                view.ShowChanges();
        }

        // The menu of a commit, or of the changes that aren't committed

        private void Menu_Opening(object sender, CancelEventArgs e) {
            if (Selected is not Commit commit) {
                e.Cancel = true;
                return;
            }
            bool isCommit = !commit.IsWorkingFolder;
            showChanges.Available = stash.Available = !isCommit;
            createBranch.Available = createTag.Available = switchTo.Available = isCommit;
            moveSeparator.Available = cherryPick.Available = revert.Available = rebase.Available = reset.Available = isCommit;
            copySeparator.Available = copyHash.Available = copyDescription.Available = isCommit;
            if (!isCommit)
                return;
            string current = RepositoryView.Escape(view.CurrentName);
            switchTo.Enabled = commit.Hash != state.HeadHash;
            cherryPick.Enabled = rebase.Enabled = reset.Enabled = view.CanMoveTo(commit.Hash);
            revert.Enabled = view.CanCommit;
            rebase.Text = "&Rebase " + current + " onto This Commit\u2026";
            reset.Text = "R&eset " + current + " to This Commit\u2026";
            copyDescription.Enabled = commit.Subject.Length > 0;
        }

        private static string NameOf(Commit commit) => "commit " + RepositoryView.Short(commit.Hash);

        private void ShowChanges_Click(object sender, EventArgs e) {
            view.ShowChanges();
        }

        private void Stash_Click(object sender, EventArgs e) {
            view.CreateStashAsync().Forget();
        }

        private void CreateBranch_Click(object sender, EventArgs e) {
            view.CreateBranchAsync(Selected.Hash, Selected.ShortHash).Forget();
        }

        private void CreateTag_Click(object sender, EventArgs e) {
            view.CreateTagAsync(Selected.Hash, Selected.ShortHash).Forget();
        }

        private void CherryPick_Click(object sender, EventArgs e) {
            view.CherryPickAsync(Selected).Forget();
        }

        private void Revert_Click(object sender, EventArgs e) {
            view.RevertAsync(Selected).Forget();
        }

        private void SwitchTo_Click(object sender, EventArgs e) {
            view.SwitchToCommitAsync(Selected.Hash).Forget();
        }

        private void Rebase_Click(object sender, EventArgs e) {
            view.RebaseAsync(Selected.Hash, NameOf(Selected)).Forget();
        }

        private void Reset_Click(object sender, EventArgs e) {
            view.ResetAsync(Selected.Hash, NameOf(Selected)).Forget();
        }

        private void CopyHash_Click(object sender, EventArgs e) {
            Clipboard.SetText(Selected.Hash);
        }

        private void CopyDescription_Click(object sender, EventArgs e) {
            Clipboard.SetText(Selected.Subject);
        }
    }
}
