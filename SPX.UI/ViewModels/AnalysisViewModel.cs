using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SPX.UI.Services;

namespace SPX.UI
{
    public partial class AnalysisViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;

        [ObservableProperty]
        private string _filePath = string.Empty;

        [ObservableProperty]
        private ProcessInfo? _selectedProcess;

        [ObservableProperty]
        private string _breadcrumb = string.Empty;

        public AnalysisViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        public void Initialize(string filePath, ProcessInfo process)
        {
            FilePath = filePath;
            SelectedProcess = process;
            UpdateBreadcrumb();
            
            // TODO: Load ETL data for the selected process
        }

        private void UpdateBreadcrumb()
        {
            var fileName = System.IO.Path.GetFileName(FilePath);
            Breadcrumb = $"📂 {fileName}  >  {SelectedProcess?.Name} (PID: {SelectedProcess?.Pid})";
        }

        [RelayCommand]
        private void OpenFile()
        {
            // Navigate back to launcher to select a new file
            _navigationService.NavigateTo<LauncherViewModel>();
        }

        [RelayCommand]
        private void CloseFile()
        {
            // Navigate back to launcher
            _navigationService.NavigateTo<LauncherViewModel>();
        }
    }
}
