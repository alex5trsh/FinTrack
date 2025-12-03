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
    public class BudgetService
    {
        private readonly FinTrackContext _context;

        public BudgetService(FinTrackContext context)
        {
            _context = context;
        }

        public decimal GetSpentAmount(Budget budget)
        {
            return _context.Operations
                .Where(o =>
                    o.UserId == budget.UserId &&
                    (o.CategoryId == budget.CategoryId || o.Category.ParentCategoryId == budget.CategoryId )&&
                    o.AccountFromId == budget.AccountId &&
                    o.Date >= budget.StartOfPeriod &&
                    o.Date <= budget.EndOfPeriod &&
                    o.Type == TypeOperation.Расход)
                .Sum(o => (decimal?)o.Sum ?? 0);
        }

        public decimal GetRemainingAmount(Budget budget)
        {
            var spent = GetSpentAmount(budget);
            return budget.LimitAmount - spent;
        }

        public bool IsLimitExceeded(Budget budget)
        {
            return GetSpentAmount(budget) > budget.LimitAmount;
        }

        public void UpdateBudget(Budget budget)
        {
            budget.Spent = GetSpentAmount(budget);
            budget.Remaining = budget.LimitAmount - budget.Spent;
            budget.IsExceeded = budget.Spent > budget.LimitAmount;

            _context.Budgets.Update(budget);
            _context.SaveChanges();
        }
    }
}
