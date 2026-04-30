using FinTrack.Data;
using FinTrack.Models;

namespace FinTrack.Services.Core.User
{
    public class UserService
    {
        public UserService() 
        { 
        }

        public bool DeleteUser()
        {
            using var context = new FinTrackContext();
            var reminders = context.Reminders.Where(o => o.FamilyMemberId == Session.CurrentFamilyMemberId).ToList();
            context.Reminders.RemoveRange(reminders);

            var budgets = context.Budgets.Where(o => o.FamilyMemberId == Session.CurrentFamilyMemberId).ToList();
            context.Budgets.RemoveRange(budgets);

            var financialGoals = context.FinancialGoals.Where(o => o.FamilyMemberId == Session.CurrentFamilyMemberId).ToList();
            context.FinancialGoals.RemoveRange(financialGoals);

            var operations = context.Operations.Where(o => o.FamilyMemberId == Session.CurrentFamilyMemberId).ToList();
            context.Operations.RemoveRange(operations);

            var categories = context.Categories.Where(o => o.FamilyId == Session.CurrentFamilyId).ToList();
            context.Categories.RemoveRange(categories);

            var accounts = context.Accounts.Where(o => o.FamilyMemberId == Session.CurrentFamilyMemberId).ToList();
            context.Accounts.RemoveRange(accounts);

            var familyMembers = context.FamilyMembers.Where(o => o.UserId == Session.CurrentUserId).ToList();
            context.FamilyMembers.RemoveRange(familyMembers);

            var family = context.Families.First(o => o.Id == Session.CurrentFamilyId);
            context.Families.Remove(family);

            var user = context.Users.First(o => o.Id == Session.CurrentUserId);
            context.Users.Remove(user);

            context.SaveChanges();
            context.Dispose();

            return true;
        }
    }
}
