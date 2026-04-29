using FinTrack.Data;

namespace FinTrack.Services.Sync.Push
{
    public class PushService
    {
        private readonly FinTrackContext _context;

        private readonly AccountPushService _accountPushService;

        private readonly CategoryPushService _categoryPushService;

        private readonly OperationPushService _operationPushService;

        private readonly FinancialGoalPushService _financialGoalPushService;

        private readonly BudgetPushService _budgetPushService;

        private readonly ReminderPushService _reminderPushService;

        public PushService(FinTrackContext context)
        {
            _context = context;
            _accountPushService = new AccountPushService(_context);
            _categoryPushService = new CategoryPushService(_context);
            _operationPushService = new OperationPushService(_context);
            _financialGoalPushService = new FinancialGoalPushService(_context);
            _budgetPushService = new BudgetPushService(_context);
            _reminderPushService = new ReminderPushService(_context);
        }

        public async Task PushAll()
        {
            await PushDeleted();
            await PushCreated();
        }

        public async Task PushDeleted()
        {
            await _reminderPushService.PushDeletedRemindersAsync();
            await _budgetPushService.PushDeletedBudgetsAsync();
            await _financialGoalPushService.PushDeletedFinancialGoalsAsync();
            await _operationPushService.PushDeletedOperationsAsync();
            await _categoryPushService.PushDeletedCategoriesAsync();
            await _accountPushService.PushDeletedAccountsAsync();
        }

        public async Task PushCreated()
        {
            await _accountPushService.PushCreatedAccountsAsync();
            await _categoryPushService.PushCreatedCategoriesAsync();
            await _operationPushService.PushCreatedOperationsAsync();
            await _financialGoalPushService.PushCreatedFinancialGoalsAsync();
            await _budgetPushService.PushCreatedBudgetsAsync();
            await _reminderPushService.PushCreatedRemindersAsync();
        }
    }
}
