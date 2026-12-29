using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CommitExplorer.Controls;
using CommitExplorer.Dialogs;
using CommitExplorer.Git;
using CommitExplorer.Views;
using Softelvdm.SftStyleNET;
using Softelvdm.SftTabsNET;
using DarkModeEnum = Softelvdm.SftStyleNET.Controls.DarkModeEnum;

namespace CommitExplorer {

    // The window with one tab for each open repository.
    internal partial class MainForm : Form {

        // the tabs in the order they were looked at, the current one at the end
        private readonly List<TabClass> visited = new List<TabClass>();

        public MainForm() {
            InitializeComponent();
            Theme.Follow(style);
            SetAppearance(Settings.Current.Appearance);
            ShowCurrent();
        }

        internal SftStyle StyleComponent => style;
        internal SftTabs Repositories => repositories;
        internal StartPage Start => start;
        internal ToolStrip Tools => tools;
        internal string StatusText => summary.Text;
        internal RepositoryView Current => repositories.SelectedTab?.Tag as RepositoryView;
        private IEnumerable<RepositoryView> Views => repositories.Tabs.Cast<TabClass>().Select(t => (RepositoryView)t.Tag);

        // Commands

        private void Open_ButtonClick(object sender, EventArgs e) {
            ChooseRepository();
        }

        private void Open_DropDownOpening(object sender, EventArgs e) {
            FillRecent();
        }

        private void Clone_Click(object sender, EventArgs e) {
            CloneAsync().Forget();
        }

        private void Fetch_Click(object sender, EventArgs e) {
            Current.FetchAsync().Forget();
        }

        private void Pull_Click(object sender, EventArgs e) {
            Current.PullAsync().Forget();
        }

        private void Push_Click(object sender, EventArgs e) {
            Current.PushAsync().Forget();
        }

        private void Push_DropDownOpening(object sender, EventArgs e) {
            forcePushStack.Available = Current?.State != null && Current.MayHaveStack;
        }

        private void ForcePushStack_Click(object sender, EventArgs e) {
            Current.ForcePushStackAsync().Forget();
        }

        private void ForcePush_Click(object sender, EventArgs e) {
            Current.ForcePushAsync().Forget();
        }

        private void Branch_Click(object sender, EventArgs e) {
            Current.CreateBranchAsync().Forget();
        }

        private void Stash_Click(object sender, EventArgs e) {
            Current.CreateStashAsync().Forget();
        }

        private void Refresh_Click(object sender, EventArgs e) {
            Current.RefreshAsync().Forget();
        }

        private void Cancel_Click(object sender, EventArgs e) {
            Current?.CancelNetwork();
        }

        private void About_Click(object sender, EventArgs e) {
            ShowAbout();
        }

        internal void ShowAbout() {
            using AboutForm form = new AboutForm();
            form.ShowDialog(this);
        }

        internal ToolStripDropDownItem Appearances => appearance;

        private void Appearance_DropDownOpening(object sender, EventArgs e) {
            likeWindows.Checked = Settings.Current.Appearance == Appearance.Windows;
            light.Checked = Settings.Current.Appearance == Appearance.Light;
            dark.Checked = Settings.Current.Appearance == Appearance.Dark;
        }

        private void LikeWindows_Click(object sender, EventArgs e) {
            SetAppearance(Appearance.Windows);
        }

        private void Light_Click(object sender, EventArgs e) {
            SetAppearance(Appearance.Light);
        }

        private void Dark_Click(object sender, EventArgs e) {
            SetAppearance(Appearance.Dark);
        }

        internal void SetAppearance(Appearance chosen) {
            Settings.Current.Appearance = chosen;
            style.DarkMode = chosen == Appearance.Dark ? DarkModeEnum.On : chosen == Appearance.Light ? DarkModeEnum.Off : DarkModeEnum.Auto;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
            switch (keyData) {
                case Keys.Control | Keys.O:
                    ChooseRepository();
                    return true;
                case Keys.F5 when Current != null:
                    Current.RefreshAsync().Forget();
                    return true;
                case Keys.Control | Keys.W when Current != null:
                    Close(repositories.SelectedTab);
                    return true;
                case Keys.Control | Keys.B when Current != null && Current.State != null:
                    Current.CreateBranchAsync().Forget();
                    return true;
                case Keys.Control | Keys.F when Current != null:
                    Current.ShowHistory();
                    Current.History.FocusSearch();
                    return true;
                case Keys.Control | Keys.D1 when Current != null:
                    Current.ShowHistory();
                    Current.FocusPage();
                    return true;
                case Keys.Control | Keys.D2 when Current != null:
                    Current.ShowChanges();
                    Current.FocusPage();
                    return true;
                case Keys.Control | Keys.D3 when Current != null:
                    Current.ShowStatisticsPage();
                    Current.FocusPage();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Repositories

        private void Start_OpenClicked(object sender, EventArgs e) {
            ChooseRepository();
        }

        private void Start_CloneClicked(object sender, EventArgs e) {
            CloneAsync().Forget();
        }

        private void Start_RecentClicked(object sender, string folder) {
            OpenAsync(folder).Forget();
        }

        private void Repositories_Switched(object sender, TabSwitchedEventArgs e) {
            ShowCurrent();
            ReadCurrent();
        }

        private void Repositories_TabCloseButtonClicked(object sender, TabEventArgs e) {
            Close(e.Tab);
        }

        private void ChooseRepository() {
            string near = Current?.Repository.Folder ?? Settings.Current.RecentRepositories.FirstOrDefault();
            folderDialog.SelectedPath = near != null && Directory.Exists(near) ? near : "";
            if (folderDialog.ShowDialog(this) == DialogResult.OK)
                OpenAsync(folderDialog.SelectedPath).Forget();
        }

        internal async Task CloneAsync() {
            string folder = Settings.Current.CloneFolder;
            if (!Directory.Exists(folder))
                folder = Path.GetDirectoryName(Settings.Current.RecentRepositories.FirstOrDefault());
            using CloneForm form = new CloneForm { ParentFolder = folder ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) };
            if (form.Ask(this) != DialogResult.OK)
                return;
            await OpenAsync(form.Folder);
            if (form.SubmoduleProblem != null)
                Prompts.Error(this, "The submodules couldn't be cloned", form.SubmoduleProblem);
        }

        private void FillRecent() {
            open.DropDownItems.Clear();
            foreach (string folder in Settings.Current.RecentRepositories)
                open.DropDownItems.Add(folder.Replace("&", "&&"), null, (s, e) => OpenAsync(folder).Forget());
            if (open.DropDownItems.Count == 0)
                open.DropDownItems.Add(noRecent);
        }

        internal async Task<RepositoryView> OpenAsync(string folder) {
            Repository repository;
            UseWaitCursor = true;
            try {
                repository = await Repository.OpenAsync(folder);
            } catch (Exception e) when (e is GitException || e is IOException) {
                Prompts.Error(this, "The repository couldn't be opened", e.Message);
                return null;
            } finally {
                UseWaitCursor = false;
            }
            TabClass tab = repositories.Tabs.Cast<TabClass>().FirstOrDefault(t => string.Equals(((RepositoryView)t.Tag).Repository.Folder, repository.Folder, StringComparison.OrdinalIgnoreCase));
            if (tab == null)
                tab = Add(repository);
            repositories.SelectedTab = tab;
            Settings.Current.AddRecent(repository.Folder);
            ShowCurrent();
            Current.FocusPage();
            await ((RepositoryView)tab.Tag).RefreshAsync();
            return (RepositoryView)tab.Tag;
        }

        private TabClass Add(Repository repository) {
            RepositoryView view = new RepositoryView(repository) { Dock = DockStyle.Fill };
            view.StatusChanged += (s, e) => UpdateStatus();
            view.OpenRequested += (s, folder) => OpenAsync(folder).Forget();
            TabClass tab = repositories.Tabs.Add(repository.Name.Replace("&", "&&"));
            tab.ToolTip = repository.Folder;
            tab.Tag = view;
            tab.Page.Controls.Add(view);
            return tab;
        }

        // Goes back to the tab that was open before, such as the one a submodule was opened from; the control would select the first one.
        internal void Close(TabClass tab) {
            visited.Remove(tab);
            bool current = tab == repositories.SelectedTab;
            if (current && visited.Count > 0)
                repositories.SelectedTab = visited[^1];
            RepositoryView view = (RepositoryView)tab.Tag;
            view.Dispose();
            repositories.Tabs.Remove(tab);
            ShowCurrent();
            if (current)
                Current?.FocusPage();
        }

        private void ShowCurrent() {
            bool any = repositories.Tabs.Count > 0;
            if (any) {
                visited.Remove(repositories.SelectedTab);
                visited.Add(repositories.SelectedTab);
            }
            if (!any)
                start.ShowRecent(Settings.Current.RecentRepositories);
            repositories.Visible = any;
            start.Visible = !any;
            UpdateStatus();
        }

        private void UpdateStatus() {
            RepositoryView view = Current;
            bool ready = view != null && view.State != null;
            foreach (ToolStripItem item in new ToolStripItem[] { branch, stash, refresh })
                item.Enabled = ready;
            foreach (ToolStripItem item in new ToolStripItem[] { fetch, pull, push })
                item.Enabled = ready && !view.IsNetworkBusy;
            Text = view == null ? "Commit Explorer" : view.Repository.Name + " - Commit Explorer";
            summary.Text = ready ? DescribeHead(view.State, view.Working) + DescribeSubmodules(view.Submodules) : view == null ? "Ready" : "Loading\u2026";
            activity.Text = view?.Activity ?? "";
            cancel.Visible = view != null && view.IsNetworkBusy;
        }

        private static string DescribeHead(RepositoryState state, WorkingState working) {
            string head = state.HeadHash == null ? (state.HeadBranch ?? "") + ", no commits yet" : state.HeadBranch ?? "HEAD detached at " + state.HeadHash.Substring(0, 8);
            if (state.CurrentBranch is Reference current && BranchTree.Distance(current) is string distance && distance.Length > 0)
                head += "  " + distance;
            return head.Replace("&", "&&") + "  \u00b7  " + (working.Files.Count == 0 ? "no changes" : working.Files.Count == 1 ? "1 changed file" : working.Files.Count.ToString("N0") + " changed files");
        }

        private static string DescribeSubmodules(IReadOnlyList<Submodule> submodules) {
            int changed = submodules.Count(s => s.Changed > 0), behind = submodules.Count(s => s.NeedsPull);
            if (changed + behind == 0)
                return "";
            string what = changed == 0 ? RepositoryView.Count(behind, "submodule") + " to pull" : RepositoryView.Count(changed, "submodule") + " changed" + (behind > 0 ? ", " + behind + " to pull" : "");
            return "  \u00b7  " + what;
        }

        protected override void OnActivated(EventArgs e) {
            base.OnActivated(e);
            ReadCurrent();
        }

        // Another program, or the tab of a submodule, may have changed the repository.
        private void ReadCurrent() {
            if (Current != null && Current.State != null && Current.Activity.Length == 0)
                Current.RefreshAsync().Forget();
        }

        // The window

        protected override async void OnLoad(EventArgs e) {
            base.OnLoad(e);
            Settings settings = Settings.Current;
            if (settings.Bounds.Width > 0 && Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(settings.Bounds))) {
                StartPosition = FormStartPosition.Manual;
                Bounds = settings.Bounds;
            }
            if (settings.Maximized)
                WindowState = FormWindowState.Maximized;
            int selected = settings.SelectedRepository;
            foreach (string folder in settings.OpenRepositories.Where(Directory.Exists).ToList())
                await OpenAsync(folder);
            if (selected >= 0 && selected < repositories.Tabs.Count)
                repositories.SelectedIndex = selected;
        }

        protected override void OnFormClosing(FormClosingEventArgs e) {
            base.OnFormClosing(e);
            if (e.Cancel)
                return;
            Settings settings = Settings.Current;
            settings.OpenRepositories = Views.Select(v => v.Repository.Folder).ToList();
            settings.SelectedRepository = repositories.SelectedIndex;
            settings.Bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            settings.Maximized = WindowState == FormWindowState.Maximized;
            Settings.Save();
        }
    }
}
