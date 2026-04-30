using FinTrack.Models;
using FinTrackLibrary.DTO.Auth;
using FinTrackLibrary.DTO.Email;
using FinTrackLibrary.DTO.User;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Sync.Push
{
    public class UserPushService
    {
        private readonly HttpClient _client;

        public UserPushService()
        {
            _client = App.HttpClient;
        }

        public async Task<bool> ResendConfirmationAsync(User user)
        {
            var request = new EmailConfirmationDTO
            {
                UserId = user.ServerId,
                Email = user.Email,
            };

            var response = await _client.PostAsJsonAsync("api/user/resend", request);

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            return true;
        }

        public async Task<AuthResponse> ChangeEmailAsync(User user)
        {
            var request = new EmailConfirmationDTO
            {
                UserId = user.ServerId,
                Email = user.Email,
            };

            var response = await _client.PostAsJsonAsync("api/user/change-email", request);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }

        public async Task<AuthResponse> ConfirmEmailAsync(string code)
        {
            var response = await _client.GetAsync($"api/user/confirm-email/{code}");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }

        public async Task<bool> CheckEmailAsync(string email)
        {
            var response = await _client.GetAsync($"api/user/{email}/check-email");

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> UpdateUser(User user, string password, bool isPasswordEdit)
        {
            var dto = new UserDTO
            {
                ServerId = user.ServerId,
                Name = user.Name,
                Email = user.Email,
                Password = isPasswordEdit ? password : null
            };

            var response = await _client.PutAsJsonAsync($"api/user", dto);

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> DeleteUser()
        {
            var response = await _client.DeleteAsync($"api/user/{Session.CurrentServerUserId}");

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            return true;
        }

    }
}
