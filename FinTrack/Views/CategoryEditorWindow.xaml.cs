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
    /// Interaction logic for CategoryEditorWindow.xaml
    /// </summary>
    public partial class CategoryEditorWindow : Window
    {
        public CategoryEditorWindow(Category? category)
        {
            InitializeComponent();
            var vm=new CategoryEditorViewModel(category);
            DataContext = vm;
            vm.RequestClose += (result) =>
            {
                DialogResult = result;
                Close();
            };

        }
    }
}
