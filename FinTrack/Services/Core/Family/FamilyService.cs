using FinTrack.Data;
using FinTrack.Models;
using FinTrackLibrary.DTO.Family;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Services.Core.Family
{
    public class FamilyService
    {
        private readonly FinTrackContext _context;

        public FamilyService(FinTrackContext context) 
        { 
            _context = context;
        }

        public async Task ApplyFamilyContext(FamilyContextPullDTO server)
        {
            var localFamily = await _context.Families
                    .FirstOrDefaultAsync(f => f.ServerId == server.FamilyDTO.ServerId);

            if (localFamily == null)
            {
                localFamily = new Models.Family(server.FamilyDTO.ServerId, server.FamilyDTO.CreatedAt);

                _context.Families.Add(localFamily);
                await _context.SaveChangesAsync();
            }
            var localFamilyMember = await _context.FamilyMembers
                    .FirstOrDefaultAsync(f => f.ServerId == server.CurrentFamilyMember.ServerId);

            if (localFamilyMember == null)
            {
                localFamilyMember = new FamilyMember(server.CurrentFamilyMember.ServerId, Session.CurrentUserId,
                    Session.CurrentServerUserId, localFamily.Id, localFamily.ServerId, server.CurrentFamilyMember.IsAdmin,
                    server.CurrentFamilyMember.CreatedAt, server.CurrentFamilyMember.UpdatedAt);
                _context.FamilyMembers.Add(localFamilyMember);
                await _context.SaveChangesAsync();
            }
            else
            {
                localFamilyMember.UpdateFamilyMember(server.CurrentFamilyMember.IsAdmin,
                    server.CurrentFamilyMember.UpdatedAt);
            }

            var oldFamilyId = Session.CurrentFamilyId;
            var oldFamilyMemberId = Session.CurrentFamilyMemberId;

            Session.UpdateFamilyContext(localFamily, localFamilyMember);

            await DeleteFamily(oldFamilyId, oldFamilyMemberId);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteFamily(int oldFamilyId, int oldFamilyMemberId)
        {
            _context.Reminders.RemoveRange(
                _context.Reminders.Where(x => x.FamilyMember.FamilyId == oldFamilyId));

            _context.Budgets.RemoveRange(
                _context.Budgets.Where(x => x.FamilyMember.FamilyId == oldFamilyId));

            _context.FinancialGoals.RemoveRange(
               _context.FinancialGoals.Where(x => x.FamilyMember.FamilyId == oldFamilyId));

            _context.Operations.RemoveRange(
                _context.Operations.Where(x => x.FamilyMember.FamilyId == oldFamilyId));

            _context.Categories.RemoveRange(
               _context.Categories.Where(x => x.FamilyId == oldFamilyId));

            _context.Accounts.RemoveRange(
                _context.Accounts.Where(x => x.FamilyMember.FamilyId == oldFamilyId));

            _context.FamilyMembers.RemoveRange(
                _context.FamilyMembers.Where(x => x.FamilyId == oldFamilyId
                && x.Id != Session.CurrentFamilyMemberId
                && x.User.PasswordHash == null));

            _context.FamilyMembers.Remove(
                _context.FamilyMembers.FirstOrDefault(x => x.FamilyId == oldFamilyId
                && x.Id == oldFamilyMemberId));

            _context.Users.RemoveRange(
                _context.Users.Where(x => x.FamilyMembers.Any(fm =>
                fm.FamilyId == oldFamilyId)
                && x.PasswordHash == null));

            var canDelete = await _context.Families
                .Where(f => f.Id == oldFamilyId)
                .Select(f => f.FamilyMembers.All(m => m.User.PasswordHash == null))
                .FirstOrDefaultAsync();

            if (canDelete)
            {
                _context.Families.Remove(_context.Families.FirstOrDefault(x => x.Id == oldFamilyId));
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch(Exception ex)
            {

            }
        }

        public async Task DeleteFamilyMember(FamilyMember familyMember)
        {
            _context.Reminders.RemoveRange(
                _context.Reminders.Where(x => x.FamilyMemberId == familyMember.Id));

            _context.Budgets.RemoveRange(
                _context.Budgets.Where(x => x.FamilyMemberId == familyMember.Id));

            _context.FinancialGoals.RemoveRange(
               _context.FinancialGoals.Where(x => x.FamilyMemberId == familyMember.Id));

            _context.Operations.RemoveRange(
                _context.Operations.Where(x => x.FamilyMemberId == familyMember.Id));

            _context.Accounts.RemoveRange(
                _context.Accounts.Where(x => x.FamilyMemberId == familyMember.Id));

            _context.FamilyMembers.Remove(familyMember);

            _context.Users.RemoveRange(
                _context.Users.Where(x => x.FamilyMembers.Any(fm => fm.Id == familyMember.Id)
                && x.PasswordHash == null));

            await _context.SaveChangesAsync();
        }
    }
}
