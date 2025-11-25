using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services;
using FinTrack.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace FinTrack.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private string _surname;

        [ObservableProperty]
        private string _password;

        private readonly MainWindow mainWindow;


        public LoginViewModel(MainWindow mainWindow)
        {
            this.mainWindow = mainWindow;
        }


        [RelayCommand]
        private void Login()
        {
            using (var context = new FinTrackContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Name == Name && u.Surname == Surname);

                if (user != null && PasswordHelper.VerifyPassword(Password, user.Password))
                {
                    Session.CurrentUser = user;
                    //MainWindow mainWindow = new MainWindow();
                    mainWindow.Show();
                    Application.Current.Windows.OfType<LoginWindow>().First().Close();
                }
                else
                {
                    MessageBox.Show("Пользователь не найден в системе.");
                }
            }
        }

        [RelayCommand]
        private void OpenRegisterWindow()
        {
            var registerWindow = new RegisterWindow();

            // передаем ссылку на окно входа, если нужно
            registerWindow.Owner = Application.Current.Windows.OfType<LoginWindow>().FirstOrDefault();

            // показываем модально (блокирует родительское окно)
            bool? result = registerWindow.ShowDialog();

            // result = true если пользователь успешно зарегистрирован
            if (result == true)
            {
                MessageBox.Show("Регистрация прошла успешно! Теперь можно войти.");
            }
        }
    }

}