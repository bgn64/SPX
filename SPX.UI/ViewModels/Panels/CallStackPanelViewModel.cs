using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace SPX.UI.ViewModels.Panels;

public partial class CallStackPanelViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = "Call Stack";

    public ObservableCollection<CallStackItem> CallStack { get; } = new();

    public CallStackPanelViewModel()
    {
        // Sample data - hot path
        CallStack.Add(new CallStackItem { FunctionName = "ProcessFrame", Level = 0, Percentage = 45.2 });
        CallStack.Add(new CallStackItem { FunctionName = "RenderScene", Level = 1, Percentage = 35.8 });
        CallStack.Add(new CallStackItem { FunctionName = "DrawMesh", Level = 2, Percentage = 28.4 });
        CallStack.Add(new CallStackItem { FunctionName = "glDrawElements", Level = 3, Percentage = 25.1 });
    }
}

public class CallStackItem
{
    public string FunctionName { get; set; } = string.Empty;
    public int Level { get; set; }
    public double Percentage { get; set; }
}
