namespace CommitExplorer.Dialogs {
    partial class AboutForm {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
            table = new System.Windows.Forms.TableLayoutPanel();
            logo = new CommitExplorer.Controls.AppLogo();
            title = new System.Windows.Forms.Label();
            version = new System.Windows.Forms.Label();
            description = new System.Windows.Forms.Label();
            controls = new Softelvdm.SftTreeNET.SftTree();
            runtime = new System.Windows.Forms.Label();
            copyright = new System.Windows.Forms.Label();
            website = new System.Windows.Forms.LinkLabel();
            close = new System.Windows.Forms.Button();
            table.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)controls).BeginInit();
            SuspendLayout();
            // 
            // table
            // 
            table.AutoSize = true;
            table.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            table.ColumnCount = 3;
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            table.Controls.Add(logo, 0, 0);
            table.Controls.Add(title, 1, 0);
            table.Controls.Add(version, 1, 1);
            table.Controls.Add(description, 0, 2);
            table.Controls.Add(controls, 0, 3);
            table.Controls.Add(runtime, 0, 4);
            table.Controls.Add(copyright, 0, 5);
            table.Controls.Add(website, 0, 6);
            table.Controls.Add(close, 2, 5);
            table.Location = new System.Drawing.Point(0, 0);
            table.Name = "table";
            table.Padding = new System.Windows.Forms.Padding(16);
            table.RowCount = 7;
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.Size = new System.Drawing.Size(508, 383);
            table.TabIndex = 0;
            // 
            // logo
            // 
            logo.AccessibleName = "Icon of Commit Explorer";
            logo.AccessibleRole = System.Windows.Forms.AccessibleRole.Graphic;
            logo.Location = new System.Drawing.Point(19, 19);
            logo.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            logo.Name = "logo";
            table.SetRowSpan(logo, 2);
            logo.Size = new System.Drawing.Size(48, 48);
            logo.TabIndex = 0;
            logo.TabStop = false;
            // 
            // title
            // 
            title.AutoSize = true;
            table.SetColumnSpan(title, 2);
            title.Font = new System.Drawing.Font("Segoe UI", 16F);
            title.Location = new System.Drawing.Point(79, 16);
            title.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            title.Name = "title";
            title.Size = new System.Drawing.Size(176, 30);
            title.TabIndex = 1;
            title.Text = "Commit Explorer";
            // 
            // version
            // 
            version.AutoSize = true;
            table.SetColumnSpan(version, 2);
            version.Location = new System.Drawing.Point(82, 46);
            version.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            version.Name = "version";
            version.Size = new System.Drawing.Size(45, 15);
            version.TabIndex = 2;
            version.Text = "Version";
            // 
            // description
            // 
            description.AutoSize = true;
            table.SetColumnSpan(description, 3);
            description.Location = new System.Drawing.Point(16, 82);
            description.Margin = new System.Windows.Forms.Padding(0, 12, 3, 10);
            description.Name = "description";
            description.Size = new System.Drawing.Size(359, 15);
            description.TabIndex = 3;
            description.Text = "A Git client made with the Softel vdm controls for Windows Forms.";
            // 
            // controls
            // 
            controls.AccessibleName = "Controls";
            controls.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            controls.Columns.Collection.AddRange(new Softelvdm.SftTreeNET.ColumnClass[] { new Softelvdm.SftTreeNET.ColumnClass(130, 0, true, false, false, 0, 0, false, false, false, false, true, true, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default), new Softelvdm.SftTreeNET.ColumnClass(70, 1, true, false, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default), new Softelvdm.SftTreeNET.ColumnClass(268, 2, true, false, false, 0, 0, false, false, false, false, true, false, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, System.Drawing.Color.Empty, Softelvdm.SftTreeNET.GridLinesOptStyleEnum.Default) });
            table.SetColumnSpan(controls, 3);
            controls.Contents = (Softelvdm.SftTreeNET.ContentsClass)resources.GetObject("controls.Contents");
            controls.Dimensions.ItemMinHeight = 22;
            controls.Dimensions.LevelIndent = 0;
            controls.FlybyHighlightUnderline = false;
            controls.Footers.Visible = false;
            controls.GridLines = Softelvdm.SftTreeNET.GridLinesStyleEnum.None;
            controls.HighContrastMode = Softelvdm.Controls.HighContrastModeEnum.Auto;
            controls.ImageScaling = Softelvdm.Controls.ImageScalingEnum.Stretch;
            controls.Location = new System.Drawing.Point(19, 110);
            controls.MaxLines = 1;
            controls.Name = "controls";
            controls.PixelScaling = Softelvdm.Controls.PixelScalingEnum.Stretch;
            controls.RowHeaders.Width = 0;
            controls.ScrollbarHorizontal = Softelvdm.SftTreeNET.ScrollStyleEnum.Conditional;
            controls.ScrollbarVertical = Softelvdm.SftTreeNET.ScrollStyleEnum.Conditional;
            controls.ShowExpandCollapseButtons = Softelvdm.SftTreeNET.ShowExpandCollapseButtonsEnum.None;
            controls.Size = new System.Drawing.Size(470, 184);
            controls.TabIndex = 4;
            controls.TreeLineStyle = Softelvdm.SftTreeNET.TreeLineStyleEnum.None;
            controls.ItemClick += Controls_ItemClick;
            controls.KeyDown += Controls_KeyDown;
            controls.PreviewKeyDown += Controls_PreviewKeyDown;
            // 
            // runtime
            // 
            runtime.AutoSize = true;
            table.SetColumnSpan(runtime, 3);
            runtime.Location = new System.Drawing.Point(16, 307);
            runtime.Margin = new System.Windows.Forms.Padding(0, 10, 3, 3);
            runtime.Name = "runtime";
            runtime.Size = new System.Drawing.Size(22, 15);
            runtime.TabIndex = 5;
            runtime.Text = "Git";
            // 
            // copyright
            // 
            copyright.Anchor = System.Windows.Forms.AnchorStyles.Left;
            copyright.AutoSize = true;
            table.SetColumnSpan(copyright, 2);
            copyright.Location = new System.Drawing.Point(16, 328);
            copyright.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            copyright.Name = "copyright";
            copyright.Size = new System.Drawing.Size(130, 15);
            copyright.TabIndex = 6;
            copyright.Text = "© 2026 Softel vdm, Inc.";
            // 
            // website
            // 
            website.AutoSize = true;
            table.SetColumnSpan(website, 2);
            website.Location = new System.Drawing.Point(16, 349);
            website.Margin = new System.Windows.Forms.Padding(0, 3, 3, 3);
            website.Name = "website";
            website.Size = new System.Drawing.Size(87, 15);
            website.TabIndex = 7;
            website.TabStop = true;
            website.Text = "softelvdm.com";
            website.LinkClicked += Website_LinkClicked;
            // 
            // close
            // 
            close.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            close.AutoSize = true;
            close.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            close.Location = new System.Drawing.Point(414, 335);
            close.MinimumSize = new System.Drawing.Size(75, 23);
            close.Name = "close";
            close.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            table.SetRowSpan(close, 2);
            close.Size = new System.Drawing.Size(75, 29);
            close.TabIndex = 8;
            close.Text = "Close";
            close.UseVisualStyleBackColor = true;
            // 
            // AboutForm
            // 
            AcceptButton = close;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            AutoSize = true;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            CancelButton = close;
            ClientSize = new System.Drawing.Size(520, 400);
            Controls.Add(table);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AboutForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "About Commit Explorer";
            table.ResumeLayout(false);
            table.PerformLayout();
            ((System.Configuration.IPersistComponentSettings)controls).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)controls).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel table;
        private CommitExplorer.Controls.AppLogo logo;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label version;
        private System.Windows.Forms.Label description;
        private Softelvdm.SftTreeNET.SftTree controls;
        private System.Windows.Forms.Label runtime;
        private System.Windows.Forms.Label copyright;
        private System.Windows.Forms.LinkLabel website;
        private System.Windows.Forms.Button close;
    }
}
