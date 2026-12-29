using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;
using CommitExplorer.Controls;
using CommitExplorer.Git;
using Softelvdm.SftTreeNET;
using SftBox = Softelvdm.SftBoxNET.SftBox;
using SftChart = Softelvdm.SftChartNET.SftChart;
using SftDate = Softelvdm.SftDateNET.SftDate;
using SftFolderDialog = Softelvdm.SftDirectoryNET.SftFolderDialog;
using SftStyle = Softelvdm.SftStyleNET.SftStyle;
using SftTabs = Softelvdm.SftTabsNET.SftTabs;

namespace CommitExplorer.Dialogs {

    // Names the program and the controls it is made with, whose list is designed, and the versions it runs with.
    internal partial class AboutForm : Form {

        private const string Website = "https://softelvdm.com";

        private static readonly Dictionary<string, (Type Control, int ProductId)> products = new Dictionary<string, (Type, int)> {
            ["SftTree/NET"] = (typeof(SftTree), 3119), ["SftTabs/NET"] = (typeof(SftTabs), 3133), ["SftChart/NET"] = (typeof(SftChart), 3145), ["SftBox/NET"] = (typeof(SftBox), 3138),
            ["SftDate/NET"] = (typeof(SftDate), 3137), ["SftDirectory/NET"] = (typeof(SftFolderDialog), 3144), ["SftStyle/NET"] = (typeof(SftStyle), 3142),
        };

        public AboutForm() {
            InitializeComponent();
            ActiveControl = close;
            Theme.ColorSelection(controls);
            Theme.ColorLink(website);
            ColorTexts(null, EventArgs.Empty);
            Theme.Changed += ColorTexts;
            Disposed += (s, e) => Theme.Changed -= ColorTexts;
            version.Text = "Version " + Application.ProductVersion;
            foreach (ItemClass item in controls.ItemCollection) {
                string name = item.Cells[0].Text;
                item.TagObject = name;
                item.Cells[0].Parts.Clear();
                item.Cells[0].Parts.Add(new LinkPart(controls, name));
                item.Cells[1].Text = VersionOf(products[name].Control);
            }
        }

        // Opens a page in the browser; an automated test can note its address instead.
        internal static Action<string> Browse { get; set; } = address => Process.Start(new ProcessStartInfo(address) { UseShellExecute = true })?.Dispose();

        internal SftTree List => controls;
        internal string Runtime => runtime.Text;

        private void ColorTexts(object sender, EventArgs e) {
            version.ForeColor = runtime.ForeColor = copyright.ForeColor = Theme.SubtleText;
        }

        // such as 3.0.4 for 3.0.4.0
        private static string VersionOf(Type type) {
            Version version = new Version(type.Assembly.GetCustomAttribute<AssemblyFileVersionAttribute>().Version);
            return version.ToString(3);
        }

        internal static string AddressOf(string product) {
            return Website + "/Store/Product-Detail/Name/" + product.Replace("/NET", "%20NET%203%200") + "?ProductId=" + products[product].ProductId;
        }

        protected override async void OnLoad(EventArgs e) {
            base.OnLoad(e);
            string git;
            try {
                git = "Git " + await GitRunner.ReadVersionAsync();
            } catch (GitException) {
                git = "Git isn't installed";
            }
            if (!IsDisposed)
                runtime.Text = git + "  \u00b7  .NET " + Environment.Version;
        }

        private void Controls_ItemClick(object sender, ItemClickEventArgs e) {
            if (e.Part is LinkPart)
                Open(AddressOf((string)e.Item.TagObject));
        }

        // otherwise Enter closes the dialog
        private void Controls_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e) {
            if (e.KeyData == Keys.Enter)
                e.IsInputKey = true;
        }

        private void Controls_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyData == Keys.Enter && controls.FocusItem?.TagObject is string product) {
                e.SuppressKeyPress = true;
                Open(AddressOf(product));
            }
        }

        private void Website_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) {
            Open(Website);
        }

        private void Open(string address) {
            try {
                Browse(address);
            } catch (Win32Exception e) {
                Prompts.Error(this, "The page couldn't be opened", address + "\n\n" + e.Message);
            }
        }
    }
}
