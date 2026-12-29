using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CommitExplorer.Controls;
using CommitExplorer.Git;

namespace CommitExplorer.Views {

    // Says that Git stopped in the middle of a rebase or a merge, and how to go on.
    internal partial class OperationBanner : ScaledView {

        public OperationBanner() {
            InitializeComponent();
            OnThemeChanged();
        }

        internal RepositoryView View { get; set; }
        internal string Message => text.Text;
        internal Button ContinueButton => go;
        internal Button SkipButton => skip;
        internal Button AbortButton => abort;

        // comes from the theme, so the designer must not save it with the page that holds the banner
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor { get => base.BackColor; set => base.BackColor = value; }

        protected override void OnThemeChanged() {
            BackColor = Theme.LabelBack(LabelKind.Tag);
            text.ForeColor = Theme.Text;
        }

        private void Go_Click(object sender, EventArgs e) {
            View.ContinueAsync().Forget();
        }

        private void Skip_Click(object sender, EventArgs e) {
            View.SkipAsync().Forget();
        }

        private void Abort_Click(object sender, EventArgs e) {
            View.AbortAsync().Forget();
        }

        internal void ShowProblem(string problem) {
            text.Text = problem;
            go.Visible = skip.Visible = abort.Visible = false;
            Visible = true;
        }

        internal void Show(WorkingState working) {
            PendingOperation operation = working.Operation;
            Visible = operation.Exists;
            if (!operation.Exists)
                return;
            text.Text = Describe(operation) + " " + NextStep(operation, working.ConflictCount);
            // the commit button of the Changes page ends a merge
            go.Visible = operation.Kind != OperationKind.Merge;
            go.Enabled = working.ConflictCount == 0;
            skip.Visible = operation.CanSkip;
            abort.Visible = true;
        }

        private static string Describe(PendingOperation operation) {
            string name = NameOf(operation.Kind);
            string steps = operation.Steps > 1 ? ", commit " + operation.Step + " of " + operation.Steps : "";
            return char.ToUpper(name[0]) + name.Substring(1) + (operation.Branch.Length > 0 ? " of " + operation.Branch : "") + " in progress" + steps + ".";
        }

        internal static string NameOf(OperationKind kind) {
            return kind switch {
                OperationKind.Rebase => "rebase",
                OperationKind.Merge => "merge",
                OperationKind.CherryPick => "cherry-pick",
                _ => "revert",
            };
        }

        private static string NextStep(PendingOperation operation, int conflicts) {
            string end = operation.Kind == OperationKind.Merge ? "commit." : "continue.";
            if (conflicts > 0)
                return (conflicts == 1 ? "1 file has conflicts" : conflicts + " files have conflicts") + ". Resolve them and stage the " + (conflicts == 1 ? "file" : "files") + ", then " + end;
            return "Stage your changes, then " + end;
        }
    }
}
