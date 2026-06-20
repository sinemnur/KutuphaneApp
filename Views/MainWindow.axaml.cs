using Avalonia.Controls;
using KutuphaneApp.ViewModels;

namespace KutuphaneApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }
    }
}
