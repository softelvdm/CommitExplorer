namespace CommitExplorer.Views {
    partial class ChangesPage {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangesPage));
            split = new CommitExplorer.Controls.SplitView();
            left = new CommitExplorer.Controls.SplitView();
            files = new Softelvdm.SftTreeNET.SftTree();
            menu = new System.Windows.Forms.ContextMenuStrip(components);
            stage = new System.Windows.Forms.ToolStripMenuItem();
            unstage = new System.Windows.Forms.ToolStripMenuItem();
            discard = new System.Windows.Forms.ToolStripMenuItem();
            openSeparator = new System.Windows.Forms.ToolStripSeparator();
            open = new System.Windows.Forms.ToolStripMenuItem();
            showInFolder = new System.Windows.Forms.ToolStripMenuItem();
            copySeparator = new System.Windows.Forms.ToolStripSeparator();
            copyPath = new System.Windows.Forms.ToolStripMenuItem();
            stageAll = new System.Windows.Forms.CheckBox();
            commitArea = new System.Windows.Forms.TableLayoutPanel();
            message = new CommitExplorer.Controls.TextField();
            amend = new System.Windows.Forms.CheckBox();
            commit = new System.Windows.Forms.Button();
            diff = new DiffView();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)left).BeginInit();
            left.Panel1.SuspendLayout();
            left.Panel2.SuspendLayout();
            left.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)files).BeginInit();
            menu.SuspendLayout();
            commitArea.SuspendLayout();
            SuspendLayout();
            // 
            // split
            // 
            split.AccessibleName = "Divider";
            split.Dock = System.Windows.Forms.DockStyle.Fill;
            split.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            split.Location = new System.Drawing.Point(0, 0);
            split.Name = "split";
            // 
            // split.Panel1
            // 
            split.Panel1.Controls.Add(left);
            split.Panel1MinSize = 80;
            // 
            // split.Panel2
            // 
            split.Panel2.Controls.Add(diff);
            split.Panel2MinSize = 80;
            split.Size = new System.Drawing.Size(1000, 700);
            split.SplitterDistance = 340;
            split.SplitterWidth = 6;
            split.TabIndex = 0;
            // 
            // left
            // 
            left.AccessibleName = "Divider";
            left.Dock = System.Windows.Forms.DockStyle.Fill;
            left.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            left.Location = new System.Drawing.Point(0, 0);
            left.Name = "left";
            left.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // left.Panel1
            // 
            left.Panel1.Controls.Add(files);
            left.Panel1.Controls.Add(stageAll);
            left.Panel1MinSize = 80;
            // 
            // left.Panel2
            // 
            left.Panel2.Controls.Add(commitArea);
            left.Panel2MinSize = 80;
            left.Size = new System.Drawing.Size(340, 700);
            left.SplitterDistance = 534;
            left.SplitterWidth = 6;
            left.TabIndex = 0;
            // 
            // files
            // 
            files.AccessibleName = "Changed files";
            files.BorderStyle = System.Windows.Forms.BorderStyle.None;
            files.Columns.Collection.AddRange(new Softelvdm.SftTreeNET.ColumnClass[] { new Softelvdm.SftTreeNET.ColumnClass(338, 0, true, true, false, 0, 0, false, false, false, false, true, true, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default) });
            files.Columns.LastOpenended = false;
            files.Contents = (Softelvdm.SftTreeNET.ContentsClass)resources.GetObject("files.Contents");
            files.ContextMenuStrip = menu;
            files.Dimensions.ItemMinHeight = 22;
            files.Dimensions.LevelIndent = 0;
            files.Dock = System.Windows.Forms.DockStyle.Fill;
            files.FlybyHighlightUnderline = false;
            files.Footers.Visible = false;
            files.GridLines = Softelvdm.SftTreeNET.GridLinesStyleEnum.None;
            files.Headers.Visible = false;
            files.HighContrastMode = Softelvdm.Controls.HighContrastModeEnum.Auto;
            files.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch;
            files.Location = new System.Drawing.Point(0, 29);
            files.MaxLines = 1;
            files.Name = "files";
            files.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch;
            files.RowHeaders.Width = 0;
            files.ScrollbarHorizontal = Softelvdm.SftTreeNET.ScrollStyleEnum.Conditional;
            files.ScrollbarVertical = Softelvdm.SftTreeNET.ScrollStyleEnum.Conditional;
            files.SelectionStyle = Softelvdm.SftTreeNET.SelectionStyleEnum.MultipleItems;
            files.ShowExpandCollapseButtons = Softelvdm.SftTreeNET.ShowExpandCollapseButtonsEnum.None;
            files.Size = new System.Drawing.Size(340, 505);
            files.TabIndex = 1;
            files.TreeLineStyle = Softelvdm.SftTreeNET.TreeLineStyleEnum.None;
            files.ItemClick += Files_ItemClick;
            files.ItemDoubleClick += Files_ItemDoubleClick;
            files.SelectionChanged += Files_SelectionChanged;
            files.CheckBoxClicked += Files_CheckBoxClicked;
            files.SizeChanged += Files_SizeChanged;
            files.KeyDown += Files_KeyDown;
            files.DpiChangedAfterParent += Files_SizeChanged;
            // 
            // menu
            // 
            menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { stage, unstage, discard, openSeparator, open, showInFolder, copySeparator, copyPath });
            menu.Name = "menu";
            menu.Size = new System.Drawing.Size(172, 148);
            menu.Opening += Menu_Opening;
            // 
            // stage
            // 
            stage.Name = "stage";
            stage.Size = new System.Drawing.Size(171, 22);
            stage.Text = "&Stage";
            stage.Click += Stage_Click;
            // 
            // unstage
            // 
            unstage.Name = "unstage";
            unstage.Size = new System.Drawing.Size(171, 22);
            unstage.Text = "&Unstage";
            unstage.Click += Unstage_Click;
            // 
            // discard
            // 
            discard.Name = "discard";
            discard.Size = new System.Drawing.Size(171, 22);
            discard.Text = "&Discard Changes…";
            discard.Click += Discard_Click;
            // 
            // openSeparator
            // 
            openSeparator.Name = "openSeparator";
            openSeparator.Size = new System.Drawing.Size(168, 6);
            // 
            // open
            // 
            open.Name = "open";
            open.Size = new System.Drawing.Size(171, 22);
            open.Text = "&Open";
            open.Click += Open_Click;
            // 
            // showInFolder
            // 
            showInFolder.Name = "showInFolder";
            showInFolder.Size = new System.Drawing.Size(171, 22);
            showInFolder.Text = "Show in &Folder";
            showInFolder.Click += ShowInFolder_Click;
            // 
            // copySeparator
            // 
            copySeparator.Name = "copySeparator";
            copySeparator.Size = new System.Drawing.Size(168, 6);
            // 
            // copyPath
            // 
            copyPath.Name = "copyPath";
            copyPath.Size = new System.Drawing.Size(171, 22);
            copyPath.Text = "&Copy Path";
            copyPath.Click += CopyPath_Click;
            // 
            // stageAll
            // 
            stageAll.AutoCheck = false;
            stageAll.AutoSize = true;
            stageAll.Dock = System.Windows.Forms.DockStyle.Top;
            stageAll.Location = new System.Drawing.Point(0, 0);
            stageAll.Name = "stageAll";
            stageAll.Padding = new System.Windows.Forms.Padding(6, 6, 0, 4);
            stageAll.Size = new System.Drawing.Size(340, 29);
            stageAll.TabIndex = 0;
            stageAll.Text = "No changes";
            stageAll.ThreeState = true;
            stageAll.UseVisualStyleBackColor = true;
            stageAll.Click += StageAll_Click;
            // 
            // commitArea
            // 
            commitArea.ColumnCount = 2;
            commitArea.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            commitArea.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            commitArea.Controls.Add(message, 0, 0);
            commitArea.Controls.Add(amend, 0, 1);
            commitArea.Controls.Add(commit, 1, 1);
            commitArea.Dock = System.Windows.Forms.DockStyle.Fill;
            commitArea.Location = new System.Drawing.Point(0, 0);
            commitArea.Name = "commitArea";
            commitArea.Padding = new System.Windows.Forms.Padding(6);
            commitArea.RowCount = 2;
            commitArea.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            commitArea.RowStyles.Add(new System.Windows.Forms.RowStyle());
            commitArea.Size = new System.Drawing.Size(340, 160);
            commitArea.TabIndex = 0;
            // 
            // message
            // 
            commitArea.SetColumnSpan(message, 2);
            message.Dock = System.Windows.Forms.DockStyle.Fill;
            message.FieldName = "Commit message";
            message.Location = new System.Drawing.Point(9, 9);
            message.Multiline = true;
            message.Name = "message";
            message.PlaceholderText = "Commit message";
            message.Size = new System.Drawing.Size(322, 105);
            message.TabIndex = 0;
            message.TextChanged += Message_TextChanged;
            message.KeyDown += Message_KeyDown;
            // 
            // amend
            // 
            amend.Anchor = System.Windows.Forms.AnchorStyles.Left;
            amend.AutoSize = true;
            amend.Location = new System.Drawing.Point(9, 126);
            amend.Name = "amend";
            amend.Size = new System.Drawing.Size(131, 19);
            amend.TabIndex = 1;
            amend.Text = "&Amend last commit";
            amend.UseVisualStyleBackColor = true;
            amend.CheckedChanged += Amend_CheckedChanged;
            // 
            // commit
            // 
            commit.Anchor = System.Windows.Forms.AnchorStyles.Right;
            commit.AutoSize = true;
            commit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            commit.Location = new System.Drawing.Point(250, 120);
            commit.MinimumSize = new System.Drawing.Size(75, 23);
            commit.Name = "commit";
            commit.Padding = new System.Windows.Forms.Padding(10, 3, 10, 3);
            commit.Size = new System.Drawing.Size(81, 31);
            commit.TabIndex = 2;
            commit.Text = "&Commit";
            commit.UseVisualStyleBackColor = true;
            commit.Click += Commit_Click;
            // 
            // diff
            // 
            diff.Dock = System.Windows.Forms.DockStyle.Fill;
            diff.Location = new System.Drawing.Point(0, 0);
            diff.Name = "diff";
            diff.Size = new System.Drawing.Size(654, 700);
            diff.TabIndex = 0;
            diff.StageClicked += Diff_StageClicked;
            diff.DiscardClicked += Diff_DiscardClicked;
            // 
            // ChangesPage
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(split);
            Name = "ChangesPage";
            Size = new System.Drawing.Size(1000, 700);
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            left.Panel1.ResumeLayout(false);
            left.Panel1.PerformLayout();
            left.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)left).EndInit();
            left.ResumeLayout(false);
            ((System.Configuration.IPersistComponentSettings)files).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)files).EndInit();
            menu.ResumeLayout(false);
            commitArea.ResumeLayout(false);
            commitArea.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private CommitExplorer.Controls.SplitView split;
        private CommitExplorer.Controls.SplitView left;
        private Softelvdm.SftTreeNET.SftTree files;
        private System.Windows.Forms.ContextMenuStrip menu;
        private System.Windows.Forms.ToolStripMenuItem stage;
        private System.Windows.Forms.ToolStripMenuItem unstage;
        private System.Windows.Forms.ToolStripMenuItem discard;
        private System.Windows.Forms.ToolStripSeparator openSeparator;
        private System.Windows.Forms.ToolStripMenuItem open;
        private System.Windows.Forms.ToolStripMenuItem showInFolder;
        private System.Windows.Forms.ToolStripSeparator copySeparator;
        private System.Windows.Forms.ToolStripMenuItem copyPath;
        private System.Windows.Forms.CheckBox stageAll;
        private System.Windows.Forms.TableLayoutPanel commitArea;
        private CommitExplorer.Controls.TextField message;
        private System.Windows.Forms.CheckBox amend;
        private System.Windows.Forms.Button commit;
        private CommitExplorer.Views.DiffView diff;
    }
}
