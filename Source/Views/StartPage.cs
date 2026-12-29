using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using CommitExplorer.Controls;

namespace CommitExplorer.Views {

    // What the window shows while no repository is open.
    internal partial class StartPage : ScaledView {

        public event EventHandler OpenClicked;
        public event EventHandler CloneClicked;
        public event EventHandler<string> RecentClicked;

        public StartPage() {
            InitializeComponent();
        }

        internal void ShowRecent(IReadOnlyList<string> folders) {
            recent.SuspendLayout();
            while (recent.Controls.Count > 0)
                recent.Controls[0].Dispose();
            foreach (string folder in folders) {
                LinkLabel link = new LinkLabel { Text = Path.GetFileName(folder) + "   " + folder, AutoSize = true, UseMnemonic = false, Margin = new Padding(3, 3, 3, 3) };
                link.LinkArea = new LinkArea(0, Path.GetFileName(folder).Length);
                Theme.ColorLink(link);
                link.LinkClicked += (s, e) => RecentClicked?.Invoke(this, folder);
                recent.Controls.Add(link);
            }
            recentTitle.Visible = folders.Count > 0;
            recent.ResumeLayout();
        }

        private void Open_Click(object sender, EventArgs e) {
            OpenClicked?.Invoke(this, EventArgs.Empty);
        }

        private void Clone_Click(object sender, EventArgs e) {
            CloneClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
