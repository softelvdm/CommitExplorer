# Commit Explorer

A Git client for Windows, written in C# for **.NET 10** with the **Softel vdm controls for Windows Forms**. It is a sample: a complete application, with all of its source code, that shows what the controls can do together and how they are used in a real program. The controls themselves also work with the .NET Framework, 4.7 or later.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/history-dark.png">
  <img alt="The history of a repository: branches, remotes, stashes and submodules on the left, the commit graph, and the changes of the selected commit" src="images/history-light.png">
</picture>

Seven products work together in it:

| Product | What it does in Commit Explorer |
| --- | --- |
| [SftTree/NET 3.0](https://softelvdm.com/Store/Product-Detail/Name/SftTree%20NET%203%200?ProductId=3119) | The commit graph and history, the tree of branches, tags, stashes and submodules, the lists of files, and the diffs, in one column or side by side |
| [SftTabs/NET 3.0](https://softelvdm.com/Store/Product-Detail/Name/SftTabs%20NET%203%200?ProductId=3133) | A tab with a close button for every open repository, and the pages History, Changes and Statistics |
| [SftChart/NET 3.0](https://softelvdm.com/Store/Product-Detail/Name/SftChart%20NET%203%200?ProductId=3145) | The statistics: commits per month, by author and by day of the week, and a calendar of the last year |
| [SftBox/NET 3.0](https://softelvdm.com/Store/Product-Detail/Name/SftBox%20NET%203%200?ProductId=3138) | The combo box that filters the history by author |
| [SftDate/NET 3.0](https://softelvdm.com/Store/Product-Detail/Name/SftDate%20NET%203%200?ProductId=3137) | The date field that filters the history by a range of dates |
| [SftDirectory/NET 3.0](https://softelvdm.com/Store/Product-Detail/Name/SftDirectory%20NET%203%200?ProductId=3144) | The dialogs that choose the folder of a repository |
| [SftStyle/NET 3.0](https://softelvdm.com/Store/Product-Detail/Name/SftStyle%20NET%203%200?ProductId=3142) | Dark mode and high contrast for the whole application, and the message and task dialogs |

## Download

The finished program is on the [Releases page](https://github.com/softelvdm/CommitExplorer/releases/latest) as a ZIP file, signed by Softel vdm. Extract it into a folder and start `CommitExplorer.exe`. It needs no license or trial of the controls and doesn't expire. The computer needs:

- 64-bit Windows 10 or later
- The [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64)
- [Git for Windows](https://git-scm.com/download/win) 2.38 or later

## Features

### History

- The commit graph with the labels of branches, remote branches and tags
- Search by description, author or hash, and filters by author and by date
- The message, files and differences of every commit, with the changed words marked
- Histories with tens of thousands of commits
- Create a branch or tag at any commit, switch to it, cherry-pick or revert it, and rebase or reset the current branch to it

### Changes

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/changes-dark.png">
  <img alt="The changed files with check boxes, a commit message, and the difference of the selected file" src="images/changes-light.png">
</picture>

- Stage and unstage files or single changes in a file with check boxes
- Discard files, changes or selected lines (files go to the Recycle Bin first)
- Differences in one column or side by side
- Commit, and amend the last commit
- Stash changes, and apply or delete stashes
- The program notices changes that other programs make and shows them by itself

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/sidebyside-dark.png">
  <img alt="The same file side by side, the old version on the left and the new one on the right" src="images/sidebyside-light.png">
</picture>

### Branches, remotes and submodules

- Clone a repository, with its submodules, and cancel at any time
- Fetch, pull with a merge or a rebase, push, and force push only while the remote branch is where you last saw it
- Create, rename, merge, rebase and delete branches, and push, create and delete tags, on the remote as well
- Stacked branches: rebase a whole stack at once, and force push all of its branches together
- Submodules in their folders, with their changes and the commits to push and pull. They open in tabs of their own, a push takes them along, and a pull brings them up to date
- A banner continues, skips or aborts a merge, rebase, cherry-pick or revert that stopped at a conflict

Before anything that is hard to take back, the program says what will happen, how many commits would be lost, and how to undo it.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/stack-dark.png">
  <img alt="A task dialog that asks whether to rebase a whole stack of branches or only the current one" src="images/stack-light.png">
</picture>

### Statistics

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="images/statistics-dark.png">
  <img alt="Four charts: commits per month, by author, by day of the week, and per day in the last year" src="images/statistics-light.png">
</picture>

### Everywhere

- Dark and light mode, chosen in the program or following Windows, and Windows High Contrast
- Sharp on every monitor, also when the window moves to one with another scaling (Per-Monitor V2)
- Shortcuts and access keys for the commands, and names and roles for screen readers through UI Automation

| Keys | |
| --- | --- |
| Ctrl+O | Open a repository |
| Ctrl+W | Close its tab |
| Ctrl+1, Ctrl+2, Ctrl+3 | History, Changes, Statistics |
| Ctrl+F | Search the history |
| Ctrl+B | Create a branch at the selected commit |
| F5 | Read the repository again |
| Space | Stage or unstage the selected files or change |
| Ctrl+Enter | Commit, from the commit message |
| Delete | Discard the selected files or lines, or delete the selected branch, tag or stash |
| F2 | Rename the selected branch |

## Building Commit Explorer

You need:

- 64-bit Windows 10 or later
- Visual Studio 2026, or the .NET 10 SDK
- [Git for Windows](https://git-scm.com/download/win) 2.38 or later. The program runs the installed `git.exe`, so your credentials, hooks and settings work as on the command line
- The seven products in the table above. The free trials from the product pages work and run for 30 days

Then:

1. Install the seven products. Each Setup installs a NuGet package and registers the folder it is in as a package source, so nothing else has to be set up.
2. Open `CommitExplorer.sln` in Visual Studio and run it, or run `dotnet run --project Source` in the folder of this repository.

The forms in this repository hold the license information of a sample, so the program you build runs only on computers where the products are installed. When you design the forms of your own application with licensed products, the designer adds your license to them, and the application runs on any computer, royalty-free.

## Finding your way in the code

All windows and pages are forms and user controls of Visual Studio's Windows Forms designer, so you can open them there and use the smart tags and property dialogs of the controls.

| Folder | Contents |
| --- | --- |
| `Source/Views` | The pages: history, branches, changes, differences, statistics |
| `Source/Controls` | Parts that draw into the cells of the tree, the colors of light and dark mode, and small helpers |
| `Source/Dialogs` | Cloning, entering a name, the task dialogs and the About box |
| `Source/Git` | Runs `git.exe`, reads what it says and calculates the lanes of the graph. It has no user interface |

Some places to start:

- `GraphPart` in [Source/Controls/Parts.cs](Source/Controls/Parts.cs) draws the commit graph into the cells of a SftTree/NET column. `LabelPart` and `CodePart` in the same file draw the branch labels and the lines of code.
- [Source/Views/DiffView.cs](Source/Views/DiffView.cs) fills the two trees that show a difference, one of them with the split view of SftTree/NET.
- [Source/Views/StatisticsPage.cs](Source/Views/StatisticsPage.cs) turns the commits into the data of the four charts.
- [Source/Controls/Theme.cs](Source/Controls/Theme.cs) has the colors the program draws with and follows the `SftStyle` component when the mode changes.

## What it isn't

Commit Explorer is a sample, not a finished Git client. Conflicts are solved in another program, for example Visual Studio, and there is no view for pull requests or issues.

## AI coding assistants

GitHub Copilot, Claude Code and other assistants that support remote MCP servers can search and read the documentation of the controls through `https://softelvdm.com/mcp` after you sign in once with a softelvdm.com account. The documentation is also published as [llms.txt](https://softelvdm.com/llms.txt) and online at [softelvdm.com/Documentation](https://softelvdm.com/Documentation).

## License

The source code in this repository is available under the [MIT License](LICENSE), so you can copy it into your own applications. The controls themselves are commercial software, licensed under the [Softel vdm License Agreement](https://softelvdm.com/Purchase/License%20Agreement).
