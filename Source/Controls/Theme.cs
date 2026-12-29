using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Softelvdm.SftStyleNET;
using Softelvdm.SftTreeNET;

namespace CommitExplorer.Controls {

    // The colors that carry a meaning, for light mode, dark mode and high contrast. The controls bring all other colors themselves.
    internal static class Theme {

        private static SftStyle style;

        internal static event EventHandler Changed;

        internal static bool Dark => style != null && style.DarkModeActive;
        internal static bool HighContrast => style != null && style.HighContrastActive;

        internal static void Follow(SftStyle followed) {
            style = followed;
            style.DarkModeChanged += (s, e) => Changed?.Invoke(null, EventArgs.Empty);
            style.HighContrastChanged += (s, e) => Changed?.Invoke(null, EventArgs.Empty);
        }

        private static Color Pick(int light, int dark, Color highContrast) {
            return HighContrast ? highContrast : Color.FromArgb(255, Color.FromArgb(Dark ? dark : light));
        }

        internal static Color Text => Pick(0x1F1F1F, 0xE6E6E6, SystemColors.WindowText);
        internal static Color SelectedText => HighContrast ? SystemColors.HighlightText : Text;
        internal static Color SubtleText => Pick(0x5F6368, 0xA8ACB1, SystemColors.WindowText);
        internal static Color Accent => Pick(0x0B62C4, 0x6CB2FF, SystemColors.Highlight);
        internal static Color Link => Pick(0x0B62C4, 0x6CB2FF, SystemColors.HotTrack);
        internal static Color Window => Pick(0xFFFFFF, 0x202020, SystemColors.Window);
        internal static Color FieldBorder => Pick(0x8A8A8A, 0x8A8A8A, SystemColors.WindowFrame);
        internal static Color GridLine => Pick(0xE3E5E8, 0x3A3D41, SystemColors.GrayText);
        internal static Color HeatLow => Pick(0xE9EDF2, 0x2C3138, SystemColors.Window);
        internal static Color HeatHigh => Pick(0x084A94, 0x8CC4FF, SystemColors.Highlight);

        internal static Color AddedBack => Pick(0xE3F8E8, 0x17331F, SystemColors.Window);
        internal static Color AddedMark => Pick(0xA6E9B5, 0x23683A, SystemColors.Highlight);
        internal static Color DeletedBack => Pick(0xFFE9E7, 0x43201F, SystemColors.Window);
        internal static Color DeletedMark => Pick(0xFFBDB6, 0x8C322F, SystemColors.Highlight);
        internal static Color MarkText => HighContrast ? SystemColors.HighlightText : Text;
        internal static Color HunkBack => Pick(0xEAF1FA, 0x2A3442, SystemColors.Window);
        internal static Color MissingBack => Pick(0xF3F3F3, 0x292929, SystemColors.Window);

        // Gives a tree flat colors for the selected item and the one under the mouse, now and whenever the mode changes.
        internal static void ColorSelection(SftTree tree) {
            void Apply(object sender, EventArgs e) {
                tree.SelectionFill1 = tree.SelectionFill2 = tree.SelectionInnerBorder = Pick(0xCFE4FA, 0x1D3F66, SystemColors.Highlight);
                tree.SelectionOutlineBorder = Pick(0x8FBDEB, 0x3A6EA5, SystemColors.Highlight);
                tree.HoverFill1 = tree.HoverFill2 = tree.HoverInnerBorder = tree.HoverOutlineBorder = Pick(0xEAF3FC, 0x2A2F36, SystemColors.Window);
                tree.SelectionHoverFill1 = tree.SelectionHoverFill2 = tree.SelectionHoverInnerBorder = Pick(0xBFDBF7, 0x254B78, SystemColors.Highlight);
                tree.SelectionHoverOutlineBorder = tree.SelectionOutlineBorder;
            }
            Apply(null, EventArgs.Empty);
            Changed += Apply;
            tree.Disposed += (s, e) => Changed -= Apply;
        }

        internal static void ColorLink(LinkLabel link) {
            void Apply(object sender, EventArgs e) {
                link.LinkColor = link.VisitedLinkColor = link.ActiveLinkColor = Link;
            }
            Apply(null, EventArgs.Empty);
            Changed += Apply;
            link.Disposed += (s, e) => Changed -= Apply;
        }

        // the letter in front of a changed file
        internal static Color StatusText(char status) {
            return status switch {
                'A' => Pick(0x1A7332, 0x6FD08C, SystemColors.WindowText),
                'D' => Pick(0xB3261E, 0xFF9A92, SystemColors.WindowText),
                'U' => Pick(0xB3261E, 0xFF9A92, SystemColors.WindowText),
                'R' or 'C' => Pick(0x7A3DB8, 0xCFA3FF, SystemColors.WindowText),
                _ => Pick(0x8A5300, 0xF0B357, SystemColors.WindowText),
            };
        }

        private static readonly int[] lightLanes = { 0x1967D2, 0xC4570C, 0x188038, 0x9334B8, 0x007B83, 0xC5221F, 0x7A6A00, 0xB5327E };
        private static readonly int[] darkLanes = { 0x6CA8FF, 0xFFA35C, 0x6FD08C, 0xD59BF5, 0x5ED3DC, 0xFF8A80, 0xD9C94A, 0xFF94CB };

        internal static Color Lane(int index) {
            return Pick(lightLanes[index % lightLanes.Length], darkLanes[index % darkLanes.Length], SystemColors.WindowText);
        }

        internal static Color LabelBack(LabelKind kind) {
            return kind switch {
                LabelKind.Current => Pick(0x0B62C4, 0x2F6DB5, SystemColors.Highlight),
                LabelKind.Branch => Pick(0xD6E6FA, 0x2B4460, SystemColors.Window),
                LabelKind.RemoteBranch => Pick(0xE4E7EB, 0x3C4148, SystemColors.Window),
                LabelKind.Changes => Pick(0xFFDDAF, 0x6B4510, SystemColors.Window),
                _ => Pick(0xFBEBB9, 0x54471C, SystemColors.Window),
            };
        }

        internal static Color LabelText(LabelKind kind) {
            return kind == LabelKind.Current ? HighContrast ? SystemColors.HighlightText : Color.White : Text;
        }
    }

    // Fonts for what the application draws itself, in the size for a monitor's DPI.
    internal static class Fonts {

        private static readonly Dictionary<(string, int, FontStyle), Font> fonts = new Dictionary<(string, int, FontStyle), Font>();
        private static readonly string iconFamily = IsInstalled("Segoe Fluent Icons") ? "Segoe Fluent Icons" : "Segoe MDL2 Assets";

        private static bool IsInstalled(string family) {
            using Font font = new Font(family, 9);
            return font.Name == family;
        }

        private static Font Get(string family, int pixels, FontStyle style) {
            if (!fonts.TryGetValue((family, pixels, style), out Font font)) {
                font = new Font(family, pixels, style, GraphicsUnit.Pixel);
                fonts.Add((family, pixels, style), font);
            }
            return font;
        }

        internal static Font Text(int dpi, FontStyle style = FontStyle.Regular) => Get("Segoe UI", 12 * dpi / 96, style);
        internal static Font Code(int dpi) => Get("Consolas", 13 * dpi / 96, FontStyle.Regular);
        internal static Font Icons(int pixels) => Get(iconFamily, pixels, FontStyle.Regular);

        // for the controls, which scale fonts themselves
        internal static Font Bold { get; } = new Font("Segoe UI", 9F, FontStyle.Bold);
        internal static Font Italic { get; } = new Font("Segoe UI", 9F, FontStyle.Italic);
    }
}
