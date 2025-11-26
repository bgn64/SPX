using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SPX.Core;
using SPX.Core.Models;
using SPX.UI.Services;
using SPX.UI.ViewModels;
using System.Collections.ObjectModel;

namespace SPX.UI
{
    public partial class ProcessSelectionViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;
        private readonly IEtlFileFactory _etlFileFactory;

        [ObservableProperty]
        private string _filePath = string.Empty;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private ProcessViewModel? _selectedProcess;

        [ObservableProperty]
        private ObservableCollection<ProcessViewModel> _processes = new();

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        [ObservableProperty]
        private int _loadProgress;

        public ProcessSelectionViewModel(INavigationService navigationService, IEtlFileFactory etlFileFactory)
        {
            _navigationService = navigationService;
            _etlFileFactory = etlFileFactory;
        }

        public async Task InitializeAsync(string filePath)
        {
            FilePath = filePath;
            await LoadProcessesAsync();
        }

        private async Task LoadProcessesAsync()
        {
            try
            {
                IsLoading = true;
                Processes.Clear();

                var progress = new Progress<LoadProgress>(p =>
                {
                    var progressViewModel = LoadProgressViewModel.FromModel(p);
                    StatusMessage = progressViewModel.ProgressMessage;
                    LoadProgress = progressViewModel.PercentComplete;
                });

                // Use factory to create IEtlFile instance
                var etlFile = _etlFileFactory.Create(FilePath);
                var etlProcesses = await etlFile.LoadProcessesAsync(progress);

                // Transform Core models to ViewModels
                foreach (var coreProcess in etlProcesses.Processes)
                {
                    Processes.Add(ProcessViewModel.FromModel(coreProcess));
                }

                StatusMessage = $"Loaded {Processes.Count} processes";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error loading processes: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task OpenProcessAsync()
        {
            if (SelectedProcess != null)
            {
                await _navigationService.NavigateToAnalysisAsync(FilePath, SelectedProcess);
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            _navigationService.NavigateTo<LauncherViewModel>();
        }
    }
}
