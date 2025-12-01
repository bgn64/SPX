using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using SPX.UI;
using SPX.UI.Services;
using SPX.UI.ViewModels.Panels;

namespace SPX
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly ServiceProvider _serviceProvider;

        public IServiceProvider Services => _serviceProvider;

        public App()
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Register ViewModels
            services.AddSingleton<MainWindowViewModel>();
            services.AddTransient<LauncherViewModel>();
            services.AddTransient<ProcessSelectionViewModel>();
            services.AddTransient<AnalysisViewModel>();
            services.AddTransient<LoadedFileViewModel>();

            // Register Panel ViewModels (Transient - new instances for each analysis)
            services.AddTransient<ModulesPanelViewModel>();
            services.AddTransient<FunctionsPanelViewModel>();
            services.AddTransient<CallStackPanelViewModel>();
            services.AddTransient<DetailsPanelViewModel>();
            services.AddTransient<InstructionsPanelViewModel>();
            services.AddTransient<TimelinePanelViewModel>();

            // Register Services
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<IFileDialogService, SPX.UI.WPF.Services.FileDialogService>();
            services.AddSingleton<IRecentFilesService, SPX.UI.WPF.Services.RecentFilesService>();
            services.AddSingleton<IEtlFileFactory, SPX.UI.Services.EtlFileFactory>();

            // Register Views
            services.AddSingleton<SPX.UI.WPF.MainWindow>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Initialize navigation to the launcher view
            var navigationService = _serviceProvider.GetRequiredService<INavigationService>();
            navigationService.NavigateTo<LauncherViewModel>();
            
            var mainWindow = _serviceProvider.GetRequiredService<SPX.UI.WPF.MainWindow>();
            mainWindow.DataContext = _serviceProvider.GetRequiredService<MainWindowViewModel>();
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }

}
