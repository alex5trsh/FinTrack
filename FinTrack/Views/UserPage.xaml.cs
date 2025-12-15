using FinTrack.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FinTrack.Views
{
    /// <summary>
    /// Interaction logic for UserPage.xaml
    /// </summary>
    public partial class UserPage : Page
    {
        public UserPage()
        {
            InitializeComponent();
            var vm = new UserViewModel();           
            vm.LogoutRequested += OnLogoutRequested;
            DataContext = vm;
        }

        private void OnLogoutRequested()
        {
            var loginWindow = new LoginWindow();
            var mainWindow = Application.Current.MainWindow;
            Application.Current.MainWindow = loginWindow;
            loginWindow.Show();
            mainWindow?.Close();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            var passwordBox = sender as PasswordBox;
            if (passwordBox != null && DataContext is UserViewModel vm)
            {
                vm.Password = passwordBox.Password;
            }
        }
    }
}
