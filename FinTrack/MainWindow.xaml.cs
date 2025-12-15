using FinTrack.Data;
using FinTrack.Services;
using FinTrack.ViewModels;
using FinTrack.Views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FinTrack
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public Navigator Navigation { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            Navigation = new Navigator(MainFrame);
            var vm = new MainViewModel(Navigation);
            vm.LogoutRequested += OnLogoutRequested;

            DataContext = vm;
            Navigation.Navigate(new MainPanelPage());
        }

        private void OnLogoutRequested()
        {
            var loginWindow = new LoginWindow();
            var mainWindow = Application.Current.MainWindow;
            Application.Current.MainWindow = loginWindow;
            loginWindow.Show();
            mainWindow?.Close();
        }
    }
}