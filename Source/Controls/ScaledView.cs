using System;
using System.Windows.Forms;

namespace CommitExplorer.Controls {

    // A part of a window that is designed on its own, at 96 dots per inch.
    internal class ScaledView : UserControl {

        public ScaledView() {
            Theme.Changed += Theme_Changed;
        }

        protected override void Dispose(bool disposing) {
            if (disposing)
                Theme.Changed -= Theme_Changed;
            base.Dispose(disposing);
        }

        private void Theme_Changed(object sender, EventArgs e) {
            OnThemeChanged();
        }

        // The colors are other ones now.
        protected virtual void OnThemeChanged() {
        }

        // Only now do the controls know their monitor: Windows Forms measured the box of a check box for the primary one.
        protected override void OnLoad(EventArgs e) {
            base.OnLoad(e);
            LayOut(this);
        }

        private static void LayOut(Control parent) {
            foreach (Control control in parent.Controls)
                LayOut(control);
            parent.PerformLayout();
        }
    }
}
