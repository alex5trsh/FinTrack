using FinTrack.Data;
using FinTrack.Models;
using FinTrack.Services.Infrastructure;
using FinTrack.Services.Sync.Pull;
using FinTrack.Services.Sync.Push;
using Microsoft.EntityFrameworkCore;


namespace FinTrack.Services.Sync
{
    public class SyncService
    {
        private readonly FinTrackContext _context;

        private readonly PushService _pushService;

        private readonly PullService _pullService;

        public SyncService(FinTrackContext context)
        {
            _context = context;
            _pushService = new PushService(_context);
            _pullService = new PullService(_context);
        }

        public async Task SyncAll()
        {
            if (! await NetworkHelper.IsInternetAvailable())
            {
                return;
            }

            await _pushService.PushDeleted();
            await _pushService.PushCreated();

            await _pullService.PullAll();

            await UpdateLastSync();            
        }
        
        private async Task UpdateLastSync()
        {
            DateTime dateNow = DateTime.UtcNow;

            Session.LastSync = dateNow;

            var user = await _context.Users.FirstAsync(a => a.Id == Session.CurrentFamilyMemberId);
            user.LastSync = dateNow;

            await _context.SaveChangesAsync();
        }
    }
}
