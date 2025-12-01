using CommunityToolkit.Mvvm.ComponentModel;
using SPX.Core;

namespace SPX.UI.ViewModels;

/// <summary>
/// View model representing detailed analysis of a specific process.
/// Wraps the Core analysis model and exposes UI-relevant data.
/// </summary>
public partial class ProcessAnalysisViewModel : ObservableObject
{
    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private int _processId;

    [ObservableProperty]
    private string _processName = string.Empty;

    [ObservableProperty]
    private long _totalSamples;

    /// <summary>
    /// Formatted display string for total samples.
    /// </summary>
    public string TotalSamplesFormatted => TotalSamples.ToString("N0");

    // Future: Add collections for modules, functions, call stacks, etc.
    // [ObservableProperty]
    // private ObservableCollection<ModuleViewModel> _modules = new();

    /// <summary>
    /// Creates a ProcessAnalysisViewModel from a Core IEtlProcessAnalysis model.
    /// </summary>
    public static ProcessAnalysisViewModel FromModel(IEtlProcessAnalysis model)
    {
        return new ProcessAnalysisViewModel
        {
            FilePath = model.FilePath,
            ProcessId = model.ProcessId,
            ProcessName = model.ProcessName,
            TotalSamples = model.TotalSamples
        };
    }
}
