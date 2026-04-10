using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;

namespace FinTrack.Services.Core.Accounts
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
                && c.FamilyMemberId == Session.CurrentFamilyMemberId)
                .ToList();
            foreach (var budget in budgets)
            {
                if (budget.SyncState == SyncState.Created)
                {
                    _context.Budgets.Remove(budget);
                }
                else
                {
                    budget.SyncState = SyncState.Deleted;
                    budget.UpdatedAt = DateTime.UtcNow;
                    _context.Budgets.Update(budget);
                }
            }
        }

        private void CleanupAccountReminders(Account account)
        {
            var reminders = _context.Reminders.Where(c => c.AccountId == account.Id 
                && c.FamilyMemberId == Session.CurrentFamilyMemberId)
                .ToList();
            foreach (var reminder in reminders)
            {
                if (reminder.SyncState == SyncState.Created)
                {
                    _context.Reminders.Remove(reminder);
                }
                else
                {                    
                    reminder.SyncState = SyncState.Deleted;
                    reminder.UpdatedAt = DateTime.UtcNow;
                    _context.Reminders.Update(reminder);
                }
            }
        }

        private void CleanupAccountFinancialGoal(Account account)
        {
            var financialGoal = _context.FinancialGoals.FirstOrDefault(c => c.FamilyMemberId == Session.CurrentFamilyMemberId
                && c.AccountId == account.Id);
            if (financialGoal == null)
            {
                return;
            }

            if (financialGoal.SyncState == SyncState.Created)
            {
                _context.FinancialGoals.Remove(financialGoal);
            }
            else
            {
                financialGoal.SyncState = SyncState.Deleted;
                financialGoal.UpdatedAt = DateTime.UtcNow;
                _context.FinancialGoals.Update(financialGoal);
            }
        }
    }
}
