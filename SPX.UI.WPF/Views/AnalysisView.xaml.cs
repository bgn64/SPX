using System.Windows;
using System.Windows.Controls;

namespace SPX.UI.WPF.Views
{
    /// <summary>
    /// Interaction logic for AnalysisView.xaml
    /// </summary>
    public partial class AnalysisView : UserControl
    {
        public AnalysisView()
        {
            InitializeComponent();
        }

        // Panel menu item click handlers
        private void ShowSummaryPanel(object sender, RoutedEventArgs e)
        {
            if (!SummaryAnchorable.IsVisible)
                SummaryAnchorable.Show();
        }
    }
}
