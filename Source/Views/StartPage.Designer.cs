namespace CommitExplorer.Views {
    partial class StartPage {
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
            center = new System.Windows.Forms.TableLayoutPanel();
            table = new System.Windows.Forms.TableLayoutPanel();
            heading = new System.Windows.Forms.FlowLayoutPanel();
            logo = new CommitExplorer.Controls.AppLogo();
            title = new System.Windows.Forms.Label();
            description = new System.Windows.Forms.Label();
            commands = new System.Windows.Forms.FlowLayoutPanel();
            open = new System.Windows.Forms.Button();
            clone = new System.Windows.Forms.Button();
            recentTitle = new System.Windows.Forms.Label();
            recent = new System.Windows.Forms.FlowLayoutPanel();
            center.SuspendLayout();
            table.SuspendLayout();
            heading.SuspendLayout();
            commands.SuspendLayout();
            SuspendLayout();
            // 
            // center
            // 
            center.ColumnCount = 1;
            center.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            center.Controls.Add(table, 0, 0);
            center.Dock = System.Windows.Forms.DockStyle.Fill;
            center.Location = new System.Drawing.Point(0, 0);
            center.Name = "center";
            center.RowCount = 1;
            center.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            center.Size = new System.Drawing.Size(900, 500);
            center.TabIndex = 0;
            // 
            // table
            // 
            table.Anchor = System.Windows.Forms.AnchorStyles.None;
            table.AutoSize = true;
            table.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            table.ColumnCount = 1;
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            table.Controls.Add(heading, 0, 0);
            table.Controls.Add(description, 0, 1);
            table.Controls.Add(commands, 0, 2);
            table.Controls.Add(recentTitle, 0, 3);
            table.Controls.Add(recent, 0, 4);
            table.Location = new System.Drawing.Point(276, 159);
            table.Name = "table";
            table.RowCount = 5;
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.Size = new System.Drawing.Size(347, 181);
            table.TabIndex = 0;
            // 
            // heading
            // 
            heading.AutoSize = true;
            heading.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            heading.Controls.Add(logo);
            heading.Controls.Add(title);
            heading.Location = new System.Drawing.Point(0, 0);
            heading.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            heading.Name = "heading";
            heading.Size = new System.Drawing.Size(275, 48);
            heading.TabIndex = 0;
            heading.WrapContents = false;
            // 
            // logo
            // 
            logo.AccessibleName = "Icon of Commit Explorer";
            logo.AccessibleRole = System.Windows.Forms.AccessibleRole.Graphic;
            logo.Location = new System.Drawing.Point(3, 0);
            logo.Margin = new System.Windows.Forms.Padding(3, 0, 8, 0);
            logo.Name = "logo";
            logo.Size = new System.Drawing.Size(48, 48);
            logo.TabIndex = 0;
            logo.TabStop = false;
            // 
            // title
            // 
            title.Anchor = System.Windows.Forms.AnchorStyles.Left;
            title.AutoSize = true;
            title.Font = new System.Drawing.Font("Segoe UI", 20F);
            title.Location = new System.Drawing.Point(59, 5);
            title.Margin = new System.Windows.Forms.Padding(0);
            title.Name = "title";
            title.Size = new System.Drawing.Size(216, 37);
            title.TabIndex = 0;
            title.Text = "Commit Explorer";
            // 
            // description
            // 
            description.AutoSize = true;
            description.Location = new System.Drawing.Point(3, 56);
            description.Margin = new System.Windows.Forms.Padding(3, 0, 3, 16);
            description.Name = "description";
            description.Size = new System.Drawing.Size(341, 15);
            description.TabIndex = 1;
            description.Text = "View the history, branches and changes of your Git repositories.";
            // 
            // commands
            // 
            commands.AutoSize = true;
            commands.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            commands.Controls.Add(open);
            commands.Controls.Add(clone);
            commands.Location = new System.Drawing.Point(0, 87);
            commands.Margin = new System.Windows.Forms.Padding(0);
            commands.Name = "commands";
            commands.Size = new System.Drawing.Size(308, 43);
            commands.TabIndex = 2;
            commands.WrapContents = false;
            // 
            // open
            // 
            open.AutoSize = true;
            open.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            open.Location = new System.Drawing.Point(3, 3);
            open.MinimumSize = new System.Drawing.Size(75, 23);
            open.Name = "open";
            open.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            open.Size = new System.Drawing.Size(147, 37);
            open.TabIndex = 0;
            open.Text = "&Open a Repository…";
            open.UseVisualStyleBackColor = true;
            open.Click += Open_Click;
            // 
            // clone
            // 
            clone.AutoSize = true;
            clone.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            clone.Location = new System.Drawing.Point(156, 3);
            clone.MinimumSize = new System.Drawing.Size(75, 23);
            clone.Name = "clone";
            clone.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            clone.Size = new System.Drawing.Size(149, 37);
            clone.TabIndex = 1;
            clone.Text = "&Clone a Repository…";
            clone.UseVisualStyleBackColor = true;
            clone.Click += Clone_Click;
            // 
            // recentTitle
            // 
            recentTitle.AutoSize = true;
            recentTitle.Location = new System.Drawing.Point(3, 154);
            recentTitle.Margin = new System.Windows.Forms.Padding(3, 24, 3, 6);
            recentTitle.Name = "recentTitle";
            recentTitle.Size = new System.Drawing.Size(107, 15);
            recentTitle.TabIndex = 3;
            recentTitle.Text = "Recent repositories";
            // 
            // recent
            // 
            recent.AutoSize = true;
            recent.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            recent.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            recent.Location = new System.Drawing.Point(3, 178);
            recent.Name = "recent";
            recent.Size = new System.Drawing.Size(0, 0);
            recent.TabIndex = 4;
            recent.WrapContents = false;
            // 
            // StartPage
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(center);
            Name = "StartPage";
            Size = new System.Drawing.Size(900, 500);
            center.ResumeLayout(false);
            center.PerformLayout();
            table.ResumeLayout(false);
            table.PerformLayout();
            heading.ResumeLayout(false);
            heading.PerformLayout();
            commands.ResumeLayout(false);
            commands.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel center;
        private System.Windows.Forms.TableLayoutPanel table;
        private System.Windows.Forms.FlowLayoutPanel heading;
        private CommitExplorer.Controls.AppLogo logo;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label description;
        private System.Windows.Forms.FlowLayoutPanel commands;
        private System.Windows.Forms.Button open;
        private System.Windows.Forms.Button clone;
        private System.Windows.Forms.Label recentTitle;
        private System.Windows.Forms.FlowLayoutPanel recent;
    }
}
