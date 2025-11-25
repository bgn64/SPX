using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

namespace SPX.UI.Services;

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void NavigateTo<TViewModel>() where TViewModel : ObservableObject
    {
        var mainWindowViewModel = _serviceProvider.GetRequiredService<MainWindowViewModel>();
        var viewModel = _serviceProvider.GetRequiredService<TViewModel>();
        mainWindowViewModel.CurrentViewModel = viewModel;
    }

    public void NavigateToProcessSelection(string filePath)
    {
        var mainWindowViewModel = _serviceProvider.GetRequiredService<MainWindowViewModel>();
        var viewModel = _serviceProvider.GetRequiredService<ProcessSelectionViewModel>();
        viewModel.Initialize(filePath);
        mainWindowViewModel.CurrentViewModel = viewModel;
    }

    public void NavigateToAnalysis(string filePath, ProcessInfo process)
    {
        var mainWindowViewModel = _serviceProvider.GetRequiredService<MainWindowViewModel>();
        var viewModel = _serviceProvider.GetRequiredService<AnalysisViewModel>();
        viewModel.Initialize(filePath, process);
        mainWindowViewModel.CurrentViewModel = viewModel;
    }
}
