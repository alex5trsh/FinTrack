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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FinTrack.Views
{
    /// <summary>
    /// Interaction logic for FinancialGoalsPage.xaml
    /// </summary>
    public partial class FinancialGoalsPage : Page
    {
        public FinancialGoalsPage()
        {
            InitializeComponent();
            DataContext = new FinancialGoalsViewModel();
        }

    private void MinSumTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var tb = sender as TextBox;

            string fullText = tb.Text.Insert(tb.SelectionStart, e.Text);

            if (!System.Text.RegularExpressions.Regex.IsMatch(fullText, @"^\d+(?:[,]\d{0,2})?$"))
            {
                e.Handled = true;
            }
        }

        private void MinSumTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var tb = sender as TextBox;

            if (decimal.TryParse(tb.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal value))
            {
                tb.Text = value.ToString("N2", CultureInfo.CurrentCulture);
            }
        }

        private void MaxSumTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var tb = sender as TextBox;

            string fullText = tb.Text.Insert(tb.SelectionStart, e.Text);

            if (!System.Text.RegularExpressions.Regex.IsMatch(fullText, @"^\d+(?:[,]\d{0,2})?$"))
            {
                e.Handled = true;
            }
        }

        private void MaxSumTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var tb = sender as TextBox;

            if (decimal.TryParse(tb.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal value))
            {
                tb.Text = value.ToString("N2", CultureInfo.CurrentCulture);
            }
        }
    }
}
