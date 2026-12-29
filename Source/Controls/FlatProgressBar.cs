using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CommitExplorer.Controls {

    // A slim progress bar in the accent color. It still is the one of Windows, so screen readers get its value.
    [DesignerCategory("Code")]
    internal class FlatProgressBar : ProgressBar {

        private const int WM_NCCALCSIZE = 0x83;

        public FlatProgressBar() {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        // leaves out the border Windows Forms gives it in dark mode
        protected override void WndProc(ref Message m) {
            if (m.Msg != WM_NCCALCSIZE)
                base.WndProc(ref m);
        }

        protected override void OnPaint(PaintEventArgs e) {
            e.Graphics.Clear(Theme.GridLine);
            using Brush brush = new SolidBrush(Theme.Accent);
            e.Graphics.FillRectangle(brush, 0, 0, (int)((long)Width * (Value - Minimum) / (Maximum - Minimum)), Height);
        }
    }
}
