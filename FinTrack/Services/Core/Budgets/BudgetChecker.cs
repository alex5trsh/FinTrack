using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services.Core.Reminders;
using FinTrackLibrary.Models.Enums;

namespace FinTrack.Services.Core.Budgets
{
    public class BudgetChecker
    {
        private readonly FinTrackContext _context;

        private readonly BudgetService _budgetService;

        private readonly ReminderService _reminderService;

        public BudgetChecker(FinTrackContext context)
        {
            _context = context;
            _budgetService = new BudgetService(context);
            _reminderService = new ReminderService(context);
        }

        public void CheckBudget(Operation operation)
        {
            if (operation.Type != TypeOperation.Expense)
            {
                return;
            }
            var date = operation.Date.Date;
            var budgets = _context.Budgets.Where(c => c.UserId == Session.CurrentUserId && c.StartOfPeriod <= date
            && c.EndOfPeriod >= date).ToList();
            if (!budgets.Any())
            {
                return;
            }

            var categoryBudget = budgets.FirstOrDefault(c => c.CategoryId == operation.Category.Id && c.AccountId == null);
            var budgetService = new BudgetService(_context);

            if (categoryBudget != null && budgetService.IsLimitExceeded(categoryBudget))
            {
                _reminderService.CreateReminder(null, operation.Category, TypeReminder.Превышение_лимита, 
                    "Вы превысили бюджет по категории!");
            }

            var accountBudgets = budgets.FirstOrDefault(c => c.CategoryId == null && c.AccountId == operation.AccountFrom.Id);

            if (accountBudgets != null && budgetService.IsLimitExceeded(accountBudgets))
            {
                _reminderService.CreateReminder(operation.AccountFrom, null, TypeReminder.Превышение_лимита,
                    "Вы превысили бюджет по счету!");
            }

            var categoryAccountBudgets = budgets.FirstOrDefault(c => c.CategoryId == operation.Category.Id 
                && c.AccountId == operation.AccountFrom.Id);

            if (categoryAccountBudgets != null && budgetService.IsLimitExceeded(categoryAccountBudgets))
            {
                _reminderService.CreateReminder(operation.AccountFrom, operation.Category, TypeReminder.Превышение_лимита,
                    "Вы превысили бюджет по категории и счету!");
            }
        }
    }
}
