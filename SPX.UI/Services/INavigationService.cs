using CommunityToolkit.Mvvm.ComponentModel;
using SPX.UI.ViewModels;

namespace SPX.UI.Services
{
    public interface INavigationService
    {
        void NavigateTo<TViewModel>() where TViewModel : ObservableObject;
        Task NavigateToProcessSelectionAsync(string filePath);
        Task NavigateToAnalysisAsync(string filePath, ProcessViewModel process);
    }
}