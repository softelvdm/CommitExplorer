namespace CommitExplorer.Views {
    partial class StatisticsPage {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StatisticsPage));
            table = new System.Windows.Forms.TableLayoutPanel();
            summary = new System.Windows.Forms.Label();
            overTime = new Softelvdm.SftChartNET.SftChart();
            authors = new Softelvdm.SftChartNET.SftChart();
            weekdays = new Softelvdm.SftChartNET.SftChart();
            activity = new Softelvdm.SftChartNET.SftChart();
            table.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)overTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)authors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)weekdays).BeginInit();
            ((System.ComponentModel.ISupportInitialize)activity).BeginInit();
            SuspendLayout();
            // 
            // table
            // 
            table.ColumnCount = 2;
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            table.Controls.Add(summary, 0, 0);
            table.Controls.Add(overTime, 0, 1);
            table.Controls.Add(authors, 0, 2);
            table.Controls.Add(weekdays, 1, 2);
            table.Controls.Add(activity, 0, 3);
            table.Dock = System.Windows.Forms.DockStyle.Fill;
            table.Location = new System.Drawing.Point(0, 0);
            table.Name = "table";
            table.Padding = new System.Windows.Forms.Padding(4);
            table.RowCount = 4;
            table.RowStyles.Add(new System.Windows.Forms.RowStyle());
            table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            table.Size = new System.Drawing.Size(1000, 700);
            table.TabIndex = 0;
            // 
            // summary
            // 
            summary.AutoSize = true;
            table.SetColumnSpan(summary, 2);
            summary.Location = new System.Drawing.Point(4, 4);
            summary.Margin = new System.Windows.Forms.Padding(0);
            summary.Name = "summary";
            summary.Padding = new System.Windows.Forms.Padding(4, 4, 8, 8);
            summary.Size = new System.Drawing.Size(12, 27);
            summary.TabIndex = 0;
            summary.UseMnemonic = false;
            // 
            // overTime
            // 
            overTime.AccessibleName = "Commits over time";
            overTime.BorderStyle = System.Windows.Forms.BorderStyle.None;
            table.SetColumnSpan(overTime, 2);
            overTime.Contents = (Softelvdm.SftChartNET.ContentsClass)resources.GetObject("overTime.Contents");
            overTime.Dock = System.Windows.Forms.DockStyle.Fill;
            overTime.HighContrastMode = Softelvdm.SftChartNET.Controls.HighContrastModeEnum.Auto;
            overTime.Location = new System.Drawing.Point(7, 34);
            overTime.Name = "overTime";
            overTime.Size = new System.Drawing.Size(986, 215);
            overTime.TabIndex = 1;
            // 
            // authors
            // 
            authors.AccessibleName = "Commits by author";
            authors.BorderStyle = System.Windows.Forms.BorderStyle.None;
            authors.Contents = (Softelvdm.SftChartNET.ContentsClass)resources.GetObject("authors.Contents");
            authors.Dock = System.Windows.Forms.DockStyle.Fill;
            authors.HighContrastMode = Softelvdm.SftChartNET.Controls.HighContrastModeEnum.Auto;
            authors.Location = new System.Drawing.Point(7, 255);
            authors.Name = "authors";
            authors.Size = new System.Drawing.Size(490, 215);
            authors.TabIndex = 2;
            // 
            // weekdays
            // 
            weekdays.AccessibleName = "Commits by day of the week";
            weekdays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            weekdays.Contents = (Softelvdm.SftChartNET.ContentsClass)resources.GetObject("weekdays.Contents");
            weekdays.Dock = System.Windows.Forms.DockStyle.Fill;
            weekdays.HighContrastMode = Softelvdm.SftChartNET.Controls.HighContrastModeEnum.Auto;
            weekdays.Location = new System.Drawing.Point(503, 255);
            weekdays.Name = "weekdays";
            weekdays.Size = new System.Drawing.Size(490, 215);
            weekdays.TabIndex = 3;
            // 
            // activity
            // 
            activity.AccessibleName = "Commits per day in the last year";
            activity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            table.SetColumnSpan(activity, 2);
            activity.Contents = (Softelvdm.SftChartNET.ContentsClass)resources.GetObject("activity.Contents");
            activity.Dock = System.Windows.Forms.DockStyle.Fill;
            activity.HighContrastMode = Softelvdm.SftChartNET.Controls.HighContrastModeEnum.Auto;
            activity.Location = new System.Drawing.Point(7, 476);
            activity.Name = "activity";
            activity.Size = new System.Drawing.Size(986, 217);
            activity.TabIndex = 4;
            // 
            // StatisticsPage
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            Controls.Add(table);
            Name = "StatisticsPage";
            Size = new System.Drawing.Size(1000, 700);
            table.ResumeLayout(false);
            table.PerformLayout();
            ((System.Configuration.IPersistComponentSettings)overTime).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)overTime).EndInit();
            ((System.Configuration.IPersistComponentSettings)authors).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)authors).EndInit();
            ((System.Configuration.IPersistComponentSettings)weekdays).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)weekdays).EndInit();
            ((System.Configuration.IPersistComponentSettings)activity).LoadComponentSettings();
            ((System.ComponentModel.ISupportInitialize)activity).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel table;
        private Softelvdm.SftChartNET.SftChart overTime;
        private Softelvdm.SftChartNET.SftChart authors;
        private Softelvdm.SftChartNET.SftChart weekdays;
        private Softelvdm.SftChartNET.SftChart activity;
        private System.Windows.Forms.Label summary;
    }
}
