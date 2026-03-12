using FinTrack.Data;
using FinTrackLibrary.Services;
using System.Net.Http;

namespace FinTrack.Services.Sync
{
    public class SyncService
    {
        private readonly FinTrackContext _context;

        private readonly AccountSyncService _accountSyncService;

        private readonly CategorySyncService _categorySyncService;

        private readonly OperationSyncService _operationSyncService;

        private readonly FinancialGoalSyncService _financialGoalSyncService;

        private readonly BudgetSyncService _budgetSyncService;

        private readonly ReminderSyncService _reminderSyncService;

        public SyncService(FinTrackContext context)
        {
            _context = context;
            _accountSyncService = new AccountSyncService(_context);
            _categorySyncService = new CategorySyncService(_context);
            _operationSyncService = new OperationSyncService(_context);
            _financialGoalSyncService = new FinancialGoalSyncService(_context);
            _budgetSyncService = new BudgetSyncService(_context);
            _reminderSyncService = new ReminderSyncService(_context);
        }

        public async Task SyncAll()
        {
            if (! await NetworkHelper.IsInternetAvailable())
            {
                return;
            }

            await SyncDeleted();
            await SyncCreated();
        }  
        
        private async Task SyncDeleted()
        {            
            await _reminderSyncService.SyncDeletedRemindersAsync();
            await _budgetSyncService.SyncDeletedBudgetsAsync();
            await _financialGoalSyncService.SyncDeletedFinancialGoalsAsync();
            await _operationSyncService.SyncDeletedOperationsAsync();
            await _categorySyncService.SyncDeletedCategoriesAsync();
            await _accountSyncService.SyncDeletedAccountsAsync();
        }

        private async Task SyncCreated()
        {
            await _accountSyncService.SyncCreatedAccountsAsync();
            await _categorySyncService.SyncCreatedCategoriesAsync();
            await _operationSyncService.SyncCreatedOperationsAsync();
            await _financialGoalSyncService.SyncCreatedFinancialGoalsAsync();
            await _budgetSyncService.SyncCreatedBudgetsAsync();
            await _reminderSyncService.SyncCreatedRemindersAsync();
        }
    }
}
