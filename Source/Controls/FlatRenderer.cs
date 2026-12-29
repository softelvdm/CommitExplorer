using System.Drawing;
using System.Windows.Forms;

namespace CommitExplorer.Controls {

    // Draws the tool strip and the status strip without gradients, in the colors of the mode.
    internal sealed class FlatRenderer : ToolStripProfessionalRenderer {

        internal FlatRenderer() : base(new FlatColors()) {
            RoundedEdges = false;
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e) {
            if (e.ToolStrip is ToolStripDropDown)
                base.OnRenderToolStripBorder(e);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e) {
            if (e.Item.Enabled && !Theme.HighContrast)
                e.TextColor = Theme.Text;
            base.OnRenderItemText(e);
        }

        // Windows Forms draws the arrows in the size for the primary monitor.
        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e) {
            int half = (e.Item?.Owner?.DeviceDpi ?? 96) / 32;
            int x = e.ArrowRectangle.Left + e.ArrowRectangle.Width / 2, y = e.ArrowRectangle.Top + e.ArrowRectangle.Height / 2, tip = (half + 1) / 2;
            Point[] corners = e.Direction switch {
                ArrowDirection.Right => new[] { new Point(x - tip, y - half), new Point(x - tip, y + half + 1), new Point(x - tip + half, y) },
                ArrowDirection.Left => new[] { new Point(x + tip, y - half), new Point(x + tip, y + half + 1), new Point(x + tip - half, y) },
                ArrowDirection.Up => new[] { new Point(x - half, y + tip), new Point(x + half + 1, y + tip), new Point(x, y + tip - half - 1) },
                _ => new[] { new Point(x - half, y - tip), new Point(x + half + 1, y - tip), new Point(x, y - tip + half + 1) },
            };
            using Brush brush = new SolidBrush(e.Item == null || e.Item.Enabled ? Theme.Text : e.ArrowColor);
            e.Graphics.FillPolygon(brush, corners);
        }

        private sealed class FlatColors : ProfessionalColorTable {

            private static Color Hot => Theme.LabelBack(LabelKind.Branch);

            public override Color ToolStripGradientBegin => SystemColors.Control;
            public override Color ToolStripGradientMiddle => SystemColors.Control;
            public override Color ToolStripGradientEnd => SystemColors.Control;
            public override Color StatusStripGradientBegin => SystemColors.Control;
            public override Color StatusStripGradientEnd => SystemColors.Control;
            public override Color ToolStripDropDownBackground => Theme.Window;
            public override Color ImageMarginGradientBegin => Theme.Window;
            public override Color ImageMarginGradientMiddle => Theme.Window;
            public override Color ImageMarginGradientEnd => Theme.Window;
            public override Color MenuBorder => SystemColors.ControlDark;
            public override Color MenuItemBorder => Theme.Accent;
            public override Color MenuItemSelected => Hot;
            public override Color ButtonSelectedBorder => Theme.Accent;
            public override Color ButtonSelectedGradientBegin => Hot;
            public override Color ButtonSelectedGradientMiddle => Hot;
            public override Color ButtonSelectedGradientEnd => Hot;
            public override Color ButtonPressedGradientBegin => Hot;
            public override Color ButtonPressedGradientMiddle => Hot;
            public override Color ButtonPressedGradientEnd => Hot;
            public override Color SeparatorDark => SystemColors.ControlDark;
            public override Color SeparatorLight => SystemColors.Control;
        }
    }
}
