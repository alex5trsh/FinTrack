using FinTrack.Data;
using FinTrack.ViewModels;
using FinTrack.Views;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Net.Http;
using System.Windows;

namespace FinTrack
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static HttpClient HttpClient { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            var culture = new CultureInfo("ru-RU");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            FrameworkElement.LanguageProperty.OverrideMetadata(
        typeof(FrameworkElement),
        new FrameworkPropertyMetadata(
            System.Windows.Markup.XmlLanguage.GetLanguage(culture.IetfLanguageTag)));

            HttpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5223/")
            };

            base.OnStartup(e);
            using (var context = new FinTrackContext())
            {
                context.Database.EnsureCreated();   
            }

            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }

}
