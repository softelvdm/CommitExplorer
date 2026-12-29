using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CommitExplorer.Controls {

    // Shows the icon of the program in the size of the control, from the picture in the icon file that was drawn for that size.
    [DesignerCategory("Code")]
    internal class AppLogo : Control {

        private Icon icon;

        public AppLogo() {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
            AccessibleRole = AccessibleRole.Graphic;
        }

        protected override void OnPaint(PaintEventArgs e) {
            int size = Math.Min(Width, Height);
            if (icon == null || icon.Width != size) {
                icon?.Dispose();
                using Stream file = typeof(AppLogo).Assembly.GetManifestResourceStream("CommitExplorer.ico");
                icon = new Icon(file, size, size);
            }
            e.Graphics.DrawIcon(icon, new Rectangle(0, 0, size, size));
        }

        protected override void Dispose(bool disposing) {
            if (disposing)
                icon?.Dispose();
            base.Dispose(disposing);
        }
    }
}
