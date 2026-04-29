using FinTrack.Data;
using FinTrack.Models;
using FinTrackLibrary.DTO.Account;
using FinTrackLibrary.DTO.Budget;
using FinTrackLibrary.DTO.Category;
using FinTrackLibrary.DTO.Family;
using FinTrackLibrary.DTO.FinancialGoal;
using FinTrackLibrary.DTO.Operation;
using FinTrackLibrary.DTO.Reminder;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Services.Sync.Pull
{
    public class PullService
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

        private FamilyContextPullDTO _familyMemberPullDTO;

        private AccountPullDTO _accountPullDTO;

        private CategoryPullDTO _categoryPullDTO;

        private BudgetPullDTO _budgetPullDTO;

        private FinancialGoalPullDTO _financialGoalPullDTO;

        private OperationPullDTO _operationPullDTO;

        private ReminderPullDTO _reminderPullDTO;

        public PullService(FinTrackContext context)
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

        public async Task PullAll()
        {
            await GetAll();
            await PullDeleted();
            await PullCreated();
            await UpdateLastSync();
        }

        private async Task GetAll()
        {
            _familyMemberPullDTO = await _familyMemberPullService.GetFamilyContextAsync();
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
            await _familyMemberPullService.PullDeletedlFamilyMemberAsync(_familyMemberPullDTO.DeletedFamilyMemberIds);           
        }

        private async Task PullCreated()
        {
            _familyMemberMap = await _familyMemberPullService.PullCreatedFamilyMemberAsync(_familyMemberPullDTO.UpdatedFamilyMembers);
            _accountMap = await _accountPullService.PullCreatedAccountsAsync(_familyMemberMap, _accountPullDTO.UpdatedAccounts);
            _categoryMap = await _categoryPullService.PullCreatedCategoriesAsync(_categoryPullDTO.UpdatedCategories);
            await _operationPullService.PullCreatedOperationsAsync(_familyMemberMap, _categoryMap, _accountMap, 
                _operationPullDTO.UpdatedOperations);
            await _financialGoalPullService.PullCreatedFinancialGoalsAsync(_familyMemberMap, _accountMap,
                _financialGoalPullDTO.UpdatedFinancialGoals);
            await _budgetPullService.PullCreatedBudgetsAsync(_familyMemberMap,_categoryMap, _accountMap,
                _budgetPullDTO.UpdatedBudgets);
            await _reminderPullService.PullCreatedRemindersAsync(_familyMemberMap, _categoryMap, _accountMap, 
                _reminderPullDTO.UpdatedReminders);
        }

        private async Task UpdateLastSync()
        {
            var family = await _context.Families.FirstAsync(a => a.Id == Session.CurrentFamilyId);
            var newLastSync = _familyMemberPullDTO.FamilyDTO.LastSync;

            family.LastSync = newLastSync;
            Session.LastSync = newLastSync;

            await _context.SaveChangesAsync();
        }
    }
}
