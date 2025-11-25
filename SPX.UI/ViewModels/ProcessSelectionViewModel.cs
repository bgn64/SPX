using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SPX.UI.Services;
using System.Collections.ObjectModel;

namespace SPX.UI
{
    public partial class ProcessSelectionViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private string _filePath = string.Empty;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private ProcessInfo? _selectedProcess;

        [ObservableProperty]
        private ObservableCollection<ProcessInfo> _processes = new();

        public ProcessSelectionViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        public void Initialize(string filePath)
        {
            FilePath = filePath;
            LoadProcesses();
        }

        private void LoadProcesses()
        {
            // TODO: Implement actual ETL scanning logic
            // For now, populate with mock data
            Processes.Clear();
            Processes.Add(new ProcessInfo { Name = "myapp.exe", Pid = 4532, SampleCount = 125430, SamplePercentage = 45.2 });
            Processes.Add(new ProcessInfo { Name = "chrome.exe", Pid = 2156, SampleCount = 85234, SamplePercentage = 30.7 });
            Processes.Add(new ProcessInfo { Name = "explorer.exe", Pid = 1024, SampleCount = 42156, SamplePercentage = 15.2 });
            Processes.Add(new ProcessInfo { Name = "svchost.exe", Pid = 892, SampleCount = 15234, SamplePercentage = 5.5 });
            Processes.Add(new ProcessInfo { Name = "System", Pid = 4, SampleCount = 9456, SamplePercentage = 3.4 });
        }

        [RelayCommand]
        private void OpenProcess()
        {
            if (SelectedProcess != null)
            {
                _navigationService.NavigateToAnalysis(FilePath, SelectedProcess);
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            _navigationService.NavigateTo<LauncherViewModel>();
        }
    }

    public class ProcessInfo
    {
        public string Name { get; set; } = string.Empty;
        public int Pid { get; set; }
        public int SampleCount { get; set; }
        public double SamplePercentage { get; set; }
    }
}
