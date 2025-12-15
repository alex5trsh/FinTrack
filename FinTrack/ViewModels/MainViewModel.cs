using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services;
using FinTrack.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace FinTrack.ViewModels
{
    public partial  class MainViewModel:ObservableObject
    {
        private readonly Navigator _nav;

        public event Action? LogoutRequested;

        public MainViewModel(Navigator nav)
        {
            _nav = nav;
        }

        [RelayCommand]
        private void OpenDashboardPage()
        {
            _nav.Navigate(new MainPanelPage());
        }

        [RelayCommand]
        private void OpenUserPage()
        {
            _nav.Navigate(new UserPage());
        }

        [RelayCommand]
        private void OpenCategoryPage()
        {
            _nav.Navigate(new CategoriesPage());
        }

        [RelayCommand]
        private void OpenAccountPage()
        {
            _nav.Navigate(new AccountsPage());
        }

        [RelayCommand]
        private void OpenOperationPage()
        {
            _nav.Navigate(new OperationsPage());
        }

        [RelayCommand]
        private void OpenFinancialGoalPage()
        {
            _nav.Navigate(new FinancialGoalsPage());
        }

        [RelayCommand]
        private void OpenBudgetPage()
        {
            _nav.Navigate(new BudgetsPage());
        }

        [RelayCommand]
        private void OpenReminderPage()
        {
            _nav.Navigate(new RemindersPage());
        }

        [RelayCommand]
        private void OpenReportsPage()
        {
            _nav.Navigate(new ReportsPage());
        }

        [RelayCommand]
        private void OpenOperationEditorWindow()
        {
            var operationEditorWindow = new OperationEditorWindow(null);

            if (operationEditorWindow.ShowDialog() == true)
            {
                MessageBox.Show("Операция добавлена успешно!");
            }
        }

        [RelayCommand]
        private void OpenAccountEditorWindow()
        {
            var accountEditorWindow = new AccountEditorWindow(null);

            if (accountEditorWindow.ShowDialog() == true)
            {
                MessageBox.Show("Счет добавлен успешно!");
            }
        }

        [RelayCommand]
        private void OpenCategoryEditorWindow()
        {
            var categoryEditorWindow = new CategoryEditorWindow(null);

            if (categoryEditorWindow.ShowDialog() == true)
            {
                MessageBox.Show("Категория добавлена успешно!");
            }
        }


        [RelayCommand]
        private void Logout()
        {
            string messageBoxText = "Вы уверены, что хотите выйти из учетной записи?.";
            string caption = "Удаление учетной записи";
            MessageBoxButton button = MessageBoxButton.YesNo;
            MessageBoxImage icon = MessageBoxImage.Warning;
            MessageBoxResult result;

            result = MessageBox.Show(messageBoxText, caption, button, icon, MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                Session.Loogout();
                LogoutRequested?.Invoke();
            }
        }

    }
}
