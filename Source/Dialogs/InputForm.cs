using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CommitExplorer.Dialogs {

    // Asks for one line of text, with an optional second text of several lines and an optional check box.
    internal partial class InputForm : Form {

        private Func<string, Task<string>> validate;

        // An automated test can answer the dialog here.
        internal static Func<InputForm, DialogResult> Answer { get; set; }

        internal string Input { get => input.Text; set => input.Text = value; }
        internal string Details { get => details.Text; set => details.Text = value; }
        internal bool Option { get => option.Checked; set => option.Checked = value; }

        public InputForm() {
            InitializeComponent();
        }

        internal InputForm(string caption, string label, string action, string optionText, string detailsLabel = null) : this() {
            Text = caption;
            prompt.Text = input.FieldName = label;
            accept.Text = action;
            option.Text = optionText;
            option.Visible = optionText != null;
            detailsPrompt.Text = details.FieldName = detailsLabel ?? "";
            detailsPrompt.Visible = details.Visible = detailsLabel != null;
        }

        // The function returns what is wrong with the text, or null.
        internal DialogResult Ask(IWin32Window owner, Func<string, Task<string>> validation) {
            validate = validation;
            return Answer != null ? Answer(this) : ShowDialog(owner);
        }

        private void Input_TextChanged(object sender, EventArgs e) {
            problem.Text = " ";
        }

        private async void Accept_Click(object sender, EventArgs e) {
            accept.Enabled = false;
            string wrong = validate == null ? null : await validate(Input);
            accept.Enabled = true;
            if (wrong == null) {
                DialogResult = DialogResult.OK;
            } else {
                problem.Text = wrong;
                input.Box.Focus();
                input.Box.SelectAll();
            }
        }
    }
}
