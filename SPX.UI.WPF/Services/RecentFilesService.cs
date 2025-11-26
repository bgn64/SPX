using SPX.UI;
using SPX.UI.Services;
using System.Collections.Specialized;
using System.IO;

namespace SPX.UI.WPF.Services
{
    public class RecentFilesService : IRecentFilesService
    {
        private const int MaxRecentFiles = 10;

        public List<RecentFileInfo> GetRecentFiles()
        {
            var recentFiles = new List<RecentFileInfo>();
            
            if (Properties.Settings.Default.RecentFiles == null)
            {
                Properties.Settings.Default.RecentFiles = new StringCollection();
                Properties.Settings.Default.Save();
                return recentFiles;
            }

            // Parse the stored strings back into RecentFileInfo objects
            // Format: "FilePath|LastOpened"
            foreach (string? entry in Properties.Settings.Default.RecentFiles)
            {
                if (entry == null) continue;
                
                var parts = entry.Split('|');
                if (parts.Length == 2 && DateTime.TryParse(parts[1], out var lastOpened))
                {
                    recentFiles.Add(new RecentFileInfo
                    {
                        FilePath = parts[0],
                        FileName = Path.GetFileName(parts[0]),
                        LastOpened = lastOpened
                    });
                }
            }

            return recentFiles.OrderByDescending(f => f.LastOpened).ToList();
        }

        public void AddRecentFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                return;

            if (Properties.Settings.Default.RecentFiles == null)
            {
                Properties.Settings.Default.RecentFiles = new StringCollection();
            }

            // Create entry: "FilePath|LastOpened"
            var entry = $"{filePath}|{DateTime.Now:O}";

            // Remove any existing entries for this file
            var toRemove = new List<string>();
            foreach (string? existingEntry in Properties.Settings.Default.RecentFiles)
            {
                if (existingEntry != null && existingEntry.StartsWith(filePath + "|"))
                {
                    toRemove.Add(existingEntry);
                }
            }
            foreach (var item in toRemove)
            {
                Properties.Settings.Default.RecentFiles.Remove(item);
            }

            // Add the new entry at the beginning
            Properties.Settings.Default.RecentFiles.Insert(0, entry);

            // Trim to max count
            while (Properties.Settings.Default.RecentFiles.Count > MaxRecentFiles)
            {
                Properties.Settings.Default.RecentFiles.RemoveAt(Properties.Settings.Default.RecentFiles.Count - 1);
            }

            Properties.Settings.Default.Save();
        }

        public void ClearRecentFiles()
        {
            if (Properties.Settings.Default.RecentFiles != null)
            {
                Properties.Settings.Default.RecentFiles.Clear();
                Properties.Settings.Default.Save();
            }
        }
    }
}
