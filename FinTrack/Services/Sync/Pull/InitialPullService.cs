using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Models.Enums;
using FinTrackLibrary.DTO;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Pull
{
    public class InitialPullService
    {
        private readonly FinTrackContext _context;

        private Dictionary<int, int> _accountMap;

        private Dictionary<int, int> _categoryMap;

        private readonly AccountPullService _accountPullService;

        private readonly CategoryPullService _categoryPullService;

        private readonly OperationPullService _operationPullService;

        private readonly FinancialGoalPullService _financialGoalPullService;

        private readonly BudgetPullService _budgetPullService;

        private readonly ReminderPullService _reminderPullService;

        public InitialPullService(FinTrackContext context)
        {
            _context = context;
            _accountPullService = new AccountPullService(_context);
            _categoryPullService = new CategoryPullService(_context);
            _operationPullService = new OperationPullService(_context);
            _financialGoalPullService = new FinancialGoalPullService(_context);
            _budgetPullService = new BudgetPullService(_context);
            _reminderPullService = new ReminderPullService(_context);
        }

        public async Task PullAllAsync()
        {
            _accountMap = await _accountPullService.PullInitialAccountsAsync();
            _categoryMap = await _categoryPullService.PullInitialCategoriesAsync();
            await _operationPullService.PullInitialOperationsAsync(_categoryMap, _accountMap);
            await _financialGoalPullService.PullInitialFinancialGoalsAsync(_accountMap);
            await _budgetPullService.PullInitialBudgetsAsync(_categoryMap, _accountMap);
            await _reminderPullService.PullInitialRemindersAsync(_categoryMap, _accountMap);
        }
    }
}
