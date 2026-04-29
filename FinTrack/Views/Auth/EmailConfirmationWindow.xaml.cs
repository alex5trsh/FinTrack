using FinTrack.ViewModels.Auth;
using System.Windows;

namespace FinTrack.Views
{
    /// <summary>
    /// Interaction logic for EmailConfirmationWindow.xaml
    /// </summary>
    public partial class EmailConfirmationWindow : Window
    {
        public EmailConfirmationWindow(Models.User user)
        {
            InitializeComponent();
            var vm = new EmailConfirmationViewModel(user);
            DataContext = vm;
            vm.RequestClose += (result) =>
            {
                DialogResult = result;
                Close();
            };
        }
    }
}
