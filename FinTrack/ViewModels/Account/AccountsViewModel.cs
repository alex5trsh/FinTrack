using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Views;
using FinTrackLibrary.Models.Enums;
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
        private string _selectedTypeFilter = "All";       

        [ObservableProperty]
        private string _selectedActiveFilter = "All";       

        [ObservableProperty]
        private bool _filterByAlphabet;       

        [ObservableProperty]
        private string _findAccount;

        [ObservableProperty]
        private decimal _sumActiveAccounts =0;

        [ObservableProperty]
        private decimal _sumNoActiveAccounts=0;

        partial void OnSelectedTypeFilterChanged(string value) => ApplyFilter();

        partial void OnSelectedActiveFilterChanged(string value) => ApplyFilter();

        partial void OnFilterByAlphabetChanged(bool value) => ApplyFilter();

        partial void OnFindAccountChanged(string value) => ApplyFilter();

        public ObservableCollection<Account> Accounts { get; } = new ObservableCollection<Account>();

        public AccountsViewModel()
        {
            LoadAccounts();
            SumBalanceAccounts();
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
                SumBalanceAccounts();
            }
        }

        [RelayCommand]
        private void AddAccount()
        {
            var accountEditorWindow = new AccountEditorWindow(null);

            if (accountEditorWindow.ShowDialog() == true)
            {
                LoadAccounts();
                SumBalanceAccounts();
            }
        }

        private void LoadAccounts()
        {
            using var context = new FinTrackContext();
            Accounts.Clear();
            var accounts = context.Accounts
                .Where(c => c.FamilyMember.FamilyId == Session.CurrentFamilyId && c.SyncState != SyncState.Deleted).ToList();
            foreach (var account in accounts)
            {
                Accounts.Add(account);
            }
        }

        private void SumBalanceAccounts()
        {
            SumActiveAccounts=0;
            SumNoActiveAccounts = 0;
            foreach(var account in Accounts)
            {
                if(account.IsActive)
                {
                    SumActiveAccounts += account.CurrentBalance;
                }
                else
                {
                    SumNoActiveAccounts += account.CurrentBalance;
                }
            }
        }

        private void ApplyFilter()
        {
            using var context = new FinTrackContext();
            var query = context.Accounts.Where(c => c.FamilyMember.FamilyId == Session.CurrentFamilyId
                && c.SyncState != SyncState.Deleted).AsQueryable();

            if (!string.IsNullOrWhiteSpace(FindAccount))
            {
                query = query.Where(c => c.Name.Contains(FindAccount));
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
            {
                Accounts.Add(account);
            }
        }
    }
}

