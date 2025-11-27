using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Views;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;

namespace FinTrack.ViewModels
{
    public partial class CategoriesViewModel:ObservableObject
    {
        [ObservableProperty]
        private Category _selectedCategory;

        [ObservableProperty]
        private Category _parentCategory;

        [ObservableProperty] 
        private string _name;

        [ObservableProperty]
        private TypeOperation _type;

        [ObservableProperty]
        private string _selectedTypeFilter = "All";

        partial void OnSelectedTypeFilterChanged(string value) => ApplyFilter();

        [ObservableProperty]
        private string _selectedParentFilter = "All";

        partial void OnSelectedParentFilterChanged(string value) => ApplyFilter();

        [ObservableProperty]
        private bool _filterByAlphabet;

        partial void OnFilterByAlphabetChanged(bool value) => ApplyFilter();

        [ObservableProperty]
        private string _findCategory;

        partial void OnFindCategoryChanged(string value) => ApplyFilter();

        private FinTrackContext _context;

        public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

        public CategoriesViewModel()
        {
            LoadCategories();
        }

        [RelayCommand]
        public void EditCategory()
        {
            if(SelectedCategory==null)
            { 
                return;
            }
            var categoryEditorWindow = new CategoryEditorWindow(SelectedCategory);

            if (categoryEditorWindow.ShowDialog() == true) 
            {
                LoadCategories();
            }
        }

        [RelayCommand]
        private void AddCategory()
        {
            var categoryEditorWindow = new CategoryEditorWindow(null);

            if (categoryEditorWindow.ShowDialog() == true)
            {
                LoadCategories();

            }
        }

        private void LoadCategories()
        {
            _context = new FinTrackContext();
            Categories.Clear();
            var categories = _context.Categories.Include(c => c.ParentCategory).ToList();
            foreach (var c in categories)
            {
                Categories.Add(c);
            }
        }

        private void ApplyFilter()
        {

            var query = _context.Categories.AsQueryable();

            if (!string.IsNullOrWhiteSpace(FindCategory))
            {
                query = _context.Categories.Where(c => c.Name.Contains(FindCategory)
                || (c.ParentCategory != null && c.ParentCategory.Name.Contains(FindCategory)));
            }

            switch (SelectedTypeFilter)
            {
                case "Income":
                    query = query.Where(c => c.Type == TypeOperation.Доход);
                    break;
                case "Expense":
                    query = query.Where(c => c.Type == TypeOperation.Расход);
                    break;
                case "Transfer":
                    query = query.Where(c => c.Type == TypeOperation.Перевод);
                    break;

            }

            switch (SelectedParentFilter)
            {
                case "WithParent":
                    query = query.Where(c => c.ParentCategoryId != null);
                    break;
                case "WithoutParent":
                    query = query.Where(c => c.ParentCategoryId == null);
                    break;

            }

            if (FilterByAlphabet)
                query = query.OrderBy(c => c.Name);

            var filteredCategories = query
                .Include(c => c.ParentCategory)
                .ToList();

            Categories.Clear();
            foreach (var c in filteredCategories)
                Categories.Add(c);
        }        
    }
}
