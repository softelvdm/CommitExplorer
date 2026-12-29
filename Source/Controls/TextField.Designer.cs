namespace CommitExplorer.Controls {
    partial class TextField {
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
            box = new System.Windows.Forms.TextBox();
            SuspendLayout();
            // 
            // box
            // 
            box.BorderStyle = System.Windows.Forms.BorderStyle.None;
            box.Location = new System.Drawing.Point(5, 5);
            box.Name = "box";
            box.Size = new System.Drawing.Size(190, 16);
            box.TabIndex = 0;
            box.TextChanged += Box_TextChanged;
            box.GotFocus += Box_FocusChanged;
            box.KeyDown += Box_KeyDown;
            box.LostFocus += Box_FocusChanged;
            // 
            // TextField
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(box);
            Name = "TextField";
            Size = new System.Drawing.Size(200, 26);
            Click += TextField_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox box;
    }
}
