namespace CommitExplorer.Views {
    partial class DiffView {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DiffView));
            oneColumn = new Softelvdm.SftTreeNET.SftTree();
            menu = new System.Windows.Forms.ContextMenuStrip(components);
            discard = new System.Windows.Forms.ToolStripMenuItem();
            discardSeparator = new System.Windows.Forms.ToolStripSeparator();
            copy = new System.Windows.Forms.ToolStripMenuItem();
            selectAll = new System.Windows.Forms.ToolStripMenuItem();
            twoColumns = new Softelvdm.SftTreeNET.SftTree();
            header = new System.Windows.Forms.TableLayoutPanel();
            title = new System.Windows.Forms.Label();
            counts = new System.Windows.Forms.Label();
            sideBySide = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)oneColumn).BeginInit();
            menu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)twoColumns).BeginInit();
            header.SuspendLayout();
            SuspendLayout();
            // 
            // oneColumn
            // 
            oneColumn.AccessibleName = "Changes in this file";
            oneColumn.BorderStyle = System.Windows.Forms.BorderStyle.None;
            oneColumn.CharSearchMode = Softelvdm.SftTreeNET.CharSearchModeEnum.None;
            oneColumn.Columns.Collection.AddRange(new Softelvdm.SftTreeNET.ColumnClass[] { new Softelvdm.SftTreeNET.ColumnClass(48, 0, true, false, false, 0, 0, false, false, false, false, false, true, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default), new Softelvdm.SftTreeNET.ColumnClass(48, 1, true, false, false, 0, 0, false, false, false, false, false, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default), new Softelvdm.SftTreeNET.ColumnClass(560, 2, true, false, false, 0, 0, false, false, false, false, false, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default) });
            oneColumn.Columns.LastOpenended = false;
            oneColumn.Contents = (Softelvdm.SftTreeNET.ContentsClass)resources.GetObject("oneColumn.Contents");
            oneColumn.ContextMenuStrip = menu;
            oneColumn.Dimensions.LevelIndent = 0;
            oneColumn.Dimensions.PartsBottomEdge = 0;
            oneColumn.Dimensions.PartsTopEdge = 0;
            oneColumn.Dock = System.Windows.Forms.DockStyle.Fill;
            oneColumn.FlybyHighlight = false;
            oneColumn.FlybyHighlightUnderline = false;
            oneColumn.Footers.Visible = false;
            oneColumn.GridLines = Softelvdm.SftTreeNET.GridLinesStyleEnum.None;
            oneColumn.Headers.Visible = false;
            oneColumn.HighContrastMode = Softelvdm.Controls.HighContrastModeEnum.Auto;
            oneColumn.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch;
            oneColumn.Location = new System.Drawing.Point(0, 33);
            oneColumn.MaxLines = 1;
            oneColumn.Name = "oneColumn";
            oneColumn.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch;
            oneColumn.RowHeaders.Width = 0;
            oneColumn.ScrollbarHorizontal = Softelvdm.SftTreeNET.ScrollStyleEnum.Conditional;
            oneColumn.ScrollbarVertical = Softelvdm.SftTreeNET.ScrollStyleEnum.Conditional;
            oneColumn.SelectionStyle = Softelvdm.SftTreeNET.SelectionStyleEnum.MultipleItems;
            oneColumn.ShowExpandCollapseButtons = Softelvdm.SftTreeNET.ShowExpandCollapseButtonsEnum.None;
            oneColumn.Size = new System.Drawing.Size(660, 467);
            oneColumn.TabIndex = 1;
            oneColumn.TreeLineStyle = Softelvdm.SftTreeNET.TreeLineStyleEnum.None;
            oneColumn.ItemClick += Tree_ItemClick;
            oneColumn.CheckBoxClicked += Tree_CheckBoxClicked;
            oneColumn.SizeChanged += Tree_SizeChanged;
            oneColumn.KeyDown += Tree_KeyDown;
            oneColumn.DpiChangedAfterParent += Tree_SizeChanged;
            // 
            // menu
            // 
            menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { discard, discardSeparator, copy, selectAll });
            menu.Name = "menu";
            menu.Size = new System.Drawing.Size(153, 76);
            menu.Opening += Menu_Opening;
            // 
            // discard
            // 
            discard.Name = "discard";
            discard.Size = new System.Drawing.Size(152, 22);
            discard.Text = "&Discard Lines…";
            discard.Click += Discard_Click;
            // 
            // discardSeparator
            // 
            discardSeparator.Name = "discardSeparator";
            discardSeparator.Size = new System.Drawing.Size(149, 6);
            // 
            // copy
            // 
            copy.Name = "copy";
            copy.Size = new System.Drawing.Size(152, 22);
            copy.Text = "&Copy";
            copy.Click += Copy_Click;
            // 
            // selectAll
            // 
            selectAll.Name = "selectAll";
            selectAll.Size = new System.Drawing.Size(152, 22);
            selectAll.Text = "Select &All";
            selectAll.Click += SelectAll_Click;
            // 
            // twoColumns
            // 
            twoColumns.AccessibleName = "Changes in this file, side by side";
            twoColumns.BorderStyle = System.Windows.Forms.BorderStyle.None;
            twoColumns.CharSearchMode = Softelvdm.SftTreeNET.CharSearchModeEnum.None;
            twoColumns.Columns.Collection.AddRange(new Softelvdm.SftTreeNET.ColumnClass[] { new Softelvdm.SftTreeNET.ColumnClass(48, 0, true, false, false, 0, 0, false, false, false, false, false, true, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default), new Softelvdm.SftTreeNET.ColumnClass(280, 1, true, false, false, 0, 0, false, false, false, false, false, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default), new Softelvdm.SftTreeNET.ColumnClass(48, 2, true, false, false, 0, 0, false, false, false, false, false, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default), new Softelvdm.SftTreeNET.ColumnClass(280, 3, true, false, false, 0, 0, false, false, false, false, false, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default) });
            twoColumns.Columns.LastOpenended = false;
            twoColumns.Contents = (Softelvdm.SftTreeNET.ContentsClass)resources.GetObject("twoColumns.Contents");
            twoColumns.ContextMenuStrip = menu;
            twoColumns.Dimensions.LevelIndent = 0;
            twoColumns.Dimensions.PartsBottomEdge = 0;
            twoColumns.Dimensions.PartsTopEdge = 0;
            twoColumns.Dock = System.Windows.Forms.DockStyle.Fill;
            twoColumns.FlybyHighlight = false;
            twoColumns.FlybyHighlightUnderline = false;
            twoColumns.Footers.Visible = false;
            twoColumns.GridLines = Softelvdm.SftTreeNET.GridLinesStyleEnum.None;
            twoColumns.Headers.Visible = false;
            twoColumns.HighContrastMode = Softelvdm.Controls.HighContrastModeEnum.Auto;
            twoColumns.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch;
            twoColumns.Location = new System.Drawing.Point(0, 33);
            twoColumns.MaxLines = 1;
            twoColumns.Name = "twoColumns";
            twoColumns.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch;
            twoColumns.RowHeaders.Width = 0;
            twoColumns.ScrollbarHorizontal = Softelvdm.SftTreeNET.ScrollStyleEnum.Conditional;
            twoColumns.ScrollbarVertical = Softelvdm.SftTreeNET.ScrollStyleEnum.Conditional;
            twoColumns.SelectionStyle = Softelvdm.SftTreeNET.SelectionStyleEnum.MultipleItems;
            twoColumns.ShowExpandCollapseButtons = Softelvdm.SftTreeNET.ShowExpandCollapseButtonsEnum.None;
            twoColumns.Size = new System.Drawing.Size(660, 467);
            twoColumns.Splitter.Left.Columns = 2;
            twoColumns.Splitter.Offset = 330;
            twoColumns.Splitter.Visible = true;
            twoColumns.TabIndex = 2;
            twoColumns.TreeLineStyle = Softelvdm.SftTreeNET.TreeLineStyleEnum.None;
            twoColumns.Visible = false;
            twoColumns.ItemClick += Tree_ItemClick;
            twoColumns.CheckBoxClicked += Tree_CheckBoxClicked;
            twoColumns.SizeChanged += Tree_SizeChanged;
            twoColumns.KeyDown += Tree_KeyDown;
            twoColumns.DpiChangedAfterParent += Tree_SizeChanged;
            // 
            // header
            // 
            header.AutoSize = true;
            header.ColumnCount = 3;
            header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            header.Controls.Add(title, 0, 0);
            header.Controls.Add(counts, 1, 0);
            header.Controls.Add(sideBySide, 2, 0);
            header.Dock = System.Windows.Forms.DockStyle.Top;
            header.Location = new System.Drawing.Point(0, 0);
            header.Name = "header";
            header.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            header.RowCount = 1;
            header.RowStyles.Add(new System.Windows.Forms.RowStyle());
            header.Size = new System.Drawing.Size(660, 33);
            header.TabIndex = 0;
            // 
            // title
            // 
            title.Anchor = System.Windows.Forms.AnchorStyles.Left;
            title.AutoEllipsis = true;
            title.AutoSize = true;
            title.Location = new System.Drawing.Point(9, 9);
            title.Name = "title";
            title.Size = new System.Drawing.Size(0, 15);
            title.TabIndex = 0;
            title.UseMnemonic = false;
            // 
            // counts
            // 
            counts.Anchor = System.Windows.Forms.AnchorStyles.Left;
            counts.AutoSize = true;
            counts.Location = new System.Drawing.Point(15, 9);
            counts.Name = "counts";
            counts.Size = new System.Drawing.Size(0, 15);
            counts.TabIndex = 1;
            // 
            // sideBySide
            // 
            sideBySide.Anchor = System.Windows.Forms.AnchorStyles.Right;
            sideBySide.AutoSize = true;
            sideBySide.Location = new System.Drawing.Point(563, 7);
            sideBySide.Name = "sideBySide";
            sideBySide.Size = new System.Drawing.Size(88, 19);
            sideBySide.TabIndex = 2;
            sideBySide.Text = "Side &by side";
            sideBySide.UseVisualStyleBackColor = true;
            sideBySide.CheckedChanged += SideBySide_CheckedChanged;
            // 
            // DiffView
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(oneColumn);
            Controls.Add(twoColumns);
            Controls.Add(header);
            Name = "DiffView";
            Size = new System.Drawing.Size(660, 500);
            ((System.Configuration.IPersistComponentSettings)oneColumn).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)oneColumn).EndInit();
            menu.ResumeLayout(false);
            ((System.Configuration.IPersistComponentSettings)twoColumns).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)twoColumns).EndInit();
            header.ResumeLayout(false);
            header.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Softelvdm.SftTreeNET.SftTree oneColumn;
        private System.Windows.Forms.ContextMenuStrip menu;
        private System.Windows.Forms.ToolStripMenuItem discard;
        private System.Windows.Forms.ToolStripSeparator discardSeparator;
        private System.Windows.Forms.ToolStripMenuItem copy;
        private System.Windows.Forms.ToolStripMenuItem selectAll;
        private Softelvdm.SftTreeNET.SftTree twoColumns;
        private System.Windows.Forms.TableLayoutPanel header;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label counts;
        private System.Windows.Forms.CheckBox sideBySide;
    }
}
