namespace CommitExplorer.Views {
    partial class HistoryPage {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HistoryPage));
            split = new CommitExplorer.Controls.SplitView();
            commits = new Softelvdm.SftTreeNET.SftTree();
            menu = new System.Windows.Forms.ContextMenuStrip(components);
            showChanges = new System.Windows.Forms.ToolStripMenuItem();
            stash = new System.Windows.Forms.ToolStripMenuItem();
            createBranch = new System.Windows.Forms.ToolStripMenuItem();
            createTag = new System.Windows.Forms.ToolStripMenuItem();
            switchTo = new System.Windows.Forms.ToolStripMenuItem();
            moveSeparator = new System.Windows.Forms.ToolStripSeparator();
            cherryPick = new System.Windows.Forms.ToolStripMenuItem();
            revert = new System.Windows.Forms.ToolStripMenuItem();
            rebase = new System.Windows.Forms.ToolStripMenuItem();
            reset = new System.Windows.Forms.ToolStripMenuItem();
            copySeparator = new System.Windows.Forms.ToolStripSeparator();
            copyHash = new System.Windows.Forms.ToolStripMenuItem();
            copyDescription = new System.Windows.Forms.ToolStripMenuItem();
            details = new CommitView();
            filters = new System.Windows.Forms.TableLayoutPanel();
            search = new CommitExplorer.Controls.TextField();
            author = new Softelvdm.SftBoxNET.SftBox();
            dates = new Softelvdm.SftDateNET.SftDate();
            found = new System.Windows.Forms.Label();
            searchTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)commits).BeginInit();
            menu.SuspendLayout();
            filters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)author).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dates).BeginInit();
            SuspendLayout();
            // 
            // split
            // 
            split.AccessibleName = "Divider";
            split.Dock = System.Windows.Forms.DockStyle.Fill;
            split.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            split.Location = new System.Drawing.Point(0, 40);
            split.Name = "split";
            split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // split.Panel1
            // 
            split.Panel1.Controls.Add(commits);
            split.Panel1MinSize = 80;
            // 
            // split.Panel2
            // 
            split.Panel2.Controls.Add(details);
            split.Panel2MinSize = 80;
            split.Size = new System.Drawing.Size(1000, 660);
            split.SplitterDistance = 364;
            split.SplitterWidth = 6;
            split.TabIndex = 1;
            // 
            // commits
            // 
            commits.AccessibleName = "Commits";
            commits.BorderStyle = System.Windows.Forms.BorderStyle.None;
            commits.CharSearchMode = Softelvdm.SftTreeNET.CharSearchModeEnum.None;
            commits.Columns.Collection.AddRange(new Softelvdm.SftTreeNET.ColumnClass[] { new Softelvdm.SftTreeNET.ColumnClass(60, 0, true, false, false, 0, 0, false, false, false, false, true, true, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default), new Softelvdm.SftTreeNET.ColumnClass(400, 1, true, false, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default), new Softelvdm.SftTreeNET.ColumnClass(150, 2, true, false, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default), new Softelvdm.SftTreeNET.ColumnClass(130, 3, true, false, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default), new Softelvdm.SftTreeNET.ColumnClass(84, 4, true, false, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default) });
            commits.Columns.LastOpenended = false;
            commits.Contents = (Softelvdm.SftTreeNET.ContentsClass)resources.GetObject("commits.Contents");
            commits.ContextMenuStrip = menu;
            commits.Dimensions.ItemMinHeight = 22;
            commits.Dimensions.LevelIndent = 0;
            commits.Dock = System.Windows.Forms.DockStyle.Fill;
            commits.FlybyHighlightUnderline = false;
            commits.Footers.Visible = false;
            commits.GridLines = Softelvdm.SftTreeNET.GridLinesStyleEnum.None;
            commits.HighContrastMode = Softelvdm.Controls.HighContrastModeEnum.Auto;
            commits.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch;
            commits.Location = new System.Drawing.Point(0, 0);
            commits.MaxLines = 1;
            commits.Name = "commits";
            commits.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch;
            commits.RowHeaders.Width = 0;
            commits.ScrollbarHorizontal = Softelvdm.SftTreeNET.ScrollStyleEnum.Conditional;
            commits.ScrollbarVertical = Softelvdm.SftTreeNET.ScrollStyleEnum.Conditional;
            commits.SelectionHighlightStyle = Softelvdm.SftTreeNET.SelectionHighlightStyleEnum.Complete;
            commits.ShowExpandCollapseButtons = Softelvdm.SftTreeNET.ShowExpandCollapseButtonsEnum.None;
            commits.Size = new System.Drawing.Size(1000, 364);
            commits.TabIndex = 0;
            commits.TreeLineStyle = Softelvdm.SftTreeNET.TreeLineStyleEnum.None;
            commits.ItemClick += Commits_ItemClick;
            commits.ItemDoubleClick += Commits_ItemDoubleClick;
            commits.SelectionChanged += Commits_SelectionChanged;
            commits.SizeChanged += Commits_SizeChanged;
            commits.KeyDown += Commits_KeyDown;
            commits.DpiChangedAfterParent += Commits_SizeChanged;
            // 
            // menu
            // 
            menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { showChanges, stash, createBranch, createTag, switchTo, moveSeparator, cherryPick, revert, rebase, reset, copySeparator, copyHash, copyDescription });
            menu.Name = "menu";
            menu.Size = new System.Drawing.Size(218, 258);
            menu.Opening += Menu_Opening;
            // 
            // showChanges
            // 
            showChanges.Name = "showChanges";
            showChanges.Size = new System.Drawing.Size(217, 22);
            showChanges.Text = "Show &Changes";
            showChanges.Click += ShowChanges_Click;
            // 
            // stash
            // 
            stash.Name = "stash";
            stash.Size = new System.Drawing.Size(217, 22);
            stash.Text = "&Stash…";
            stash.Click += Stash_Click;
            // 
            // createBranch
            // 
            createBranch.Name = "createBranch";
            createBranch.Size = new System.Drawing.Size(217, 22);
            createBranch.Text = "Create &Branch Here…";
            createBranch.Click += CreateBranch_Click;
            // 
            // createTag
            // 
            createTag.Name = "createTag";
            createTag.Size = new System.Drawing.Size(217, 22);
            createTag.Text = "Create &Tag Here…";
            createTag.Click += CreateTag_Click;
            // 
            // switchTo
            // 
            switchTo.Name = "switchTo";
            switchTo.Size = new System.Drawing.Size(217, 22);
            switchTo.Text = "&Switch to This Commit…";
            switchTo.Click += SwitchTo_Click;
            // 
            // moveSeparator
            // 
            moveSeparator.Name = "moveSeparator";
            moveSeparator.Size = new System.Drawing.Size(214, 6);
            // 
            // cherryPick
            // 
            cherryPick.Name = "cherryPick";
            cherryPick.Size = new System.Drawing.Size(217, 22);
            cherryPick.Text = "Cherry-&Pick This Commit…";
            cherryPick.Click += CherryPick_Click;
            // 
            // revert
            // 
            revert.Name = "revert";
            revert.Size = new System.Drawing.Size(217, 22);
            revert.Text = "Re&vert This Commit…";
            revert.Click += Revert_Click;
            // 
            // rebase
            // 
            rebase.Name = "rebase";
            rebase.Size = new System.Drawing.Size(217, 22);
            rebase.Text = "&Rebase";
            rebase.Click += Rebase_Click;
            // 
            // reset
            // 
            reset.Name = "reset";
            reset.Size = new System.Drawing.Size(217, 22);
            reset.Text = "R&eset";
            reset.Click += Reset_Click;
            // 
            // copySeparator
            // 
            copySeparator.Name = "copySeparator";
            copySeparator.Size = new System.Drawing.Size(214, 6);
            // 
            // copyHash
            // 
            copyHash.Name = "copyHash";
            copyHash.Size = new System.Drawing.Size(217, 22);
            copyHash.Text = "&Copy Hash";
            copyHash.Click += CopyHash_Click;
            // 
            // copyDescription
            // 
            copyDescription.Name = "copyDescription";
            copyDescription.Size = new System.Drawing.Size(217, 22);
            copyDescription.Text = "Copy &Description";
            copyDescription.Click += CopyDescription_Click;
            // 
            // details
            // 
            details.Dock = System.Windows.Forms.DockStyle.Fill;
            details.Location = new System.Drawing.Point(0, 0);
            details.Name = "details";
            details.Size = new System.Drawing.Size(1000, 290);
            details.TabIndex = 0;
            // 
            // filters
            // 
            filters.AutoSize = true;
            filters.ColumnCount = 4;
            filters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            filters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            filters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 230F));
            filters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            filters.Controls.Add(search, 0, 0);
            filters.Controls.Add(author, 1, 0);
            filters.Controls.Add(dates, 2, 0);
            filters.Controls.Add(found, 3, 0);
            filters.Dock = System.Windows.Forms.DockStyle.Top;
            filters.Location = new System.Drawing.Point(0, 0);
            filters.Name = "filters";
            filters.Padding = new System.Windows.Forms.Padding(4);
            filters.RowCount = 1;
            filters.RowStyles.Add(new System.Windows.Forms.RowStyle());
            filters.Size = new System.Drawing.Size(1000, 40);
            filters.TabIndex = 0;
            // 
            // search
            // 
            search.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            search.FieldName = "Search";
            search.Location = new System.Drawing.Point(7, 7);
            search.Name = "search";
            search.PlaceholderText = "Search by description, author or hash";
            search.Size = new System.Drawing.Size(535, 26);
            search.TabIndex = 0;
            search.TextChanged += Search_TextChanged;
            search.KeyDown += Search_KeyDown;
            // 
            // author
            // 
            author.AccessibleName = "Author";
            author.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            author.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            author.Contents = (Softelvdm.SftBoxNET.ContentsClass)resources.GetObject("author.Contents");
            author.HighContrastMode = Softelvdm.SftBoxNET.Controls.HighContrastModeEnum.Auto;
            author.Location = new System.Drawing.Point(548, 7);
            author.Name = "author";
            author.PixelScaling = Softelvdm.SftBoxNET.Controls.PixelScalingEnum.Stretch;
            author.Placeholder = "All authors";
            author.SearchMode = Softelvdm.SftBoxNET.SearchModeEnum.Filter;
            author.ShowClearButton = true;
            author.Size = new System.Drawing.Size(204, 26);
            author.TabIndex = 1;
            author.SelectedItemChanged += Author_SelectedItemChanged;
            author.EditTextChanged += Author_EditTextChanged;
            // 
            // dates
            // 
            dates.AccessibleName = "Dates";
            dates.AllowEmpty = true;
            dates.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dates.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dates.Contents = (Softelvdm.SftDateNET.ContentsClass)resources.GetObject("dates.Contents");
            dates.HighContrastMode = Softelvdm.SftDateNET.Controls.HighContrastModeEnum.Auto;
            dates.Location = new System.Drawing.Point(758, 7);
            dates.Name = "dates";
            dates.PixelScaling = Softelvdm.SftDateNET.Controls.PixelScalingEnum.Stretch;
            dates.PlaceholderText = "All dates";
            dates.SelectionMode = Softelvdm.SftDateNET.SelectionModeEnum.Range;
            dates.ShowClearButton = true;
            dates.Size = new System.Drawing.Size(224, 26);
            dates.TabIndex = 2;
            dates.Value = null;
            dates.RangeChanged += Dates_RangeChanged;
            // 
            // found
            // 
            found.Anchor = System.Windows.Forms.AnchorStyles.Left;
            found.AutoSize = true;
            found.Location = new System.Drawing.Point(993, 12);
            found.Margin = new System.Windows.Forms.Padding(8, 3, 3, 3);
            found.Name = "found";
            found.Size = new System.Drawing.Size(0, 15);
            found.TabIndex = 3;
            // 
            // searchTimer
            // 
            searchTimer.Interval = 300;
            searchTimer.Tick += SearchTimer_Tick;
            // 
            // HistoryPage
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(split);
            Controls.Add(filters);
            Name = "HistoryPage";
            Size = new System.Drawing.Size(1000, 700);
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            ((System.Configuration.IPersistComponentSettings)commits).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)commits).EndInit();
            menu.ResumeLayout(false);
            filters.ResumeLayout(false);
            filters.PerformLayout();
            ((System.Configuration.IPersistComponentSettings)author).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)author).EndInit();
            ((System.Configuration.IPersistComponentSettings)dates).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)dates).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CommitExplorer.Controls.SplitView split;
        private Softelvdm.SftTreeNET.SftTree commits;
        private System.Windows.Forms.ContextMenuStrip menu;
        private System.Windows.Forms.ToolStripMenuItem showChanges;
        private System.Windows.Forms.ToolStripMenuItem stash;
        private System.Windows.Forms.ToolStripMenuItem createBranch;
        private System.Windows.Forms.ToolStripMenuItem createTag;
        private System.Windows.Forms.ToolStripMenuItem switchTo;
        private System.Windows.Forms.ToolStripSeparator moveSeparator;
        private System.Windows.Forms.ToolStripMenuItem cherryPick;
        private System.Windows.Forms.ToolStripMenuItem revert;
        private System.Windows.Forms.ToolStripMenuItem rebase;
        private System.Windows.Forms.ToolStripMenuItem reset;
        private System.Windows.Forms.ToolStripSeparator copySeparator;
        private System.Windows.Forms.ToolStripMenuItem copyHash;
        private System.Windows.Forms.ToolStripMenuItem copyDescription;
        private CommitExplorer.Views.CommitView details;
        private System.Windows.Forms.TableLayoutPanel filters;
        private CommitExplorer.Controls.TextField search;
        private Softelvdm.SftBoxNET.SftBox author;
        private Softelvdm.SftDateNET.SftDate dates;
        private System.Windows.Forms.Label found;
        private System.Windows.Forms.Timer searchTimer;
    }
}
