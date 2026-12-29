namespace CommitExplorer.Views {
    partial class CommitView {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CommitView));
            split = new CommitExplorer.Controls.SplitView();
            left = new CommitExplorer.Controls.SplitView();
            message = new System.Windows.Forms.TextBox();
            files = new Softelvdm.SftTreeNET.SftTree();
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
            split.Size = new System.Drawing.Size(1000, 290);
            split.SplitterDistance = 320;
            split.SplitterWidth = 6;
            split.TabIndex = 0;
            // 
            // left
            // 
            left.AccessibleName = "Divider";
            left.Dock = System.Windows.Forms.DockStyle.Fill;
            left.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            left.Location = new System.Drawing.Point(0, 0);
            left.Name = "left";
            left.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // left.Panel1
            // 
            left.Panel1.Controls.Add(message);
            left.Panel1.Padding = new System.Windows.Forms.Padding(8, 6, 0, 4);
            left.Panel1.Layout += Message_Layout;
            left.Panel1MinSize = 80;
            // 
            // left.Panel2
            // 
            left.Panel2.Controls.Add(files);
            left.Panel2MinSize = 80;
            left.Size = new System.Drawing.Size(320, 290);
            left.SplitterDistance = 150;
            left.SplitterWidth = 6;
            left.TabIndex = 0;
            // 
            // message
            // 
            message.AccessibleName = "Commit";
            message.BorderStyle = System.Windows.Forms.BorderStyle.None;
            message.Location = new System.Drawing.Point(8, 6);
            message.Multiline = true;
            message.Name = "message";
            message.ReadOnly = true;
            message.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            message.Size = new System.Drawing.Size(312, 135);
            message.TabIndex = 0;
            // 
            // files
            // 
            files.AccessibleName = "Files in this commit";
            files.BorderStyle = System.Windows.Forms.BorderStyle.None;
            files.Columns.Collection.AddRange(new Softelvdm.SftTreeNET.ColumnClass[] { new Softelvdm.SftTreeNET.ColumnClass(318, 0, true, true, false, 0, 0, false, false, false, false, true, true, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default) });
            files.Columns.LastOpenended = false;
            files.Contents = (Softelvdm.SftTreeNET.ContentsClass)resources.GetObject("files.Contents");
            files.Dimensions.ItemMinHeight = 22;
            files.Dimensions.LevelIndent = 0;
            files.Dock = System.Windows.Forms.DockStyle.Fill;
            files.FlybyHighlightUnderline = false;
            files.Footers.Visible = false;
            files.GridLines = Softelvdm.SftTreeNET.GridLinesStyleEnum.None;
            files.Headers.Visible = false;
            files.HighContrastMode = Softelvdm.Controls.HighContrastModeEnum.Auto;
            files.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch;
            files.Location = new System.Drawing.Point(0, 0);
            files.MaxLines = 1;
            files.Name = "files";
            files.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch;
            files.RowHeaders.Width = 0;
            files.ScrollbarHorizontal = Softelvdm.SftTreeNET.ScrollStyleEnum.Conditional;
            files.ScrollbarVertical = Softelvdm.SftTreeNET.ScrollStyleEnum.Conditional;
            files.ShowExpandCollapseButtons = Softelvdm.SftTreeNET.ShowExpandCollapseButtonsEnum.None;
            files.Size = new System.Drawing.Size(320, 134);
            files.TabIndex = 0;
            files.TreeLineStyle = Softelvdm.SftTreeNET.TreeLineStyleEnum.None;
            files.SelectionChanged += Files_SelectionChanged;
            files.SizeChanged += Files_SizeChanged;
            files.DpiChangedAfterParent += Files_SizeChanged;
            // 
            // diff
            // 
            diff.Dock = System.Windows.Forms.DockStyle.Fill;
            diff.Location = new System.Drawing.Point(0, 0);
            diff.Name = "diff";
            diff.Size = new System.Drawing.Size(674, 290);
            diff.TabIndex = 0;
            // 
            // CommitView
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(split);
            Name = "CommitView";
            Size = new System.Drawing.Size(1000, 290);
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
            ResumeLayout(false);
        }

        #endregion

        private CommitExplorer.Controls.SplitView split;
        private CommitExplorer.Controls.SplitView left;
        private System.Windows.Forms.TextBox message;
        private Softelvdm.SftTreeNET.SftTree files;
        private CommitExplorer.Views.DiffView diff;
    }
}
