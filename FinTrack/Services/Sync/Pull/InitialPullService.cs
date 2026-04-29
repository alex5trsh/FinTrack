using FinTrack.Data;

namespace FinTrack.Services.Sync.Pull
{
    public class InitialPullService
    {
        private readonly FinTrackContext _context;

        private Dictionary<int, int> _familyMemberMap;

        private Dictionary<int, int> _accountMap;

        private Dictionary<int, int> _categoryMap;       

        private readonly FamilyMemberPullService _familyMemberPullService;

        private readonly AccountPullService _accountPullService;

        private readonly CategoryPullService _categoryPullService;

        private readonly OperationPullService _operationPullService;

        private readonly FinancialGoalPullService _financialGoalPullService;

        private readonly BudgetPullService _budgetPullService;

        private readonly ReminderPullService _reminderPullService;

        public InitialPullService(FinTrackContext context)
        {
            _context = context;
            _familyMemberPullService = new FamilyMemberPullService(_context);
            _accountPullService = new AccountPullService(_context);
            _categoryPullService = new CategoryPullService(_context);
            _operationPullService = new OperationPullService(_context);
            _financialGoalPullService = new FinancialGoalPullService(_context);
            _budgetPullService = new BudgetPullService(_context);
            _reminderPullService = new ReminderPullService(_context);
        }

        public async Task PullAllAsync()
        {
            _familyMemberMap = await _familyMemberPullService.PullInitialFamilyMemberAsync();
            _accountMap = await _accountPullService.PullInitialAccountsAsync(_familyMemberMap);
            _categoryMap = await _categoryPullService.PullInitialCategoriesAsync(_familyMemberMap);
            await _operationPullService.PullInitialOperationsAsync(_familyMemberMap,_categoryMap, _accountMap);
            await _financialGoalPullService.PullInitialFinancialGoalsAsync(_familyMemberMap,_accountMap);
            await _budgetPullService.PullInitialBudgetsAsync(_familyMemberMap, _categoryMap, _accountMap);
            await _reminderPullService.PullInitialRemindersAsync(_familyMemberMap,_categoryMap, _accountMap);
        }
    }
}
