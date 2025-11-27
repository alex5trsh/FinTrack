using FinTrack.Models;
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
using System.Windows.Shapes;

namespace FinTrack.Views
{
    /// <summary>
    /// Interaction logic for AccountEditorWindow.xaml
    /// </summary>
    public partial class AccountEditorWindow : Window
    {
        public AccountEditorWindow(Account? account)
        {
            InitializeComponent();
            var vm = new AccountEditorViewModel(account);
            DataContext = vm;
            vm.RequestClose += (result) =>
            {
                DialogResult = result;
                Close();
            };
        }
    }
}
