using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Services
{
    public class OperationCheckService
    {
        private readonly FinTrackContext _context;

        private readonly BudgetService _budgetService;

        private readonly ReminderService _reminderService;

        public OperationCheckService(FinTrackContext context) 
        {
            _context = context;
            _budgetService=new BudgetService(context);
            _reminderService=new ReminderService(context);
        }

        public void ApplyRules(Operation operation)
        {
            CheckBudget(operation);
            CheckFinancialGoal(operation);
        }

        private void CheckBudget(Operation operation)
        {
            if (operation.Type != TypeOperation.Расход)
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
                _reminderService.CreateReminder(null, operation.Category, TypeReminder.Превышение_лимита, "Вы превысили бюджет по категории!");
            }
            var accountBudgets = budgets.FirstOrDefault(c => c.CategoryId == null && c.AccountId == operation.AccountFrom.Id);
            if (accountBudgets != null && budgetService.IsLimitExceeded(accountBudgets))
            {
                _reminderService.CreateReminder(operation.AccountFrom, null, TypeReminder.Превышение_лимита, "Вы превысили бюджет по счету!");
            }
            var categoryAccountBudgets = budgets.FirstOrDefault(c => c.CategoryId == operation.Category.Id && c.AccountId == operation.AccountFrom.Id);
            if (categoryAccountBudgets != null && budgetService.IsLimitExceeded(categoryAccountBudgets))
            {
                _reminderService.CreateReminder(operation.AccountFrom, operation.Category, TypeReminder.Превышение_лимита, "Вы превысили бюджет по категории и счету!");
            }
        }

        private void CheckFinancialGoal(Operation operation)
        {
            if (operation.Type == TypeOperation.Расход)
            {
                return;
            }
            if (operation.AccountTo.Type != TypeAccount.Финансовая_цель)
            {
                return;
            }

            var financialGoal = _context.FinancialGoals.FirstOrDefault(c => c.UserId == Session.CurrentUserId && c.AccountId == operation.AccountTo.Id);
            if (financialGoal != null && operation.AccountTo.CurrentBalance >= financialGoal.Sum)
            {
                _reminderService.CreateReminder(operation.AccountTo, null, TypeReminder.Цель_достигнута, "Вы достигли финансовой цели!");
            }
        }     
    }
}
