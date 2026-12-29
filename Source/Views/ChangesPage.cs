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
using Softelvdm.SftTreeNET;

namespace CommitExplorer.Views {

    // The files that changed since the last commit. Their check boxes put them into the next commit, as do the ones of the changes in the diff.
    internal partial class ChangesPage : ScaledView {

        private RepositoryState state;
        private WorkingState working;
        private string draft = "";
        private string prepared = "";
        private bool filling;
        private CancellationTokenSource loading;

        public ChangesPage() {
            InitializeComponent();
            Theme.ColorSelection(files);
            Disposed += (s, e) => loading?.Cancel();
        }

        internal RepositoryView View { get; set; }
        internal SftTree Files => files;
        internal DiffView Diff => diff;
        internal TextBox Message => message.Box;
        internal CheckBox Amend => amend;
        internal CheckBox StageAll => stageAll;
        internal Button CommitButton => commit;
        internal ContextMenuStrip Menu => menu;
        internal Task Loading { get; private set; } = Task.CompletedTask;

        protected override void OnThemeChanged() {
            if (working != null)
                Fill();
        }

        // Contents

        internal void Show(RepositoryState repositoryState, WorkingState shown) {
            state = repositoryState;
            bool sameFiles = working != null && working.Files.Select(KeyOf).SequenceEqual(shown.Files.Select(KeyOf));
            working = shown;
            if (sameFiles)
                Loading = ShowFileAsync();
            else
                Fill();
            if (shown.PreparedMessage != prepared) {
                if (message.Text.Length == 0 || message.Text == prepared)
                    message.Text = shown.PreparedMessage;
                prepared = shown.PreparedMessage;
            }
            amend.Enabled = state.HeadHash != null && !shown.Operation.Exists;
            if (!amend.Enabled)
                amend.Checked = false;
            UpdateCommitButton();
        }

        private static string KeyOf(WorkingFile file) {
            return file.Path + "\0" + file.IndexStatus + file.FolderStatus + file.IsUntracked + file.IsConflict;
        }

        private void Fill() {
            HashSet<string> selected = SelectedFiles.Select(f => f.Path).ToHashSet();
            string focused = (files.FocusItem?.TagObject as WorkingFile)?.Path;
            int focusedRow = files.FocusItem?.VisibleIndex ?? 0;
            int top = files.TopItem?.VisibleIndex ?? 0;
            filling = true;
            files.Initializing = true;
            files.ItemCollection.Clear();
            ItemClass focus = null;
            foreach (WorkingFile file in working.Files) {
                ItemClass item = files.ItemCollection.Add();
                item.TagObject = file;
                item.Cells[0].Parts.Add(new CheckBoxPartClass(StateOf(file.State)));
                FileList.AddFile(files, item.Cells[0], file.Status, file.Path, file.OldPath);
                item.Selected = selected.Contains(file.Path);
                if (file.Path == focused)
                    focus = item;
            }
            int count = working.Files.Count;
            if (count > 0) {
                focus ??= files.ItemCollection[Math.Min(focusedRow, count - 1)];
                if (SelectedFiles.Count == 0)
                    focus.Selected = true;
                files.FocusItem = focus;
                files.TopItem = files.ItemCollection[Math.Min(top, count - 1)];
            }
            files.Initializing = false;
            FileList.FitColumn(files);
            filling = false;
            UpdateStageAll();
            Loading = ShowFileAsync();
        }

        private static CheckBoxStateEnum StateOf(StageState state) {
            return state == StageState.Staged ? CheckBoxStateEnum.Checked : state == StageState.Partly ? CheckBoxStateEnum.Indeterminate : CheckBoxStateEnum.Unchecked;
        }

        private void UpdateStageAll() {
            int count = working.Files.Count;
            int staged = working.StagedCount;
            stageAll.Enabled = count > 0;
            stageAll.CheckState = count > 0 && working.Files.All(f => f.State == StageState.Staged) ? CheckState.Checked : staged > 0 ? CheckState.Indeterminate : CheckState.Unchecked;
            stageAll.Text = count == 0 ? "No changes" : staged.ToString("N0") + " of " + count.ToString("N0") + (count == 1 ? " file staged" : " files staged");
        }

        internal List<WorkingFile> SelectedFiles => files.SelectedObjects.OfType<ItemClass>().Select(i => i.TagObject).OfType<WorkingFile>().ToList();
        private WorkingFile FocusedFile => files.FocusItem?.TagObject as WorkingFile;

        private void Files_SizeChanged(object sender, EventArgs e) {
            FileList.FitColumn(files);
        }

        private void Files_SelectionChanged(object sender, EventArgs e) {
            if (!filling)
                Loading = ShowFileAsync();
        }

        private async Task ShowFileAsync() {
            loading?.Cancel();
            loading = new CancellationTokenSource();
            CancellationToken cancel = loading.Token;
            WorkingFile file = FocusedFile;
            if (file == null || SelectedFiles.Count == 0) {
                diff.ShowMessage(working.Files.Count == 0 ? "There are no uncommitted changes." : "");
                return;
            }
            try {
                List<DiffSection> sections = new List<DiffSection>();
                bool both = file.HasStaged && file.HasUnstaged;
                if (file.HasStaged)
                    sections.Add(NewSection(await View.Repository.LoadStagedDiffAsync(file, cancel), true, both));
                if (file.HasUnstaged)
                    sections.Add(NewSection(await View.Repository.LoadUnstagedDiffAsync(file, cancel), false, both));
                if (!cancel.IsCancellationRequested)
                    diff.Show(file.Path, sections);
            } catch (OperationCanceledException) {
                // another file was selected meanwhile
            } catch (GitException e) {
                diff.ShowMessage(e.Message);
            }
        }

        private static DiffSection NewSection(FileDiff loaded, bool staged, bool both) {
            return new DiffSection { Diff = loaded, IsStaged = staged, CanStage = loaded.HasSeparateHunks, Title = both ? staged ? "Staged" : "Unstaged" : null };
        }

        // Staging

        private void StageAll_Click(object sender, EventArgs e) {
            bool unstage = working.Files.All(f => f.State == StageState.Staged);
            StageAsync(working.Files, !unstage).Forget();
        }

        private void Files_CheckBoxClicked(object sender, PartEventArgs e) {
            if (e.Item?.TagObject is WorkingFile file)
                Toggle(file);
        }

        // Several selected files follow the one that was clicked.
        private void Toggle(WorkingFile file) {
            List<WorkingFile> selected = SelectedFiles;
            StageAsync(selected.Contains(file) ? selected : new List<WorkingFile> { file }, file.State != StageState.Staged).Forget();
        }

        private async Task StageAsync(IReadOnlyList<WorkingFile> chosen, bool stage) {
            if (stage) {
                int unresolved = chosen.Count(f => f.IsConflict && View.Repository.HasConflictMarkers(f));
                if (unresolved > 0 && !Dialogs.Prompts.Confirm(View, "Stage files with unresolved conflicts?", (unresolved == 1 ? "1 file still contains" : unresolved + " files still contain") + " conflict markers (<<<<<<< and >>>>>>>). Staging marks the conflicts as resolved.", "&Stage")) {
                    Fill();
                    return;
                }
            }
            List<WorkingFile> wanted = chosen.Where(f => stage ? f.HasUnstaged : f.HasStaged).ToList();
            if (wanted.Count > 0)
                await View.RunAsync(stage ? "Staging" : "Unstaging", () => stage ? View.Repository.StageAsync(wanted) : View.Repository.UnstageAsync(wanted));
        }

        private void Diff_StageClicked(object sender, HunkEventArgs e) {
            View.RunAsync(e.Section.IsStaged ? "Unstaging" : "Staging", () => e.Section.IsStaged ? View.Repository.UnstageHunkAsync(e.Section.Diff, e.Hunk) : View.Repository.StageHunkAsync(e.Section.Diff, e.Hunk)).Forget();
        }

        // Discarding

        private void Diff_DiscardClicked(object sender, LinesEventArgs e) {
            int count = e.Lines.Count;
            if (Dialogs.Prompts.Confirm(View, "Discard " + (count == 1 ? "1 changed line" : count.ToString("N0") + " changed lines") + " in " + FocusedFile.Path + "?", "This can't be undone.", "&Discard"))
                View.RunAsync("Discarding", () => View.Repository.DiscardLinesAsync(e.Section.Diff, e.Lines)).Forget();
        }

        private void Discard(IReadOnlyList<WorkingFile> chosen) {
            List<WorkingFile> files = chosen.Where(Repository.CanDiscard).ToList();
            if (files.Count == 0)
                return;
            string text = files.Count > 1 ? "The files will be restored to their staged or last committed version, and untracked files will be deleted. The current versions go to the Recycle Bin."
                : files[0].IsUntracked ? "The file isn't tracked by Git. It will be moved to the Recycle Bin."
                : "The file will be restored to its staged or last committed version. The current version goes to the Recycle Bin.";
            string heading = files.Count == 1 ? "Discard changes in " + files[0].Path + "?" : "Discard changes in " + files.Count.ToString("N0") + " files?";
            if (Dialogs.Prompts.Confirm(View, heading, text, "&Discard"))
                View.RunAsync("Discarding", () => View.Repository.DiscardAsync(files, RecycleBin.Send)).Forget();
        }

        // The file list

        private void Files_ItemClick(object sender, ItemClickEventArgs e) {
            files.SelectOnRightClick(e);
        }

        private void Files_ItemDoubleClick(object sender, ItemClickEventArgs e) {
            if (e.Part is not CheckBoxPartClass && e.Item?.TagObject is WorkingFile file)
                View.OpenFile(file);
        }

        private void Files_KeyDown(object sender, KeyEventArgs e) {
            WorkingFile file = FocusedFile;
            if (file == null)
                return;
            if (e.KeyData == Keys.Space) {
                e.SuppressKeyPress = true;
                Toggle(file);
            } else if (e.KeyData == Keys.Enter) {
                e.SuppressKeyPress = true;
                View.OpenFile(file);
            } else if (e.KeyData == Keys.Delete) {
                e.SuppressKeyPress = true;
                Discard(SelectedFiles);
            }
        }

        private void Menu_Opening(object sender, CancelEventArgs e) {
            List<WorkingFile> selected = SelectedFiles;
            e.Cancel = selected.Count == 0;
            stage.Enabled = selected.Any(f => f.HasUnstaged);
            unstage.Enabled = selected.Any(f => f.HasStaged);
            discard.Enabled = selected.Any(Repository.CanDiscard);
            openSeparator.Available = open.Available = showInFolder.Available = selected.Count == 1;
        }

        private void Stage_Click(object sender, EventArgs e) {
            StageAsync(SelectedFiles, true).Forget();
        }

        private void Unstage_Click(object sender, EventArgs e) {
            StageAsync(SelectedFiles, false).Forget();
        }

        private void Discard_Click(object sender, EventArgs e) {
            Discard(SelectedFiles);
        }

        private void Open_Click(object sender, EventArgs e) {
            View.OpenFile(SelectedFiles[0]);
        }

        private void ShowInFolder_Click(object sender, EventArgs e) {
            View.ShowInFolder(SelectedFiles[0]);
        }

        private void CopyPath_Click(object sender, EventArgs e) {
            Clipboard.SetText(string.Join(Environment.NewLine, SelectedFiles.Select(f => View.Repository.FullPath(f.Path))));
        }

        // Committing

        private void Message_TextChanged(object sender, EventArgs e) {
            UpdateCommitButton();
        }

        private void Commit_Click(object sender, EventArgs e) {
            CommitAsync().Forget();
        }

        private void Message_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyData == (Keys.Control | Keys.Enter)) {
                e.SuppressKeyPress = true;
                if (commit.Enabled)
                    CommitAsync().Forget();
            }
        }

        private void Amend_CheckedChanged(object sender, EventArgs e) {
            if (amend.Checked) {
                draft = message.Text;
                if (string.IsNullOrWhiteSpace(draft))
                    LoadLastMessageAsync().Forget();
            } else if (draft.Length > 0 || !filling) {
                message.Text = draft;
            }
            UpdateCommitButton();
        }

        private async Task LoadLastMessageAsync() {
            try {
                CommitDetails last = await View.Repository.LoadDetailsAsync(state.HeadHash);
                if (amend.Checked && string.IsNullOrWhiteSpace(message.Text))
                    message.Text = last.Message.Trim().Replace("\r", "").Replace("\n", "\r\n");
            } catch (GitException) {
                // the message can be typed
            }
        }

        private void UpdateCommitButton() {
            if (working == null)
                return;
            bool isMerge = working.Operation.Kind == OperationKind.Merge;
            bool blocked = working.Operation.Exists && !isMerge || working.ConflictCount > 0;
            commit.Text = amend.Checked ? "&Amend" : isMerge ? "&Commit Merge" : "&Commit";
            commit.Enabled = !blocked && message.Text.Trim().Length > 0 && (working.StagedCount > 0 || amend.Checked || isMerge);
        }

        internal async Task CommitAsync() {
            Reference branch = state.CurrentBranch;
            if (amend.Checked && branch != null && branch.Upstream.Length > 0 && !branch.UpstreamGone && branch.Ahead == 0
                && !Dialogs.Prompts.Confirm(View, "Amend a commit that's already pushed?", "The last commit is already on " + branch.Upstream + ". After amending it, you'll need to force push, which affects everyone who has already pulled it.", "&Amend"))
                return;
            bool amended = amend.Checked;
            string text = message.Text;
            if (!await View.RunAsync("Committing", () => View.Repository.CommitAsync(text, amended)))
                return;
            draft = "";
            filling = true;
            amend.Checked = false;
            message.Text = "";
            filling = false;
            UpdateCommitButton();
        }
    }
}
