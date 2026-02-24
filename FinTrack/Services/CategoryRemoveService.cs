using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Services
{
    public class CategoryRemoveService
    {
        private readonly FinTrackContext _context;

        private readonly OperationService _operationService;

        public CategoryRemoveService(FinTrackContext context) 
        { 
            _context= context;
            _operationService = new OperationService(context);
        }
        public void RemoveCategoryDependencies(Category category)
        {
            RemoveCategoryOperations(category);
            RemoveCategoryBudgets(category);
            RemoveCategoryReminders(category);
            _context.SaveChanges();
        }

        private void RemoveCategoryOperations(Category category)
        {
            var operations = _context.Operations.Where(c => c.CategoryId == category.Id && c.UserId == Session.CurrentUserId).ToList();
            if (category.ParentCategoryId == null)
            {
                foreach (var operation in operations)
                {
                    _operationService.DeleteOperation(operation);
                }
            }
            else
            {
                foreach (var operation in operations)
                {
                    operation.CategoryId = category.ParentCategoryId;
                    _context.Update(operation);
                }
            }
        }

        private void RemoveCategoryBudgets(Category category)
        {
            if (category.ParentCategoryId != null)
            {
                return;
            }
            if (category.Type != TypeCategory.Расход)
            {
                return;
            }
            var budgets = _context.Budgets.Where(c => c.CategoryId == category.Id && c.UserId == Session.CurrentUserId).ToList();
            foreach (var budget in budgets)
            {
                _context.Budgets.Remove(budget);
            }
        }

        private void RemoveCategoryReminders(Category category)
        {
            if (category.ParentCategoryId != null)
            {
                return;
            }
            if (category.Type != TypeCategory.Расход)
            {
                return;
            }

            var reminders = _context.Reminders.Where(c => c.CategoryId == category.Id && c.UserId == Session.CurrentUserId).ToList();
            foreach (var reminder in reminders)
            {
                _context.Reminders.Remove(reminder);
            }
        }
    }
}
