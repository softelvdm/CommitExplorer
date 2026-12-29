using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CommitExplorer.Controls;
using CommitExplorer.Git;
using Softelvdm.Controls;
using Softelvdm.SftTreeNET;

namespace CommitExplorer.Views {

    // The branches, remote branches, tags, stashes and submodules of a repository.
    internal partial class BranchTree : ScaledView {

        private readonly HashSet<string> collapsed = new HashSet<string> { "Tags" };
        private RepositoryState state;
        private IReadOnlyList<Submodule> submodules = Array.Empty<Submodule>();

        public BranchTree() {
            InitializeComponent();
            Theme.ColorSelection(tree);
        }

        internal RepositoryView View { get; set; }
        internal SftTree Tree => tree;
        internal ContextMenuStrip Menu => tree.ContextMenuStrip;

        private Reference SelectedReference => tree.SelectedItem?.TagObject as Reference;
        private Stash SelectedStash => tree.SelectedItem?.TagObject as Stash;
        private Submodule SelectedSubmodule => tree.SelectedItem?.TagObject as Submodule;

        private void Tree_SizeChanged(object sender, EventArgs e) {
            FitColumns();
        }

        private void FitColumns() {
            tree.Columns[0].Width = Math.Max(80, tree.ColumnRoom() - tree.Columns[1].Width - 2);
        }

        protected override void OnThemeChanged() {
            if (state != null)
                Fill();
        }

        internal void Show(RepositoryState shown, IReadOnlyList<Submodule> shownSubmodules) {
            if (state == shown && submodules.SequenceEqual(shownSubmodules))
                return;
            state = shown;
            submodules = shownSubmodules;
            Fill();
        }

        private void Fill() {
            object selected = tree.SelectedItem?.TagObject;
            tree.Initializing = true;
            RememberCollapsed(tree.ItemCollection);
            tree.ItemCollection.Clear();

            ItemClass branches = AddGroup("Branches", Icons.Branch);
            foreach (Reference branch in state.References.Where(r => r.Kind == ReferenceKind.Branch))
                AddReference(branches, branch, branch.Name);
            if (state.HeadBranch == null && state.HeadHash != null)
                AddEntry(branches, "HEAD detached at " + state.HeadHash.Substring(0, 8), null, Fonts.Italic);
            ItemClass remotes = AddGroup("Remotes", Icons.Remote);
            foreach (string name in state.Remotes) {
                ItemClass remote = AddEntry(remotes, name, name);
                foreach (Reference branch in state.References.Where(r => r.Kind == ReferenceKind.RemoteBranch && r.Remote == name))
                    AddReference(remote, branch, branch.NameOnRemote);
            }
            ItemClass tags = AddGroup("Tags", Icons.Tag);
            foreach (Reference tag in state.References.Where(r => r.Kind == ReferenceKind.Tag).Reverse())
                AddReference(tags, tag, tag.Name);
            ItemClass stashes = AddGroup("Stashes", Icons.Stash);
            foreach (Stash stash in state.Stashes)
                AddEntry(stashes, stash.Description, stash);
            AddSubmodules();

            tree.ItemCollection.Expand(ExpandStyleEnum.All);
            Collapse(tree.ItemCollection);
            ShowSubmoduleStates();
            if (selected != null)
                Select(selected);
            tree.Initializing = false;
            FitColumns();
            ChooseMenu();
        }

        private void RememberCollapsed(ItemCollectionClass items) {
            foreach (ItemClass item in Groups(items)) {
                if (item.Expanded)
                    collapsed.Remove(item.Cells[0].Text);
                else
                    collapsed.Add(item.Cells[0].Text);
            }
        }

        private void Collapse(ItemCollectionClass items) {
            foreach (ItemClass item in Groups(items).Where(i => collapsed.Contains(i.Cells[0].Text)))
                item.Collapse(CollapseStyleEnum.SaveCurrent);
        }

        private static IEnumerable<ItemClass> Groups(ItemCollectionClass items) {
            return items.WithChildren().Where(i => i.HasChildren);
        }

        private ItemClass AddGroup(string name, Icons icon) {
            ItemClass item = tree.ItemCollection.Add();
            item.Cells[0].Parts.Add(new IconPart(tree, icon));
            item.Cells[0].Parts.Add(new TextPartClass(name) { Font = Fonts.Bold });
            return item;
        }

        private ItemClass AddEntry(ItemClass parent, string text, object tag, Font font = null, Icons icon = Icons.None) {
            ItemClass item = parent.Add();
            if (icon != Icons.None)
                item.Cells[0].Parts.Add(new IconPart(tree, icon));
            item.Cells[0].Parts.Add(new TextPartClass(text) { TextStyle = LineStyleEnum.NoWrap, Font = font });
            item.TagObject = tag;
            return item;
        }

        private void AddReference(ItemClass parent, Reference reference, string text) {
            ItemClass item = AddEntry(parent, text, reference, reference.IsCurrent ? Fonts.Bold : null);
            string distance = Distance(reference);
            if (distance.Length > 0)
                item.Cells[1].Parts.Add(new TextPartClass(distance) { ForeColor = Theme.Accent, PartAlignment = PartAlignmentEnum.EndingEdge });
        }

        private void Tree_ItemToggled(object sender, EventArgs e) {
            if (!tree.Initializing)
                ShowSubmoduleStates();
        }

        // A closed folder shows what the submodules in it would show.
        private void ShowSubmoduleStates() {
            ItemClass group = tree.ItemCollection.Cast<ItemClass>().LastOrDefault();
            if (submodules.Count > 0 && group != null)
                ShowSubmoduleState(group);
        }

        private void ShowSubmoduleState(ItemClass item) {
            List<Submodule> shown = item.HasChildren && !item.Expanded ? item.Children.WithChildren().Select(i => i.TagObject).OfType<Submodule>().ToList() : new List<Submodule>();
            if (item.TagObject is Submodule own)
                shown.Add(own);
            CellClass cell = item.Cells[1];
            cell.Parts.Clear();
            int changed = shown.Sum(s => s.Changed);
            if (changed > 0)
                cell.Parts.Add(new LabelPart(tree, LabelKind.Changes, RepositoryView.Count(changed, "changed file")) { PartAlignment = PartAlignmentEnum.EndingEdge });
            string distance = Distance(shown.Sum(s => s.Ahead), shown.Sum(s => Math.Max(s.Behind, s.Missing)));
            // what a submodule hasn't fetched can't be counted
            if (shown.Any(s => s.Missing < 0) && !distance.Contains('\u2193'))
                distance = (distance + " \u2193").Trim();
            if (distance.Length > 0)
                cell.Parts.Add(new TextPartClass(distance) { ForeColor = Theme.Accent, PartAlignment = PartAlignmentEnum.EndingEdge });
            if (item.HasChildren) {
                foreach (ItemClass child in item.Children)
                    ShowSubmoduleState(child);
            }
        }

        internal static string Distance(Reference branch) => Distance(branch.Ahead, branch.Behind);

        private static string Distance(int ahead, int behind) {
            return ((ahead > 0 ? "\u2191" + ahead : "") + (behind > 0 ? " \u2193" + behind : "")).Trim();
        }

        private void AddSubmodules() {
            if (submodules.Count == 0)
                return;
            // the repository and the submodules around the current one, which their folders are below
            List<ItemClass> parents = new List<ItemClass> { AddGroup("Submodules", Icons.Submodule) };
            Dictionary<string, ItemClass> folders = new Dictionary<string, ItemClass>();
            foreach (Submodule submodule in submodules) {
                string[] names = submodule.LocalPath.Split('/');
                string path = submodule.Path.Substring(0, submodule.Path.Length - submodule.LocalPath.Length);
                ItemClass parent = parents[submodule.Depth];
                foreach (string name in names.SkipLast(1)) {
                    path += name + "/";
                    if (!folders.TryGetValue(path, out ItemClass folder)) {
                        folder = AddEntry(parent, name, path, null, Icons.Folder);
                        folders.Add(path, folder);
                    }
                    parent = folder;
                }
                ItemClass item = AddEntry(parent, names[^1], submodule, submodule.IsCheckedOut ? null : Fonts.Italic);
                parents.RemoveRange(submodule.Depth + 1, parents.Count - submodule.Depth - 1);
                parents.Add(item);
            }
        }

        private void Select(object tag) {
            string key = KeyOf(tag);
            ItemClass item = tree.ItemCollection.WithChildren().FirstOrDefault(i => i.TagObject != null && KeyOf(i.TagObject) == key);
            if (item != null)
                tree.SelectOnly(item);
        }

        private static string KeyOf(object tag) {
            return tag is Reference reference ? reference.FullName : tag is Stash stash ? stash.Hash : tag is Submodule submodule ? submodule.Folder : tag as string;
        }

        private void Tree_SelectionChanged(object sender, EventArgs e) {
            if (tree.Initializing)
                return;
            ChooseMenu();
            if (SelectedReference is Reference reference)
                View.ShowCommit(reference.Hash);
        }

        private void Tree_ItemClick(object sender, ItemClickEventArgs e) {
            tree.SelectOnRightClick(e);
        }

        private void Tree_ItemDoubleClick(object sender, ItemClickEventArgs e) {
            Open(e.Item);
        }

        private void Tree_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Enter && tree.FocusItem?.TagObject is not null) {
                e.SuppressKeyPress = true;
                Open(tree.FocusItem);
            } else if (e.KeyData == Keys.F2 && SelectedReference?.Kind == ReferenceKind.Branch) {
                e.SuppressKeyPress = true;
                View.RenameBranchAsync(SelectedReference).Forget();
            } else if (e.KeyData == Keys.Delete && (SelectedReference != null || SelectedStash != null)) {
                e.SuppressKeyPress = true;
                (SelectedStash != null ? View.DropStashAsync(SelectedStash) : View.DeleteAsync(SelectedReference)).Forget();
            }
        }

        private void Open(ItemClass item) {
            if (item?.TagObject is Reference reference && !reference.IsCurrent)
                View.SwitchToAsync(reference).Forget();
            else if (item?.TagObject is Stash stash)
                View.ApplyStashAsync(stash).Forget();
            else if (item?.TagObject is Submodule submodule)
                View.OpenSubmodule(submodule);
        }

        // The menu of a branch or tag

        private void ChooseMenu() {
            tree.ContextMenuStrip = SelectedStash != null ? stashMenu : SelectedSubmodule != null ? submoduleMenu : referenceMenu;
        }

        private void ReferenceMenu_Opening(object sender, CancelEventArgs e) {
            if (SelectedReference is not Reference reference) {
                e.Cancel = true;
                return;
            }
            bool idle = !View.IsNetworkBusy;
            bool hasUpstream = reference.Upstream.Length > 0;
            string name = RepositoryView.Escape(reference.Name);
            string current = RepositoryView.Escape(View.CurrentName);
            pull.Available = reference.IsCurrent;
            pull.Enabled = idle && hasUpstream;
            switchTo.Available = !reference.IsCurrent;
            switchTo.Text = "&Switch to " + name;
            push.Available = reference.Kind != ReferenceKind.RemoteBranch;
            forcePush.Available = rename.Available = reference.Kind == ReferenceKind.Branch;
            push.Enabled = idle;
            forcePush.Enabled = idle && hasUpstream && !reference.UpstreamGone;
            forcePushStack.Available = reference.IsCurrent && View.MayHaveStack;
            forcePushStack.Enabled = idle;
            moveSeparator.Available = merge.Available = rebase.Available = reset.Available = deleteReference.Available = !reference.IsCurrent;
            deleteReference.Enabled = idle;
            merge.Enabled = rebase.Enabled = reset.Enabled = View.CanMoveTo(reference.Hash);
            merge.Text = "&Merge " + name + " into " + current + "\u2026";
            rebase.Text = "&Rebase " + current + " onto " + name + "\u2026";
            reset.Text = "R&eset " + current + " to " + name + "\u2026";
        }

        private void Pull_Click(object sender, EventArgs e) {
            View.PullAsync().Forget();
        }

        private void SwitchTo_Click(object sender, EventArgs e) {
            View.SwitchToAsync(SelectedReference).Forget();
        }

        private void Push_Click(object sender, EventArgs e) {
            (SelectedReference.Kind == ReferenceKind.Tag ? View.PushTagAsync(SelectedReference) : View.PushAsync(SelectedReference)).Forget();
        }

        private void Merge_Click(object sender, EventArgs e) {
            View.MergeAsync(SelectedReference).Forget();
        }

        private void ForcePush_Click(object sender, EventArgs e) {
            View.ForcePushAsync(SelectedReference).Forget();
        }

        private void ForcePushStack_Click(object sender, EventArgs e) {
            View.ForcePushStackAsync().Forget();
        }

        private void Rebase_Click(object sender, EventArgs e) {
            View.RebaseAsync(SelectedReference.FullName, SelectedReference.Name).Forget();
        }

        private void Reset_Click(object sender, EventArgs e) {
            View.ResetAsync(SelectedReference.Hash, SelectedReference.Name).Forget();
        }

        private void CreateBranch_Click(object sender, EventArgs e) {
            View.CreateBranchAsync(SelectedReference.Hash, SelectedReference.Name).Forget();
        }

        private void CreateTag_Click(object sender, EventArgs e) {
            View.CreateTagAsync(SelectedReference.Hash, SelectedReference.Name).Forget();
        }

        private void Rename_Click(object sender, EventArgs e) {
            View.RenameBranchAsync(SelectedReference).Forget();
        }

        private void DeleteReference_Click(object sender, EventArgs e) {
            View.DeleteAsync(SelectedReference).Forget();
        }

        private void CopyName_Click(object sender, EventArgs e) {
            Clipboard.SetText(SelectedReference.Name);
        }

        // The menu of a stash

        private void Apply_Click(object sender, EventArgs e) {
            View.ApplyStashAsync(SelectedStash).Forget();
        }

        private void ApplyAndDelete_Click(object sender, EventArgs e) {
            View.PopStashAsync(SelectedStash).Forget();
        }

        private void Delete_Click(object sender, EventArgs e) {
            View.DropStashAsync(SelectedStash).Forget();
        }

        // The menu of a submodule

        private void OpenSubmodule_Click(object sender, EventArgs e) {
            View.OpenSubmodule(SelectedSubmodule);
        }
    }
}
