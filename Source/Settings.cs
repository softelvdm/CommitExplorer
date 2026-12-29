using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CommitExplorer {

    internal enum Appearance { Windows, Light, Dark }

    // What the program remembers for the next start.
    internal sealed class Settings {

        private const int MostRecent = 10;

        internal static Settings Current { get; private set; } = new Settings();

        // null keeps the settings in memory, for automated tests
        internal static string FilePath { get; set; }

        public List<string> OpenRepositories { get; set; } = new List<string>();
        public List<string> RecentRepositories { get; set; } = new List<string>();
        public int SelectedRepository { get; set; }
        // where the last clone went
        public string CloneFolder { get; set; } = "";
        public Appearance Appearance { get; set; } = Appearance.Windows;
        public bool SideBySide { get; set; }
        public Rectangle Bounds { get; set; }
        public bool Maximized { get; set; }

        internal static void Load() {
            FilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Softelvdm", "Commit Explorer", "settings.json");
            Read();
        }

        internal static void Read() {
            try {
                if (File.Exists(FilePath))
                    Current = JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new Settings();
            } catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is JsonException) {
                Current = new Settings();
            }
        }

        internal static void Save() {
            if (FilePath == null)
                return;
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, new JsonSerializerOptions { WriteIndented = true }));
            } catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) {
                // the program works without its settings
            }
        }

        internal static void Reset() {
            Current = new Settings();
        }

        internal void AddRecent(string folder) {
            RecentRepositories.RemoveAll(r => string.Equals(r, folder, StringComparison.OrdinalIgnoreCase));
            RecentRepositories.Insert(0, folder);
            if (RecentRepositories.Count > MostRecent)
                RecentRepositories = RecentRepositories.Take(MostRecent).ToList();
        }
    }
}
