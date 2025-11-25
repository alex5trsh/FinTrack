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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FinTrack.ViewModels
{
    public partial class RegisterViewModel: ObservableObject
    {
        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private string _surname;

        [ObservableProperty]
        private string _password;

        private string _error;

        public string Error
        {
            get => _error;
        }

        public RegisterViewModel()
        {

        }

        public string this[string columnName]
        {
            get
            {
                _error = System.String.Empty;
                switch (columnName)
                {
                    case "Name":
                        if (Name != null)
                        {
                            if (!ValueValidator.CheckStringForMaxLength(Name, 50))
                            {
                                _error = "Длина имени должна быть менее 50 символов.";
                            }
                        }
                        break;
                    case "Surname":
                        if (Surname != null)
                        {
                            if (!ValueValidator.CheckStringForMaxLength(Surname, 50))
                            {
                                _error = "Длина фамилии должна быть менее 50 символов.";
                            }
                        }
                        break;
                    case "Password":
                        if (Password != null)
                        {
                            if (!ValueValidator.CheckStringForMaxLength(Password, 50))
                            {
                                _error = "Длина пароля должна быть менее 50 символов.";
                            }
                        }
                        break;
                }

                //if (_error != String.Empty)
                //{
                //    IsApplyVisible = false;
                //}
                //else if (Name != null && NumberPhone != null && Email != null)
                //{
                //    IsApplyVisible = true;
                //}

                return _error;
            }
        }


        [RelayCommand]
        private void Register()
        {
            if (Name != null && Surname != null && Password !=null)
            {
                using (var context = new FinTrackContext())
                {
                    var user = context.Users.FirstOrDefault(u => u.Name == Name && u.Surname == Surname && u.Password == Password);

                    if (user != null)
                    {
                        MessageBox.Show("Пользователь с таким именем и фамилией уже существует.");
                        return;
                    }

                    var newUser = new User(Name, Surname, PasswordHelper.HashPassword(Password));
                    context.Users.Add(newUser);
                    context.SaveChanges();
                    //this.DialogResult = true;
                    //this.Close();
                }
            }
            else
            {
                MessageBox.Show("Заполните все поля!");
            }
        }      

    }

}
