using FinTrack.ViewModels;
using System.Windows.Controls;

namespace FinTrack.Views.User
{
    /// <summary>
    /// Interaction logic for FamilyControl.xaml
    /// </summary>
    public partial class FamilyControl : UserControl
    {
        public FamilyControl()
        {
            InitializeComponent();
            var vm = new FamilyViewModel();
            DataContext = vm;
            //vm.RequestClose += (result) =>
            //{
            //    DialogResult = result;
            //    Close();
            //};
        }
    }
}
