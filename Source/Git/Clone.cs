using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace CommitExplorer.Git {

    internal sealed partial class Repository {

        // what Git reports about its progress, which says nothing about an error
        private static readonly Regex progressLine = new Regex(@"^(Cloning into |Submodule '|remote: (Enumerating|Counting|Compressing|Total) |.*, done\.$)", RegexOptions.Compiled);

        // The folder must be empty or not exist. Returns why the submodules couldn't be fetched, or null.
        internal static async Task<string> CloneAsync(string address, string folder, bool withSubmodules, IProgress<string> progress, CancellationToken cancel) {
            bool existed = Directory.Exists(folder);
            try {
                GitRunner anywhere = new GitRunner(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
                GitResult clone = await anywhere.RunAsync(new[] { "clone", "--progress", "--", address, folder }, null, progress, cancel).ConfigureAwait(false);
                if (!clone.Succeeded)
                    throw new GitException(ReasonOf(clone));
                if (!withSubmodules || !File.Exists(Path.Combine(folder, ".gitmodules")))
                    return null;
                GitResult submodules = await new GitRunner(folder).RunAsync(new[] { "submodule", "update", "--init", "--recursive", "--progress" }, null, progress, cancel).ConfigureAwait(false);
                return submodules.Succeeded ? null : ReasonOf(submodules);
            } catch (OperationCanceledException) {
                await RemoveCloneAsync(folder, existed).ConfigureAwait(false);
                throw;
            }
        }

        private static string ReasonOf(GitResult result) {
            string reason = string.Join("\n", Lines(result.Message).Where(l => !progressLine.IsMatch(l)));
            return reason.Length > 0 ? reason : result.Message;
        }

        // Git cleans up when it fails, but not when it is stopped.
        private static async Task RemoveCloneAsync(string folder, bool keepFolder) {
            for (int attempt = 1; Directory.Exists(folder); ++attempt) {
                try {
                    // Git makes its object files read-only
                    foreach (string file in Directory.EnumerateFiles(folder, "*", new EnumerationOptions { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.ReparsePoint }))
                        File.SetAttributes(file, FileAttributes.Normal);
                    if (!keepFolder) {
                        Directory.Delete(folder, true);
                        return;
                    }
                    foreach (string inside in Directory.GetDirectories(folder))
                        Directory.Delete(inside, true);
                    foreach (string file in Directory.GetFiles(folder))
                        File.Delete(file);
                    return;
                } catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) {
                    // the processes Git started may take a moment to end
                    if (attempt == 30)
                        throw new GitException("The incomplete clone in " + folder + " couldn't be removed: " + e.Message);
                    await Task.Delay(100).ConfigureAwait(false);
                }
            }
        }

        // Returns the name Git gives the folder of a clone, such as tools for https://example.com/team/tools.git.
        internal static string NameFromAddress(string address) {
            string path = Regex.Replace(address.Trim(), @"[/\\]+(\.git[/\\]*)?$", "");
            string name = path.Substring(path.LastIndexOfAny(new[] { '/', '\\', ':' }) + 1);
            if (name.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
                name = name.Substring(0, name.Length - 4);
            return string.Concat(name.Split(Path.GetInvalidFileNameChars())).Trim();
        }
    }
}
