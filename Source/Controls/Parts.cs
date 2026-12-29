using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using CommitExplorer.Git;
using Softelvdm.Controls;
using Softelvdm.SftTreeNET;

namespace CommitExplorer.Controls {

    internal enum LabelKind { Current, Branch, RemoteBranch, Tag, Changes }

    // A cell of SftTree holds parts such as texts, check boxes and images. These are parts of the application's own: the control asks
    // them for their size and has them draw themselves. The ones with a text derive from TextPartClass, so screen readers read it.

    // The lines and the dot of a commit in the graph.
    internal sealed class GraphPart : GenericPartClass {

        internal const int LaneWidth = 14;
        private const int DotRadius = 4;
        private const int Margin = 4;

        private readonly SftTree tree;
        private readonly Commit commit;
        private readonly bool isHead;
        private readonly bool isAlone;

        // A list that leaves commits out can't show lines between them.
        internal GraphPart(SftTree tree, Commit commit, bool isHead, bool isAlone) {
            this.tree = tree;
            this.commit = commit;
            this.isHead = isHead;
            this.isAlone = isAlone;
        }

        protected override GenericPartClass Copy() {
            GraphPart copy = new GraphPart(tree, commit, isHead, isAlone);
            CopyPart(this, copy);
            return copy;
        }

        protected override Size CalcSize(PartsRenderingClass pr, Graphics g, Rectangle area, CalcSizeEnum calc) {
            return new Size(tree.Dip((isAlone ? 1 : commit.Graph.LaneCount) * LaneWidth), tree.Dip(18));
        }

        protected override bool StrategyRoutine(StrategyClass strategy, PartsRenderingClass pr, Rectangle area) {
            if (strategy.reason != StrategyReasonEnum.Paint)
                return false;
            Graphics g = strategy.g;
            SmoothingMode before = g.SmoothingMode;
            PixelOffsetMode offset = g.PixelOffsetMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            // whole pixels, so that the pieces of a line meet without a seam
            g.PixelOffsetMode = PixelOffsetMode.Half;
            GraphRow row = commit.Graph;
            int middle = area.Top + area.Height / 2;
            int margin = tree.Dip(Margin);
            if (!isAlone) {
                foreach (GraphLine line in row.Upper)
                    DrawLine(g, line, X(area, line.From), X(area, line.To), area.Top, middle, area.Top - margin);
                foreach (GraphLine line in row.Lower)
                    DrawLine(g, line, X(area, line.From), X(area, line.To), middle, area.Bottom, area.Bottom + margin);
            }
            DrawDot(g, X(area, isAlone ? 0 : row.Lane), middle, Theme.Lane(row.Color));
            g.SmoothingMode = before;
            g.PixelOffsetMode = offset;
            return false;
        }

        private int X(Rectangle area, int lane) {
            return area.Left + tree.Dip(lane * LaneWidth + LaneWidth / 2);
        }

        // The line goes straight on to the outer end, which lies in the margin of the row: the tree cuts it off there, and a bend would miss its lane.
        private void DrawLine(Graphics g, GraphLine line, int x1, int x2, int top, int bottom, int outer) {
            using Pen pen = new Pen(Theme.Lane(line.Color), tree.Dip(2));
            if (x1 == x2)
                g.DrawLine(pen, x1, top, x2, bottom);
            else
                g.DrawBezier(pen, x1, top, x1, (top + bottom) / 2, x2, (top + bottom) / 2, x2, bottom);
            if (outer < top)
                g.DrawLine(pen, x1, outer, x1, top);
            else
                g.DrawLine(pen, x2, bottom, x2, outer);
        }

        private void DrawDot(Graphics g, int x, int y, Color color) {
            int radius = tree.Dip(isHead ? DotRadius + 1 : DotRadius);
            Rectangle dot = new Rectangle(x - radius, y - radius, 2 * radius, 2 * radius);
            bool hollow = isHead || commit.IsWorkingFolder;
            using Brush brush = new SolidBrush(hollow ? Theme.Window : color);
            g.FillEllipse(brush, dot);
            if (hollow) {
                using Pen pen = new Pen(color, tree.Dip(2));
                if (commit.IsWorkingFolder)
                    pen.DashStyle = DashStyle.Dot;
                g.DrawEllipse(pen, dot);
            }
        }
    }

    // The name of a branch or a tag in front of a commit's description, or a number such as the one in "3 changed files", which screen
    // readers read as a whole.
    internal sealed class LabelPart : TextPartClass {

        private const int LongestText = 32;
        private const string TagIcon = "\uE8EC";

        private readonly SftTree tree;
        private readonly LabelKind kind;

        internal LabelPart(SftTree tree, LabelKind kind, string text) : base(text) {
            this.tree = tree;
            this.kind = kind;
        }

        protected override GenericPartClass Copy() {
            LabelPart copy = new LabelPart(tree, kind, Text);
            CopyPart(this, copy);
            return copy;
        }

        private Font TextFont => Fonts.Text(tree.DeviceDpi, kind == LabelKind.Current ? FontStyle.Bold : FontStyle.Regular);
        private int IconWidth => kind == LabelKind.Tag ? tree.Dip(14) : 0;
        private string ShownText => kind == LabelKind.Changes ? Text.Substring(0, Text.IndexOf(' ')) : Text.Length > LongestText ? Text.Substring(0, LongestText - 1) + "\u2026" : Text;

        protected override Size CalcSize(PartsRenderingClass pr, Graphics g, Rectangle area, CalcSizeEnum calc) {
            Size text = TextRenderer.MeasureText(ShownText, TextFont, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            return new Size(text.Width + IconWidth + tree.Dip(10), text.Height + tree.Dip(1));
        }

        protected override bool StrategyRoutine(StrategyClass strategy, PartsRenderingClass pr, Rectangle area) {
            if (strategy.reason != StrategyReasonEnum.Paint)
                return false;
            Size size = CalcSize(pr, strategy.g, area, CalcSizeEnum.Exact);
            Rectangle box = new Rectangle(area.Left, area.Top + (area.Height - size.Height) / 2, size.Width - 1, size.Height);
            Graphics g = strategy.g;
            SmoothingMode before = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Rounded(box, tree.Dip(4)))
            using (Brush brush = new SolidBrush(Theme.LabelBack(kind))) {
                g.FillPath(brush, path);
                if (Theme.HighContrast) {
                    using Pen pen = new Pen(Theme.Text);
                    g.DrawPath(pen, path);
                }
            }
            g.SmoothingMode = before;
            Color color = Theme.LabelText(kind);
            Rectangle text = Rectangle.FromLTRB(box.Left + tree.Dip(5), box.Top, box.Right, box.Bottom);
            if (IconWidth > 0) {
                TextRenderer.DrawText(g, TagIcon, Fonts.Icons(tree.Dip(10)), text, color, DrawFlags);
                text = Rectangle.FromLTRB(text.Left + IconWidth, text.Top, text.Right, text.Bottom);
            }
            TextRenderer.DrawText(g, ShownText, TextFont, text, color, DrawFlags);
            return false;
        }

        internal const TextFormatFlags DrawFlags = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform;

        private static GraphicsPath Rounded(Rectangle box, int radius) {
            GraphicsPath path = new GraphicsPath();
            int size = 2 * radius;
            path.AddArc(box.Left, box.Top, size, size, 180, 90);
            path.AddArc(box.Right - size, box.Top, size, size, 270, 90);
            path.AddArc(box.Right - size, box.Bottom - size, size, size, 0, 90);
            path.AddArc(box.Left, box.Bottom - size, size, size, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    // A text that opens something when it is clicked.
    internal sealed class LinkPart : TextPartClass {

        private readonly SftTree tree;

        internal LinkPart(SftTree tree, string text) : base(text) {
            this.tree = tree;
        }

        protected override GenericPartClass Copy() {
            LinkPart copy = new LinkPart(tree, Text);
            CopyPart(this, copy);
            return copy;
        }

        private Font LinkFont => Fonts.Text(tree.DeviceDpi, FontStyle.Underline);

        protected override Size CalcSize(PartsRenderingClass pr, Graphics g, Rectangle area, CalcSizeEnum calc) {
            // the size the tree compares the position of the mouse with
            base.CalcSize(pr, g, area, calc);
            return TextRenderer.MeasureText(Text, LinkFont, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }

        protected override bool StrategyRoutine(StrategyClass strategy, PartsRenderingClass pr, Rectangle area) {
            if (strategy.reason == StrategyReasonEnum.Paint) {
                bool selected = PartOwner is CellClass cell && cell.OwningItem.Selected;
                TextRenderer.DrawText(strategy.g, Text, LinkFont, area, selected && Theme.HighContrast ? Theme.SelectedText : Theme.Link, LabelPart.DrawFlags);
                return false;
            }
            bool handled = base.StrategyRoutine(strategy, pr, area);
            if (handled && strategy.reason == StrategyReasonEnum.Hover)
                strategy.HoverCursor = Cursors.Hand;
            return handled;
        }
    }

    // A line of a file in a fixed-width font, with the part that changed marked.
    internal sealed class CodePart : TextPartClass {

        private readonly SftTree tree;
        private readonly DiffLine line;
        private readonly bool showSign;

        internal CodePart(SftTree tree, DiffLine line, bool showSign) : base(line.Text) {
            this.tree = tree;
            this.line = line;
            this.showSign = showSign;
        }

        protected override GenericPartClass Copy() {
            CodePart copy = new CodePart(tree, line, showSign);
            CopyPart(this, copy);
            return copy;
        }

        internal static Size Measure(SftTree tree, string text) {
            return TextRenderer.MeasureText(text.Length == 0 ? " " : text, Fonts.Code(tree.DeviceDpi), Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }

        private int SignWidth => showSign ? tree.Dip(16) : 0;

        protected override Size CalcSize(PartsRenderingClass pr, Graphics g, Rectangle area, CalcSizeEnum calc) {
            Size size = Measure(tree, line.Text);
            return new Size(size.Width + SignWidth, size.Height);
        }

        protected override bool StrategyRoutine(StrategyClass strategy, PartsRenderingClass pr, Rectangle area) {
            if (strategy.reason != StrategyReasonEnum.Paint)
                return false;
            Graphics g = strategy.g;
            Font font = Fonts.Code(tree.DeviceDpi);
            CellClass cell = PartOwner as CellClass;
            Color color = cell != null && cell.OwningItem.Selected ? Theme.SelectedText : Theme.Text;
            if (showSign && line.Kind != LineKind.Context)
                TextRenderer.DrawText(g, line.Kind == LineKind.Added ? "+" : "\u2212", font, new Rectangle(area.Left + tree.Dip(3), area.Top, SignWidth, area.Height), color, LabelPart.DrawFlags);
            Rectangle text = Rectangle.FromLTRB(area.Left + SignWidth, area.Top, Math.Max(area.Right, area.Left + SignWidth + Measure(tree, line.Text).Width), area.Bottom);
            TextRenderer.DrawText(g, line.Text, font, text, color, LabelPart.DrawFlags);
            if (line.ChangeLength > 0)
                DrawChange(g, font, text);
            return false;
        }

        private void DrawChange(Graphics g, Font font, Rectangle text) {
            int left = line.ChangeStart == 0 ? 0 : Measure(tree, line.Text.Substring(0, line.ChangeStart)).Width;
            string changed = line.Text.Substring(line.ChangeStart, line.ChangeLength);
            Rectangle box = new Rectangle(text.Left + left, text.Top, Measure(tree, changed).Width, text.Height);
            using (Brush brush = new SolidBrush(line.Kind == LineKind.Added ? Theme.AddedMark : Theme.DeletedMark))
                g.FillRectangle(brush, box);
            TextRenderer.DrawText(g, changed, font, box, Theme.MarkText, LabelPart.DrawFlags);
        }
    }

    // The letter that says how a file changed: A added, M modified, D deleted, R renamed, C copied, T type changed, U in conflict.
    internal sealed class StatusPart : TextPartClass {

        private readonly SftTree tree;
        private readonly char status;

        internal StatusPart(SftTree tree, char status) : base(Describe(status)) {
            this.tree = tree;
            this.status = status;
        }

        internal static string Describe(char status) {
            return status switch {
                'A' => "Added",
                'D' => "Deleted",
                'R' => "Renamed",
                'C' => "Copied",
                'T' => "Type changed",
                'U' => "Conflicted",
                _ => "Modified",
            };
        }

        protected override GenericPartClass Copy() {
            StatusPart copy = new StatusPart(tree, status);
            CopyPart(this, copy);
            return copy;
        }

        protected override Size CalcSize(PartsRenderingClass pr, Graphics g, Rectangle area, CalcSizeEnum calc) {
            return new Size(tree.Dip(16), tree.Dip(16));
        }

        protected override bool StrategyRoutine(StrategyClass strategy, PartsRenderingClass pr, Rectangle area) {
            if (strategy.reason == StrategyReasonEnum.Paint)
                TextRenderer.DrawText(strategy.g, status == 'U' ? "!" : status.ToString(), Fonts.Text(tree.DeviceDpi, FontStyle.Bold), new Rectangle(area.Left, area.Top, tree.Dip(16), area.Height), Theme.StatusText(status), LabelPart.DrawFlags | TextFormatFlags.HorizontalCenter);
            return false;
        }
    }
}
