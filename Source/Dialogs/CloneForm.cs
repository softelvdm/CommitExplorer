using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using CommitExplorer.Controls;
using CommitExplorer.Git;

namespace CommitExplorer.Dialogs {

    // Asks for the address of a repository and copies it. The dialog stays open while Git works, and Cancel stops it.
    internal partial class CloneForm : Form {

        private string suggestedName = "";
        private CancellationTokenSource running;

        // An automated test can answer the dialog here.
        internal static Func<CloneForm, DialogResult> Answer { get; set; }

        internal string Address { get => address.Text; set => address.Text = value; }
        internal string ParentFolder { get => parentFolder.Text; set => parentFolder.Text = value; }
        internal string FolderName { get => folderName.Text; set => folderName.Text = value; }
        internal bool WithSubmodules { get => withSubmodules.Checked; set => withSubmodules.Checked = value; }
        internal string Message => message.Text;
        internal int Percent => progress.Value;
        internal bool IsCloning => running != null;

        // the folder of the new repository, and why its submodules couldn't be fetched, or null
        internal string Folder { get; private set; }
        internal string SubmoduleProblem { get; private set; }

        public CloneForm() {
            InitializeComponent();
        }

        internal DialogResult Ask(IWin32Window owner) {
            return Answer != null ? Answer(this) : ShowDialog(owner);
        }

        // The name follows the address until the user types another one.
        private void Address_TextChanged(object sender, EventArgs e) {
            string name = Repository.NameFromAddress(Address);
            if (FolderName == suggestedName)
                FolderName = name;
            suggestedName = name;
            ShowTarget();
        }

        private void Target_TextChanged(object sender, EventArgs e) {
            ShowTarget();
        }

        private void ShowTarget() {
            message.ForeColor = Theme.SubtleText;
            message.Text = Target is string target ? "Will be cloned to " + target
                : Address.Trim().Length == 0 ? "Example: https://github.com/owner/repository.git" : "Enter a folder and a name.";
        }

        // null while the folder or the name is missing or can't be one
        private string Target {
            get {
                string parent = ParentFolder.Trim();
                string name = FolderName.Trim();
                if (name.Length == 0 || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.All(c => c == '.') || !Path.IsPathFullyQualified(parent) || parent.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
                    return null;
                return Path.GetFullPath(Path.Combine(parent, name));
            }
        }

        private void Browse_Click(object sender, EventArgs e) {
            folderDialog.SelectedPath = Directory.Exists(ParentFolder) ? ParentFolder : "";
            if (folderDialog.ShowDialog(this) == DialogResult.OK)
                ParentFolder = folderDialog.SelectedPath;
        }

        private void Clone_Click(object sender, EventArgs e) {
            CloneAsync().Forget();
        }

        internal async Task CloneAsync() {
            string target = Target;
            if (Address.Trim().Length == 0)
                Refuse(address, "Enter the URL of the repository.");
            else if (!Path.IsPathFullyQualified(ParentFolder.Trim()))
                Refuse(parentFolder, "Enter a full path, for example C:\\Projects.");
            else if (target == null)
                Refuse(folderName, "Enter a valid folder name.");
            else if (File.Exists(target) || Directory.Exists(target) && Directory.EnumerateFileSystemEntries(target).Any())
                Refuse(folderName, "The folder \"" + FolderName.Trim() + "\" already exists and isn't empty.");
            else
                await RunAsync(target);
        }

        private void Refuse(TextField field, string problem) {
            message.ForeColor = Theme.StatusText('D');
            message.Text = problem;
            field.Box.Focus();
            field.Box.SelectAll();
        }

        private async Task RunAsync(string target) {
            string failure = null;
            using (running = new CancellationTokenSource()) {
                SetRunning(true);
                CancellationTokenSource current = running;
                Progress<string> lines = new Progress<string>(line => {
                    if (running == current)
                        ShowProgress(line);
                });
                try {
                    SubmoduleProblem = await Repository.CloneAsync(Address.Trim(), target, WithSubmodules, lines, running.Token);
                    Folder = target;
                } catch (OperationCanceledException) {
                    failure = "";
                } catch (Exception e) when (e is GitException || e is IOException || e is UnauthorizedAccessException) {
                    failure = e.Message;
                }
            }
            running = null;
            if (failure == null) {
                Settings.Current.CloneFolder = Path.GetDirectoryName(target);
                DialogResult = DialogResult.OK;
                return;
            }
            SetRunning(false);
            ShowTarget();
            if (failure.Length > 0)
                Prompts.Error(this, "The repository couldn't be cloned", failure);
            address.Box.Focus();
        }

        private void SetRunning(bool on) {
            foreach (Control control in new Control[] { address, parentFolder, browse, folderName, withSubmodules, clone })
                control.Enabled = !on;
            progress.Value = 0;
            progress.Visible = on;
            if (on) {
                message.ForeColor = Theme.SubtleText;
                message.Text = "Connecting\u2026";
                cancel.Focus();
            }
        }

        // a line such as "Receiving objects:  45% (450/1000), 1.20 MiB | 500.00 KiB/s"
        private void ShowProgress(string line) {
            Match percent = Regex.Match(line, @"(\d+)%");
            if (percent.Success)
                progress.Value = Math.Min(100, int.Parse(percent.Groups[1].Value));
            message.Text = Regex.Replace(line, @"^remote: |\s+(?=\s)", "");
        }

        // While Git works, Cancel, Escape and the button in the title bar stop it and leave the dialog open.
        protected override void OnFormClosing(FormClosingEventArgs e) {
            if (running != null) {
                e.Cancel = true;
                DialogResult = DialogResult.None;
                message.Text = "Canceling\u2026";
                running.Cancel();
            }
            base.OnFormClosing(e);
        }
    }
}
