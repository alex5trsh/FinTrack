using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services.Sync.Push;
using FinTrack.Services.Validation;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows;

namespace FinTrack.ViewModels
{
    public partial class FinancialGoalEditorViewModel : ObservableObject, INotifyDataErrorInfo
    {
        private readonly FinTrackContext _context;

        private readonly FinancialGoal _financialGoal;

        private readonly FinancialGoal _oldFinancialGoal;

        private readonly Dictionary<string, List<string>> _errors = new();

        private readonly FinancialGoalPushService _financialGoalPushService;

        private readonly AccountPushService _accountPushService;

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
        private string _familyMemberName;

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
        private bool _isEnabledDateOfStart;

        [ObservableProperty]
        private string _nameWork;

        private bool _isEditMode;

        private void OnErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        partial void OnNameChanged(string value)
        {
            ValidateName();
        }

        partial void OnDateOfStartChanged(DateTime value)
        {
            ValidateDateOfStart();
        }

        partial void OnDateOfEndChanged(DateTime value)
        {
            ValidateDateOfEnd();
        }

        partial void OnSumChanged(string value)
        {
            ValidateSum();
        }

        partial void OnStatusChanged(Status value)
        {
            ValidateStatus();
        }

        partial void OnDescriptionChanged(string? value)
        {
            ValidateDescription();
        }

        public ObservableCollection<Status> Statuses { get; } = new();

        public event Action<bool>? RequestClose;

        public event Action? GoalUpdated;

        public bool HasErrors => _errors.Any();

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return _errors.SelectMany(e => e.Value);
            return _errors.ContainsKey(propertyName)
                ? _errors[propertyName] : Enumerable.Empty<string>();
        }

        public FinancialGoalEditorViewModel(FinancialGoal? financialGoal)
        {
            _context = new FinTrackContext();
            _accountPushService = new AccountPushService(_context);
            _financialGoalPushService = new FinancialGoalPushService(_context);
            _financialGoal = new FinancialGoal
            {
                FamilyMemberId = Session.CurrentFamilyMemberId,
                ServerFamilyMemberId = Session.CurrentServerFamilyMemberId
            };
            if (financialGoal == null)
            {
                DateOfStart = DateTime.Today;
                DateOfEnd = DateTime.Today.AddDays(1);
                Status = Status.InProcess;
                SetAccessControl(true);
                NameWork = "Добавление новой финансовой цели";
                _financialGoal.SyncState = SyncState.Created;
            }
            else
            {
                _oldFinancialGoal = _context.FinancialGoals.Include(a => a.FamilyMember)
                    .ThenInclude(fm => fm.User)
                    .First(o => o.Id == financialGoal.Id 
                    && o.FamilyMember.FamilyId == Session.CurrentFamilyId);
                _financialGoal.CopyFinancialGoal(financialGoal);
                if (_financialGoal.SyncState != SyncState.Created)
                {
                    _financialGoal.SyncState = SyncState.Updated;
                }
                Account = _context.Accounts.First(c => c.Id == financialGoal.AccountId 
                    && c.FamilyMember.FamilyId == Session.CurrentFamilyId);
                Name = _financialGoal.Name;
                DateOfStart = _financialGoal.DateOfStart;
                DateOfEnd = _financialGoal.DateOfEnd;
                Sum = _financialGoal.Sum.ToString("F2", CultureInfo.CurrentCulture);
                Status = _financialGoal.Status;
                Description = _financialGoal.Description;
                FamilyMemberName = _oldFinancialGoal.FamilyMember.User.Name;
                NameWork = "Редактирование финансовой цели";
                CheckFinancialGoalAchieved();
                SetAccessControl(false);
            }
            LoadStatusFinanialGoals();
        }

        public void OnWindowClosing()
        {
            if(_financialGoal.Status == Status.Achieved)
            {
                GoalUpdated?.Invoke();
            }
        }

        [RelayCommand]
        private void Edit()
        {
            _isEditMode = true;
            SetAccessControl(true);
        }

        [RelayCommand]
        private async Task Delete()
        {
            string messageBoxText = "Финансовая цель будет безвозвратно удалена. Продолжить?";
            string caption = "Word Processor";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                Account.Type = TypeAccount.DebitAccount;
                if (Account.SyncState == SyncState.Synchronized)
                {
                    Account.UpdatedAt = DateTime.UtcNow;
                    Account.SyncState = SyncState.Updated;
                }
                if(_oldFinancialGoal.SyncState == SyncState.Created)
                {
                    _context.FinancialGoals.Remove(_oldFinancialGoal);
                }
                else
                {
                    _oldFinancialGoal.SyncState = SyncState.Deleted;
                    _oldFinancialGoal.UpdatedAt = DateTime.UtcNow;
                    _context.FinancialGoals.Update(_oldFinancialGoal);
                }
                    
                _context.SaveChanges();

                await _accountPushService.PushCreatedAccountsAsync();
                await _financialGoalPushService.PushDeletedFinancialGoalsAsync();
                RequestClose?.Invoke(true);
                _context.Dispose();
            }
        }

        [RelayCommand]
        private async Task Save()
        {
            ValidateName();
            ValidateDateOfStart();
            ValidateDateOfEnd();
            ValidateSum();
            ValidateStatus();
            ValidateDescription();

            if (HasErrors)
            {
                MessageBox.Show("Проверьте ошибки перед сохранением.");
                return;
            }

            if (_isEditMode)
            {
                if (_oldFinancialGoal.Name != _financialGoal.Name)
                {
                    Account.Name = _financialGoal.Name;
                    Account.SyncState = SyncState.Updated;
                    Account.UpdatedAt = DateTime.UtcNow;
                }
                _oldFinancialGoal.CopyFinancialGoal(_financialGoal);
                _oldFinancialGoal.UpdatedAt = DateTime.UtcNow;
                _context.FinancialGoals.Update(_oldFinancialGoal);
                _context.Accounts.Update(Account);
            }
            else
            {
                var financialGoal = _context.FinancialGoals.AsNoTracking().FirstOrDefault(u => u.Name == _financialGoal.Name
                && u.DateOfStart == _financialGoal.DateOfStart 
                && u.DateOfEnd == _financialGoal.DateOfEnd
                && u.Sum == _financialGoal.Sum
                && u.Description == _financialGoal.Description
                && u.FamilyMemberId == Session.CurrentFamilyMemberId);

                if (financialGoal != null)
                {
                    MessageBox.Show("Такая финансовая цель уже существует.");
                    return;
                }

                var newAccount = new Account {
                    FamilyMemberId = Session.CurrentFamilyMemberId,
                    ServerFamilyMemberId = Session.CurrentServerFamilyMemberId,
                    Name = _financialGoal.Name,
                    Type = TypeAccount.FinancialGoal,
                    CurrentBalance = 0,
                    IsActive =true,
                    SyncState = SyncState.Created,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Accounts.Add(newAccount);
                _context.SaveChanges();
                _financialGoal.AccountId = newAccount.Id;
                _financialGoal.UpdatedAt = DateTime.UtcNow;
                _context.FinancialGoals.Add(_financialGoal);
            }
            _context.SaveChanges();
            await _accountPushService.PushCreatedAccountsAsync();
            await _financialGoalPushService.PushCreatedFinancialGoalsAsync();
            RequestClose?.Invoke(true);
            _context.Dispose();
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
                _context.Dispose();
            }
        }

        private void SetAccessControl(bool isEdit)
        {
            if (_financialGoal.FamilyMemberId != Session.CurrentFamilyMemberId)
            {
                IsReadOnlyTextBox = true;
                IsEnabledComboBox = false;
                IsVisibleSaveButtons = false;
            }
            else
            {
                IsReadOnlyTextBox = !isEdit;
                IsEnabledComboBox = isEdit;
                IsVisibleSaveButtons = isEdit;
            }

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
            if (_financialGoal.FamilyMemberId == Session.CurrentFamilyMemberId && !isEdit)
            {
                switch (Status)
                {
                    case (Status.Achieved):
                        IsVisibleDeleteButton = true;
                        IsVisibleEditButton = false;
                        break;

                    case (Status.InProcess):
                        IsVisibleDeleteButton = false;
                        IsVisibleEditButton = true;
                        break;
                    case (Status.Paused):
                        IsVisibleDeleteButton = false;
                        IsVisibleEditButton = true;
                        break;
                    case (Status.Canceled):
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

        // TODO: ДОРАБОТАТЬ
        private async Task CheckFinancialGoalAchieved()
        {

            if (Account.CurrentBalance >= _oldFinancialGoal.Sum && _oldFinancialGoal.Status != Status.Achieved)
            {
                string messageBoxText = "Ваша цель достигнута, подтвердите достижение цели.";
                string caption = "Word Processor";
                MessageBoxButton button = MessageBoxButton.OK;
                MessageBoxImage icon = MessageBoxImage.Question;
                MessageBoxResult result;

                result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

                if (result == MessageBoxResult.OK)
                {
                    _oldFinancialGoal.Status = Status.Achieved;
                    Status = Status.Achieved;
                    _context.FinancialGoals.Update(_oldFinancialGoal);
                    _context.SaveChanges();
                    await _financialGoalPushService.PushCreatedFinancialGoalsAsync();
                }
            }
        }

        private void LoadStatusFinanialGoals()
        {
            Statuses.Clear();
            bool includeFinancialGoal = true;
            if (_oldFinancialGoal != null && _oldFinancialGoal.Status != Status.Achieved)
            {
                includeFinancialGoal = false;
            }

            foreach (var status in Enum.GetValues(typeof(Status)).Cast<Status>())
            {
                if (!includeFinancialGoal && status == Status.Achieved)
                    continue;
                Statuses.Add(status);
            }
        }

        private void ValidateName()
        {
            ClearErrors(nameof(Name));
            if (string.IsNullOrWhiteSpace(Name))
            {
                AddError(nameof(Name), "Название счета не должно быть пустым.");
                return;
            }
            if (!ValueValidator.CheckStringInRange(Name, 1, 50))
            {
                AddError(nameof(Name), "Длина названия должна быть от 1 до 50 символов.");
                return;
            }
            _financialGoal.Name = Name;
        }

        private void ValidateDateOfStart()
        {
            ClearErrors(nameof(DateOfStart));
            if (DateOfStart == default)
            {
                AddError(nameof(DateOfStart), "Введите дату начала.");
                return;
            }
            if (DateOfEnd != default && !ValueValidator.CheckStartAndEndDates(DateOfStart, DateOfEnd))
            {
                AddError(nameof(DateOfStart), "Дата начала не может быть больше даты окончания.");
                return;
            }
            _financialGoal.DateOfStart = DateOfStart;
        }

        private void ValidateDateOfEnd()
        {
            ClearErrors(nameof(DateOfEnd));
            if (DateOfEnd == default)
            {
                AddError(nameof(DateOfEnd), "Введите дату окончания.");
                return;
            }
            if (DateOfStart != default && !ValueValidator.CheckStartAndEndDates(DateOfStart, DateOfEnd))
            {
                AddError(nameof(DateOfEnd), "Дата окончания не может быть меньше даты начала.");
                return;
            }
            _financialGoal.DateOfEnd = DateOfEnd;
        }

        private void ValidateSum()
        {
            ClearErrors(nameof(Sum));
            if (string.IsNullOrWhiteSpace(Sum))
            {
                AddError(nameof(Sum), "Сумма не должна быть пустой.");
                return;
            }

            if (!decimal.TryParse(Sum, out decimal sum))
            {
                AddError(nameof(Sum), "Введите корректное число.");
                return;
            }

            if (!ValueValidator.CheckNumberInRange(sum, 0, decimal.MaxValue))
            {
                AddError(nameof(Sum), "Баланс не может быть отрицательным.");
                return;
            }
            _financialGoal.Sum = sum;
        }


        private void ValidateStatus()
        {
            ClearErrors(nameof(Status));
            if (!Enum.IsDefined(typeof(Status), Status))
            {
                AddError(nameof(Status), "Выберите корректный статус финансовой цели.");
                return;
            }
            _financialGoal.Status = Status;
        }

        private void ValidateDescription()
        {
            ClearErrors(nameof(Description));
            if (Description!= null && !ValueValidator.CheckStringToMaxLength(Description, 500))
            {
                AddError(nameof(Sum), "Описание не может быть более 500 символов.");
                return;
            }
            _financialGoal.Description = Description;
        }

        private void AddError(string propertyName, string error)
        {
            if (!_errors.ContainsKey(propertyName))
                _errors[propertyName] = new List<string>();

            if (!_errors[propertyName].Contains(error))
            {
                _errors[propertyName].Add(error);
                OnErrorsChanged(propertyName);
            }
        }

        private void ClearErrors(string propertyName)
        {
            if (_errors.ContainsKey(propertyName))
            {
                _errors.Remove(propertyName);
                OnErrorsChanged(propertyName);
            }
        }

    }    
}
