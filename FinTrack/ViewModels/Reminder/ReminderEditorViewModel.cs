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
using System.Windows;

namespace FinTrack.ViewModels
{
    public partial class ReminderEditorViewModel: ObservableObject, INotifyDataErrorInfo
    {
        private readonly FinTrackContext _context;

        private readonly Reminder _reminder;

        private readonly Reminder _oldReminder;

        private readonly Dictionary<string, List<string>> _errors = new();

        private readonly ReminderPushService _reminderPushService;

        [ObservableProperty]
        private Category _category;

        [ObservableProperty]
        private Account _account;

        [ObservableProperty]
        private TypeReminder _type;

        [ObservableProperty]
        private string _text;

        [ObservableProperty]
        private DateTime _date;

        [ObservableProperty]
        private int _hour;

        [ObservableProperty]
        private int _minute;

        [ObservableProperty]
        private bool _isCompleted;

        [ObservableProperty]
        private bool _isComplete;

        [ObservableProperty]
        private string _familyMemberName;

        [ObservableProperty]
        private bool _isVisibleSaveButtons;

        [ObservableProperty]
        private bool _isVisibleEditButton;

        [ObservableProperty]
        private bool _isVisibleDeleteButton;

        [ObservableProperty]
        private bool _isReadOnlyTextBox;

        [ObservableProperty]
        private bool _isEnabledComboBox;

        [ObservableProperty]
        private bool _isVisibleCheckBox;

        [ObservableProperty]
        private string _nameWork;

        private bool _isEditMode;
        private void OnErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        partial void OnCategoryChanged(Category? value)
        {
            ValidateCategoryAndAccount();
        }

        partial void OnAccountChanged(Account? value)
        {
            ValidateCategoryAndAccount();
        }


        partial void OnTypeChanged(TypeReminder value)
        {
            ValidateType();
        }

        partial void OnTextChanged(string value)
        {
            ValidateText();
        }

        partial void OnDateChanged(DateTime value)
        {
            ValidateDate();
            ValidateTime();
        }

        partial void OnHourChanged(int value)
        {
            ValidateHour();
            ValidateTime();
        }

        partial void OnMinuteChanged(int value)
        {
            ValidateMinute();
            ValidateTime();
        }

        partial void OnIsCompleteChanged(bool value)
        {
            _reminder.IsComplete = value;
        }

        public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

        public ObservableCollection<Account> Accounts { get; } = new ObservableCollection<Account>();

        //public Array TypeReminders => Enum.GetValues(typeof(TypeReminder));

        public List<TypeReminder> TypeReminders { get; } = Enum.GetValues(typeof(TypeReminder)).Cast<TypeReminder>().ToList();

        public ObservableCollection<int> Hours { get; } = new ObservableCollection<int> (new[] { 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17,
        18,19, 20,21,22});

        public ObservableCollection<int> Minutes { get; } = new ObservableCollection<int> (new[] {0, 15, 30, 45});

        public event Action<bool>? RequestClose;

        public bool HasErrors => _errors.Any();

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return _errors.SelectMany(e => e.Value);
            return _errors.ContainsKey(propertyName)
                ? _errors[propertyName] : Enumerable.Empty<string>();
        }

        public ReminderEditorViewModel(Reminder? reminder)
        {
            _context = new FinTrackContext();
            _reminderPushService = new ReminderPushService(_context);
            _reminder = new Reminder
            {
                FamilyMemberId = Session.CurrentFamilyMemberId,
                ServerFamilyMemberId = Session.CurrentServerFamilyMemberId
            };
            if (reminder == null)
            {
                Date = DateTime.Today.AddDays(1);
                Hour = DateTime.Now.AddHours(1).Hour;
                Minute = 0;
                IsComplete = false;
                SetAccessControl(true);
                NameWork = "Добавление нового напоминания";
                _reminder.SyncState = SyncState.Created;
            }
            else
            {
                _oldReminder = _context.Reminders.AsNoTracking()
                    .Include(a => a.FamilyMember)
                    .ThenInclude(fm => fm.User)
                    .First(o => o.FamilyMember.FamilyId == Session.CurrentFamilyId
                    && o.Id == reminder.Id);
                _reminder.CopyReminder(reminder);
                if (_oldReminder.SyncState != SyncState.Created)
                {
                    _oldReminder.SyncState = SyncState.Updated;
                }
                Category = _context.Categories.FirstOrDefault(c => c.FamilyId == Session.CurrentFamilyId 
                    && c.Id == reminder.CategoryId);
                Account = _context.Accounts.FirstOrDefault(c => c.FamilyMemberId == Session.CurrentFamilyMemberId 
                    && c.Id == reminder.AccountId);
                Type=_reminder.Type;
                Text=_reminder.Text;
                TimeSpan time= _reminder.Time;
                Hour = time.Hours;
                Minute = time.Minutes;
                Date =_reminder.Date;         
                IsComplete=_reminder.IsComplete;
                FamilyMemberName = _oldReminder.FamilyMember.User.Name;
                SetAccessControl(false);
                NameWork = "Редактирование напоминания";          
            }
            LoadCollections();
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
            string messageBoxText = "Напоминание будет безвозвратно удалено. Продолжить?";
            string caption = "Word Processor";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                if (_oldReminder.SyncState == SyncState.Created)
                {
                    _context.Reminders.Remove(_oldReminder);
                }
                else
                {
                    _oldReminder.SyncState = SyncState.Deleted;
                    _oldReminder.UpdatedAt = DateTime.UtcNow;
                    _context.Reminders.Update(_oldReminder);
                }

                _context.SaveChanges();

                await _reminderPushService.PushDeletedRemindersAsync();
                RequestClose?.Invoke(true);
                _context.Dispose();
            }
        }

        [RelayCommand]
        private async Task Save()
        {
            ValidateCategoryAndAccount();
            ValidateType();
            ValidateDate();
            ValidateHour();
            ValidateMinute();
            ValidateTime();

            if (HasErrors)
            {
                MessageBox.Show("Проверьте ошибки перед сохранением.");
                return;
            }

            if (_isEditMode)
            {
                _oldReminder.CopyReminder(_reminder);
                _oldReminder.UpdatedAt = DateTime.UtcNow;
                _context.Reminders.Update(_oldReminder);
            }
            else
            {
                _reminder.UpdatedAt = DateTime.UtcNow;
                _context.Reminders.Add(_reminder);
            }
            _context.SaveChanges();
            await _reminderPushService.PushCreatedRemindersAsync();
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
            if (_reminder.FamilyMemberId != Session.CurrentFamilyMemberId)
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

            SetVisibilityByComplete(isEdit);
            if (_reminder.FamilyMemberId == Session.CurrentFamilyMemberId && _oldReminder != null)
            {
                IsVisibleCheckBox = true;
            }
        }

        private void LoadCollections()
        {
            Categories.Clear();
            var noCategory = new Category { Name = "Без категории" };
            Categories.Add(noCategory);
            var categories = _context.Categories.Where(c => c.FamilyId == Session.CurrentFamilyId && 
            c.ParentCategoryId == null && 
            c.Type == TypeCategory.Expense
            && c.SyncState != SyncState.Deleted).ToList();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }

            Accounts.Clear();
            var noAccount = new Account { Name = "Без счета" };
            Accounts.Add(noAccount);
            var accounts = _context.Accounts.Where(c => c.FamilyMemberId == Session.CurrentFamilyMemberId 
                && c.IsActive == true
                && c.SyncState != SyncState.Deleted).ToList();
            foreach (var account in accounts)
            {
                Accounts.Add(account);
            }
        }

        private void SetVisibilityByComplete(bool isEdit)
        {
            if (_reminder.FamilyMemberId == Session.CurrentFamilyMemberId && !isEdit)
            {
                if (!IsComplete)
                {
                    IsVisibleEditButton = true;
                }
                IsVisibleDeleteButton = true;
            }
            else
            {
                IsVisibleDeleteButton = false;
                IsVisibleEditButton = false;
            }
        }

        private void ValidateCategoryAndAccount()
        {
            ClearErrors(nameof(Category));
            ClearErrors(nameof(Account));
            if ((Category == null || Category.Id == 0) && (Account == null || Account.Id == 0))
            {
                AddError(nameof(Category), "Укажите категорию или счет.");
                AddError(nameof(Account), "Укажите категорию или счет.");
                return;
            }
            _reminder.CategoryId = Category?.Id;
            _reminder.Category = Category;
            _reminder.ServerCategoryId = Category?.ServerId;
            _reminder.AccountId = Account?.Id;
            _reminder.Account = Account;
            _reminder.ServerAccountId = Account?.ServerId;
        }

        private void ValidateType()
        {
            ClearErrors(nameof(Type));
            if (!Enum.IsDefined(typeof(TypeReminder), Type))
            {
                AddError(nameof(Type), "Выберите корректный тип напоминания.");
                return;
            }
            _reminder.Type = Type;
        }

        private void ValidateText()
        {
            ClearErrors(nameof(Text));
            if (string.IsNullOrWhiteSpace(Text))
            {
                AddError(nameof(Text), "Текст напоминания не должен быть пустым.");
                return;
            }
            else if (!ValueValidator.CheckStringInRange(Text, 1, 100))
            {
                AddError(nameof(Text), "Текст напоминания должен быть от 1 до 100 символов.");
                return;
            }
            _reminder.Text = Text;
        }

        private void ValidateDate()
        {
            ClearErrors(nameof(Date));
            if (Date.Date < DateTime.Today.Date && Date.Date != _reminder.Date.Date)
            {
                AddError(nameof(Date), "Дата напоминания должна быть меньше сегодняшей даты");
                return;
            }
            _reminder.Date = Date;
        }

        private void ValidateHour()
        {
            ClearErrors(nameof(Hour));
            if (Hour == null)
            {
                AddError(nameof(Hour), "Укажите часы.");
                return;
            }
            if (Hour < 7 || Hour > 22)
            {
                AddError(nameof(Hour), "Часы должны быть от 7 до 23");
            }
        }

        private void ValidateMinute()
        {
            ClearErrors(nameof(Minute));
            if (Minute == null)
            {
                AddError(nameof(Minute), "Укажите минуты.");
                return;
            }
            if (Minute < 0 || Minute > 59)
            {
                AddError(nameof(Minute), "Минуты должны быть от 0 до 59");
                return;
            }
        }

        private void ValidateTime()
        {
            ClearErrors(nameof(Hour));
            ClearErrors(nameof(Minute));
            var time = new TimeSpan(Hour, Minute,0);
            if(Date.Date == DateTime.Today && time < DateTime.Now.TimeOfDay)
            {
                AddError(nameof(Hour), "Время уже прошло");
                AddError(nameof(Minute), "Время уже прошло");
                return;
            }
            _reminder.Time = time;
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
