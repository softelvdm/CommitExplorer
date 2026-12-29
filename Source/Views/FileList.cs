using System;
using CommitExplorer.Controls;
using Softelvdm.Controls;
using Softelvdm.SftTreeNET;

namespace CommitExplorer.Views {

    // What the lists of changed files have in common: a letter for the change, the name and the folder.
    internal static class FileList {

        internal static void FitColumn(SftTree tree) {
            tree.Columns[0].Width = Math.Max(60, tree.ColumnRoom() - 1);
        }

        internal static void AddFile(SftTree tree, CellClass cell, char status, string path, string oldPath) {
            cell.Parts.Add(new StatusPart(tree, status));
            int slash = path.LastIndexOf('/');
            cell.Parts.Add(new TextPartClass(path.Substring(slash + 1)) { TextStyle = LineStyleEnum.NoWrap });
            string where = slash > 0 ? path.Substring(0, slash) : "";
            if (!string.IsNullOrEmpty(oldPath) && oldPath != path)
                where = (where + "  \u2190 " + oldPath).Trim();
            if (where.Length > 0)
                cell.Parts.Add(new TextPartClass(where) { ForeColor = Theme.SubtleText, TextStyle = LineStyleEnum.NoWrap });
        }
    }
}
