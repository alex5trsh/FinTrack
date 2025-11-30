using Azure;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services;
using Microsoft.EntityFrameworkCore;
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
        private readonly FinTrackContext _context;

        private readonly Category _category;

        private readonly Category _oldCategory;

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

        partial void OnParentCategoryChanged(Category? value)
        {
            _category.ParentCategoryId = value?.Id;
            AddParentType();
        }

        partial void OnNameChanged(string value)
        {
            _category.Name = value;
        }

        partial void OnTypeChanged(TypeCategory value)
        {
            _category.Type = value;
        }

        public ObservableCollection<Category> ParentCategories { get; }=new ObservableCollection<Category>();

        public Array TypeCategories => Enum.GetValues(typeof(TypeCategory));

        public event Action<bool>? RequestClose;

        public CategoryEditorViewModel(Category? category)
        {   
            _context = new FinTrackContext();
            _category = new Category();
            _category.UserId=Session.CurrentUser.Id;
            if (category == null)
            {
                SetAccessControl(true);
                NameWork = "Добавление новой категории";
            }
            else 
            {
                _oldCategory= _context.Categories.First(o => o.Id == category.Id);
                _category.CopyCategory(category);
                Name = _category.Name;
                Type= _category.Type;
                ParentCategory= _context.Categories.FirstOrDefault(c => c.Id == _category.ParentCategoryId);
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
                    _context.Categories.Remove(_oldCategory);
                    _context.SaveChanges();
                    RequestClose?.Invoke(true);
                }
            }
        }

        [RelayCommand]
        private void Save()
        {
            if (Name == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (_category.ParentCategoryId == -1)
            {
                _category.ParentCategory = null;
                _category.ParentCategoryId = null;
            }

            if (_isEditMode)
            {
                _oldCategory.CopyCategory(_category);
                _context.Categories.Update(_oldCategory);
            }
            else
            {
                var category = _context.Categories.AsNoTracking().FirstOrDefault(u => u.Name == _category.Name 
                && u.ParentCategoryId == _category.ParentCategoryId && u.Type == _category.Type);

                if (category != null)
                {
                    MessageBox.Show("Такая категория уже существует.");
                    return;
                }
                _context.Categories.Add(_category);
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


        private void AddParentType()
        {
            if (ParentCategory != null && ParentCategory.Id != -1)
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
            var noParent = new Category(Session.CurrentUser.Id, null, "Без родителя", TypeCategory.Доход);
            noParent.Id = -1;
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
    }
}

