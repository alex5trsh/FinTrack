using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;

namespace FinTrack.Services.Core.Categories
{
    public class CategoryDependencyCleanupService
    {
        private readonly FinTrackContext _context;

        public CategoryDependencyCleanupService(FinTrackContext context) 
        { 
            _context= context;
        }

        public void CleanupCategoryDependencies(Category category)
        {
            CleanupCategoryBudgets(category);
            CleanupCategoryReminders(category);
            _context.SaveChanges();
        }

        private void CleanupCategoryBudgets(Category category)
        {
            if (category.ParentCategoryId != null)
            {
                return;
            }
            if (category.Type != TypeCategory.Expense)
            {
                return;
            }
            var budgets = _context.Budgets.Where(c => c.CategoryId == category.Id 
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

        private void CleanupCategoryReminders(Category category)
        {
            if (category.ParentCategoryId != null)
            {
                return;
            }
            if (category.Type != TypeCategory.Expense)
            {
                return;
            }

            var reminders = _context.Reminders.Where(c => c.CategoryId == category.Id 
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
    }
}
