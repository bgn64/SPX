using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SPX.UI.Services;

namespace SPX.UI
{
    public partial class LoadedFileViewModel : ObservableObject
    {
        INavigationService _navigationService;

        public LoadedFileViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        [RelayCommand]
        public void QuitFile()
        {
            _navigationService.NavigateTo<LauncherViewModel>();
        }
    }
}