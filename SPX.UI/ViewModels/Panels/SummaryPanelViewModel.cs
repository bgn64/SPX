using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SPX.Core;
using SPX.Core.Models;
using System.Collections.ObjectModel;

namespace SPX.UI.ViewModels.Panels;

/// <summary>
/// ViewModel for the Summary panel showing modules and functions with profiling data.
/// </summary>
public partial class SummaryPanelViewModel : ObservableObject
{
    private IEtlProcessAnalysis? _analysis;

    [ObservableProperty]
    private string _title = "Summary";

    [ObservableProperty]
    private string _moduleFilterText = string.Empty;

    [ObservableProperty]
    private string _functionFilterText = string.Empty;

    [ObservableProperty]
    private ModuleItemViewModel? _selectedModule;

    [ObservableProperty]
    private FunctionItemViewModel? _selectedFunction;

    [ObservableProperty]
    private ObservableCollection<ModuleItemViewModel> _modules = new();

    [ObservableProperty]
    private ObservableCollection<FunctionItemViewModel> _functions = new();

    [ObservableProperty]
    private ObservableCollection<FunctionItemViewModel> _filteredFunctions = new();

    public SummaryPanelViewModel()
    {
    }

    partial void OnModuleFilterTextChanged(string value)
    {
        ApplyFilters();
    }

    partial void OnFunctionFilterTextChanged(string value)
    {
        ApplyFilters();
    }

    partial void OnSelectedModuleChanged(ModuleItemViewModel? value)
    {
        // When a module is selected, filter functions to show only those from that module
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        FilteredFunctions.Clear();

        foreach (var function in Functions)
        {
            // Filter by selected module if one is selected
            if (SelectedModule != null)
            {
                if (!function.ModuleName.Equals(SelectedModule.Name, StringComparison.OrdinalIgnoreCase))
                    continue;
            }

            // Filter by search text
            if (!string.IsNullOrWhiteSpace(FunctionFilterText))
            {
                if (!function.Name.Contains(FunctionFilterText, StringComparison.OrdinalIgnoreCase) &&
                    !function.ModuleName.Contains(FunctionFilterText, StringComparison.OrdinalIgnoreCase))
                    continue;
            }

            FilteredFunctions.Add(function);
        }
    }

    /// <summary>
    /// Loads data from an ETL process analysis.
    /// </summary>
    public void LoadAnalysis(IEtlProcessAnalysis analysis)
    {
        _analysis = analysis;

        // Clear existing data
        Modules.Clear();
        Functions.Clear();
        FilteredFunctions.Clear();

        // Load modules
        foreach (var module in analysis.Modules)
        {
            Modules.Add(new ModuleItemViewModel(module));
        }

        // Load functions
        foreach (var function in analysis.Functions)
        {
            var functionVm = new FunctionItemViewModel(function);
            Functions.Add(functionVm);
            FilteredFunctions.Add(functionVm);
        }
    }

    [RelayCommand]
    private void ClearModuleFilter()
    {
        ModuleFilterText = string.Empty;
    }

    [RelayCommand]
    private void ClearFunctionFilter()
    {
        FunctionFilterText = string.Empty;
    }

    [RelayCommand]
    private void ClearModuleSelection()
    {
        SelectedModule = null;
    }
}

/// <summary>
/// ViewModel wrapper for a Module with additional UI properties.
/// </summary>
public partial class ModuleItemViewModel : ObservableObject
{
    public ModuleItemViewModel(Module module)
    {
        Name = module.Name;
        Path = module.Path;
        Samples = module.SampleCount;
        Percentage = module.Percentage;
        InclusiveTime = module.InclusiveTime;
        ExclusiveTime = module.ExclusiveTime;
    }

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _path = string.Empty;

    [ObservableProperty]
    private long _samples;

    [ObservableProperty]
    private double _percentage;

    [ObservableProperty]
    private double _inclusiveTime;

    [ObservableProperty]
    private double _exclusiveTime;

    public string SamplesFormatted => $"{Samples:N0}";
    public string PercentageFormatted => $"{Percentage:F2}%";
    public string InclusiveTimeFormatted => $"{InclusiveTime:F2} ms";
    public string ExclusiveTimeFormatted => $"{ExclusiveTime:F2} ms";
}

/// <summary>
/// ViewModel wrapper for a Function with additional UI properties.
/// </summary>
public partial class FunctionItemViewModel : ObservableObject
{
    public FunctionItemViewModel(Function function)
    {
        Name = function.Name;
        ModuleName = function.ModuleName;
        Samples = function.SampleCount;
        Percentage = function.Percentage;
        InclusiveTime = function.InclusiveTime;
        ExclusiveTime = function.ExclusiveTime;
        SourceFile = function.SourceFile ?? string.Empty;
        SourceLineNumber = function.SourceLineNumber;
    }

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _moduleName = string.Empty;

    [ObservableProperty]
    private long _samples;

    [ObservableProperty]
    private double _percentage;

    [ObservableProperty]
    private double _inclusiveTime;

    [ObservableProperty]
    private double _exclusiveTime;

    [ObservableProperty]
    private string _sourceFile = string.Empty;

    [ObservableProperty]
    private int? _sourceLineNumber;

    public string SamplesFormatted => $"{Samples:N0}";
    public string PercentageFormatted => $"{Percentage:F2}%";
    public string InclusiveTimeFormatted => $"{InclusiveTime:F2} ms";
    public string ExclusiveTimeFormatted => $"{ExclusiveTime:F2} ms";
    public string SourceLocation => SourceLineNumber.HasValue 
        ? $"{System.IO.Path.GetFileName(SourceFile)}:{SourceLineNumber}" 
        : string.Empty;
}
