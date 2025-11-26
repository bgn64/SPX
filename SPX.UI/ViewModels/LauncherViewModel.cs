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

        [ObservableProperty]
        private ObservableCollection<RecentFileInfo> _recentFiles = new();

        public LauncherViewModel(INavigationService navigationService, IFileDialogService fileDialogService)
        {
            _navigationService = navigationService;
            _fileDialogService = fileDialogService;
            LoadRecentFiles();
        }

        private void LoadRecentFiles()
        {
            // TODO: Load from settings/registry
            // For now, populate with mock data
            RecentFiles.Clear();
            RecentFiles.Add(new RecentFileInfo 
            { 
                FileName = "trace_001.etl", 
                FilePath = @"C:\Traces\trace_001.etl", 
                LastOpened = DateTime.Now.AddHours(-2) 
            });
            RecentFiles.Add(new RecentFileInfo 
            { 
                FileName = "performance.etl", 
                FilePath = @"D:\Data\performance.etl", 
                LastOpened = DateTime.Now.AddDays(-1) 
            });
            RecentFiles.Add(new RecentFileInfo 
            { 
                FileName = "app_trace.etl", 
                FilePath = @"C:\Work\app_trace.etl", 
                LastOpened = DateTime.Now.AddDays(-3) 
            });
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
