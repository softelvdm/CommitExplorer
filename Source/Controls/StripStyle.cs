using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CommitExplorer.Controls {

    // Adds two properties to the Properties window: FlatLook of a tool strip or status strip, and Icon of their items. The icons
    // have the color of the mode and the size for the monitor. Windows Forms scales neither them nor the font and the arrows of a strip.
    [DesignerCategory("Code")]
    [ProvideProperty("FlatLook", typeof(ToolStrip))]
    [ProvideProperty("Icon", typeof(ToolStripItem))]
    internal class StripStyle : Component, IExtenderProvider {

        private const int IconSize = 16;
        private const int ArrowWidth = 13;

        private readonly HashSet<ToolStrip> strips = new HashSet<ToolStrip>();
        private readonly Dictionary<ToolStripItem, Icons> icons = new Dictionary<ToolStripItem, Icons>();

        public StripStyle(IContainer container) {
            container.Add(this);
            Theme.Changed += Theme_Changed;
        }

        protected override void Dispose(bool disposing) {
            if (disposing)
                Theme.Changed -= Theme_Changed;
            base.Dispose(disposing);
        }

        bool IExtenderProvider.CanExtend(object extendee) {
            return extendee is ToolStripItem || extendee is ToolStrip and not ToolStripDropDown;
        }

        [DefaultValue(false)]
        [Category("Appearance")]
        [Description("Draws the strip without gradients, in the colors of the mode and in the size for its monitor.")]
        public bool GetFlatLook(ToolStrip strip) => strips.Contains(strip);

        public void SetFlatLook(ToolStrip strip, bool flat) {
            if (!flat || !strips.Add(strip)) {
                if (!flat)
                    strips.Remove(strip);
                return;
            }
            if (DesignMode)
                return;
            strip.Renderer = new FlatRenderer();
            strip.HandleCreated += (s, e) => Update(strip);
            strip.DpiChangedAfterParent += (s, e) => Update(strip);
        }

        [DefaultValue(Icons.None)]
        [Category("Appearance")]
        [Description("The icon of the item, from the icon font of Windows.")]
        public Icons GetIcon(ToolStripItem item) => icons.GetValueOrDefault(item);

        public void SetIcon(ToolStripItem item, Icons icon) {
            icons[item] = icon;
        }

        private void Theme_Changed(object sender, EventArgs e) {
            foreach (ToolStrip strip in strips)
                Update(strip);
        }

        private void Update(ToolStrip strip) {
            if (DesignMode)
                return;
            strip.Font = SystemInformation.GetMenuFontForDpi(strip.DeviceDpi);
            int size = strip.Dip(IconSize);
            strip.ImageScalingSize = new Size(size, size);
            foreach (ToolStripItem item in strip.Items) {
                if (item is ToolStripSplitButton split)
                    split.DropDownButtonWidth = strip.Dip(ArrowWidth);
                if (GetIcon(item) is Icons icon and not Icons.None)
                    item.Image = IconImages.Get(icon, size, Theme.Text);
            }
        }
    }
}
