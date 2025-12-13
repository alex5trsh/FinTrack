using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Services
{
    public class AccountRemoveService
    {
        private readonly FinTrackContext _context;

        public AccountRemoveService(FinTrackContext context)
        {
            _context = context;
        }

        public void RemoveAccountDependencies(Account account)
        {
            RemoveAccountBudgets(account);
            RemoveAccountReminders(account);
            RemoveAccountFinancialGoal(account);
            _context.SaveChanges();
        }

        private void RemoveAccountBudgets(Account account)
        {
            var budgets = _context.Budgets.Where(c => c.AccountId == account.Id && c.UserId == Session.CurrentUserId).ToList();
            foreach (var budget in budgets)
            {
                _context.Budgets.Remove(budget);
            }
        }

        private void RemoveAccountReminders(Account account)
        {
            var reminders = _context.Reminders.Where(c => c.AccountId == account.Id && c.UserId == Session.CurrentUserId).ToList();
            foreach (var reminder in reminders)
            {
                _context.Reminders.Remove(reminder);
            }
        }

        private void RemoveAccountFinancialGoal(Account account)
        {
            var financialGoal = _context.FinancialGoals.FirstOrDefault(c => c.UserId == Session.CurrentUserId && c.AccountId == account.Id);
            if (financialGoal == null)
            {
                return;
            }
            _context.FinancialGoals.Remove(financialGoal);
        }
    }
}
