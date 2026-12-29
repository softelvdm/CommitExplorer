namespace CommitExplorer.Dialogs {
    partial class InputForm {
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
            table = new System.Windows.Forms.TableLayoutPanel();
            prompt = new System.Windows.Forms.Label();
            input = new CommitExplorer.Controls.TextField();
            problem = new System.Windows.Forms.Label();
            detailsPrompt = new System.Windows.Forms.Label();
            details = new CommitExplorer.Controls.TextField();
            option = new System.Windows.Forms.CheckBox();
            buttons = new System.Windows.Forms.FlowLayoutPanel();
            cancel = new System.Windows.Forms.Button();
            accept = new System.Windows.Forms.Button();
            table.SuspendLayout();
            buttons.SuspendLayout();
            SuspendLayout();
            // 
            // table
            // 
            table.AutoSize = true;
            table.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            table.ColumnCount = 1;
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 380F));
            table.Controls.Add(prompt, 0, 0);
            table.Controls.Add(input, 0, 1);
            table.Controls.Add(problem, 0, 2);
            table.Controls.Add(detailsPrompt, 0, 3);
            table.Controls.Add(details, 0, 4);
            table.Controls.Add(option, 0, 5);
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
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.Size = new System.Drawing.Size(404, 283);
            table.TabIndex = 0;
            // 
            // prompt
            // 
            prompt.AutoSize = true;
            prompt.Location = new System.Drawing.Point(15, 15);
            prompt.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            prompt.Name = "prompt";
            prompt.Size = new System.Drawing.Size(39, 15);
            prompt.TabIndex = 0;
            prompt.Text = "Name";
            // 
            // input
            // 
            input.Dock = System.Windows.Forms.DockStyle.Fill;
            input.Location = new System.Drawing.Point(15, 39);
            input.Name = "input";
            input.Size = new System.Drawing.Size(374, 26);
            input.TabIndex = 1;
            input.TextChanged += Input_TextChanged;
            // 
            // problem
            // 
            problem.AutoSize = true;
            problem.Location = new System.Drawing.Point(15, 74);
            problem.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            problem.Name = "problem";
            problem.Size = new System.Drawing.Size(10, 15);
            problem.TabIndex = 2;
            problem.Text = " ";
            // 
            // detailsPrompt
            // 
            detailsPrompt.AutoSize = true;
            detailsPrompt.Location = new System.Drawing.Point(15, 95);
            detailsPrompt.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            detailsPrompt.Name = "detailsPrompt";
            detailsPrompt.Size = new System.Drawing.Size(42, 15);
            detailsPrompt.TabIndex = 3;
            detailsPrompt.Text = "Details";
            // 
            // details
            // 
            details.Dock = System.Windows.Forms.DockStyle.Fill;
            details.Location = new System.Drawing.Point(15, 119);
            details.Multiline = true;
            details.Name = "details";
            details.Size = new System.Drawing.Size(374, 72);
            details.TabIndex = 4;
            // 
            // option
            // 
            option.AutoSize = true;
            option.Location = new System.Drawing.Point(15, 202);
            option.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            option.Name = "option";
            option.Size = new System.Drawing.Size(63, 19);
            option.TabIndex = 5;
            option.Text = "&Option";
            option.UseVisualStyleBackColor = true;
            // 
            // buttons
            // 
            buttons.AutoSize = true;
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(accept);
            buttons.Dock = System.Windows.Forms.DockStyle.Fill;
            buttons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            buttons.Location = new System.Drawing.Point(12, 236);
            buttons.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            buttons.Name = "buttons";
            buttons.Size = new System.Drawing.Size(380, 35);
            buttons.TabIndex = 6;
            // 
            // cancel
            // 
            cancel.AutoSize = true;
            cancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            cancel.Location = new System.Drawing.Point(302, 3);
            cancel.MinimumSize = new System.Drawing.Size(75, 23);
            cancel.Name = "cancel";
            cancel.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            cancel.Size = new System.Drawing.Size(75, 29);
            cancel.TabIndex = 0;
            cancel.Text = "Cancel";
            cancel.UseVisualStyleBackColor = true;
            // 
            // accept
            // 
            accept.AutoSize = true;
            accept.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            accept.Location = new System.Drawing.Point(221, 3);
            accept.MinimumSize = new System.Drawing.Size(75, 23);
            accept.Name = "accept";
            accept.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            accept.Size = new System.Drawing.Size(75, 29);
            accept.TabIndex = 1;
            accept.Text = "OK";
            accept.UseVisualStyleBackColor = true;
            accept.Click += Accept_Click;
            // 
            // InputForm
            // 
            AcceptButton = accept;
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            AutoSize = true;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            CancelButton = cancel;
            ClientSize = new System.Drawing.Size(404, 181);
            Controls.Add(table);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "InputForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Name";
            table.ResumeLayout(false);
            table.PerformLayout();
            buttons.ResumeLayout(false);
            buttons.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel table;
        private System.Windows.Forms.Label prompt;
        private CommitExplorer.Controls.TextField input;
        private System.Windows.Forms.Label problem;
        private System.Windows.Forms.Label detailsPrompt;
        private CommitExplorer.Controls.TextField details;
        private System.Windows.Forms.CheckBox option;
        private System.Windows.Forms.FlowLayoutPanel buttons;
        private System.Windows.Forms.Button cancel;
        private System.Windows.Forms.Button accept;
    }
}
