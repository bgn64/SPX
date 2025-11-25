using CommunityToolkit.Mvvm.ComponentModel;

namespace SPX.UI.Services
{
    public interface INavigationService
    {
        void NavigateTo<TViewModel>() where TViewModel : ObservableObject;
        void NavigateToProcessSelection(string filePath);
        void NavigateToAnalysis(string filePath, ProcessInfo process);
    }
}