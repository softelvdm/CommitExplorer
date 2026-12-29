using System.Drawing;
using Softelvdm.Controls;
using Softelvdm.SftTreeNET;

namespace CommitExplorer.Controls {

    // An icon in front of a cell's text, in the color of the text.
    internal sealed class IconPart : GenericPartClass {

        private const int IconSize = 16;

        private readonly SftTree tree;
        private readonly Icons icon;

        internal IconPart(SftTree tree, Icons icon) {
            this.tree = tree;
            this.icon = icon;
        }

        protected override GenericPartClass Copy() {
            IconPart copy = new IconPart(tree, icon);
            CopyPart(this, copy);
            return copy;
        }

        protected override Size CalcSize(PartsRenderingClass pr, Graphics g, Rectangle area, CalcSizeEnum calc) {
            return new Size(tree.Dip(IconSize), tree.Dip(IconSize));
        }

        protected override bool StrategyRoutine(StrategyClass strategy, PartsRenderingClass pr, Rectangle area) {
            if (strategy.reason != StrategyReasonEnum.Paint)
                return false;
            bool selected = PartOwner is CellClass cell && cell.OwningItem.Selected;
            int size = tree.Dip(IconSize);
            strategy.g.DrawImageUnscaled(IconImages.Get(icon, size, selected ? Theme.SelectedText : Theme.Text), area.Left, area.Top + (area.Height - size) / 2);
            return false;
        }
    }
}
