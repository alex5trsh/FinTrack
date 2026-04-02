using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Services.Core.Budgets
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
            var query = _context.Operations.AsQueryable();

            if (budget.CategoryId != null)
            {
                query = query.Where(o => o.CategoryId == budget.CategoryId || o.Category.ParentCategoryId == budget.CategoryId);
            }

            if (budget.AccountId != null)
            {
                query = query.Where(o => o.AccountFromId == budget.AccountId);
            }

            query = query.Where(o =>
                    o.UserId == budget.UserId &&
                    o.Date >= budget.StartOfPeriod &&
                    o.Date <= budget.EndOfPeriod &&
                    o.Type == TypeOperation.Expense);

            var spent = query
                .Sum(o => (decimal?)o.Sum ?? 0);

            return spent;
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
    }
}
