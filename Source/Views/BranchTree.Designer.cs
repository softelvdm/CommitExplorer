namespace CommitExplorer.Views {
    partial class BranchTree {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BranchTree));
            tree = new Softelvdm.SftTreeNET.SftTree();
            referenceMenu = new System.Windows.Forms.ContextMenuStrip(components);
            pull = new System.Windows.Forms.ToolStripMenuItem();
            switchTo = new System.Windows.Forms.ToolStripMenuItem();
            push = new System.Windows.Forms.ToolStripMenuItem();
            forcePush = new System.Windows.Forms.ToolStripMenuItem();
            forcePushStack = new System.Windows.Forms.ToolStripMenuItem();
            moveSeparator = new System.Windows.Forms.ToolStripSeparator();
            merge = new System.Windows.Forms.ToolStripMenuItem();
            rebase = new System.Windows.Forms.ToolStripMenuItem();
            reset = new System.Windows.Forms.ToolStripMenuItem();
            createSeparator = new System.Windows.Forms.ToolStripSeparator();
            createBranch = new System.Windows.Forms.ToolStripMenuItem();
            createTag = new System.Windows.Forms.ToolStripMenuItem();
            nameSeparator = new System.Windows.Forms.ToolStripSeparator();
            rename = new System.Windows.Forms.ToolStripMenuItem();
            deleteReference = new System.Windows.Forms.ToolStripMenuItem();
            copyName = new System.Windows.Forms.ToolStripMenuItem();
            stashMenu = new System.Windows.Forms.ContextMenuStrip(components);
            apply = new System.Windows.Forms.ToolStripMenuItem();
            applyAndDelete = new System.Windows.Forms.ToolStripMenuItem();
            delete = new System.Windows.Forms.ToolStripMenuItem();
            submoduleMenu = new System.Windows.Forms.ContextMenuStrip(components);
            openSubmodule = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)tree).BeginInit();
            referenceMenu.SuspendLayout();
            stashMenu.SuspendLayout();
            submoduleMenu.SuspendLayout();
            SuspendLayout();
            // 
            // tree
            // 
            tree.AccessibleName = "Branches, tags, stashes and submodules";
            tree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            tree.Columns.Collection.AddRange(new Softelvdm.SftTreeNET.ColumnClass[] { new Softelvdm.SftTreeNET.ColumnClass(154, 0, true, true, false, 0, 0, true, false, false, false, true, true, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default), new Softelvdm.SftTreeNET.ColumnClass(64, 1, true, true, false, 0, 0, false, false, true, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default) });
            tree.Columns.LastOpenended = false;
            tree.Contents = (Softelvdm.SftTreeNET.ContentsClass)resources.GetObject("tree.Contents");
            tree.ContextMenuStrip = referenceMenu;
            tree.Dock = System.Windows.Forms.DockStyle.Fill;
            tree.FlybyHighlightUnderline = false;
            tree.Footers.Visible = false;
            tree.GridLines = Softelvdm.SftTreeNET.GridLinesStyleEnum.None;
            tree.Headers.Visible = false;
            tree.HighContrastMode = Softelvdm.Controls.HighContrastModeEnum.Auto;
            tree.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch;
            tree.Location = new System.Drawing.Point(0, 0);
            tree.MaxLines = 1;
            tree.Name = "tree";
            tree.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch;
            tree.RowHeaders.Width = 0;
            tree.ScrollbarHorizontal = Softelvdm.SftTreeNET.ScrollStyleEnum.Conditional;
            tree.ScrollbarVertical = Softelvdm.SftTreeNET.ScrollStyleEnum.Conditional;
            tree.Size = new System.Drawing.Size(220, 720);
            tree.TabIndex = 0;
            tree.TreeLineStyle = Softelvdm.SftTreeNET.TreeLineStyleEnum.None;
            tree.ItemClick += Tree_ItemClick;
            tree.ItemDoubleClick += Tree_ItemDoubleClick;
            tree.ItemExpanded += Tree_ItemToggled;
            tree.ItemCollapsed += Tree_ItemToggled;
            tree.SelectionChanged += Tree_SelectionChanged;
            tree.SizeChanged += Tree_SizeChanged;
            tree.KeyDown += Tree_KeyDown;
            tree.DpiChangedAfterParent += Tree_SizeChanged;
            // 
            // referenceMenu
            // 
            referenceMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { pull, switchTo, push, forcePush, forcePushStack, moveSeparator, merge, rebase, reset, createSeparator, createBranch, createTag, nameSeparator, rename, deleteReference, copyName });
            referenceMenu.Name = "referenceMenu";
            referenceMenu.Size = new System.Drawing.Size(186, 308);
            referenceMenu.Opening += ReferenceMenu_Opening;
            // 
            // pull
            // 
            pull.Name = "pull";
            pull.Size = new System.Drawing.Size(185, 22);
            pull.Text = "&Pull";
            pull.Click += Pull_Click;
            // 
            // switchTo
            // 
            switchTo.Name = "switchTo";
            switchTo.Size = new System.Drawing.Size(185, 22);
            switchTo.Text = "&Switch to";
            switchTo.Click += SwitchTo_Click;
            // 
            // push
            // 
            push.Name = "push";
            push.Size = new System.Drawing.Size(185, 22);
            push.Text = "P&ush";
            push.Click += Push_Click;
            // 
            // forcePush
            // 
            forcePush.Name = "forcePush";
            forcePush.Size = new System.Drawing.Size(185, 22);
            forcePush.Text = "&Force Push…";
            forcePush.Click += ForcePush_Click;
            // 
            // forcePushStack
            // 
            forcePushStack.Name = "forcePushStack";
            forcePushStack.Size = new System.Drawing.Size(185, 22);
            forcePushStack.Text = "F&orce Push Stack…";
            forcePushStack.Click += ForcePushStack_Click;
            // 
            // moveSeparator
            // 
            moveSeparator.Name = "moveSeparator";
            moveSeparator.Size = new System.Drawing.Size(182, 6);
            // 
            // merge
            // 
            merge.Name = "merge";
            merge.Size = new System.Drawing.Size(185, 22);
            merge.Text = "&Merge";
            merge.Click += Merge_Click;
            // 
            // rebase
            // 
            rebase.Name = "rebase";
            rebase.Size = new System.Drawing.Size(185, 22);
            rebase.Text = "&Rebase";
            rebase.Click += Rebase_Click;
            // 
            // reset
            // 
            reset.Name = "reset";
            reset.Size = new System.Drawing.Size(185, 22);
            reset.Text = "R&eset";
            reset.Click += Reset_Click;
            // 
            // createSeparator
            // 
            createSeparator.Name = "createSeparator";
            createSeparator.Size = new System.Drawing.Size(182, 6);
            // 
            // createBranch
            // 
            createBranch.Name = "createBranch";
            createBranch.Size = new System.Drawing.Size(185, 22);
            createBranch.Text = "Create &Branch Here…";
            createBranch.Click += CreateBranch_Click;
            // 
            // createTag
            // 
            createTag.Name = "createTag";
            createTag.Size = new System.Drawing.Size(185, 22);
            createTag.Text = "Create &Tag Here…";
            createTag.Click += CreateTag_Click;
            // 
            // nameSeparator
            // 
            nameSeparator.Name = "nameSeparator";
            nameSeparator.Size = new System.Drawing.Size(182, 6);
            // 
            // rename
            // 
            rename.Name = "rename";
            rename.Size = new System.Drawing.Size(185, 22);
            rename.Text = "Re&name…";
            rename.Click += Rename_Click;
            // 
            // deleteReference
            // 
            deleteReference.Name = "deleteReference";
            deleteReference.Size = new System.Drawing.Size(185, 22);
            deleteReference.Text = "&Delete…";
            deleteReference.Click += DeleteReference_Click;
            // 
            // copyName
            // 
            copyName.Name = "copyName";
            copyName.Size = new System.Drawing.Size(185, 22);
            copyName.Text = "&Copy Name";
            copyName.Click += CopyName_Click;
            // 
            // stashMenu
            // 
            stashMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { apply, applyAndDelete, delete });
            stashMenu.Name = "stashMenu";
            stashMenu.Size = new System.Drawing.Size(165, 70);
            // 
            // apply
            // 
            apply.Name = "apply";
            apply.Size = new System.Drawing.Size(164, 22);
            apply.Text = "&Apply";
            apply.Click += Apply_Click;
            // 
            // applyAndDelete
            // 
            applyAndDelete.Name = "applyAndDelete";
            applyAndDelete.Size = new System.Drawing.Size(164, 22);
            applyAndDelete.Text = "Apply and De&lete";
            applyAndDelete.Click += ApplyAndDelete_Click;
            // 
            // delete
            // 
            delete.Name = "delete";
            delete.Size = new System.Drawing.Size(164, 22);
            delete.Text = "&Delete…";
            delete.Click += Delete_Click;
            // 
            // submoduleMenu
            // 
            submoduleMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { openSubmodule });
            submoduleMenu.Name = "submoduleMenu";
            submoduleMenu.Size = new System.Drawing.Size(104, 26);
            // 
            // openSubmodule
            // 
            openSubmodule.Name = "openSubmodule";
            openSubmodule.Size = new System.Drawing.Size(103, 22);
            openSubmodule.Text = "&Open";
            openSubmodule.Click += OpenSubmodule_Click;
            // 
            // BranchTree
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(tree);
            Name = "BranchTree";
            Size = new System.Drawing.Size(220, 720);
            ((System.Configuration.IPersistComponentSettings)tree).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)tree).EndInit();
            referenceMenu.ResumeLayout(false);
            stashMenu.ResumeLayout(false);
            submoduleMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Softelvdm.SftTreeNET.SftTree tree;
        private System.Windows.Forms.ContextMenuStrip referenceMenu;
        private System.Windows.Forms.ToolStripMenuItem pull;
        private System.Windows.Forms.ToolStripMenuItem switchTo;
        private System.Windows.Forms.ToolStripMenuItem push;
        private System.Windows.Forms.ToolStripMenuItem forcePush;
        private System.Windows.Forms.ToolStripMenuItem forcePushStack;
        private System.Windows.Forms.ToolStripSeparator moveSeparator;
        private System.Windows.Forms.ToolStripMenuItem merge;
        private System.Windows.Forms.ToolStripMenuItem rebase;
        private System.Windows.Forms.ToolStripMenuItem reset;
        private System.Windows.Forms.ToolStripSeparator createSeparator;
        private System.Windows.Forms.ToolStripMenuItem createBranch;
        private System.Windows.Forms.ToolStripMenuItem createTag;
        private System.Windows.Forms.ToolStripSeparator nameSeparator;
        private System.Windows.Forms.ToolStripMenuItem rename;
        private System.Windows.Forms.ToolStripMenuItem deleteReference;
        private System.Windows.Forms.ToolStripMenuItem copyName;
        private System.Windows.Forms.ContextMenuStrip stashMenu;
        private System.Windows.Forms.ToolStripMenuItem apply;
        private System.Windows.Forms.ToolStripMenuItem applyAndDelete;
        private System.Windows.Forms.ToolStripMenuItem delete;
        private System.Windows.Forms.ContextMenuStrip submoduleMenu;
        private System.Windows.Forms.ToolStripMenuItem openSubmodule;
    }
}
