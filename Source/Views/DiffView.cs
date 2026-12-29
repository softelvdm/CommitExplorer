using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CommitExplorer.Controls;
using CommitExplorer.Git;
using Softelvdm.Controls;
using Softelvdm.SftTreeNET;

namespace CommitExplorer.Views {

    // Shows a diff in one column or with the old and the new version side by side. Each line of the file is an item of a tree control.
    internal partial class DiffView : ScaledView {

        private const int MostLines = 50000;
        private const int NumberWidth = 48;

        // what the item of a hunk's header stands for
        private sealed class HunkRow {
            internal DiffSection Section { get; init; }
            internal DiffHunk Hunk { get; init; }
        }

        // what the item of a line stands for (both are the same line where nothing changed)
        private sealed class LineRow {
            internal DiffSection Section { get; init; }
            internal DiffLine Old { get; init; }
            internal DiffLine New { get; init; }
        }

        private IReadOnlyList<DiffSection> sections = Array.Empty<DiffSection>();
        private string note = "";
        private int widest;

        public event EventHandler<HunkEventArgs> StageClicked;
        public event EventHandler<LinesEventArgs> DiscardClicked;

        public DiffView() {
            InitializeComponent();
            Theme.ColorSelection(oneColumn);
            Theme.ColorSelection(twoColumns);
            sideBySide.Checked = Settings.Current.SideBySide;
        }

        internal SftTree Tree => sideBySide.Checked ? twoColumns : oneColumn;
        internal bool SideBySide { get => sideBySide.Checked; set => sideBySide.Checked = value; }
        internal string Note => note;
        internal static bool IsHunk(ItemClass item) => item.TagObject is HunkRow;

        private void SideBySide_CheckedChanged(object sender, EventArgs e) {
            Settings.Current.SideBySide = sideBySide.Checked;
            ShowTree();
            Fill();
        }

        private void ShowTree() {
            twoColumns.Visible = sideBySide.Checked;
            oneColumn.Visible = !sideBySide.Checked;
            (sideBySide.Checked ? oneColumn : twoColumns).ItemCollection.Clear();
        }

        protected override void OnThemeChanged() {
            Fill();
        }

        // Contents

        internal void ShowMessage(string message) {
            Show("", Array.Empty<DiffSection>(), message);
        }

        internal void Show(string path, IReadOnlyList<DiffSection> shown) {
            string message = "";
            if (shown.All(s => s.Diff.Hunks.Count == 0))
                message = shown.Any(s => s.Diff.IsBinary) ? "This is a binary file. Its changes can't be displayed." : "The contents of this file haven't changed.";
            Show(path, shown, message);
        }

        private void Show(string path, IReadOnlyList<DiffSection> shown, string message) {
            bool sameFile = path == title.Text && path.Length > 0;
            // the program reads the changes again whenever its window becomes active, and the selection stays then
            if (sameFile && message == note && shown.Count == sections.Count && shown.Zip(sections).All(s => s.First.IsSameAs(s.Second)))
                return;
            ItemClass top = Tree.TopItem;
            int topRow = sameFile && top != null ? top.VisibleIndex : 0;
            int focusRow = sameFile && Tree.FocusItem != null ? Tree.FocusItem.VisibleIndex : -1;
            sections = shown;
            note = message;
            title.Text = path;
            sideBySide.Visible = path.Length > 0;
            int added = shown.Sum(s => s.Diff.Added);
            int deleted = shown.Sum(s => s.Diff.Deleted);
            counts.Text = added + deleted == 0 ? "" : "+" + added.ToString("N0") + "  \u2212" + deleted.ToString("N0");
            Fill();
            if (focusRow >= 0 && Tree.TotalItems > 0)
                Tree.FocusItem = Tree.ItemCollection[Math.Min(focusRow, Tree.TotalItems - 1)];
            if (topRow > 0 && Tree.TotalItems > 0)
                Tree.TopItem = Tree.ItemCollection[Math.Min(topRow, Tree.TotalItems - 1)];
        }

        private void Fill() {
            SftTree tree = Tree;
            tree.Initializing = true;
            tree.ItemCollection.Clear();
            widest = 0;
            int lines = 0;
            if (note.Length > 0)
                AddText(tree, note, Theme.SubtleText);
            foreach (DiffSection section in sections) {
                if (section.Title != null && section.Diff.Hunks.Count > 0)
                    AddText(tree, section.Title, Theme.Accent);
                foreach (DiffHunk hunk in section.Diff.Hunks) {
                    if (lines > MostLines)
                        break;
                    AddHunkHeader(tree, section, hunk);
                    if (sideBySide.Checked)
                        AddPairs(tree, section, hunk);
                    else
                        hunk.Lines.ForEach(l => AddLine(tree, section, l));
                    lines += hunk.Lines.Count;
                }
            }
            if (lines > MostLines)
                AddText(tree, "This file has too many changes to display all of them.", Theme.SubtleText);
            tree.Initializing = false;
            FitColumns();
            tree.HorizontalOffset = 0;
        }

        private int TextColumn => sideBySide.Checked ? 1 : 2;

        private void AddText(SftTree tree, string text, Color color) {
            ItemClass item = tree.ItemCollection.Add();
            TextPartClass part = new TextPartClass(text) { ForeColor = color, TextStyle = LineStyleEnum.NoWrap };
            item.Cells[TextColumn].Parts.Add(part);
        }

        private void AddHunkHeader(SftTree tree, DiffSection section, DiffHunk hunk) {
            ItemClass item = tree.ItemCollection.Add();
            item.TagObject = new HunkRow { Section = section, Hunk = hunk };
            item.BackColor = Theme.HunkBack;
            CellClass cell = item.Cells[TextColumn];
            if (section.CanStage)
                cell.Parts.Add(new CheckBoxPartClass(section.IsStaged ? CheckBoxStateEnum.Checked : CheckBoxStateEnum.Unchecked));
            int first = hunk.NewCount > 0 ? hunk.NewStart : hunk.OldStart;
            int count = hunk.NewCount > 0 ? hunk.NewCount : hunk.OldCount;
            string text = count > 1 ? "Lines " + first + "\u2013" + (first + count - 1) : "Line " + first;
            if (hunk.Section.Length > 0)
                text += "   " + hunk.Section;
            cell.Parts.Add(new TextPartClass(text) { ForeColor = Theme.SubtleText, TextStyle = LineStyleEnum.NoWrap });
            if (section.CanDiscard)
                cell.Parts.Add(new ButtonPartClass { Text = "Discard" });
        }

        private void AddLine(SftTree tree, DiffSection section, DiffLine line) {
            ItemClass item = tree.ItemCollection.Add();
            item.TagObject = new LineRow { Section = section, Old = line.Kind == LineKind.Added ? null : line, New = line.Kind == LineKind.Deleted ? null : line };
            Color back = BackColorOf(line.Kind);
            if (!back.IsEmpty)
                item.BackColor = back;
            AddNumber(item.Cells[0], line.OldNumber);
            AddNumber(item.Cells[1], line.NewNumber);
            AddCode(item.Cells[2], line, true);
        }

        // Deleted lines face the added lines that replace them.
        private void AddPairs(SftTree tree, DiffSection section, DiffHunk hunk) {
            List<DiffLine> deleted = new List<DiffLine>();
            List<DiffLine> added = new List<DiffLine>();
            void Flush() {
                for (int i = 0; i < Math.Max(deleted.Count, added.Count); ++i)
                    AddPair(tree, section, i < deleted.Count ? deleted[i] : null, i < added.Count ? added[i] : null);
                deleted.Clear();
                added.Clear();
            }
            foreach (DiffLine line in hunk.Lines) {
                if (line.Kind == LineKind.Deleted) {
                    deleted.Add(line);
                } else if (line.Kind == LineKind.Added) {
                    added.Add(line);
                } else {
                    Flush();
                    AddPair(tree, section, line, line);
                }
            }
            Flush();
        }

        private void AddPair(SftTree tree, DiffSection section, DiffLine oldLine, DiffLine newLine) {
            ItemClass item = tree.ItemCollection.Add();
            item.TagObject = new LineRow { Section = section, Old = oldLine, New = newLine };
            AddSide(item, 0, oldLine, oldLine?.OldNumber ?? 0);
            AddSide(item, 2, newLine, newLine?.NewNumber ?? 0);
        }

        private void AddSide(ItemClass item, int column, DiffLine line, int number) {
            Color back = line == null ? Theme.MissingBack : BackColorOf(line.Kind);
            if (!back.IsEmpty)
                item.Cells[column].BackColor = item.Cells[column + 1].BackColor = back;
            if (line == null)
                return;
            AddNumber(item.Cells[column], number);
            AddCode(item.Cells[column + 1], line, true);
        }

        private static Color BackColorOf(LineKind kind) {
            return kind == LineKind.Added ? Theme.AddedBack : kind == LineKind.Deleted ? Theme.DeletedBack : Color.Empty;
        }

        private static void AddNumber(CellClass cell, int number) {
            if (number > 0)
                cell.Parts.Add(new TextPartClass(number.ToString()) { ForeColor = Theme.SubtleText, TextStyle = LineStyleEnum.NoWrap, PartAlignment = PartAlignmentEnum.EndingEdge });
        }

        private void AddCode(CellClass cell, DiffLine line, bool showSign) {
            cell.Parts.Add(new CodePart(Tree, line, showSign));
            widest = Math.Max(widest, line.Text.Length);
        }

        private void Tree_SizeChanged(object sender, EventArgs e) {
            FitColumns();
        }

        // A column is as wide as its longest line, so that the tree scrolls horizontally, or fills the room there is.
        private void FitColumns() {
            SftTree tree = Tree;
            if (tree.Width == 0)
                return;
            int text = (CodePart.Measure(tree, "0").Width * (widest + 1) + tree.Dip(28)) * 96 / DeviceDpi;
            if (sideBySide.Checked) {
                tree.Splitter.Offset = tree.ClientSize.Width * 96 / DeviceDpi / 2;
                tree.Columns[1].Width = Math.Max(text, tree.ColumnRoom() - NumberWidth);
                tree.Columns[3].Width = Math.Max(text, tree.ColumnRoom(true) - NumberWidth);
            } else {
                tree.Columns[2].Width = Math.Max(text, tree.ColumnRoom() - 2 * NumberWidth);
            }
            tree.RecalcHorizontalExtent();
        }

        // Staging and discarding

        private void Tree_CheckBoxClicked(object sender, PartEventArgs e) {
            if (e.Item?.TagObject is HunkRow row)
                Stage(row);
        }

        private void Tree_ItemClick(object sender, ItemClickEventArgs e) {
            Tree.SelectOnRightClick(e);
            if (e.Part is ButtonPartClass && e.MouseEv?.Button != MouseButtons.Right && e.Item?.TagObject is HunkRow row)
                Discard(row.Section, row.Hunk.Lines);
        }

        private void Tree_KeyDown(object sender, KeyEventArgs e) {
            HunkRow row = Tree.FocusItem?.TagObject as HunkRow;
            if (e.KeyData == Keys.Space && row != null && row.Section.CanStage) {
                e.SuppressKeyPress = true;
                Stage(row);
            } else if (e.KeyData == Keys.Delete) {
                e.SuppressKeyPress = true;
                if (CanDiscardLines)
                    DiscardSelected();
                else if (row != null && row.Section.CanDiscard)
                    Discard(row.Section, row.Hunk.Lines);
            } else if (e.KeyData == (Keys.Control | Keys.C)) {
                e.SuppressKeyPress = true;
                CopySelected();
            } else if (e.KeyData == (Keys.Control | Keys.A)) {
                e.SuppressKeyPress = true;
                SelectAll();
            }
        }

        private void Stage(HunkRow row) {
            StageClicked?.Invoke(this, new HunkEventArgs { Section = row.Section, Hunk = row.Hunk });
        }

        private void Discard(DiffSection section, IEnumerable<DiffLine> lines) {
            DiscardClicked?.Invoke(this, new LinesEventArgs { Section = section, Lines = lines.Where(l => l.Kind != LineKind.Context).ToList() });
        }

        // Only the section that isn't staged has lines to discard. Side by side, a row stands for the old and the new line.
        private IEnumerable<LineRow> DiscardableRows => SelectedRows.Where(r => r.Section.CanDiscard && r.Old != r.New);
        private bool CanDiscardLines => DiscardableRows.Any();

        private void DiscardSelected() {
            List<LineRow> rows = DiscardableRows.ToList();
            Discard(rows[0].Section, rows.SelectMany(r => new[] { r.Old, r.New }).Where(l => l != null));
        }

        // The menu

        internal ContextMenuStrip Menu => menu;

        private void Menu_Opening(object sender, CancelEventArgs e) {
            discard.Available = discardSeparator.Available = sections.Any(s => s.CanDiscard && s.Diff.Hunks.Count > 0);
            discard.Enabled = CanDiscardLines;
        }

        private void Discard_Click(object sender, EventArgs e) {
            DiscardSelected();
        }

        // Clipboard

        private void Copy_Click(object sender, EventArgs e) {
            CopySelected();
        }

        private void SelectAll_Click(object sender, EventArgs e) {
            SelectAll();
        }

        private void SelectAll() {
            if (Tree.TotalItems > 0)
                Tree.SelectRange(Tree.FirstItem, Tree.LastItem, true);
        }

        private void CopySelected() {
            string text = SelectedText();
            if (text.Length > 0)
                Clipboard.SetText(text);
        }

        private IEnumerable<LineRow> SelectedRows => Tree.SelectedObjects.OfType<ItemClass>().OrderBy(i => i.VisibleIndex).Select(i => i.TagObject).OfType<LineRow>();

        internal string SelectedText() {
            StringBuilder text = new StringBuilder();
            foreach (LineRow row in SelectedRows)
                text.AppendLine((row.New ?? row.Old).Text);
            return text.ToString();
        }
    }

    // The changes of one file. A file with staged and other changes has two sections.
    internal sealed class DiffSection {
        internal string Title { get; init; }
        internal FileDiff Diff { get; init; }
        internal bool CanStage { get; init; }
        internal bool IsStaged { get; init; }
        internal bool CanDiscard => CanStage && !IsStaged;

        internal bool IsSameAs(DiffSection other) => Title == other.Title && CanStage == other.CanStage && IsStaged == other.IsStaged && Diff.IsSameAs(other.Diff);
    }

    internal sealed class HunkEventArgs : EventArgs {
        internal DiffSection Section { get; init; }
        internal DiffHunk Hunk { get; init; }
    }

    internal sealed class LinesEventArgs : EventArgs {
        internal DiffSection Section { get; init; }
        internal IReadOnlyList<DiffLine> Lines { get; init; }
    }
}
