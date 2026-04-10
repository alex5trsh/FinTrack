

using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services.Core.Reminders;
using FinTrackLibrary.Models.Enums;

namespace FinTrack.Services.Core.FinancialGoals
{
    public class FinancialGoalChecker
    {
        private readonly FinTrackContext _context;

        private readonly ReminderService _reminderService;

        public FinancialGoalChecker(FinTrackContext context)
        {
            _context = context;
            _reminderService = new ReminderService(context);
        }

        public void CheckFinancialGoal(Operation operation)
        {
            if (operation.Type == TypeOperation.Expense)
            {
                return;
            }
            if (operation.AccountTo.Type != TypeAccount.Финансовая_цель)
            {
                return;
            }

            var financialGoal = _context.FinancialGoals.FirstOrDefault(c => c.FamilyMemberId == Session.CurrentFamilyMemberId
                && c.AccountId == operation.AccountTo.Id);
            if (financialGoal != null && operation.AccountTo.CurrentBalance >= financialGoal.Sum)
            {
                _reminderService.CreateReminder(operation.AccountTo, null, TypeReminder.Цель_достигнута, 
                    "Вы достигли финансовой цели!");
            }
        }
    }
}
