namespace CommitExplorer {
    partial class MainForm {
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            style = new Softelvdm.SftStyleNET.SftStyle(components);
            folderDialog = new Softelvdm.SftDirectoryNET.SftFolderDialog();
            stripStyle = new CommitExplorer.Controls.StripStyle(components);
            tools = new System.Windows.Forms.ToolStrip();
            open = new System.Windows.Forms.ToolStripSplitButton();
            noRecent = new System.Windows.Forms.ToolStripMenuItem();
            clone = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            fetch = new System.Windows.Forms.ToolStripButton();
            pull = new System.Windows.Forms.ToolStripButton();
            push = new System.Windows.Forms.ToolStripSplitButton();
            pushCurrent = new System.Windows.Forms.ToolStripMenuItem();
            forcePush = new System.Windows.Forms.ToolStripMenuItem();
            forcePushStack = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            branch = new System.Windows.Forms.ToolStripButton();
            stash = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            refresh = new System.Windows.Forms.ToolStripButton();
            about = new System.Windows.Forms.ToolStripButton();
            appearance = new System.Windows.Forms.ToolStripDropDownButton();
            likeWindows = new System.Windows.Forms.ToolStripMenuItem();
            light = new System.Windows.Forms.ToolStripMenuItem();
            dark = new System.Windows.Forms.ToolStripMenuItem();
            status = new System.Windows.Forms.StatusStrip();
            summary = new System.Windows.Forms.ToolStripStatusLabel();
            activity = new System.Windows.Forms.ToolStripStatusLabel();
            cancel = new System.Windows.Forms.ToolStripButton();
            repositories = new Softelvdm.SftTabsNET.SftTabs();
            start = new CommitExplorer.Views.StartPage();
            ((System.ComponentModel.ISupportInitialize)style).BeginInit();
            tools.SuspendLayout();
            status.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)repositories).BeginInit();
            SuspendLayout();
            // 
            // style
            // 
            style.Contents = "<xml><Information Version=\"3.0.2.0\" License=\"STY0000000\" LicenseKey=\"4842270319985641728\" ControlType=\"SftStyle\" /></xml>";
            style.HighContrastMode = Softelvdm.SftStyleNET.Controls.HighContrastModeEnum.Auto;
            // 
            // folderDialog
            // 
            folderDialog.Contents = "<xml><Information Version=\"3.0.2.0\" License=\"DIR0000000\" LicenseKey=\"5995191824592488704\" ControlType=\"SftFolderDialog\" /></xml>";
            folderDialog.Description = "Select the folder of a Git repository";
            // 
            // tools
            // 
            tools.AccessibleName = "Commands";
            stripStyle.SetFlatLook(tools, true);
            tools.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            tools.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { open, clone, toolStripSeparator1, fetch, pull, push, toolStripSeparator2, branch, stash, toolStripSeparator3, refresh, about, appearance });
            tools.Location = new System.Drawing.Point(0, 0);
            tools.Name = "tools";
            tools.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            tools.Size = new System.Drawing.Size(1280, 29);
            tools.TabIndex = 2;
            // 
            // open
            // 
            open.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { noRecent });
            stripStyle.SetIcon(open, CommitExplorer.Controls.Icons.Open);
            open.Margin = new System.Windows.Forms.Padding(1);
            open.Name = "open";
            open.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            open.Size = new System.Drawing.Size(58, 23);
            open.Text = "&Open";
            open.ToolTipText = "Open a repository (Ctrl+O)";
            open.ButtonClick += Open_ButtonClick;
            open.DropDownOpening += Open_DropDownOpening;
            // 
            // noRecent
            // 
            noRecent.Enabled = false;
            noRecent.Name = "noRecent";
            noRecent.Size = new System.Drawing.Size(190, 22);
            noRecent.Text = "No recent repositories";
            // 
            // clone
            // 
            stripStyle.SetIcon(clone, CommitExplorer.Controls.Icons.Clone);
            clone.Margin = new System.Windows.Forms.Padding(1);
            clone.Name = "clone";
            clone.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            clone.Size = new System.Drawing.Size(48, 23);
            clone.Text = "Clo&ne";
            clone.ToolTipText = "Clone a repository";
            clone.Click += Clone_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Margin = new System.Windows.Forms.Padding(1);
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            toolStripSeparator1.Size = new System.Drawing.Size(6, 23);
            // 
            // fetch
            // 
            stripStyle.SetIcon(fetch, CommitExplorer.Controls.Icons.Fetch);
            fetch.Margin = new System.Windows.Forms.Padding(1);
            fetch.Name = "fetch";
            fetch.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            fetch.Size = new System.Drawing.Size(46, 23);
            fetch.Text = "&Fetch";
            fetch.ToolTipText = "Fetch from all remotes";
            fetch.Click += Fetch_Click;
            // 
            // pull
            // 
            stripStyle.SetIcon(pull, CommitExplorer.Controls.Icons.Pull);
            pull.Margin = new System.Windows.Forms.Padding(1);
            pull.Name = "pull";
            pull.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            pull.Size = new System.Drawing.Size(37, 23);
            pull.Text = "Pu&ll";
            pull.ToolTipText = "Pull the current branch";
            pull.Click += Pull_Click;
            // 
            // push
            // 
            push.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { pushCurrent, forcePush, forcePushStack });
            stripStyle.SetIcon(push, CommitExplorer.Controls.Icons.Push);
            push.Margin = new System.Windows.Forms.Padding(1);
            push.Name = "push";
            push.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            push.Size = new System.Drawing.Size(55, 23);
            push.Text = "&Push";
            push.ToolTipText = "Push the current branch";
            push.ButtonClick += Push_Click;
            push.DropDownOpening += Push_DropDownOpening;
            // 
            // pushCurrent
            // 
            pushCurrent.Name = "pushCurrent";
            pushCurrent.Size = new System.Drawing.Size(172, 22);
            pushCurrent.Text = "&Push";
            pushCurrent.Click += Push_Click;
            // 
            // forcePush
            // 
            forcePush.Name = "forcePush";
            forcePush.Size = new System.Drawing.Size(172, 22);
            forcePush.Text = "&Force Push…";
            forcePush.Click += ForcePush_Click;
            // 
            // forcePushStack
            // 
            forcePushStack.Name = "forcePushStack";
            forcePushStack.Size = new System.Drawing.Size(172, 22);
            forcePushStack.Text = "Force Push &Stack…";
            forcePushStack.Click += ForcePushStack_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Margin = new System.Windows.Forms.Padding(1);
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            toolStripSeparator2.Size = new System.Drawing.Size(6, 23);
            // 
            // branch
            // 
            stripStyle.SetIcon(branch, CommitExplorer.Controls.Icons.Branch);
            branch.Margin = new System.Windows.Forms.Padding(1);
            branch.Name = "branch";
            branch.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            branch.Size = new System.Drawing.Size(54, 23);
            branch.Text = "&Branch";
            branch.ToolTipText = "Create a branch at the selected commit (Ctrl+B)";
            branch.Click += Branch_Click;
            // 
            // stash
            // 
            stripStyle.SetIcon(stash, CommitExplorer.Controls.Icons.Stash);
            stash.Margin = new System.Windows.Forms.Padding(1);
            stash.Name = "stash";
            stash.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            stash.Size = new System.Drawing.Size(45, 23);
            stash.Text = "S&tash";
            stash.ToolTipText = "Stash uncommitted changes";
            stash.Click += Stash_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Margin = new System.Windows.Forms.Padding(1);
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            toolStripSeparator3.Size = new System.Drawing.Size(6, 23);
            // 
            // refresh
            // 
            stripStyle.SetIcon(refresh, CommitExplorer.Controls.Icons.Refresh);
            refresh.Margin = new System.Windows.Forms.Padding(1);
            refresh.Name = "refresh";
            refresh.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            refresh.Size = new System.Drawing.Size(56, 23);
            refresh.Text = "&Refresh";
            refresh.ToolTipText = "Refresh (F5)";
            refresh.Click += Refresh_Click;
            // 
            // about
            // 
            about.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            about.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            stripStyle.SetIcon(about, CommitExplorer.Controls.Icons.About);
            about.Margin = new System.Windows.Forms.Padding(1);
            about.Name = "about";
            about.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            about.Size = new System.Drawing.Size(23, 23);
            about.Text = "Abo&ut";
            about.ToolTipText = "About Commit Explorer";
            about.Click += About_Click;
            // 
            // appearance
            // 
            appearance.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            appearance.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            appearance.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { likeWindows, light, dark });
            stripStyle.SetIcon(appearance, CommitExplorer.Controls.Icons.Appearance);
            appearance.Margin = new System.Windows.Forms.Padding(1);
            appearance.Name = "appearance";
            appearance.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            appearance.Size = new System.Drawing.Size(19, 23);
            appearance.Text = "&Appearance";
            appearance.ToolTipText = "Light or dark mode";
            appearance.DropDownOpening += Appearance_DropDownOpening;
            // 
            // likeWindows
            // 
            likeWindows.Name = "likeWindows";
            likeWindows.Size = new System.Drawing.Size(185, 22);
            likeWindows.Text = "Use &Windows Setting";
            likeWindows.Click += LikeWindows_Click;
            // 
            // light
            // 
            light.Name = "light";
            light.Size = new System.Drawing.Size(185, 22);
            light.Text = "&Light";
            light.Click += Light_Click;
            // 
            // dark
            // 
            dark.Name = "dark";
            dark.Size = new System.Drawing.Size(185, 22);
            dark.Text = "&Dark";
            dark.Click += Dark_Click;
            // 
            // status
            // 
            stripStyle.SetFlatLook(status, true);
            status.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { summary, activity, cancel });
            status.Location = new System.Drawing.Point(0, 778);
            status.Name = "status";
            status.ShowItemToolTips = true;
            status.Size = new System.Drawing.Size(1280, 22);
            status.TabIndex = 3;
            // 
            // summary
            // 
            summary.Name = "summary";
            summary.Size = new System.Drawing.Size(39, 17);
            summary.Text = "Ready";
            summary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // activity
            // 
            activity.Name = "activity";
            activity.Size = new System.Drawing.Size(1226, 17);
            activity.Spring = true;
            activity.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cancel
            // 
            cancel.Name = "cancel";
            cancel.Size = new System.Drawing.Size(47, 20);
            cancel.Text = "Cancel";
            cancel.Visible = false;
            cancel.Click += Cancel_Click;
            // 
            // repositories
            // 
            repositories.AccessibleName = "Repositories";
            repositories.AllowReordering = true;
            repositories.Contents = (Softelvdm.SftTabsNET.ContentsClass)resources.GetObject("repositories.Contents");
            repositories.Dock = System.Windows.Forms.DockStyle.Fill;
            repositories.HighContrastMode = Softelvdm.SftTabsNET.Controls.HighContrastModeEnum.Auto;
            repositories.ImageScaling = Softelvdm.SftTabsNET.Controls.ImageScalingEnum.Stretch;
            repositories.Location = new System.Drawing.Point(0, 29);
            repositories.Look = Softelvdm.SftTabsNET.TabLookEnum.Document;
            repositories.Name = "repositories";
            repositories.PixelScaling = Softelvdm.SftTabsNET.Controls.PixelScalingEnum.Stretch;
            repositories.Size = new System.Drawing.Size(1280, 749);
            repositories.TabCloseButton = Softelvdm.SftTabsNET.TabCloseButtonEnum.SelectedOrHot;
            repositories.TabCloseButtonToolTip = "Close (Ctrl+W)";
            repositories.TabIndex = 0;
            repositories.Switched += Repositories_Switched;
            repositories.TabCloseButtonClicked += Repositories_TabCloseButtonClicked;
            // 
            // start
            // 
            start.Dock = System.Windows.Forms.DockStyle.Fill;
            start.Location = new System.Drawing.Point(0, 29);
            start.Name = "start";
            start.Size = new System.Drawing.Size(1280, 749);
            start.TabIndex = 1;
            start.OpenClicked += Start_OpenClicked;
            start.CloneClicked += Start_CloneClicked;
            start.RecentClicked += Start_RecentClicked;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(1280, 800);
            Controls.Add(repositories);
            Controls.Add(start);
            Controls.Add(tools);
            Controls.Add(status);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            MinimumSize = new System.Drawing.Size(760, 480);
            Name = "MainForm";
            Text = "Commit Explorer";
            ((System.ComponentModel.ISupportInitialize)style).EndInit();
            tools.ResumeLayout(false);
            tools.PerformLayout();
            status.ResumeLayout(false);
            status.PerformLayout();
            ((System.Configuration.IPersistComponentSettings)repositories).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)repositories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Softelvdm.SftStyleNET.SftStyle style;
        private Softelvdm.SftDirectoryNET.SftFolderDialog folderDialog;
        private CommitExplorer.Controls.StripStyle stripStyle;
        private System.Windows.Forms.ToolStrip tools;
        private System.Windows.Forms.ToolStripSplitButton open;
        private System.Windows.Forms.ToolStripButton clone;
        private System.Windows.Forms.ToolStripMenuItem noRecent;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton fetch;
        private System.Windows.Forms.ToolStripButton pull;
        private System.Windows.Forms.ToolStripSplitButton push;
        private System.Windows.Forms.ToolStripMenuItem pushCurrent;
        private System.Windows.Forms.ToolStripMenuItem forcePush;
        private System.Windows.Forms.ToolStripMenuItem forcePushStack;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton branch;
        private System.Windows.Forms.ToolStripButton stash;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton refresh;
        private System.Windows.Forms.ToolStripButton about;
        private System.Windows.Forms.ToolStripDropDownButton appearance;
        private System.Windows.Forms.ToolStripMenuItem likeWindows;
        private System.Windows.Forms.ToolStripMenuItem light;
        private System.Windows.Forms.ToolStripMenuItem dark;
        private System.Windows.Forms.StatusStrip status;
        private System.Windows.Forms.ToolStripStatusLabel summary;
        private System.Windows.Forms.ToolStripStatusLabel activity;
        private System.Windows.Forms.ToolStripButton cancel;
        private Softelvdm.SftTabsNET.SftTabs repositories;
        private CommitExplorer.Views.StartPage start;
    }
}
