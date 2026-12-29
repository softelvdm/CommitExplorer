namespace CommitExplorer.Dialogs {
    partial class CloneForm {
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
            folderDialog = new Softelvdm.SftDirectoryNET.SftFolderDialog();
            table = new System.Windows.Forms.TableLayoutPanel();
            addressLabel = new System.Windows.Forms.Label();
            address = new CommitExplorer.Controls.TextField();
            parentFolderLabel = new System.Windows.Forms.Label();
            parentFolder = new CommitExplorer.Controls.TextField();
            browse = new System.Windows.Forms.Button();
            folderNameLabel = new System.Windows.Forms.Label();
            folderName = new CommitExplorer.Controls.TextField();
            withSubmodules = new System.Windows.Forms.CheckBox();
            message = new System.Windows.Forms.Label();
            progress = new CommitExplorer.Controls.FlatProgressBar();
            buttons = new System.Windows.Forms.FlowLayoutPanel();
            cancel = new System.Windows.Forms.Button();
            clone = new System.Windows.Forms.Button();
            table.SuspendLayout();
            buttons.SuspendLayout();
            SuspendLayout();
            // 
            // folderDialog
            // 
            folderDialog.Contents = "<xml><Information Version=\"3.0.2.0\" License=\"DIR0000000\" LicenseKey=\"5995191824592488704\" ControlType=\"SftFolderDialog\" /></xml>";
            folderDialog.Description = "Choose where to clone the repository";
            // 
            // table
            // 
            table.AutoSize = true;
            table.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            table.ColumnCount = 3;
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 380F));
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            table.Controls.Add(addressLabel, 0, 0);
            table.Controls.Add(address, 1, 0);
            table.Controls.Add(parentFolderLabel, 0, 1);
            table.Controls.Add(parentFolder, 1, 1);
            table.Controls.Add(browse, 2, 1);
            table.Controls.Add(folderNameLabel, 0, 2);
            table.Controls.Add(folderName, 1, 2);
            table.Controls.Add(withSubmodules, 1, 3);
            table.Controls.Add(message, 0, 4);
            table.Controls.Add(progress, 0, 5);
            table.Controls.Add(buttons, 0, 6);
            table.Location = new System.Drawing.Point(0, 0);
            table.Name = "table";
            table.Padding = new System.Windows.Forms.Padding(12);
            table.RowCount = 7;
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.Size = new System.Drawing.Size(560, 244);
            table.TabIndex = 0;
            // 
            // addressLabel
            // 
            addressLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            addressLabel.AutoSize = true;
            addressLabel.Location = new System.Drawing.Point(15, 21);
            addressLabel.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            addressLabel.Name = "addressLabel";
            addressLabel.Size = new System.Drawing.Size(28, 15);
            addressLabel.TabIndex = 0;
            addressLabel.Text = "&URL";
            // 
            // address
            // 
            address.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            table.SetColumnSpan(address, 2);
            address.FieldName = "URL";
            address.Location = new System.Drawing.Point(70, 16);
            address.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            address.Name = "address";
            address.Size = new System.Drawing.Size(475, 26);
            address.TabIndex = 1;
            address.TextChanged += Address_TextChanged;
            // 
            // parentFolderLabel
            // 
            parentFolderLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            parentFolderLabel.AutoSize = true;
            parentFolderLabel.Location = new System.Drawing.Point(15, 55);
            parentFolderLabel.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            parentFolderLabel.Name = "parentFolderLabel";
            parentFolderLabel.Size = new System.Drawing.Size(40, 15);
            parentFolderLabel.TabIndex = 2;
            parentFolderLabel.Text = "&Folder";
            // 
            // parentFolder
            // 
            parentFolder.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            parentFolder.FieldName = "Folder";
            parentFolder.Location = new System.Drawing.Point(70, 50);
            parentFolder.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            parentFolder.Name = "parentFolder";
            parentFolder.Size = new System.Drawing.Size(374, 26);
            parentFolder.TabIndex = 3;
            parentFolder.TextChanged += Target_TextChanged;
            // 
            // browse
            // 
            browse.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            browse.AutoSize = true;
            browse.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            browse.Location = new System.Drawing.Point(450, 49);
            browse.MinimumSize = new System.Drawing.Size(75, 23);
            browse.Name = "browse";
            browse.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            browse.Size = new System.Drawing.Size(95, 28);
            browse.TabIndex = 4;
            browse.Text = "&Browse…";
            browse.UseVisualStyleBackColor = true;
            browse.Click += Browse_Click;
            // 
            // folderNameLabel
            // 
            folderNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            folderNameLabel.AutoSize = true;
            folderNameLabel.Location = new System.Drawing.Point(15, 89);
            folderNameLabel.Margin = new System.Windows.Forms.Padding(3, 3, 12, 3);
            folderNameLabel.Name = "folderNameLabel";
            folderNameLabel.Size = new System.Drawing.Size(39, 15);
            folderNameLabel.TabIndex = 5;
            folderNameLabel.Text = "&Name";
            // 
            // folderName
            // 
            folderName.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            folderName.FieldName = "Name";
            folderName.Location = new System.Drawing.Point(70, 84);
            folderName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            folderName.Name = "folderName";
            folderName.Size = new System.Drawing.Size(374, 26);
            folderName.TabIndex = 6;
            folderName.TextChanged += Target_TextChanged;
            // 
            // withSubmodules
            // 
            withSubmodules.AutoSize = true;
            withSubmodules.Checked = true;
            withSubmodules.CheckState = System.Windows.Forms.CheckState.Checked;
            table.SetColumnSpan(withSubmodules, 2);
            withSubmodules.Location = new System.Drawing.Point(70, 120);
            withSubmodules.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            withSubmodules.Name = "withSubmodules";
            withSubmodules.Size = new System.Drawing.Size(133, 19);
            withSubmodules.TabIndex = 7;
            withSubmodules.Text = "Include &submodules";
            withSubmodules.UseVisualStyleBackColor = true;
            // 
            // message
            // 
            message.AutoEllipsis = true;
            table.SetColumnSpan(message, 3);
            message.Dock = System.Windows.Forms.DockStyle.Fill;
            message.Location = new System.Drawing.Point(15, 156);
            message.Margin = new System.Windows.Forms.Padding(3, 14, 3, 0);
            message.Name = "message";
            message.Size = new System.Drawing.Size(530, 17);
            message.TabIndex = 8;
            message.Text = "Example: https://github.com/owner/repository.git";
            message.UseMnemonic = false;
            // 
            // progress
            // 
            progress.AccessibleName = "Progress";
            table.SetColumnSpan(progress, 3);
            progress.Dock = System.Windows.Forms.DockStyle.Fill;
            progress.Location = new System.Drawing.Point(15, 179);
            progress.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            progress.Name = "progress";
            progress.Size = new System.Drawing.Size(530, 4);
            progress.TabIndex = 9;
            progress.Visible = false;
            // 
            // buttons
            // 
            buttons.AutoSize = true;
            table.SetColumnSpan(buttons, 3);
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(clone);
            buttons.Dock = System.Windows.Forms.DockStyle.Fill;
            buttons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            buttons.Location = new System.Drawing.Point(12, 197);
            buttons.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            buttons.Name = "buttons";
            buttons.Size = new System.Drawing.Size(536, 35);
            buttons.TabIndex = 10;
            // 
            // cancel
            // 
            cancel.AutoSize = true;
            cancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            cancel.Location = new System.Drawing.Point(458, 3);
            cancel.MinimumSize = new System.Drawing.Size(75, 23);
            cancel.Name = "cancel";
            cancel.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            cancel.Size = new System.Drawing.Size(75, 29);
            cancel.TabIndex = 1;
            cancel.Text = "Cancel";
            cancel.UseVisualStyleBackColor = true;
            // 
            // clone
            // 
            clone.AutoSize = true;
            clone.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            clone.Location = new System.Drawing.Point(377, 3);
            clone.MinimumSize = new System.Drawing.Size(75, 23);
            clone.Name = "clone";
            clone.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            clone.Size = new System.Drawing.Size(75, 29);
            clone.TabIndex = 0;
            clone.Text = "&Clone";
            clone.UseVisualStyleBackColor = true;
            clone.Click += Clone_Click;
            // 
            // CloneForm
            // 
            AcceptButton = clone;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            AutoSize = true;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            CancelButton = cancel;
            ClientSize = new System.Drawing.Size(560, 230);
            Controls.Add(table);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CloneForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Clone a Repository";
            table.ResumeLayout(false);
            table.PerformLayout();
            buttons.ResumeLayout(false);
            buttons.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Softelvdm.SftDirectoryNET.SftFolderDialog folderDialog;
        private System.Windows.Forms.TableLayoutPanel table;
        private System.Windows.Forms.Label addressLabel;
        private CommitExplorer.Controls.TextField address;
        private System.Windows.Forms.Label parentFolderLabel;
        private CommitExplorer.Controls.TextField parentFolder;
        private System.Windows.Forms.Button browse;
        private System.Windows.Forms.Label folderNameLabel;
        private CommitExplorer.Controls.TextField folderName;
        private System.Windows.Forms.CheckBox withSubmodules;
        private System.Windows.Forms.Label message;
        private CommitExplorer.Controls.FlatProgressBar progress;
        private System.Windows.Forms.FlowLayoutPanel buttons;
        private System.Windows.Forms.Button cancel;
        private System.Windows.Forms.Button clone;
    }
}
