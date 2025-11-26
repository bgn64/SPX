using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using SPX.UI.ViewModels;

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

    public async Task NavigateToProcessSelectionAsync(string filePath)
    {
        var mainWindowViewModel = _serviceProvider.GetRequiredService<MainWindowViewModel>();
        var viewModel = _serviceProvider.GetRequiredService<ProcessSelectionViewModel>();
        mainWindowViewModel.CurrentViewModel = viewModel;
        await viewModel.InitializeAsync(filePath);
    }

    public async Task NavigateToAnalysisAsync(string filePath, ProcessViewModel process)
    {
        var mainWindowViewModel = _serviceProvider.GetRequiredService<MainWindowViewModel>();
        var viewModel = _serviceProvider.GetRequiredService<AnalysisViewModel>();
        mainWindowViewModel.CurrentViewModel = viewModel;
        await viewModel.InitializeAsync(filePath, process);
    }
}
