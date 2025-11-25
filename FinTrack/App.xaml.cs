using FinTrack.Data;
using FinTrack.ViewModels;
using FinTrack.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace FinTrack
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            using (var context = new FinTrackContext())
            {
                //context.Database.EnsureDeleted();
                context.Database.EnsureCreated();
                //Database.Migrate();



            }

            var mainWindow=new MainWindow();
            var loginWindow = new LoginWindow();
            loginWindow.DataContext = new LoginViewModel(mainWindow);
            loginWindow.Show();

        }
    }

}
