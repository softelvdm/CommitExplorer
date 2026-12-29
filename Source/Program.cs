using System;
using System.Windows.Forms;

namespace CommitExplorer {

    internal static class Program {

        [STAThread]
        private static void Main(string[] args) {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Settings.Load();
            foreach (string folder in args) {
                if (!Settings.Current.OpenRepositories.Contains(folder))
                    Settings.Current.OpenRepositories.Add(folder);
                Settings.Current.SelectedRepository = Settings.Current.OpenRepositories.IndexOf(folder);
            }
            Application.Run(new MainForm());
        }
    }
}
