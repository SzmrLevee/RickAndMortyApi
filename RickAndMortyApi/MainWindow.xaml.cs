using System.Diagnostics;
using System.Windows;
using System.Windows.Navigation;

namespace RickAndMortyApi
{
    public partial class MainWindow : Window
    {
        private readonly MainWindowViewModel _vm = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = _vm;
        }

        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            await _vm.SearchAsync();
        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            e.Handled = true;
        }
    }
}
