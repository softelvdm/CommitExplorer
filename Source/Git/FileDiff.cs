using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace CommitExplorer.Git {

    internal enum LineKind { Context, Added, Deleted }

    internal sealed class DiffLine {
        internal LineKind Kind { get; init; }
        // the bytes of the line as Latin-1 characters, so that a patch made from it is exact whatever the file's encoding is
        internal string Raw { get; init; }
        internal string Text { get; init; }
        // 0 where the line doesn't exist
        internal int OldNumber { get; init; }
        internal int NewNumber { get; init; }
        internal bool NoNewline { get; set; }
        // the part of Text that differs from the line it was changed from or to
        internal int ChangeStart { get; set; }
        internal int ChangeLength { get; set; }
    }

    internal sealed class DiffHunk {
        internal int OldStart { get; init; }
        internal int OldCount { get; init; }
        internal int NewStart { get; init; }
        internal int NewCount { get; init; }
        // the function or section Git found above the hunk
        internal string Section { get; init; }
        internal List<DiffLine> Lines { get; } = new List<DiffLine>();
    }

    internal sealed class FileDiff {
        internal static readonly FileDiff Empty = new FileDiff();

        internal List<DiffHunk> Hunks { get; } = new List<DiffHunk>();
        internal bool IsBinary { get; private set; }
        // Whether a hunk of the file can be staged on its own. A file that is added, deleted or in conflict is staged as a whole.
        internal bool HasSeparateHunks { get; private set; } = true;
        internal int Added => Hunks.Sum(h => h.Lines.Count(l => l.Kind == LineKind.Added));
        internal int Deleted => Hunks.Sum(h => h.Lines.Count(l => l.Kind == LineKind.Deleted));

        private const int TabSize = 4;
        private const int LongestLine = 2000;
        private static readonly Regex hunkHeader = new Regex(@"^@@ -(\d+)(?:,(\d+))? \+(\d+)(?:,(\d+))? @@ ?(.*)$", RegexOptions.Compiled);
        private static readonly UTF8Encoding strictUtf8 = new UTF8Encoding(false, true);

        private byte[] output = Array.Empty<byte>();
        private string oldName;
        private string newName;

        internal bool IsSameAs(FileDiff other) => output.AsSpan().SequenceEqual(other.output);

        internal static FileDiff Parse(byte[] output, bool wholeFile = false) {
            FileDiff diff = new FileDiff { output = output };
            if (wholeFile)
                diff.HasSeparateHunks = false;
            string[] lines = Encoding.Latin1.GetString(output).Split('\n');
            int count = lines.Length > 0 && lines[lines.Length - 1].Length == 0 ? lines.Length - 1 : lines.Length;
            int i = 0;
            for (; i < count && !lines[i].StartsWith("@@ ", StringComparison.Ordinal); ++i)
                diff.ReadHeaderLine(lines[i]);
            while (i < count) {
                Match match = hunkHeader.Match(lines[i]);
                if (!match.Success)
                    break;
                DiffHunk hunk = new DiffHunk {
                    OldStart = Number(match.Groups[1], 0), OldCount = Number(match.Groups[2], 1),
                    NewStart = Number(match.Groups[3], 0), NewCount = Number(match.Groups[4], 1),
                    Section = Decode(match.Groups[5].Value),
                };
                i = ReadHunk(hunk, lines, i + 1, count);
                MarkChanges(hunk);
                diff.Hunks.Add(hunk);
            }
            return diff;
        }

        private static int Number(Group group, int missing) {
            return group.Success ? int.Parse(group.Value, CultureInfo.InvariantCulture) : missing;
        }

        private void ReadHeaderLine(string line) {
            if (line.StartsWith("--- ", StringComparison.Ordinal))
                oldName = line.Substring(4);
            else if (line.StartsWith("+++ ", StringComparison.Ordinal))
                newName = line.Substring(4);
            else if (line.StartsWith("new file mode ", StringComparison.Ordinal) || line.StartsWith("deleted file mode ", StringComparison.Ordinal))
                HasSeparateHunks = false;
            else if (line.StartsWith("Binary files ", StringComparison.Ordinal) || line == "GIT binary patch")
                IsBinary = true;
        }

        private static int ReadHunk(DiffHunk hunk, string[] lines, int i, int count) {
            int oldNumber = hunk.OldStart;
            int newNumber = hunk.NewStart;
            int oldLeft = hunk.OldCount;
            int newLeft = hunk.NewCount;
            for (; i < count; ++i) {
                string line = lines[i];
                char mark = line.Length > 0 ? line[0] : ' ';
                if (mark == '\\') {
                    if (hunk.Lines.Count > 0)
                        hunk.Lines[hunk.Lines.Count - 1].NoNewline = true;
                    continue;
                }
                if (oldLeft <= 0 && newLeft <= 0)
                    break;
                string raw = line.Length > 0 ? line.Substring(1) : "";
                LineKind kind = mark == '+' ? LineKind.Added : mark == '-' ? LineKind.Deleted : LineKind.Context;
                hunk.Lines.Add(new DiffLine {
                    Kind = kind, Raw = raw, Text = Display(raw),
                    OldNumber = kind == LineKind.Added ? 0 : oldNumber, NewNumber = kind == LineKind.Deleted ? 0 : newNumber,
                });
                if (kind != LineKind.Added) {
                    ++oldNumber;
                    --oldLeft;
                }
                if (kind != LineKind.Deleted) {
                    ++newNumber;
                    --newLeft;
                }
            }
            return i;
        }

        private static string Decode(string raw) {
            byte[] bytes = Encoding.Latin1.GetBytes(raw);
            try {
                return strictUtf8.GetString(bytes);
            } catch (DecoderFallbackException) {
                return raw;
            }
        }

        private static string Display(string raw) {
            string text = Decode(raw.EndsWith('\r') ? raw.Substring(0, raw.Length - 1) : raw);
            if (text.Length > LongestLine)
                text = text.Substring(0, LongestLine) + "\u2026";
            if (!text.Any(char.IsControl))
                return text;
            StringBuilder shown = new StringBuilder();
            foreach (char c in text) {
                if (c == '\t')
                    shown.Append(' ', TabSize - shown.Length % TabSize);
                else if (c < ' ')
                    shown.Append((char)('\u2400' + c));
                else
                    shown.Append(c);
            }
            return shown.ToString();
        }

        private static int EndOf(List<DiffLine> lines, int start, LineKind kind) {
            while (start < lines.Count && lines[start].Kind == kind)
                ++start;
            return start;
        }

        // Pairs each deleted line with the added line in the same place and marks the part in the middle that differs.
        private static void MarkChanges(DiffHunk hunk) {
            List<DiffLine> lines = hunk.Lines;
            for (int i = 0; i < lines.Count;) {
                if (lines[i].Kind != LineKind.Deleted) {
                    ++i;
                    continue;
                }
                int added = EndOf(lines, i, LineKind.Deleted);
                int end = EndOf(lines, added, LineKind.Added);
                for (int k = 0; k < Math.Min(added - i, end - added); ++k)
                    MarkChange(lines[i + k], lines[added + k]);
                i = end;
            }
        }

        private static void MarkChange(DiffLine deleted, DiffLine added) {
            string a = deleted.Text;
            string b = added.Text;
            int shortest = Math.Min(a.Length, b.Length);
            int start = 0;
            while (start < shortest && a[start] == b[start])
                ++start;
            int end = 0;
            while (end < shortest - start && a[a.Length - 1 - end] == b[b.Length - 1 - end])
                ++end;
            if (start > 0 && char.IsHighSurrogate(a[start - 1]))
                --start;
            if (end > 0 && char.IsLowSurrogate(a[a.Length - end]))
                --end;
            // lines with little in common aren't an edit of each other
            int common = a.AsSpan(0, start).Trim().Length + a.AsSpan(a.Length - end).Trim().Length;
            if (common * 3 < Math.Max(a.Trim().Length, b.Trim().Length))
                return;
            deleted.ChangeStart = added.ChangeStart = start;
            deleted.ChangeLength = a.Length - start - end;
            added.ChangeLength = b.Length - start - end;
        }

        // Returns the patch that takes the chosen lines back when it is applied to the new version of the file in reverse.
        internal byte[] MakePatch(IEnumerable<DiffLine> chosen) {
            HashSet<DiffLine> lines = chosen.Where(l => l.Kind != LineKind.Context).ToHashSet();
            return MakePatch(Hunks.Where(h => h.Lines.Any(lines.Contains)).Select(h => PartOf(h, lines)), true);
        }

        // The added lines that aren't chosen stay in the file and are context, the deleted ones are left out. A deleted line comes back in the
        // place of the added line it was paired with, together with the chosen ones below it.
        private static DiffHunk PartOf(DiffHunk hunk, HashSet<DiffLine> chosen) {
            List<DiffLine> all = hunk.Lines;
            List<DiffLine> part = new List<DiffLine>();
            for (int i = 0; i < all.Count;) {
                if (all[i].Kind == LineKind.Context) {
                    part.Add(all[i++]);
                    continue;
                }
                int added = EndOf(all, i, LineKind.Deleted);
                int end = EndOf(all, added, LineKind.Added);
                for (int k = 0; k < Math.Max(added - i, end - added); ++k) {
                    bool first = i + k < added && (k == 0 || !chosen.Contains(all[i + k - 1]));
                    for (int d = i + k; first && d < added && chosen.Contains(all[d]); ++d)
                        part.Add(all[d]);
                    if (added + k < end) {
                        DiffLine line = all[added + k];
                        part.Add(chosen.Contains(line) ? line : Copy(line, LineKind.Context, line.Raw, line.NoNewline));
                    }
                }
                i = end;
            }
            EndLines(part, all.Any(l => !l.NoNewline && l.Raw.EndsWith('\r')) ? "\r" : "");
            DiffHunk result = new DiffHunk {
                OldStart = hunk.OldStart, OldCount = part.Count(l => l.Kind != LineKind.Added),
                NewStart = hunk.NewStart, NewCount = hunk.NewCount,
            };
            result.Lines.AddRange(part);
            return result;
        }

        // A line without a line end that isn't the last one any more gets one when the chosen lines are back.
        private static void EndLines(List<DiffLine> part, string carriageReturn) {
            int last = part.FindLastIndex(l => l.Kind != LineKind.Added);
            for (int i = last - 1; i >= 0; --i) {
                DiffLine line = part[i];
                if (!line.NoNewline || line.Kind == LineKind.Added)
                    continue;
                part[i] = Copy(line, LineKind.Deleted, line.Raw + carriageReturn, false);
                if (line.Kind == LineKind.Context)
                    part.Insert(i + 1, Copy(line, LineKind.Added, line.Raw, true));
            }
        }

        private static DiffLine Copy(DiffLine line, LineKind kind, string raw, bool noNewline) {
            return new DiffLine { Kind = kind, Raw = raw, NoNewline = noNewline };
        }

        // A reversed patch is applied to the new version of the file, the other to the old one, so the other side's position follows
        // from the side the patch meets and from the hunks above.
        internal byte[] MakePatch(IEnumerable<DiffHunk> hunks, bool reversed) {
            string name = newName.TrimEnd('\t');
            string oldSide = name.StartsWith("\"b/", StringComparison.Ordinal) ? "\"a/" + name.Substring(3) : "a/" + name.Substring(2);
            string end = newName.EndsWith('\t') ? "\t\n" : "\n";
            StringBuilder patch = new StringBuilder();
            patch.Append("diff --git ").Append(oldSide).Append(' ').Append(name).Append('\n');
            patch.Append("--- ").Append(oldSide).Append(end).Append("+++ ").Append(name).Append(end);
            int shift = 0;
            foreach (DiffHunk hunk in hunks) {
                int oldStart = reversed ? StartOfOtherSide(hunk.NewStart, hunk.NewCount, hunk.OldCount) + shift : hunk.OldStart;
                int newStart = reversed ? hunk.NewStart : StartOfOtherSide(hunk.OldStart, hunk.OldCount, hunk.NewCount) + shift;
                shift += reversed ? hunk.OldCount - hunk.NewCount : hunk.NewCount - hunk.OldCount;
                patch.Append(CultureInfo.InvariantCulture, $"@@ -{oldStart},{hunk.OldCount} +{newStart},{hunk.NewCount} @@\n");
                foreach (DiffLine line in hunk.Lines) {
                    patch.Append(line.Kind == LineKind.Added ? '+' : line.Kind == LineKind.Deleted ? '-' : ' ').Append(line.Raw).Append('\n');
                    if (line.NoNewline)
                        patch.Append("\\ No newline at end of file\n");
                }
            }
            return Encoding.Latin1.GetBytes(patch.ToString());
        }

        // A side without lines is numbered by the line above it.
        private static int StartOfOtherSide(int start, int count, int otherCount) {
            int first = count == 0 ? start + 1 : start;
            return otherCount == 0 ? first - 1 : first;
        }
    }
}
