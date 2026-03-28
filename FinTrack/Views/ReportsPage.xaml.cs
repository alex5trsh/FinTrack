using FinTrack.Services.Reports;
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
    /// Interaction logic for ReportsPage.xaml
    /// </summary>
    public partial class ReportsPage : Page
    {
        public ReportsPage()
        {
            InitializeComponent();
            DataContext = new ReportsViewModel();
        }

        private void ExportPdfButton_Click(object sender, RoutedEventArgs e)
        {
            var chart = FindVisualChild<FrameworkElement>(ReportContentControl);
            if (chart == null) return;
            var vm = (ReportsViewModel)DataContext;
           
            PDFService pdfService= new PDFService();
            var succes=pdfService.ExportChartToPdf(chart, "Отчёт по операциям", vm.ActiveFilter,vm.SelectedReportType);

            if (succes)
            {
                MessageBox.Show("Отчет успешно создан!");                
            }
        }

        private T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T tChild)
                    return tChild;

                var result = FindVisualChild<T>(child);
                if (result != null)
                    return result;
            }
            return null;
        }
    }
}
