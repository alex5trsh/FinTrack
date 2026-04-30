using FinTrack.ViewModels.Family;
using System.Windows;


namespace FinTrack.Views.Family
{
    /// <summary>
    /// Interaction logic for FamilyInvitationWindow.xaml
    /// </summary>
    public partial class FamilyInvitationWindow : Window
    {
        public FamilyInvitationWindow()
        {
            InitializeComponent();
            var vm = new FamilyInvitationViewModel();
            DataContext = vm;
            vm.RequestClose += (result) =>
            {
                DialogResult = result;
                Close();
            };
        }
    }
}
