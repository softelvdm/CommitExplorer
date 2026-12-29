namespace CommitExplorer.Views {
    partial class OperationBanner {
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
            table = new System.Windows.Forms.TableLayoutPanel();
            text = new System.Windows.Forms.Label();
            go = new System.Windows.Forms.Button();
            skip = new System.Windows.Forms.Button();
            abort = new System.Windows.Forms.Button();
            table.SuspendLayout();
            SuspendLayout();
            // 
            // table
            // 
            table.AutoSize = true;
            table.ColumnCount = 4;
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            table.Controls.Add(text, 0, 0);
            table.Controls.Add(go, 1, 0);
            table.Controls.Add(skip, 2, 0);
            table.Controls.Add(abort, 3, 0);
            table.Dock = System.Windows.Forms.DockStyle.Top;
            table.Location = new System.Drawing.Point(0, 0);
            table.Name = "table";
            table.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            table.RowCount = 1;
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.Size = new System.Drawing.Size(900, 39);
            table.TabIndex = 0;
            // 
            // text
            // 
            text.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            text.AutoSize = true;
            text.Location = new System.Drawing.Point(9, 12);
            text.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            text.Name = "text";
            text.Size = new System.Drawing.Size(639, 15);
            text.TabIndex = 0;
            text.Text = "Rebase in progress.";
            text.UseMnemonic = false;
            // 
            // go
            // 
            go.AutoSize = true;
            go.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            go.Location = new System.Drawing.Point(654, 7);
            go.MinimumSize = new System.Drawing.Size(75, 23);
            go.Name = "go";
            go.Size = new System.Drawing.Size(75, 25);
            go.TabIndex = 1;
            go.Text = "C&ontinue";
            go.UseVisualStyleBackColor = true;
            go.Click += Go_Click;
            // 
            // skip
            // 
            skip.AutoSize = true;
            skip.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            skip.Location = new System.Drawing.Point(735, 7);
            skip.MinimumSize = new System.Drawing.Size(75, 23);
            skip.Name = "skip";
            skip.Size = new System.Drawing.Size(75, 25);
            skip.TabIndex = 2;
            skip.Text = "S&kip";
            skip.UseVisualStyleBackColor = true;
            skip.Click += Skip_Click;
            // 
            // abort
            // 
            abort.AutoSize = true;
            abort.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            abort.Location = new System.Drawing.Point(816, 7);
            abort.MinimumSize = new System.Drawing.Size(75, 23);
            abort.Name = "abort";
            abort.Size = new System.Drawing.Size(75, 25);
            abort.TabIndex = 3;
            abort.Text = "A&bort";
            abort.UseVisualStyleBackColor = true;
            abort.Click += Abort_Click;
            // 
            // OperationBanner
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            AutoSize = true;
            Controls.Add(table);
            Name = "OperationBanner";
            Size = new System.Drawing.Size(900, 39);
            table.ResumeLayout(false);
            table.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel table;
        private System.Windows.Forms.Label text;
        private System.Windows.Forms.Button go;
        private System.Windows.Forms.Button skip;
        private System.Windows.Forms.Button abort;
    }
}
