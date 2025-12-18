using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.WPF;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FinTrack.Services
{
    public class PDFService
    {
        private readonly string basePath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        private readonly string reportsFolder;
        
        public PDFService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            reportsFolder= Path.Combine(basePath, "FinTrackReports");
            if(!Directory.Exists(reportsFolder))
            {
                Directory.CreateDirectory(reportsFolder);
            }
        }

        public bool ExportChartToPdf(FrameworkElement chart, string title, string filtersText, string reportName)
        {
            int width = (int)chart.ActualWidth;
            int height = (int)chart.ActualHeight;

            if (width == 0 || height == 0)
            {
                width = 1200;
                height = 600;
            }

            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                var vb = new VisualBrush(chart);
                dc.DrawRectangle(vb, null, new Rect(0, 0, width, height));
            }

            var bitmap = new RenderTargetBitmap(
                width,
                height,
                96, 96,
                PixelFormats.Pbgra32);
            bitmap.Render(dv);

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));

            byte[] imageBytes;
            using (var imgStream = new MemoryStream())
            {
                encoder.Save(imgStream);
                imageBytes = imgStream.ToArray();
            }

            string date = DateTime.Now.ToString("dd-MM-yyyy hh-mm-ss");
            string fileName= $"{reportName} {date}.pdf";
            string filePath = Path.Combine(reportsFolder, fileName);

            QuestPDF.Fluent.Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(40);
                        page.PageColor(QuestPDF.Helpers.Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(12));

                        page.Content().Column(col =>
                        {
                            col.Item().Text(title)
                                .FontSize(16)
                                .SemiBold()
                                .AlignCenter();

                            col.Item().PaddingBottom(10)
                                .Text(filtersText)
                                .FontSize(12)
                                .AlignLeft();

                            col.Item().PaddingTop(10)
                                .AlignCenter()
                                .Image(imageBytes)
                                .FitWidth();
                        });
                    });
                })
                .GeneratePdf(filePath);

            if(File.Exists(filePath))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
