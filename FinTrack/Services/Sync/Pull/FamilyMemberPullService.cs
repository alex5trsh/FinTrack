using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services.Core.Family;
using FinTrackLibrary.DTO.Family;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Pull
{
    public class FamilyMemberPullService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        private readonly FamilyService _familyService;

        public FamilyMemberPullService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
            _familyService = new FamilyService(context);
        }

        public async Task<FamilyContextPullDTO> GetFamilyContextAsync()
        {
            var response = await _client.GetAsync($"api/family/{Session.CurrentServerUserId}" +
                $"/context?familyId={Session.CurrentServerFamilyId}&lastSync={Session.LastSync:o}");            

            if (!response.IsSuccessStatusCode)
                return null;

            var server = await response.Content.ReadFromJsonAsync<FamilyContextPullDTO>();

            if (server == null) 
                return null;

            if (Session.CurrentServerFamilyId == -1 || server.FamilyDTO.ServerId != Session.CurrentServerFamilyId)
            {
                await _familyService.ApplyFamilyContext(server);         
            }
            
            return server;
        }

        public async Task PullDeletedlFamilyMemberAsync(List<int> familyMemberIds)
        {
            if (familyMemberIds.Count == 0)
                return;

            foreach (var id in familyMemberIds)
            {
                var local = await _context.FamilyMembers.FirstOrDefaultAsync(a => a.ServerId == id
                    && a.FamilyId == Session.CurrentFamilyId);

                if (local != null)
                {
                    await _familyService.DeleteFamilyMember(local);
                }
            }

            await _context.SaveChangesAsync();
        }

        
        public async Task<Dictionary<int, int>> PullCreatedFamilyMemberAsync(List<FamilyMemberDTO> familyMembers)
        {
            if (familyMembers.Count == 0)
                return await _context.FamilyMembers.Where(c => c.FamilyId == Session.CurrentFamilyId)
                .ToDictionaryAsync(c => c.ServerId, c => c.Id); ;

            foreach (var server in familyMembers)
            {
                if (server.ServerUserId == Session.CurrentServerUserId)
                    continue;

                var local = await _context.FamilyMembers.FirstOrDefaultAsync(c => c.ServerId == server.ServerId
                    && c.FamilyId == Session.CurrentFamilyId);

                if (local != null)
                {
                    if (server.UpdatedAt > local.UpdatedAt)
                    {
                        local.UpdateFamilyMember(server.IsAdmin, server.UpdatedAt);
                    }
                }
                else
                {
                    var user = await _context.Users.FirstOrDefaultAsync(c => c.FamilyMembers.Any(fm =>
                        fm.ServerId == server.ServerId));

                    if(user == null)
                    {
                        user = new User(server.ServerUserId, server.User.Name, server.User.Email, true,
                            null, server.User.CreatedAt, server.User.UpdatedAt);
                        _context.Users.Add(user);
                    }

                    var newFamilyMember = new FamilyMember(server.ServerId, user.Id, server.ServerUserId,
                        Session.CurrentFamilyId, Session.CurrentServerFamilyId, server.IsAdmin,
                        server.CreatedAt, server.UpdatedAt);


                    _context.FamilyMembers.Add(newFamilyMember);
                }
            }

            await _context.SaveChangesAsync();

            return await _context.FamilyMembers.Where(c => c.FamilyId == Session.CurrentFamilyId)
                .ToDictionaryAsync(c => c.ServerId, c => c.Id);
        }

        public async Task<Dictionary<int, int>> PullInitialFamilyMemberAsync()
        {
            var response = await _client.GetAsync($"api/family/{Session.CurrentServerFamilyId}/initial");

            if (!response.IsSuccessStatusCode)
                return null;

            var familyMembers = await response.Content.ReadFromJsonAsync<List<FamilyMemberDTO>>();

            if (familyMembers.Count == 0)
                return null;

            var userMap = await PullUsers(familyMembers);

            var existingMembers = await _context.FamilyMembers
                .Where(f => f.ServerId != null)
                .ToDictionaryAsync(f => f.ServerId, f => f);

            foreach (var server in familyMembers)
            {
                if(server.ServerUserId == Session.CurrentServerUserId)
                    continue;

                if (!userMap.TryGetValue(server.ServerUserId, out var localUserId))
                    continue;               

                if (!existingMembers.TryGetValue(server.ServerId, out var existingMember))
                {
                    var localFamilyMember = new FamilyMember(server.ServerId, localUserId, server.ServerUserId,
                        Session.CurrentFamilyId, Session.CurrentServerFamilyId, server.IsAdmin,
                        server.CreatedAt, server.UpdatedAt);

                    _context.FamilyMembers.Add(localFamilyMember);
                }
                else if (existingMember.UpdatedAt < server.UpdatedAt)
                {
                    existingMember.UpdateFamilyMember(server.IsAdmin, server.UpdatedAt);
                }
            }

            await _context.SaveChangesAsync();

            return await _context.FamilyMembers.Where(c => c.FamilyId == Session.CurrentFamilyId)
                .ToDictionaryAsync(c => c.ServerId, c => c.Id);
        }

        private async Task<Dictionary<int, int>> PullUsers(List<FamilyMemberDTO> familyMembers)
        {
            if (familyMembers.Count == 0)
                return null;

            foreach (var server in familyMembers)
            {
                if (server.ServerUserId == Session.CurrentServerUserId)
                    continue;

                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.ServerId == server.ServerUserId);

                if (existingUser == null)
                {
                    var user = new User(server.ServerUserId, server.User.Name, server.User.Email,true,
                        null, server.User.CreatedAt, server.User.UpdatedAt);

                    _context.Users.Add(user);
                }
                else if (existingUser.UpdatedAt < server.User.UpdatedAt)
                {
                    existingUser.Name = server.User.Name;
                    existingUser.Email = server.User.Email;
                    existingUser.UpdatedAt = server.User.UpdatedAt;
                }
            }
            await _context.SaveChangesAsync();

            return await _context.Users.Where(c => c.ServerId != null)
                .ToDictionaryAsync(c => c.ServerId, c => c.Id);
        }        
    }
}
