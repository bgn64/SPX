using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SPX.UI.Services;
using System;
using System.Collections.ObjectModel;

namespace SPX.UI
{
    public partial class LauncherViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;
        private readonly IFileDialogService _fileDialogService;
        private readonly IRecentFilesService _recentFilesService;

        [ObservableProperty]
        private ObservableCollection<RecentFileInfo> _recentFiles = new();

        public LauncherViewModel(INavigationService navigationService, IFileDialogService fileDialogService, IRecentFilesService recentFilesService)
        {
            _navigationService = navigationService;
            _fileDialogService = fileDialogService;
            _recentFilesService = recentFilesService;
            LoadRecentFiles();
        }

        private void LoadRecentFiles()
        {
            RecentFiles.Clear();
            var recentFiles = _recentFilesService.GetRecentFiles();
            foreach (var file in recentFiles)
            {
                RecentFiles.Add(file);
            }
        }

        [RelayCommand]
        private async Task BrowseForFileAsync()
        {
            var filePath = _fileDialogService.OpenFileDialog("ETL Files (*.etl)|*.etl|All Files (*.*)|*.*", "Select ETL File");
            if (!string.IsNullOrEmpty(filePath))
            {
                await OpenFileAsync(filePath);
            }
        }

        [RelayCommand]
        private async Task OpenRecentFileAsync(RecentFileInfo fileInfo)
        {
            if (fileInfo != null)
            {
                await OpenFileAsync(fileInfo.FilePath);
            }
        }

        public async Task OpenFileAsync(string filePath)
        {
            // Add to recent files
            _recentFilesService.AddRecentFile(filePath);
            
            // Refresh the recent files list
            LoadRecentFiles();
            
            // Navigate to process selection view with the selected file
            await _navigationService.NavigateToProcessSelectionAsync(filePath);
        }
    }

    public class RecentFileInfo
    {
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime LastOpened { get; set; }

        public string DisplayPath
        {
            get
            {
                // Show directory path without filename
                return System.IO.Path.GetDirectoryName(FilePath) ?? string.Empty;
            }
        }

        public string TimeAgo
        {
            get
            {
                var timeSpan = DateTime.Now - LastOpened;
                if (timeSpan.TotalHours < 1)
                    return "Just now";
                if (timeSpan.TotalHours < 24)
                    return $"{(int)timeSpan.TotalHours} hours ago";
                if (timeSpan.TotalDays < 7)
                    return $"{(int)timeSpan.TotalDays} days ago";
                return LastOpened.ToShortDateString();
            }
        }
    }
}
