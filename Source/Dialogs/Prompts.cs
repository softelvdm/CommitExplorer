using System;
using System.Linq;
using System.Windows.Forms;
using Softelvdm.SftStyleNET;

namespace CommitExplorer.Dialogs {

    // Questions and messages in task dialogs, which follow the application's dark mode and high contrast.
    internal static class Prompts {

        // An automated test can answer the dialogs here.
        internal static Func<SftTaskDialogPage, SftTaskDialogButton> Answer { get; set; }

        internal static SftTaskDialogButton Show(IWin32Window owner, SftTaskDialogPage page) {
            page.Caption = "Commit Explorer";
            page.AllowCancel = true;
            page.SizeToContent = true;
            return Answer != null ? Answer(page) : SftTaskDialog.ShowDialog(owner, page, SftTaskDialogStartupLocation.CenterOwner);
        }

        internal static void Error(IWin32Window owner, string heading, string text) {
            SftTaskDialogPage page = new SftTaskDialogPage { Heading = heading, Text = text, Icon = SftTaskDialogIcon.Error };
            page.Buttons.Add(SftTaskDialogButton.Close);
            Show(owner, page);
        }

        internal static void Information(IWin32Window owner, string heading, string text) {
            SftTaskDialogPage page = new SftTaskDialogPage { Heading = heading, Text = text, Icon = SftTaskDialogIcon.Information };
            page.Buttons.Add(SftTaskDialogButton.Close);
            Show(owner, page);
        }

        // Cancel is the default button, so that Enter doesn't start something that can't be taken back.
        internal static bool Confirm(IWin32Window owner, string heading, string text, string action) {
            SftTaskDialogPage page = new SftTaskDialogPage { Heading = heading, Text = text, Icon = SftTaskDialogIcon.Warning };
            SftTaskDialogButton go = new SftTaskDialogButton(action);
            SftTaskDialogButton cancel = SftTaskDialogButton.Cancel;
            page.Buttons.Add(go);
            page.Buttons.Add(cancel);
            page.DefaultButton = cancel;
            return Show(owner, page) == go;
        }

        // Returns the number of the chosen command link, or -1.
        internal static int Choose(IWin32Window owner, string heading, string text, params (string Text, string Description)[] choices) {
            SftTaskDialogPage page = new SftTaskDialogPage { Heading = heading, Text = text };
            SftTaskDialogCommandLinkButton[] links = choices.Select(c => new SftTaskDialogCommandLinkButton(c.Text, c.Description)).ToArray();
            foreach (SftTaskDialogCommandLinkButton link in links)
                page.Buttons.Add(link);
            page.Buttons.Add(SftTaskDialogButton.Cancel);
            return Array.IndexOf(links, Show(owner, page));
        }
    }
}
