using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CommitExplorer.Controls {

    // A SplitContainer whose divider moves with the mouse, not only when the button is released, and shows the focus in the accent
    // color. The fixed panel has the same size on every monitor. The cursor is the one of Windows, which has the user's size and
    // color. SplitContainer's own cursors exist only in 32 x 32 pixels.
    [DesignerCategory("Code")]
    internal class SplitView : SplitContainer {

        private const int KeyStep = 16;
        private const int WM_SETCURSOR = 0x20;
        private const int HTCLIENT = 1;

        // of the fixed panel, in pixels at 96 dots per inch
        private int size;
        private int grip = -1;

        private bool SideBySide => Orientation == Orientation.Vertical;
        private int Length => SideBySide ? Width : Height;

        // EndInit sets the distance before the width, which would make the fixed panel larger
        public SplitView() {
            SplitterWidth = 6;
        }

        private int FixedSize {
            get => FixedPanel == FixedPanel.Panel1 ? SplitterDistance : Length - SplitterDistance - SplitterWidth;
            set {
                int most = Length - SplitterWidth - Panel2MinSize;
                int distance = FixedPanel == FixedPanel.Panel1 ? value : Length - SplitterWidth - value;
                if (most > Panel1MinSize)
                    SplitterDistance = Math.Clamp(distance, Panel1MinSize, most);
            }
        }

        protected override void ScaleControl(SizeF factor, BoundsSpecified specified) {
            if (size == 0)
                size = FixedSize;
            base.ScaleControl(factor, specified);
            FixedSize = this.Dip(size);
        }

        private void MoveDivider(int distance) {
            FixedSize = FixedPanel == FixedPanel.Panel1 ? FixedSize + distance : FixedSize - distance;
            size = FixedSize * 96 / DeviceDpi;
        }

        // With a fixed divider the base class doesn't start to move it.
        protected override void OnMouseDown(MouseEventArgs e) {
            IsSplitterFixed = true;
            base.OnMouseDown(e);
            IsSplitterFixed = false;
            if (e.Button == MouseButtons.Left && SplitterRectangle.Contains(e.Location))
                grip = SideBySide ? e.X - SplitterRectangle.X : e.Y - SplitterRectangle.Y;
        }

        protected override void OnMouseMove(MouseEventArgs e) {
            base.OnMouseMove(e);
            if (grip >= 0)
                MoveDivider(SideBySide ? e.X - SplitterRectangle.X - grip : e.Y - SplitterRectangle.Y - grip);
        }

        protected override void OnMouseUp(MouseEventArgs e) {
            base.OnMouseUp(e);
            grip = -1;
        }

        protected override void OnKeyDown(KeyEventArgs e) {
            IsSplitterFixed = true;
            base.OnKeyDown(e);
            IsSplitterFixed = false;
            if (e.KeyData == (SideBySide ? Keys.Left : Keys.Up))
                MoveDivider(-this.Dip(KeyStep));
            else if (e.KeyData == (SideBySide ? Keys.Right : Keys.Down))
                MoveDivider(this.Dip(KeyStep));
        }

        // It gets this message for its divider only: the panels cover the rest.
        protected override void WndProc(ref Message m) {
            if (m.Msg == WM_SETCURSOR && m.WParam == Handle && (short)m.LParam == HTCLIENT && !UseWaitCursor)
                Cursor.Current = SideBySide ? Cursors.SizeWE : Cursors.SizeNS;
            else
                base.WndProc(ref m);
        }

        protected override void OnGotFocus(EventArgs e) {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e) {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e) {
            e.Graphics.Clear(BackColor);
            if (!Focused)
                return;
            using Brush brush = new SolidBrush(Theme.Accent);
            int inset = SplitterWidth / 3;
            e.Graphics.FillRectangle(brush, Rectangle.Inflate(SplitterRectangle, SideBySide ? -inset : 0, SideBySide ? 0 : -inset));
        }
    }
}
