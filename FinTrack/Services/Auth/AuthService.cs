using Azure.Core;
using FinTrack.Data;
using FinTrack.Models;
using FinTrackLibrary.DTO.Auth;
using FinTrackLibrary.DTO.Email;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Auth
{
    public class AuthService
    {
        private readonly FinTrackContext _context;

        private readonly HttpClient _client;

        public AuthService(FinTrackContext context)
        {
            _context = context;
            _client = App.HttpClient;
        }

        public async Task<AuthResponse?> RegisterAsync(User user, string password)
        {
            var request = new AuthRequest
            {
                Name = user.Name,
                Password = password,
                Email = user.Email
            };

            var response = await _client.PostAsJsonAsync("api/auth/register", request);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }

        public async Task<AuthResponse?> LoginAsync(User user, string password)
        {
            var request = new AuthRequest
            {
                Name = user.Name,
                Email = user.Email,
                Password = password
            };

            var response = await _client.PostAsJsonAsync("api/auth/login", request);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }

        public async Task<bool> ResendConfirmationAsync(User user)
        {
            var request = new EmailConfirmationDTO
            {
                UserId = user.ServerId,
                Email = user.Email,
            };

            var response = await _client.PostAsJsonAsync("api/auth/resend", request);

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

            var response = await _client.PostAsJsonAsync("api/auth/change-email", request);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }

        public async Task<AuthResponse> CheckConfirmationAsync(int userId)
        {
            var response = await _client.GetAsync($"api/auth/{userId}/check-confirmation");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }

        public async Task<bool> CheckEmailAsync(string email)
        {
            var response = await _client.GetAsync($"api/auth/{email}/check-email");

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            return true;
        }

    }
}
