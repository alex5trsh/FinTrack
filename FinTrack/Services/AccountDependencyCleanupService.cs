using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Services
{
    public class AccountDependencyCleanupService
    {
        private readonly FinTrackContext _context;

        public AccountDependencyCleanupService(FinTrackContext context)
        {
            _context = context;
        }

        public void CleanupAccountDependencies(Account account)
        {
            CleanupAccountBudgets(account);
            CleanupAccountReminders(account);
            CleanupAccountFinancialGoal(account);
            _context.SaveChanges();
        }

        private void CleanupAccountBudgets(Account account)
        {
            var budgets = _context.Budgets.Where(c => c.AccountId == account.Id 
                && c.UserId == Session.CurrentUserId)
                .ToList();
            foreach (var budget in budgets)
            {
                if (budget.SyncState != SyncState.Синхронизировано)
                {
                    _context.Budgets.Remove(budget);
                }
                else
                {
                    budget.SyncState = SyncState.Удалено;
                    _context.Budgets.Update(budget);
                }
            }
        }

        private void CleanupAccountReminders(Account account)
        {
            var reminders = _context.Reminders.Where(c => c.AccountId == account.Id 
                && c.UserId == Session.CurrentUserId)
                .ToList();
            foreach (var reminder in reminders)
            {
                if (reminder.SyncState != SyncState.Синхронизировано)
                {
                    _context.Reminders.Remove(reminder);
                }
                else
                {                    
                    reminder.SyncState = SyncState.Удалено;
                    _context.Reminders.Update(reminder);
                }
            }
        }

        private void CleanupAccountFinancialGoal(Account account)
        {
            var financialGoal = _context.FinancialGoals.FirstOrDefault(c => c.UserId == Session.CurrentUserId 
                && c.AccountId == account.Id);
            if (financialGoal == null)
            {
                return;
            }

            if (financialGoal.SyncState != SyncState.Синхронизировано)
            {
                _context.FinancialGoals.Remove(financialGoal);
            }
            else
            {
                financialGoal.SyncState = SyncState.Удалено;
                _context.FinancialGoals.Update(financialGoal);
            }
        }
    }
}
