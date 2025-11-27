using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace FinTrack.ViewModels
{
    public partial class CategoryEditorViewModel: ObservableObject
    {
        [ObservableProperty]
        private Category _parentCategory;

        partial void OnParentCategoryChanged(Category value) => AddParentType();

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private TypeOperation _type;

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

        private readonly Category _category;

        private int? _parentCategoryId = null;

        private readonly FinTrackContext _context;

        public ObservableCollection<Category> ParentCategories { get; }=new ObservableCollection<Category>();

        public Array TypeOperations => Enum.GetValues(typeof(TypeOperation));

        public event Action<bool>? RequestClose;

        public CategoryEditorViewModel(Category? category)
        {   
            _context = new FinTrackContext();
            if (category == null)
            {
                _category = new Category();
                ChangeAccessFields(false);
                IsVisibleEditButtons = false;
                IsVisibleSaveButtons = true;
                NameWork = "Добавление новой категории";
            }
            else 
            {
                _category = _context.Categories.First(c => c.Id == category.Id);
                Name = category.Name;
                Type= category.Type;
                ParentCategory= _context.Categories.FirstOrDefault(c => c.Id == category.ParentCategoryId);
                ChangeAccessFields(true);
                IsVisibleEditButtons = true;
                IsVisibleSaveButtons = false;
                NameWork = "Редактирование категории";
            }
            var noParent = new Category(Session.CurrentUser.Id, null, "Без родителя", TypeOperation.Доход);
            noParent.Id = -1;
            ParentCategories.Add(noParent);
            var parents=_context.Categories.Where(c => c.ParentCategoryId == null && c.Id != _category.Id).ToList();
            foreach (var p in parents)
            {
                ParentCategories.Add(p);
            }
        }

        [RelayCommand]
        private void Edit()
        {
            _isEditMode = true;
            ChangeAccessFields(false);
            IsVisibleEditButtons = true;
            IsVisibleSaveButtons = true;
            AddParentType();
        }

        [RelayCommand]
        private void Delete()
        {
            string messageBoxText = "Категория будет безвозвратно удалена. Продолжить?";
            string caption = "Word Processor";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                if (_category != null)
                {
                    _context.Categories.Remove(_category);
                    _context.SaveChanges();
                    RequestClose?.Invoke(true);
                }
            }
        }

        [RelayCommand]
        private void Save()
        {
            if (Name != null)
            {

                if (ParentCategory != null && ParentCategory.Id >= 0)
                {
                    _parentCategoryId = ParentCategory.Id;
                }

                if (_isEditMode)
                {
                    if (_category.ParentCategoryId != _parentCategoryId)
                    {
                        _category.ParentCategoryId = _parentCategoryId;
                    }
                    if (_category.Name != Name)
                    {
                        _category.Name = Name;
                    }
                    if (_category.Type != Type)
                    {
                        _category.Type = Type;
                    }
                    _context.Categories.Update(_category);
                }
                else
                {
                    var category = _context.Categories.FirstOrDefault(u => u.Name == Name && u.ParentCategoryId == _parentCategoryId && u.Type == Type);

                    if (category != null)
                    {
                        MessageBox.Show("Такая категория уже существует.");
                        return;
                    }
                    else
                    {
                        var newCategory = new Category(Session.CurrentUser.Id, _parentCategoryId, Name, Type);
                        _context.Categories.Add(newCategory);
                    }
                }
                _context.SaveChanges();
                RequestClose?.Invoke(true);

            }
            else
            {
                MessageBox.Show("Заполните все поля!");
            }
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


        private void AddParentType()
        {
            if (ParentCategory!=null && ParentCategory.Id != -1)
            {
                Type = ParentCategory.Type;
                IsEnabledType = false;
            }
            else
            {
                IsEnabledType = true;
            }
        }

        private void ChangeAccessFields(bool value)
        {
            IsReadOnlyName = value;
            IsEnabledParentCategory = !value;
            IsEnabledType = !value;

        }
    }
}

