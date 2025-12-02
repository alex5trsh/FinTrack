using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FinTrack.ViewModels
{
    public partial class FinancialGoalEditorViewModel:ObservableObject
    {
        private readonly FinTrackContext _context;

        private readonly FinancialGoal _financialGoal;

        private readonly FinancialGoal _oldFinancialGoal;

        [ObservableProperty]
        private Account _account;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private DateTime _dateOfStart;

        [ObservableProperty]
        private DateTime _dateOfEnd;

        [ObservableProperty]
        private string _sum;

        [ObservableProperty]
        private Status _status;

        [ObservableProperty]
        private string? _description;

        [ObservableProperty]
        private bool _isVisibleSaveButtons;

        [ObservableProperty]
        private bool _isVisibleEditButton;

        [ObservableProperty]
        private bool _isVisibleDeleteButton;

        [ObservableProperty]
        private bool _isVisibleStatus;

        [ObservableProperty]
        private bool _isReadOnlyTextBox;

        [ObservableProperty]
        private bool _isEnabledComboBox;

        [ObservableProperty]
        private bool _IsEnabledDateOfStart;

        [ObservableProperty]
        private string _nameWork;

        private bool _isEditMode;

        partial void OnNameChanged(string value)
        {
            _financialGoal.Name = value;
        }

        partial void OnDateOfStartChanged(DateTime value)
        {
            _financialGoal.DateOfStart = value;
        }

        partial void OnDateOfEndChanged(DateTime value)
        {
            _financialGoal.DateOfEnd = value;
        }

        partial void OnSumChanged(string value)
        {

            if (decimal.TryParse(value, out decimal d))
            {
                _financialGoal.Sum = d;
            }
        }

        partial void OnStatusChanged(Status value)
        {
            _financialGoal.Status = value;
        }

        partial void OnDescriptionChanged(string? value)
        {
            _financialGoal.Description = value;
        }

        public Array Statuses => Enum.GetValues(typeof(Status));

    //    public Array Statuses =>
    //Enum.GetValues(typeof(Status))
    //    .Cast<Status>()
    //    .Where(s => s != Status.Достигнуто)
    //    .ToArray();

        public event Action<bool>? RequestClose;

        public FinancialGoalEditorViewModel(FinancialGoal? financialGoal)
        {
            _context = new FinTrackContext();
            _financialGoal = new FinancialGoal();
            _financialGoal.UserId = Session.CurrentUser.Id;
            if (financialGoal == null)
            {
                DateOfStart = DateTime.Today;
                DateOfEnd = DateTime.Today.AddDays(1);
                Status = Status.В_процессе;
                SetAccessControl(true);
                NameWork = "Добавление новой финансовой цели";
            }
            else
            {
                _oldFinancialGoal = _context.FinancialGoals.AsNoTracking().First(o => o.Id == financialGoal.Id);
                _financialGoal.CopyFinancialGoal(financialGoal); 
                Account = _context.Accounts.First(c => c.Id == financialGoal.AccountId);
                Name = _financialGoal.Name;
                DateOfStart = _financialGoal.DateOfStart;
                DateOfEnd = _financialGoal.DateOfEnd;
                Sum = _financialGoal.Sum.ToString("F2", CultureInfo.CurrentCulture);
                Status = _financialGoal.Status;
                Description = _financialGoal.Description;
                NameWork = "Редактирование финансовой цели";
                CheckFinancialGoalAchieved();
                SetAccessControl(false);
            }
        }

        [RelayCommand]
        private void Edit()
        {
            _isEditMode = true;
            SetAccessControl(true);
        }

        [RelayCommand]
        private void Delete()
        {
            string messageBoxText = "Операция будет безвозвратно удалена. Продолжить?";
            string caption = "Word Processor";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                Account.Type = TypeAccount.Дебетовый_счет;
                _context.FinancialGoals.Remove(_oldFinancialGoal);
                _context.SaveChanges();
                RequestClose?.Invoke(true);
            }
        }

        [RelayCommand]
        private void Save()
        {
            if (Sum == null || Name == null )
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (DateOfStart.Date >= DateOfEnd.Date)
            {
                MessageBox.Show("Дата начала не может быть позже даты окончания!");
                return;
            }

            if (_isEditMode)
            {
                if(_oldFinancialGoal.Name != _financialGoal.Name)
                {
                    Account.Name= _financialGoal.Name;                  
                }
                _oldFinancialGoal.CopyFinancialGoal(_financialGoal);
                _context.FinancialGoals.Update(_oldFinancialGoal);
                _context.Accounts.Update(Account);
            }
            else
            {
                var newAccount=new Account(Session.CurrentUser.Id,_financialGoal.Name, TypeAccount.Финансовая_цель,0);
                _context.Accounts.Add(newAccount);
                _context.SaveChanges();
                _financialGoal.AccountId = _context.Accounts.First(c => c.Name == _financialGoal.Name
                && c.Type ==TypeAccount.Финансовая_цель && c.CurrentBalance==0).Id;
                _context.FinancialGoals.Add(_financialGoal);
                
            }
            _context.SaveChanges();
            RequestClose?.Invoke(true);
        }

        [RelayCommand]
        private void Cancel()
        {
            string messageBoxText = "При отмене все введенные изменения не будут сохранены. Продолжить?";
            string caption = "Word Processor";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                RequestClose?.Invoke(false);
            }
        }

        private void SetAccessControl(bool isEdit)
        {
            IsReadOnlyTextBox = !isEdit;
            IsEnabledComboBox = isEdit;
            IsVisibleSaveButtons = isEdit;
            SetVisibilityByStatus(isEdit);
            if (_oldFinancialGoal != null)
            {
                IsVisibleStatus = true;
                IsEnabledDateOfStart = false;
            }
            else
            {
                IsVisibleStatus = false;
                IsEnabledDateOfStart = true;
            }
        }

        private void SetVisibilityByStatus(bool isEdit)
        {
            if (!isEdit)
            {
                switch (Status)
                {
                    case (Status.Достигнуто):
                        IsVisibleDeleteButton = false;
                        IsVisibleEditButton = false;
                        break;

                    case (Status.В_процессе):
                        IsVisibleDeleteButton = false;
                        IsVisibleEditButton = true;
                        break;
                    case (Status.Приостановлено):
                        IsVisibleDeleteButton = false;
                        IsVisibleEditButton = true;
                        break;
                    case (Status.Отменено):
                        IsVisibleDeleteButton = true;
                        IsVisibleEditButton = true;
                        break;
                }
            }
            else
            {
                IsVisibleDeleteButton = false;
                IsVisibleEditButton = false;
            }
        }

        private void CheckFinancialGoalAchieved()
        {

            if(_oldFinancialGoal.Sum == Account.CurrentBalance)
            {
                string messageBoxText = "Ваша цель достигнута, подтвердите достижение цели.";
                string caption = "Word Processor";
                MessageBoxButton button = MessageBoxButton.OKCancel;
                MessageBoxImage icon = MessageBoxImage.Question;
                MessageBoxResult result;

                result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

                if (result == MessageBoxResult.OK)
                {
                    _oldFinancialGoal.Status = Status.Достигнуто;
                    _context.FinancialGoals.Update(_oldFinancialGoal);
                }
            }
        }

    }    
}
