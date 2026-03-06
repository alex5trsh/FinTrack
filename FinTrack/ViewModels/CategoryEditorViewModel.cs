using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services;
using FinTrack.Services.Sync;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace FinTrack.ViewModels
{
    public partial class CategoryEditorViewModel: ObservableObject, INotifyDataErrorInfo
    {
        private readonly FinTrackContext _context;

        private readonly Category _category;

        private readonly Category _oldCategory;

        private readonly Dictionary<string, List<string>> _errors = new();

        private readonly CategoryDependencyCleanupService _dependencyCleanupService;

        private readonly CategorySyncService _categorySyncService;

        [ObservableProperty]
        private Category? _parentCategory;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private TypeCategory _type;

        [ObservableProperty]
        private bool _isVisibleSaveButtons;

        [ObservableProperty]
        private bool _isVisibleEditButtons;

        [ObservableProperty]
        private bool _isReadOnlyName;

        [ObservableProperty]
        private bool _isEnabledParentCategory;

        [ObservableProperty]
        private bool _isEnabledType;

        [ObservableProperty]
        private string _nameWork;

        private bool _isEditMode;

        private void OnErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        partial void OnParentCategoryChanged(Category? value)
        {
            ValidateParentCategory();
        }

        partial void OnNameChanged(string value)
        {
            ValidateName();
        }

        partial void OnTypeChanged(TypeCategory value)
        {
            ValidateType();
        }

        public ObservableCollection<Category> ParentCategories { get; }=new ObservableCollection<Category>();

        public Array TypeCategories => Enum.GetValues(typeof(TypeCategory));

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

        public CategoryEditorViewModel(Category? category)
        {   
            _context = new FinTrackContext();
            _dependencyCleanupService = new CategoryDependencyCleanupService(_context);
            _categorySyncService = new CategorySyncService(_context);
            _category = new Category
            {
                UserId = Session.CurrentUserId,
                ServerUserId = Session.CurrentServerUserId
            };
            if (category == null)
            {
                SetAccessControl(true);
                NameWork = "Добавление новой категории";
                _category.SyncState = SyncState.Добавлено;
            }
            else 
            {
                _oldCategory= _context.Categories.First(o => o.Id == category.Id && o.UserId == Session.CurrentUserId);
                _category.CopyCategory(category);
                if(_category.SyncState != SyncState.Добавлено)
                {
                    _category.SyncState = SyncState.Обновлено;
                }               
                Name = _category.Name;
                Type= _category.Type;
                ParentCategory= _context.Categories.FirstOrDefault(c => c.Id == _category.ParentCategoryId && c.UserId == Session.CurrentUserId);
                SetAccessControl(false);
                NameWork = "Редактирование категории";
            }
            LoadParentCategories();
        }

        [RelayCommand]
        private void Edit()
        {
            _isEditMode = true;
            SetAccessControl(true);
            AddParentType();
        }

        [RelayCommand]
        private async Task Delete()
        {
            string messageBoxText = "Категория и связанные с нею операции, бюджеты и напоминания будут безвозвратно удалены. Продолжить?";
            string caption = "Word Processor";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                if (_category != null)
                {
                    if (_oldCategory.SyncState != SyncState.Синхронизировано)
                    {
                        _context.Categories.Remove(_oldCategory);
                    }
                    else
                    {
                        _oldCategory.SyncState = SyncState.Удалено;
                        _context.Categories.Update(_oldCategory);
                    }

                    _context.SaveChanges();
                    _dependencyCleanupService.CleanupCategoryDependencies(_oldCategory);
                    await _categorySyncService.SyncCategoriesAsync();
                    RequestClose?.Invoke(true);
                    _context.Dispose();
                }
            }
        }

        [RelayCommand]
        private async Task Save()
        {
            ValidateName();
            ValidateType();
            if (HasErrors)
            {
                MessageBox.Show("Проверьте ошибки перед сохранением.");
                return;
            }

            if (_category.ParentCategoryId == 0 )
            {
                _category.ParentCategory = null;
                _category.ParentCategoryId = null;
                _category.ServerParentCategoryId = null;
            }

            if (_isEditMode)
            {                
                _oldCategory.CopyCategory(_category);
                _context.Categories.Update(_oldCategory);
            }
            else
            {
                var category = _context.Categories.AsNoTracking().FirstOrDefault(u => u.Name == _category.Name 
                && u.ParentCategoryId == _category.ParentCategoryId && u.Type == _category.Type && u.UserId == Session.CurrentUserId);

                if (category != null)
                {
                    MessageBox.Show("Такая категория уже существует.");
                    return;
                }                
                _context.Categories.Add(_category);         
            }
            
            _context.SaveChanges();
            await _categorySyncService.SyncCategoriesAsync();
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

        private void ValidateName()
        {
            ClearErrors(nameof(Name));
            if (string.IsNullOrWhiteSpace(Name))
            {
                AddError(nameof(Name), "Название категории не должно быть пустым.");
                return;
            }
            else if (!ValueValidator.CheckStringInRange(Name, 1, 50))
            {
                AddError(nameof(Name), "Длина названия должна быть от 1 до 50 символов.");
                return;
            }
            _category.Name = Name;
        }

        private void ValidateType()
        {
            ClearErrors(nameof(Type));
            if (!Enum.IsDefined(typeof(TypeCategory), Type))
            {
                AddError(nameof(Type), "Выберите корректный тип категории.");
            }
            _category.Type = Type;
        }

        private void ValidateParentCategory()
        {
            ClearErrors(nameof(ParentCategory));
            if (ParentCategory != null && ParentCategory.Id == _category.Id)
            {
                AddError(nameof(ParentCategory), "Категория не может быть родителем самой себя.");
            }
            _category.ParentCategoryId = ParentCategory?.Id;
            _category.ServerParentCategoryId = ParentCategory?.ServerId;
            AddParentType();
        }

        private void AddParentType()
        {
            if (ParentCategory != null && ParentCategory.Id != 0)
            {
                Type = ParentCategory.Type;
                IsEnabledType = false;
            }
            else
            {
                IsEnabledType = true;
            }
        }

        private void SetAccessControl(bool isEdit)
        {
            IsReadOnlyName = !isEdit;
            IsEnabledParentCategory = isEdit;
            IsEnabledType = isEdit;
            IsVisibleEditButtons = !isEdit;
            IsVisibleSaveButtons = isEdit;
        }

        private void LoadParentCategories()
        {
            ParentCategories.Clear();
            var noParent = new Category {Name = "Без родителя"};
            ParentCategories.Add(noParent);

            var query = _context.Categories.AsQueryable();
            query = _context.Categories.Where(c => c.ParentCategoryId == null);
            if (_oldCategory != null)
            {
                query = query.Where(c => c.Id != _oldCategory.Id);
            }

            var parents = query.ToList();

            foreach (var parent in parents)
            {
                ParentCategories.Add(parent);
            }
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

