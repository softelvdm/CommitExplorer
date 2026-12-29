namespace CommitExplorer.Views {
    partial class RepositoryView {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RepositoryView));
            split = new CommitExplorer.Controls.SplitView();
            branches = new BranchTree();
            pages = new Softelvdm.SftTabsNET.SftTabs();
            historyPage = new Softelvdm.SftTabsNET.TabPageClass();
            history = new HistoryPage();
            changesPage = new Softelvdm.SftTabsNET.TabPageClass();
            changes = new ChangesPage();
            statisticsPage = new Softelvdm.SftTabsNET.TabPageClass();
            statistics = new StatisticsPage();
            banner = new OperationBanner();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pages).BeginInit();
            pages.SuspendLayout();
            historyPage.SuspendLayout();
            changesPage.SuspendLayout();
            statisticsPage.SuspendLayout();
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
            split.Panel1.Controls.Add(branches);
            split.Panel1MinSize = 80;
            // 
            // split.Panel2
            // 
            split.Panel2.Controls.Add(pages);
            split.Panel2.Controls.Add(banner);
            split.Panel2MinSize = 80;
            split.Size = new System.Drawing.Size(1280, 720);
            split.SplitterDistance = 220;
            split.SplitterWidth = 6;
            split.TabIndex = 0;
            // 
            // branches
            // 
            branches.Dock = System.Windows.Forms.DockStyle.Fill;
            branches.Location = new System.Drawing.Point(0, 0);
            branches.Name = "branches";
            branches.Size = new System.Drawing.Size(220, 720);
            branches.TabIndex = 0;
            // 
            // pages
            // 
            pages.AccessibleName = "Pages";
            pages.Contents = (Softelvdm.SftTabsNET.ContentsClass)resources.GetObject("pages.Contents");
            pages.Controls.Add(historyPage);
            pages.Controls.Add(changesPage);
            pages.Controls.Add(statisticsPage);
            pages.Dock = System.Windows.Forms.DockStyle.Fill;
            pages.HighContrastMode = Softelvdm.SftTabsNET.Controls.HighContrastModeEnum.Auto;
            pages.ImageScaling = Softelvdm.SftTabsNET.Controls.ImageScalingEnum.Stretch;
            pages.Location = new System.Drawing.Point(0, 39);
            pages.Look = Softelvdm.SftTabsNET.TabLookEnum.Underline;
            pages.Name = "pages";
            pages.PixelScaling = Softelvdm.SftTabsNET.Controls.PixelScalingEnum.Stretch;
            pages.Size = new System.Drawing.Size(1054, 681);
            pages.TabIndex = 0;
            pages.Switched += Pages_Switched;
            // 
            // historyPage
            // 
            historyPage.Controls.Add(history);
            historyPage.Name = "historyPage";
            // 
            // history
            // 
            history.Dock = System.Windows.Forms.DockStyle.Fill;
            history.Location = new System.Drawing.Point(0, 0);
            history.Name = "history";
            history.Size = new System.Drawing.Size(1054, 649);
            history.TabIndex = 0;
            // 
            // changesPage
            // 
            changesPage.Controls.Add(changes);
            changesPage.Name = "changesPage";
            // 
            // changes
            // 
            changes.Dock = System.Windows.Forms.DockStyle.Fill;
            changes.Location = new System.Drawing.Point(0, 0);
            changes.Name = "changes";
            changes.Size = new System.Drawing.Size(1054, 649);
            changes.TabIndex = 0;
            // 
            // statisticsPage
            // 
            statisticsPage.Controls.Add(statistics);
            statisticsPage.Name = "statisticsPage";
            // 
            // statistics
            // 
            statistics.Dock = System.Windows.Forms.DockStyle.Fill;
            statistics.Location = new System.Drawing.Point(0, 0);
            statistics.Name = "statistics";
            statistics.Size = new System.Drawing.Size(1054, 649);
            statistics.TabIndex = 0;
            // 
            // banner
            // 
            banner.AutoSize = true;
            banner.Dock = System.Windows.Forms.DockStyle.Top;
            banner.Location = new System.Drawing.Point(0, 0);
            banner.Name = "banner";
            banner.Size = new System.Drawing.Size(1054, 39);
            banner.TabIndex = 1;
            banner.Visible = false;
            // 
            // RepositoryView
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(split);
            Name = "RepositoryView";
            Size = new System.Drawing.Size(1280, 720);
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            split.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            ((System.Configuration.IPersistComponentSettings)pages).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)pages).EndInit();
            pages.ResumeLayout(false);
            historyPage.ResumeLayout(false);
            changesPage.ResumeLayout(false);
            statisticsPage.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private CommitExplorer.Controls.SplitView split;
        private CommitExplorer.Views.BranchTree branches;
        private Softelvdm.SftTabsNET.SftTabs pages;
        private Softelvdm.SftTabsNET.TabPageClass historyPage;
        private CommitExplorer.Views.HistoryPage history;
        private Softelvdm.SftTabsNET.TabPageClass changesPage;
        private CommitExplorer.Views.ChangesPage changes;
        private Softelvdm.SftTabsNET.TabPageClass statisticsPage;
        private CommitExplorer.Views.StatisticsPage statistics;
        private CommitExplorer.Views.OperationBanner banner;
    }
}
