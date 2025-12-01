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
        private void ShowModulesPanel(object sender, RoutedEventArgs e)
        {
            if (!ModulesAnchorable.IsVisible)
                ModulesAnchorable.Show();
        }

        private void ShowFunctionsPanel(object sender, RoutedEventArgs e)
        {
            if (!FunctionsAnchorable.IsVisible)
                FunctionsAnchorable.Show();
        }

        private void ShowCallStackPanel(object sender, RoutedEventArgs e)
        {
            if (!CallStackAnchorable.IsVisible)
                CallStackAnchorable.Show();
        }

        private void ShowDetailsPanel(object sender, RoutedEventArgs e)
        {
            if (!DetailsAnchorable.IsVisible)
                DetailsAnchorable.Show();
        }

        private void ShowInstructionsPanel(object sender, RoutedEventArgs e)
        {
            if (!InstructionsAnchorable.IsVisible)
                InstructionsAnchorable.Show();
        }

        private void ShowTimelinePanel(object sender, RoutedEventArgs e)
        {
            if (!TimelineAnchorable.IsVisible)
                TimelineAnchorable.Show();
        }

        private void ResetLayout(object sender, RoutedEventArgs e)
        {
            // Show default panels
            ModulesAnchorable.Show();
            FunctionsAnchorable.Show();
            CallStackAnchorable.Show();
            DetailsAnchorable.Show();
            
            // Hide optional panels
            InstructionsAnchorable.Hide();
            TimelineAnchorable.Hide();
        }
    }
}
