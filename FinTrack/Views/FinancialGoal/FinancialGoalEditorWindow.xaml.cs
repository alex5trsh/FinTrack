using FinTrack.Models;
using FinTrack.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// Interaction logic for FinancialGoalEditorWindow.xaml
    /// </summary>
    public partial class FinancialGoalEditorWindow : Window
    {
        public FinancialGoalEditorWindow(FinancialGoal? financialGoal)
        {
            InitializeComponent();
            var vm = new FinancialGoalEditorViewModel(financialGoal);
            DataContext = vm;
            vm.RequestClose += (result) =>
            {
                DialogResult = result;
                Close();
            };

            vm.GoalUpdated += () =>
            {
                DialogResult = true;
            };
        }

        private void SumTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var tb = sender as TextBox;

            string fullText = tb.Text.Insert(tb.SelectionStart, e.Text);

            if (!System.Text.RegularExpressions.Regex.IsMatch(fullText, @"^\d+(?:[,]\d{0,2})?$"))
            {
                e.Handled = true;
            }
        }

        private void SumTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var tb = sender as TextBox;

            if (decimal.TryParse(tb.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal value))
            {
                tb.Text = value.ToString("N2", CultureInfo.CurrentCulture);
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (DataContext is FinancialGoalEditorViewModel vm)
            {
                vm.OnWindowClosing();
            }
        }
    }
}
