using CommunityToolkit.Mvvm.ComponentModel;
using SPX.Core.Models;

namespace SPX.UI.ViewModels;

/// <summary>
/// View model representing a single process from an ETL file.
/// Wraps the Core model and exposes only UI-relevant properties.
/// </summary>
public partial class ProcessViewModel : ObservableObject
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private int _processId;

    [ObservableProperty]
    private long _sampleCount;

    [ObservableProperty]
    private double _percentOfTotal;

    /// <summary>
    /// Formatted display string for sample count with thousand separators.
    /// </summary>
    public string SampleCountFormatted => SampleCount.ToString("N0");

    /// <summary>
    /// Formatted percentage string for display (e.g., "45.2%").
    /// </summary>
    public string PercentFormatted => $"{PercentOfTotal:F1}%";

    /// <summary>
    /// Creates a ProcessViewModel from a Core EtlProcess model.
    /// </summary>
    public static ProcessViewModel FromModel(EtlProcess model)
    {
        return new ProcessViewModel
        {
            Name = model.Name,
            ProcessId = model.Pid,
            SampleCount = model.SampleCount,
            PercentOfTotal = model.PercentOfTotal
        };
    }
}
