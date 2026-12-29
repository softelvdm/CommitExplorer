using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CommitExplorer.Git {

    internal sealed class GitException : Exception {
        internal GitException(string message) : base(message) { }
    }

    internal sealed class GitResult {
        internal int ExitCode { get; init; }
        internal byte[] Output { get; init; }
        internal string Error { get; init; }

        internal bool Succeeded => ExitCode == 0;
        internal string Text => Encoding.UTF8.GetString(Output);
        internal string Line => Text.TrimEnd('\r', '\n');
        internal string Message => string.IsNullOrWhiteSpace(Error) ? Text.Trim() : Error.Trim();
    }

    // Runs git.exe, so that credentials, hooks, signing, LFS and the user's configuration work as on the command line.
    internal sealed class GitRunner {

        // Settings of the user that would change the output this program reads.
        private static readonly string[] fixedSettings = {
            "-c", "color.ui=false", "-c", "core.quotePath=false", "-c", "log.showSignature=false", "-c", "core.pager=cat",
            "-c", "diff.noprefix=false", "-c", "diff.mnemonicPrefix=false", "-c", "diff.external=", "-c", "advice.detachedHead=false", "-c", "advice.pushUpdateRejected=false",
        };
        // Set while Git runs a hook. They would send every command to that repository.
        private static readonly string[] inheritedVariables = { "GIT_DIR", "GIT_WORK_TREE", "GIT_INDEX_FILE", "GIT_PREFIX", "GIT_OBJECT_DIRECTORY", "GIT_COMMON_DIR", "GIT_NAMESPACE" };

        internal static string Executable { get; } = FindExecutable();

        internal string Folder { get; }

        internal GitRunner(string folder) {
            Folder = folder;
        }

        private static string FindExecutable() {
            foreach (string folder in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)) {
                string file = Path.Combine(folder.Trim('"'), "git.exe");
                if (File.Exists(file))
                    return file;
            }
            foreach (Environment.SpecialFolder programs in new[] { Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86 }) {
                string file = Path.Combine(Environment.GetFolderPath(programs), "Git", "cmd", "git.exe");
                if (File.Exists(file))
                    return file;
            }
            return null;
        }

        // such as 2.53.0.windows.1
        internal static async Task<string> ReadVersionAsync() {
            return (await new GitRunner(Environment.SystemDirectory).RunAsync("version").ConfigureAwait(false)).Line.Replace("git version ", "");
        }

        internal Task<GitResult> RunAsync(params string[] arguments) {
            return RunAsync(arguments, null, null, CancellationToken.None);
        }

        internal async Task<GitResult> RunAsync(IEnumerable<string> arguments, byte[] input, IProgress<string> progress, CancellationToken cancel) {
            if (Executable == null)
                throw new GitException("Git isn't installed. Install Git for Windows, then try again.");
            ProcessStartInfo start = new ProcessStartInfo(Executable) {
                WorkingDirectory = Folder,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardErrorEncoding = Encoding.UTF8,
            };
            foreach (string setting in fixedSettings)
                start.ArgumentList.Add(setting);
            foreach (string argument in arguments)
                start.ArgumentList.Add(argument);
            foreach (string variable in inheritedVariables)
                start.Environment.Remove(variable);
            // without a console there is nobody to answer a prompt, and the credential manager shows its own window
            start.Environment["GIT_TERMINAL_PROMPT"] = "0";
            start.Environment["GIT_EDITOR"] = "true";
            start.Environment["GIT_MERGE_AUTOEDIT"] = "no";

            using Process process = new Process { StartInfo = start };
            try {
                process.Start();
            } catch (Win32Exception e) {
                throw new GitException("Git couldn't be started: " + e.Message);
            }
            using CancellationTokenRegistration registration = cancel.Register(() => Stop(process));
            using MemoryStream output = new MemoryStream();
            Task reading = process.StandardOutput.BaseStream.CopyToAsync(output, CancellationToken.None);
            Task<string> errors = ReadMessagesAsync(process.StandardError, progress);
            await WriteInputAsync(process, input).ConfigureAwait(false);
            await Task.WhenAll(reading, errors, process.WaitForExitAsync(CancellationToken.None)).ConfigureAwait(false);
            cancel.ThrowIfCancellationRequested();
            return new GitResult { ExitCode = process.ExitCode, Output = output.ToArray(), Error = errors.Result };
        }

        private static async Task WriteInputAsync(Process process, byte[] input) {
            try {
                if (input != null)
                    await process.StandardInput.BaseStream.WriteAsync(input).ConfigureAwait(false);
                process.StandardInput.Close();
            } catch (IOException) {
                // Git ended without reading all of its input. Its exit code and message say why
            }
        }

        private static void Stop(Process process) {
            try {
                process.Kill(true);
            } catch (InvalidOperationException) {
                // it has ended already
            } catch (Win32Exception) {
                // it is ending
            }
        }

        // A line that ends with a carriage return alone is a progress line that the next one replaces, so it isn't part of the message.
        private static async Task<string> ReadMessagesAsync(StreamReader reader, IProgress<string> progress) {
            StringBuilder message = new StringBuilder();
            StringBuilder line = new StringBuilder();
            char[] buffer = new char[1024];
            bool returned = false;
            int count;
            while ((count = await reader.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false)) > 0) {
                for (int i = 0; i < count; ++i) {
                    char c = buffer[i];
                    if (c == '\n') {
                        message.Append(line).Append('\n');
                        Report(line, progress);
                        line.Clear();
                        returned = false;
                    } else if (c == '\r') {
                        Report(line, progress);
                        returned = true;
                    } else {
                        if (returned) {
                            line.Clear();
                            returned = false;
                        }
                        line.Append(c);
                    }
                }
            }
            message.Append(line);
            return message.ToString();
        }

        private static void Report(StringBuilder line, IProgress<string> progress) {
            if (progress != null && line.Length > 0)
                progress.Report(line.ToString().Trim());
        }
    }
}
