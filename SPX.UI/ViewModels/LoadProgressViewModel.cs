using CommunityToolkit.Mvvm.ComponentModel;
using SPX.Core.Models;

namespace SPX.UI.ViewModels;

/// <summary>
/// View model representing ETL file loading progress.
/// Wraps the Core model and provides UI-specific formatting.
/// </summary>
public partial class LoadProgressViewModel : ObservableObject
{
    [ObservableProperty]
    private string _currentPhase = string.Empty;

    [ObservableProperty]
    private int _percentComplete;

    [ObservableProperty]
    private long _itemsProcessed;

    [ObservableProperty]
    private long? _totalItems;

    /// <summary>
    /// Progress message suitable for display in UI.
    /// </summary>
    public string ProgressMessage
    {
        get
        {
            if (TotalItems.HasValue && TotalItems.Value > 0)
            {
                return $"{CurrentPhase} ({ItemsProcessed:N0} / {TotalItems.Value:N0})";
            }
            else if (ItemsProcessed > 0)
            {
                return $"{CurrentPhase} ({ItemsProcessed:N0} items)";
            }
            else
            {
                return CurrentPhase;
            }
        }
    }

    /// <summary>
    /// Creates a LoadProgressViewModel from a Core LoadProgress model.
    /// </summary>
    public static LoadProgressViewModel FromModel(LoadProgress model)
    {
        return new LoadProgressViewModel
        {
            CurrentPhase = model.CurrentPhase,
            PercentComplete = model.PercentComplete,
            ItemsProcessed = model.ItemsProcessed,
            TotalItems = model.TotalItems
        };
    }
}
