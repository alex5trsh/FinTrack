using System.Net.Http;

namespace FinTrack.Services.Sync.Push
{
    public class FamilyPushService
    {
        private readonly HttpClient _client;

        public FamilyPushService()
        {
            _client = App.HttpClient;
        }

        public async Task<bool> SendInvitation(int familyId, string email)
        {
            var response = await _client.PostAsync($"api/familyMember/invite?familyId={familyId}&email={Uri.EscapeDataString(email)}",
                null);

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> ConfirmInvitation(string code)
        {
            var response = await _client.PostAsync($"api/familyMember/confirm-invitation?code={code}",null);

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> LeaveFamily(int userId)
        {
            var response = await _client.PostAsync($"api/familyMember/leave-family?userId={userId}", null);

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> RemoveFromFamily(int removeUserId, int adminUserId)
        {
            var response = await _client.DeleteAsync($"api/familyMember/remove-from-family?removeUserId={ removeUserId}" +
                $"&adminUserId={adminUserId}");

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            return true;
        }
    }
}
