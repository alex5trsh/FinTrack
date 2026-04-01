using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services.Auth;
using FinTrack.ViewModels;
using FinTrack.ViewModels.Auth;
using System.Windows;

namespace FinTrack.Views
{
    /// <summary>
    /// Interaction logic for EmailConfirmationWindow.xaml
    /// </summary>
    public partial class EmailConfirmationWindow : Window
    {
        public EmailConfirmationWindow(AuthService authService, User user)
        {
            InitializeComponent();
            var vm = new EmailConfirmationViewModel(authService, user);
            DataContext = vm;
            vm.RequestClose += (result) =>
            {
                DialogResult = result;
                Close();
            };
        }
    }
}
