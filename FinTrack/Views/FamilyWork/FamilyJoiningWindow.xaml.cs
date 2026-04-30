using FinTrack.Data;
using FinTrack.ViewModels.Family;
using System.Windows;

namespace FinTrack.Views.Family
{
    /// <summary>
    /// Interaction logic for FamilyJoiningWindow.xaml
    /// </summary>
    public partial class FamilyJoiningWindow : Window
    {
        public FamilyJoiningWindow(FinTrackContext context)
        {
            InitializeComponent();
            var vm = new FamilyJoiningViewModel(context);
            DataContext = vm;
            vm.RequestClose += (result) =>
            {
                DialogResult = result;
                Close();
            };
        }
    }
}
