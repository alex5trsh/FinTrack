using FinTrack.Data;
using FinTrackLibrary.DTO.Account;
using FinTrackLibrary.DTO.Budget;
using FinTrackLibrary.DTO.Category;
using FinTrackLibrary.DTO.FinancialGoal;
using FinTrackLibrary.DTO.Operation;
using FinTrackLibrary.DTO.Reminder;

namespace FinTrack.Services.Sync.Pull
{
    public class PullService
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

        private AccountPullDTO _accountPullDTO;

        private CategoryPullDTO _categoryPullDTO;

        private BudgetPullDTO _budgetPullDTO;

        private FinancialGoalPullDTO _financialGoalPullDTO;

        private OperationPullDTO _operationPullDTO;

        private ReminderPullDTO _reminderPullDTO;

        public PullService(FinTrackContext context)
        {
            _context = context;
            _accountPullService = new AccountPullService(_context);
            _categoryPullService = new CategoryPullService(_context);
            _operationPullService = new OperationPullService(_context);
            _financialGoalPullService = new FinancialGoalPullService(_context);
            _budgetPullService = new BudgetPullService(_context);
            _reminderPullService = new ReminderPullService(_context);
        }

        public async Task PullAll()
        {
            await GetAll();
            await PullDeleted();
            await PullCreated();
            //Добавить обновление времени синхронизации
        }

        private async Task GetAll()
        {
            _accountPullDTO = await _accountPullService.GetAccountsAsync();
            _categoryPullDTO = await _categoryPullService.GetCategoriesAsync();
            _budgetPullDTO = await _budgetPullService.GetBudgetsAsync();
            _financialGoalPullDTO = await _financialGoalPullService.GetFinancialGoalsAsync();
            _operationPullDTO = await _operationPullService.GetOperationsAsync();
            _reminderPullDTO = await _reminderPullService.GetRemindersAsync();
        }

        private async Task PullDeleted()
        {
            await _reminderPullService.PullDeletedRemindersAsync(_reminderPullDTO.DeletedReminderIds);
            await _budgetPullService.PullDeletedBudgetsAsync(_budgetPullDTO.DeletedBudgetIds);
            await _financialGoalPullService.PullDeletedFinancialGoalsAsync(_financialGoalPullDTO.DeletedFinancialGoalIds);
            await _operationPullService.PullDeletedOperationsAsync(_operationPullDTO.DeletedOperationIds);
            await _categoryPullService.PullDeletedCategoriesAsync(_categoryPullDTO.DeletedCategoryIds);
            await _accountPullService.PullDeletedAccountsAsync(_accountPullDTO.DeletedAccountIds);
            
        }

        private async Task PullCreated()
        {
            _accountMap = await _accountPullService.PullCreatedAccountsAsync(_accountPullDTO.UpdatedAccounts);
            _categoryMap = await _categoryPullService.PullCreatedCategoriesAsync(_categoryPullDTO.UpdatedCategories);
            await _operationPullService.PullCreatedOperationsAsync(_categoryMap, _accountMap, _operationPullDTO.UpdatedOperations);
            await _financialGoalPullService.PullCreatedFinancialGoalsAsync(_accountMap,_financialGoalPullDTO.UpdatedFinancialGoals);
            await _budgetPullService.PullCreatedBudgetsAsync(_categoryMap, _accountMap, _budgetPullDTO.UpdatedBudgets);
            await _reminderPullService.PullCreatedRemindersAsync(_categoryMap, _accountMap, _reminderPullDTO.UpdatedReminders);
        }
    }
}
