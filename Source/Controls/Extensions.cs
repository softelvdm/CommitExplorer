using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using Softelvdm.SftTreeNET;

namespace CommitExplorer.Controls {

    internal static class Extensions {

        // pixels at 96 dots per inch in those of the control's monitor
        internal static int Dip(this Control control, int pixels) => pixels * control.DeviceDpi / 96;

        // the room for the columns in the tree, or in one side of it, without the vertical scroll bar, in pixels at 96 dots per inch
        internal static int ColumnRoom(this SftTree tree, bool right = false) => (right ? tree.Splitter.Right.ItemsArea.Width : tree.Splitter.Left.ItemsArea.Width) * 96 / tree.DeviceDpi;

        // Starts an action from an event handler. An exception it throws is handled like one of the handler.
        internal static async void Forget(this Task task) {
            await task;
        }

        // Selects the item, which may be null, and makes it the one the keyboard moves from.
        internal static void SelectOnly(this SftTree tree, ItemClass item) {
            if (item == null)
                return;
            item.Selected = true;
            tree.FocusItem = item;
        }

        // The control selects with the left button only, but a context menu is for the item that was clicked. Several selected items stay
        // selected if it is one of them.
        internal static void SelectOnRightClick(this SftTree tree, ItemClickEventArgs e) {
            if (e.MouseEv?.Button != MouseButtons.Right || e.Usage != UsageLocationEnum.items || e.Item == null || e.Item.Selected)
                return;
            if (tree.SelectionStyle == SelectionStyleEnum.MultipleItems)
                tree.SelectRange(tree.FirstItem, tree.LastItem, false);
            tree.SelectOnly(e.Item);
        }

        // all items below a collection, each followed by its children
        internal static IEnumerable<ItemClass> WithChildren(this ItemCollectionClass items) {
            foreach (ItemClass item in items) {
                yield return item;
                if (!item.HasChildren)
                    continue;
                foreach (ItemClass child in item.Children.WithChildren())
                    yield return child;
            }
        }
    }
}
