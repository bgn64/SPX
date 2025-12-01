using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace SPX.UI.ViewModels.Panels;

public partial class ModulesPanelViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = "Modules";

    public ObservableCollection<ModuleItem> Modules { get; } = new();

    public ModulesPanelViewModel()
    {
        // Sample data
        Modules.Add(new ModuleItem { Name = "myapp.exe", Samples = 65430, Percentage = 52.1 });
        Modules.Add(new ModuleItem { Name = "user32.dll", Samples = 28156, Percentage = 22.4 });
        Modules.Add(new ModuleItem { Name = "ntdll.dll", Samples = 18234, Percentage = 14.5 });
        Modules.Add(new ModuleItem { Name = "kernel32.dll", Samples = 8920, Percentage = 7.1 });
        Modules.Add(new ModuleItem { Name = "msvcrt.dll", Samples = 4690, Percentage = 3.7 });
    }
}

public class ModuleItem
{
    public string Name { get; set; } = string.Empty;
    public int Samples { get; set; }
    public double Percentage { get; set; }
}
