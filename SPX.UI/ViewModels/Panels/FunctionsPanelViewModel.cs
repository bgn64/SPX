using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace SPX.UI.ViewModels.Panels;

public partial class FunctionsPanelViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = "Functions";

    [ObservableProperty]
    private string _filterText = string.Empty;

    public ObservableCollection<FunctionItem> Functions { get; } = new();

    public FunctionsPanelViewModel()
    {
        // Sample data
        Functions.Add(new FunctionItem { Name = "ProcessFrame", Samples = 12456, Percentage = 19.0 });
        Functions.Add(new FunctionItem { Name = "RenderScene", Samples = 9234, Percentage = 14.1 });
        Functions.Add(new FunctionItem { Name = "UpdateGameLogic", Samples = 8120, Percentage = 12.4 });
        Functions.Add(new FunctionItem { Name = "WindowProc", Samples = 6890, Percentage = 10.5 });
        Functions.Add(new FunctionItem { Name = "ParseInput", Samples = 5234, Percentage = 8.0 });
        Functions.Add(new FunctionItem { Name = "DrawMesh", Samples = 4567, Percentage = 7.0 });
        Functions.Add(new FunctionItem { Name = "LoadTexture", Samples = 3456, Percentage = 5.3 });
    }
}

public class FunctionItem
{
    public string Name { get; set; } = string.Empty;
    public int Samples { get; set; }
    public double Percentage { get; set; }
}
