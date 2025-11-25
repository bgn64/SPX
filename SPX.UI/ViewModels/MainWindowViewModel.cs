using CommunityToolkit.Mvvm.ComponentModel;

namespace SPX.UI
{
    public partial class MainWindowViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableObject? _currentViewModel;

        public MainWindowViewModel()
        {
        }
    }
}
