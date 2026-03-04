using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Services
{
    public class CategoryDependencyCleanupService
    {
        private readonly FinTrackContext _context;

        private readonly TransactionService _transactionService;

        public CategoryDependencyCleanupService(FinTrackContext context) 
        { 
            _context= context;
            _transactionService = new TransactionService(context);
        }

        public void CleanupCategoryDependencies(Category category)
        {
            CleanupCategoryOperations(category);
            CleanupCategoryBudgets(category);
            CleanupCategoryReminders(category);
            _context.SaveChanges();
        }

        private void CleanupCategoryOperations(Category category)
        {
            var operations = _context.Operations.Where(c => c.CategoryId == category.Id 
            && c.UserId == Session.CurrentUserId)
                .ToList();
            if (category.ParentCategoryId == null)
            {
                foreach (var operation in operations)
                {
                    _transactionService.DeleteOperation(operation);
                }
            }
            else
            {
                foreach (var operation in operations)
                {
                    operation.CategoryId = category.ParentCategoryId;
                    operation.ServerCategoryId = category.ServerParentCategoryId;
                    _context.Update(operation);
                }
            }
        }

        private void CleanupCategoryBudgets(Category category)
        {
            if (category.ParentCategoryId != null)
            {
                return;
            }
            if (category.Type != TypeCategory.Расход)
            {
                return;
            }
            var budgets = _context.Budgets.Where(c => c.CategoryId == category.Id 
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

        private void CleanupCategoryReminders(Category category)
        {
            if (category.ParentCategoryId != null)
            {
                return;
            }
            if (category.Type != TypeCategory.Расход)
            {
                return;
            }

            var reminders = _context.Reminders.Where(c => c.CategoryId == category.Id 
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
    }
}
