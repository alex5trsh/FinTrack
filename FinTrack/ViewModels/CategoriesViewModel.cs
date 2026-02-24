using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services;
using FinTrack.Views;
using FinTrackLibrary.Models.Enums;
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
        private string _selectedTypeFilter = "All";       

        [ObservableProperty]
        private string _selectedParentFilter = "All";        

        [ObservableProperty]
        private bool _filterByAlphabet;

        [ObservableProperty]
        private string _findCategory;       

        partial void OnSelectedTypeFilterChanged(string value) => ApplyFilter();

        partial void OnSelectedParentFilterChanged(string value) => ApplyFilter();

        partial void OnFilterByAlphabetChanged(bool value) => ApplyFilter();

        partial void OnFindCategoryChanged(string value) => ApplyFilter();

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
            using var context = new FinTrackContext();
            var categories = context.Categories.Include(c => c.ParentCategory)
                .Where(c => c.UserId==Session.CurrentUserId).ToList();
            SortByParents(categories);

            var _syncService = new SyncService(context);
            _syncService.SyncCategoriesAsync();
        }

        private void ApplyFilter()
        {
            using var context = new FinTrackContext();
            var query = context.Categories.Where(c => c.UserId==Session.CurrentUserId).Include(c => c.ParentCategory).AsQueryable();

            if (!string.IsNullOrWhiteSpace(FindCategory))
            {
                query = query.Where(c => c.Name.Contains(FindCategory)
                || (c.ParentCategory != null && c.ParentCategory.Name.Contains(FindCategory)));
            }

            switch (SelectedTypeFilter)
            {
                case "Income":
                    query = query.Where(c => c.Type == TypeCategory.Доход);
                    break;
                case "Expense":
                    query = query.Where(c => c.Type == TypeCategory.Расход);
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

            var filteredCategories = query.ToList();

            if (SelectedTypeFilter!="WithParent" && FilterByAlphabet)
            {
                SortByParents(filteredCategories);
            }
            else
            {
                Categories.Clear();
                foreach (var c in filteredCategories)
                {
                    Categories.Add(c);
                }
            }   
        } 
        
        public void SortByParents(List<Category> categories)
        {
            Categories.Clear();
            var parents = categories.Where(c => c.ParentCategoryId == null && c.UserId == Session.CurrentUserId)
                .OrderBy(c => c.Name).ToList();
            var children = categories.Where(c => c.ParentCategoryId != null && c.UserId == Session.CurrentUserId)
                .OrderBy(c => c.Name).ToList();
            foreach (var parent in parents)
            {
                Categories.Add(parent);
                var sub = children.Where(c => c.ParentCategoryId == parent.Id).ToList();
                foreach (var child in sub)
                {
                    Categories.Add(child);
                }
            }
        }
    }
}
