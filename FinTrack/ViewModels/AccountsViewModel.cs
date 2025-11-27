using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.ViewModels
{
    public partial class AccountsViewModel:ObservableObject
    {
        [ObservableProperty]
        private Account _selectedAccount;

        [ObservableProperty]
        private string _name;

        [ObservableProperty]
        private TypeAccount _type;

        [ObservableProperty]
        private decimal _currentBalance;

        [ObservableProperty]
        private bool _isActive;

        [ObservableProperty]
        private string _selectedTypeFilter = "All";

        partial void OnSelectedTypeFilterChanged(string value) => ApplyFilter();

        [ObservableProperty]
        private string _selectedActiveFilter = "All";

        partial void OnSelectedActiveFilterChanged(string value) => ApplyFilter();

        [ObservableProperty]
        private bool _filterByAlphabet;

        partial void OnFilterByAlphabetChanged(bool value) => ApplyFilter();

        [ObservableProperty]
        private string _findAccount;

        partial void OnFindAccountChanged(string value) => ApplyFilter();

        private FinTrackContext _context;

        public ObservableCollection<Account> Accounts { get; } = new ObservableCollection<Account>();

        public AccountsViewModel()
        {
            LoadAccounts();
        }

        [RelayCommand]
        public void EditAccount()
        {
            if (SelectedAccount == null)
            {
                return;
            }
            var accountEditorWindow = new AccountEditorWindow(SelectedAccount);

            if (accountEditorWindow.ShowDialog() == true)
            {
                LoadAccounts();
            }
        }

        [RelayCommand]
        private void AddAccount()
        {
            var accountEditorWindow = new AccountEditorWindow(null);

            if (accountEditorWindow.ShowDialog() == true)
            {
                LoadAccounts();
            }
        }

        private void LoadAccounts()
        {
            _context = new FinTrackContext();
            Accounts.Clear();
            var accounts = _context.Accounts.ToList();
            foreach (var account in accounts)
            {
                Accounts.Add(account);
            }
        }

        private void ApplyFilter()
        {

            var query = _context.Accounts.AsQueryable();

            if (!string.IsNullOrWhiteSpace(FindAccount))
            {
                query = _context.Accounts.Where(c => c.Name.Contains(FindAccount));
            }

            switch (SelectedTypeFilter)
            {
                case "Cash":
                    query = query.Where(c => c.Type == TypeAccount.Наличные);
                    break;
                case "SavingsAccount":
                    query = query.Where(c => c.Type == TypeAccount.Сберегательный_счет);
                    break;
                case "CreditAccount":
                    query = query.Where(c => c.Type == TypeAccount.Кредитный_счет);
                    break;
                case "Deposit":
                    query = query.Where(c => c.Type == TypeAccount.Вклад);
                    break;
                case "DebitAccount":
                    query = query.Where(c => c.Type == TypeAccount.Дебетовый_счет);
                    break;
                case "AccumulateAccount":
                    query = query.Where(c => c.Type == TypeAccount.Накопительный_счет);
                    break;
                case "FinancialGoal":
                    query = query.Where(c => c.Type == TypeAccount.Финансовая_цель);
                    break;
            }

            switch (SelectedActiveFilter)
            {
                case "Active":
                    query = query.Where(c => c.IsActive == true);
                    break;
                case "NoActive":
                    query = query.Where(c => c.IsActive == false);
                    break;

            }

            if (FilterByAlphabet)
                query = query.OrderBy(c => c.Name);

            var filteredAccounts = query.ToList();

            Accounts.Clear();
            foreach (var account in filteredAccounts)
                Accounts.Add(account);
        }
    }
}

