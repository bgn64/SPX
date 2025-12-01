using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SPX.Core;
using SPX.Core.Models;
using SPX.UI.Services;
using SPX.UI.ViewModels;
using SPX.UI.ViewModels.Panels;
using System.Collections.ObjectModel;

namespace SPX.UI
{
    public partial class AnalysisViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;
        private readonly IEtlFileFactory _etlFileFactory;

        // Panel ViewModels
        public ModulesPanelViewModel ModulesPanel { get; }
        public FunctionsPanelViewModel FunctionsPanel { get; }
        public CallStackPanelViewModel CallStackPanel { get; }
        public DetailsPanelViewModel DetailsPanel { get; }
        public InstructionsPanelViewModel InstructionsPanel { get; }
        public TimelinePanelViewModel TimelinePanel { get; }

        [ObservableProperty]
        private string _filePath = string.Empty;

        [ObservableProperty]
        private ProcessViewModel? _selectedProcess;

        [ObservableProperty]
        private string _breadcrumb = string.Empty;

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        [ObservableProperty]
        private ProcessAnalysisViewModel? _analysisData;

        public AnalysisViewModel(
            INavigationService navigationService, 
            IEtlFileFactory etlFileFactory,
            ModulesPanelViewModel modulesPanel,
            FunctionsPanelViewModel functionsPanel,
            CallStackPanelViewModel callStackPanel,
            DetailsPanelViewModel detailsPanel,
            InstructionsPanelViewModel instructionsPanel,
            TimelinePanelViewModel timelinePanel)
        {
            _navigationService = navigationService;
            _etlFileFactory = etlFileFactory;

            ModulesPanel = modulesPanel;
            FunctionsPanel = functionsPanel;
            CallStackPanel = callStackPanel;
            DetailsPanel = detailsPanel;
            InstructionsPanel = instructionsPanel;
            TimelinePanel = timelinePanel;
        }

        public async Task InitializeAsync(string filePath, ProcessViewModel process)
        {
            FilePath = filePath;
            SelectedProcess = process;
            UpdateBreadcrumb();
            
            await LoadAnalysisDataAsync();
        }

        private async Task LoadAnalysisDataAsync()
        {
            if (SelectedProcess == null) return;

            try
            {
                IsLoading = true;

                var progress = new Progress<LoadProgress>(p =>
                {
                    var progressViewModel = LoadProgressViewModel.FromModel(p);
                    StatusMessage = progressViewModel.ProgressMessage;
                });

                // Use factory to create IEtlFile instance
                var etlFile = _etlFileFactory.Create(FilePath);
                var coreAnalysis = await etlFile.LoadProcessAnalysisAsync(
                    SelectedProcess.ProcessId, 
                    progress);

                // Transform Core model to ViewModel
                AnalysisData = ProcessAnalysisViewModel.FromModel(coreAnalysis);

                StatusMessage = "Analysis loaded successfully";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error loading analysis: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void UpdateBreadcrumb()
        {
            var fileName = System.IO.Path.GetFileName(FilePath);
            Breadcrumb = $"📂 {fileName}  >  {SelectedProcess?.Name} (PID: {SelectedProcess?.ProcessId})";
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
