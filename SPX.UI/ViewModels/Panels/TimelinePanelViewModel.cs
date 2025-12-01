using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace SPX.UI.ViewModels.Panels;

public partial class TimelinePanelViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = "Timeline";

    [ObservableProperty]
    private string _description = "CPU activity over time (sample visualization)";

    public ObservableCollection<TimelinePoint> TimelineData { get; } = new();

    public TimelinePanelViewModel()
    {
        // Sample data - simulating CPU usage over time
        for (int i = 0; i < 100; i++)
        {
            TimelineData.Add(new TimelinePoint 
            { 
                Time = i * 10, 
                Value = 40 + (System.Math.Sin(i * 0.2) * 30) + (System.Math.Sin(i * 0.5) * 20) 
            });
        }
    }
}

public class TimelinePoint
{
    public double Time { get; set; }
    public double Value { get; set; }
}
