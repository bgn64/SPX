using System.Configuration;
using System.Data;
using System.Windows;

namespace SPX
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            var mainWindow = new SPX.UI.WPF.MainWindow();
            mainWindow.Show();
        }
    }

}
