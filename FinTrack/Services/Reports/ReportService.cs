using FinTrack.Data;
using FinTrack.DTO;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrack.Services.Core.Budgets;
using FinTrackLibrary.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Services.Reports
{
    public class ReportService
    {
        private readonly FinTrackContext _context;

        private BudgetService _budgetService;

        public ReportService(FinTrackContext context)
        {
            _context = context;
        }

        public List<PieChartPointDTO> GetCategoryPieData(DateTime start, DateTime end, int? accountFromId, 
            int? accountToId, int? familyMemberId, TypeOperation type)
        {
            var query = _context.Operations
                .Include(o => o.Category)
                .ThenInclude(c => c.ParentCategory)
                .Include(o => o.AccountFrom)
                .Include(o => o.AccountTo)
                .Where(o => o.FamilyMember.FamilyId== Session.CurrentFamilyId
                 && o.SyncState != SyncState.Deleted);

            if (start != default)
                query = query.Where(o => o.Date.Date >= start.Date);

            if (end != default)
                query = query.Where(o => o.Date.Date <= end.Date);

            if (type ==TypeOperation.Income)
            {
                if (accountToId != 0)
                {
                    query = query.Where(o => o.AccountToId == accountToId);
                }
                query = query.Where(o => o.Category.Type == TypeCategory.Income);
            }
            else if (type == TypeOperation.Expense)
            {
                if (accountFromId != 0)
                {
                    query = query.Where(o => o.AccountFromId == accountFromId);
                }
                query = query.Where(o => o.Category.Type == TypeCategory.Expense);
            }

            if(familyMemberId != 0)
            {
                query = query.Where(o => o.FamilyMemberId == familyMemberId);
            }

            var filtered = query
                .GroupBy(o => o.Category.ParentCategoryId ?? o.Category.Id)
                .Select(g => new PieChartPointDTO
                {
                    CategoryId = g.Key,
                    CategoryName = g.First().Category.ParentCategoryId == null
                       ? g.First().Category.Name
                       : g.First().Category.ParentCategory.Name,
                    TotalAmount = g.Sum(x => x.Sum)
                })
                .ToList();

            return filtered;
        }

        public List<BarChartPointDTO> GetBarChartData(DateTime start, DateTime end, int? accountId, int? categoryId, 
            int? familyMemberId, string groupBy)
        {
            var query = _context.Operations
                .Include(o => o.Category)
                .Include(o => o.AccountFrom)
                .Include(o => o.AccountTo)
                .Where(o => o.FamilyMember.FamilyId == Session.CurrentFamilyId
                && o.SyncState != SyncState.Deleted);

            if (start != default)
                query = query.Where(o => o.Date.Date >= start.Date);

            if (end != default)
                query = query.Where(o => o.Date.Date <= end.Date);

            if(accountId != 0)
                query = query.Where(o => o.AccountFromId == accountId || o.AccountToId == accountId);

            if (categoryId != 0)
                query = query.Where(o => 
                o.CategoryId == categoryId || o.Category.ParentCategoryId == categoryId);

            if (familyMemberId != 0)
            {
                query = query.Where(o => o.FamilyMemberId == familyMemberId);
            }

            var filtered = query.AsEnumerable()
                .GroupBy(o => groupBy switch
                {
                    "По дням" => o.Date.ToString("D"),
                    "По месяцам" => o.Date.ToString("Y"),
                    _ => o.Date.ToString("yyyy")
                })
                .Select(g => new BarChartPointDTO
                {
                    Label=g.Key,
                    Income=g.Where(x => x.Type == TypeOperation.Income).Sum(x => x.Sum),
                    Expense = g.Where(x => x.Type == TypeOperation.Expense).Sum(x => x.Sum),
                    IncomingTransfer = g.Where(x => x.Type == TypeOperation.Transfer
                    && x.AccountToId == accountId && accountId != null).Sum(x => x.Sum),
                    OutgoingTransfer = g.Where(x => x.Type == TypeOperation.Transfer
                    && x.AccountFromId == accountId && accountId != null).Sum(x => x.Sum)
                }
                )
                .OrderBy(x => x.Label)
                .ToList();

            return filtered;
        }

        public List<ProgressBarChartPointDTO> GetBudgetProgress(DateTime start, DateTime end,
            int? accountId, int? categoryId, int? familyMemberId)
        {
            _budgetService = new BudgetService(_context);

            var query = _context.Budgets
                .Include(b => b.Account)
                .Include(b => b.Category)
                .Where(b => b.FamilyMember.FamilyId == Session.CurrentFamilyId
                 && b.SyncState != SyncState.Deleted);

            if (start != default)
                query = query.Where(o => o.EndOfPeriod.Date >= start.Date);

            if (end != default)
                query = query.Where(o => o.StartOfPeriod.Date <= end.Date);

            if (accountId != 0)
                query = query.Where(o => o.AccountId == accountId);           

            if (categoryId != 0)
                query = query.Where(o => o.CategoryId == categoryId);

            if (familyMemberId != 0)
                query = query.Where(o => o.FamilyMemberId == familyMemberId);

            var filtered = query.AsEnumerable()
                .Select(g => new ProgressBarChartPointDTO
                {
                    Label = $" {g.FullName} " +
                    $"{Environment.NewLine}" +
                    $"{g.StartOfPeriod:dd.MM.yy} - {g.EndOfPeriod:dd.MM.yy}",
                    Max = g.LimitAmount,
                    Current = _budgetService.GetSpentAmount(g)
                }
                )
                .OrderBy(x => x.Label)
                .ToList();

            return filtered;
        }

        public List<ProgressBarChartPointDTO> GetFinancialGoalsProgress(DateTime start, DateTime end, Status status,
            int? familyMemberId)
        {
            var query = _context.FinancialGoals
                .Include(b => b.Account)
                .Where(b => b.FamilyMember.FamilyId == Session.CurrentFamilyId
                && b.SyncState != SyncState.Deleted);

            if (start != default)
                query = query.Where(o => o.DateOfEnd.Date >= start.Date);

            if (end != default)
                query = query.Where(o => o.DateOfStart.Date <= end.Date);

            query = query.Where(o => o.Status == status);

            if (familyMemberId != 0)
                query = query.Where(o => o.FamilyMemberId == familyMemberId);

            var filtered = query.AsEnumerable()
                .Select(g => new ProgressBarChartPointDTO
                {
                    Label = $"{g.Name} " +
                    $"{Environment.NewLine}" +
                    $"{g.DateOfStart:dd.MM.yy} - {g.DateOfEnd:dd.MM.yy}",
                    Max = g.Sum,
                    Current = g.Account.CurrentBalance
                }
                )
                .OrderBy(x => x.Label)
                .ToList();

            return filtered;
        }
    }
}
