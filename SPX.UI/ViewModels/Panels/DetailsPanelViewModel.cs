using CommunityToolkit.Mvvm.ComponentModel;

namespace SPX.UI.ViewModels.Panels;

public partial class DetailsPanelViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = "Details";

    [ObservableProperty]
    private string _selectedItem = "myapp.exe";

    [ObservableProperty]
    private int _totalSamples = 65430;

    [ObservableProperty]
    private int _exclusiveSamples = 15234;

    [ObservableProperty]
    private string _filePath = @"C:\Program Files\MyApp\myapp.exe";
}
