using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace CommitExplorer.Controls {

    internal enum Icons {
        None, Open = 0xE838, Fetch = 0xE895, Pull = 0xE896, Push = 0xE898, Stash = 0xE7B8, Refresh = 0xE72C, Appearance = 0xE706, About = 0xE946,
        Folder = 0xE8B7, Remote = 0xE753, Tag = 0xE8EC, Commit = 0xE73E, Undo = 0xE7A7, Submodule = 0xE71B, Clone = 0xE8C8, Branch = 1,
    }

    // Draws the icons from the icon font of Windows, in the color and size they are needed.
    internal static class IconImages {

        private static readonly Dictionary<(Icons, int, int), Bitmap> images = new Dictionary<(Icons, int, int), Bitmap>();

        // GDI+ never smooths text with the default hint if the first text a program draws has another one.
        static IconImages() {
            using Bitmap image = new Bitmap(1, 1);
            using Graphics g = Graphics.FromImage(image);
            g.MeasureString(" ", SystemFonts.DefaultFont);
        }

        internal static Image Get(Icons icon, int size, Color color) {
            if (!images.TryGetValue((icon, size, color.ToArgb()), out Bitmap image)) {
                image = new Bitmap(size, size);
                using Graphics g = Graphics.FromImage(image);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                if (icon == Icons.Branch)
                    DrawBranch(g, size, color);
                else
                    DrawGlyph(g, (char)icon, size, color);
                images.Add((icon, size, color.ToArgb()), image);
            }
            return image;
        }

        private static void DrawGlyph(Graphics g, char glyph, int size, Color color) {
            using Brush brush = new SolidBrush(color);
            using StringFormat format = new StringFormat(StringFormat.GenericTypographic) { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            format.FormatFlags &= ~StringFormatFlags.LineLimit;
            g.DrawString(glyph.ToString(), Fonts.Icons(size), brush, new RectangleF(0, 0, size, size), format);
        }

        // the icon font has no branch
        private static void DrawBranch(Graphics g, int size, Color color) {
            float unit = size / 16F;
            using Pen pen = new Pen(color, 1.3F * unit);
            void Dot(float x, float y) => g.DrawEllipse(pen, (x - 1.9F) * unit, (y - 1.9F) * unit, 3.8F * unit, 3.8F * unit);
            Dot(4.5F, 3.2F);
            Dot(4.5F, 12.8F);
            Dot(11.5F, 4.8F);
            g.DrawLine(pen, 4.5F * unit, 5.1F * unit, 4.5F * unit, 10.9F * unit);
            g.DrawBezier(pen, 11.5F * unit, 6.7F * unit, 11.5F * unit, 9.5F * unit, 4.5F * unit, 7.5F * unit, 4.5F * unit, 10.5F * unit);
        }
    }
}
