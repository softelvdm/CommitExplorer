using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CommitExplorer.Controls;
using CommitExplorer.Git;
using Softelvdm.Controls;
using Softelvdm.SftTreeNET;

namespace CommitExplorer.Views {

    // The message and the files of a commit, and what it changed in the selected file.
    internal partial class CommitView : ScaledView {

        private CancellationTokenSource loading;
        private CommitDetails commit;
        private string wantedHash;

        public CommitView() {
            InitializeComponent();
            Theme.ColorSelection(files);
            Disposed += (s, e) => loading?.Cancel();
        }

        internal RepositoryView View { get; set; }
        internal SftTree Files => files;
        internal DiffView Diff => diff;
        internal string Message => message.Text;
        internal bool IsEmpty => wantedHash == null;
        // completed when the details of the last selected commit and file are shown
        internal Task Loading { get; private set; } = Task.CompletedTask;

        protected override void OnThemeChanged() {
            if (commit != null)
                FillFiles();
        }

        // a text box also draws the upper half of a line
        private void Message_Layout(object sender, LayoutEventArgs e) {
            Rectangle bounds = left.Panel1.DisplayRectangle;
            bounds.Height -= bounds.Height % TextRenderer.MeasureText("0", message.Font).Height;
            message.Bounds = bounds;
        }

        private void Files_SelectionChanged(object sender, EventArgs e) {
            ShowFileAsync().Forget();
        }

        private void Files_SizeChanged(object sender, EventArgs e) {
            FileList.FitColumn(files);
        }

        private CancellationToken Restart() {
            loading?.Cancel();
            loading = new CancellationTokenSource();
            return loading.Token;
        }

        internal void ShowNothing(string text) {
            Restart();
            wantedHash = null;
            commit = null;
            files.ItemCollection.Clear();
            message.Text = text;
            diff.ShowMessage("");
        }

        internal void ShowCommit(Commit shown) {
            wantedHash = shown.Hash;
            Loading = LoadAsync(shown.Hash, Restart());
        }

        private async Task LoadAsync(string hash, CancellationToken cancel) {
            try {
                CommitDetails details = await View.Repository.LoadDetailsAsync(hash, cancel);
                if (cancel.IsCancellationRequested)
                    return;
                commit = details;
                message.Text = Describe(details);
                FillFiles();
                await ShowFileAsync();
            } catch (OperationCanceledException) {
                // another commit was selected meanwhile
            } catch (GitException e) {
                ShowNothing(e.Message);
            }
        }

        private static string Describe(CommitDetails details) {
            string text = details.Message.Trim().Replace("\r", "").Replace("\n", "\r\n") + "\r\n\r\n" + "Author: " + details.Author + " <" + details.AuthorEmail + ">\r\n" + "Date: " + details.AuthorDate.LocalDateTime.ToString("f") + "\r\n";
            if (details.Committer != details.Author)
                text += "Committer: " + details.Committer + ", " + details.CommitDate.LocalDateTime.ToString("f") + "\r\n";
            text += "Commit: " + details.Hash + "\r\n";
            if (details.Parents.Length > 0)
                text += (details.Parents.Length > 1 ? "Parents: " : "Parent: ") + string.Join(", ", details.Parents.Select(p => p.Substring(0, 8)));
            return text;
        }

        private void FillFiles() {
            string selected = (files.SelectedItem?.TagObject as FileChange)?.Path;
            files.Initializing = true;
            files.ItemCollection.Clear();
            foreach (FileChange file in commit.Files) {
                ItemClass item = files.ItemCollection.Add();
                item.TagObject = file;
                FileList.AddFile(files, item.Cells[0], file.Status, file.Path, file.OldPath);
                if (file.Path == selected)
                    files.SelectOnly(item);
            }
            if (files.SelectedItem == null)
                files.SelectOnly(files.FirstItem);
            files.Initializing = false;
            FileList.FitColumn(files);
        }

        private async Task ShowFileAsync() {
            if (commit == null || files.Initializing)
                return;
            if (files.SelectedItem?.TagObject is not FileChange file) {
                diff.ShowMessage(commit.Parents.Length > 1 ? "This merge has no changes of its own." : "This commit has no changes.");
                return;
            }
            CancellationToken cancel = Restart();
            try {
                FileDiff loaded = await View.Repository.LoadDiffAsync(commit, file, cancel);
                if (!cancel.IsCancellationRequested)
                    diff.Show(file.Path, new[] { new DiffSection { Diff = loaded } });
            } catch (OperationCanceledException) {
                // another file was selected meanwhile
            } catch (GitException e) {
                diff.ShowMessage(e.Message);
            }
        }
    }
}
