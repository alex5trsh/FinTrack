using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services.Core.Budgets;
using FinTrack.Services.Core.FinancialGoals;

namespace FinTrack.Services.Core.Operations
{
    public class OperationCheckService
    {
        private readonly BudgetChecker _budgetChecker;

        private readonly FinancialGoalChecker _financialGoalChecker;

        public OperationCheckService(FinTrackContext context) 
        {
            _budgetChecker = new BudgetChecker(context);
            _financialGoalChecker = new FinancialGoalChecker(context);
        }

        public void ApplyRules(Operation operation)
        {
            _budgetChecker.CheckBudget(operation);
            _financialGoalChecker.CheckFinancialGoal(operation);
        }
    }
}
