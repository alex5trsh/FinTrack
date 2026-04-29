using FinTrack.Models;
using FinTrackLibrary.DTO.Auth;
using System.Net.Http;
using System.Net.Http.Json;

namespace FinTrack.Services.Auth
{
    public class AuthService
    {
        private readonly HttpClient _client;

        public AuthService()
        {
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

        public async Task<AuthResponse?> LoginAsync(string email, string password)
        {
            var request = new AuthRequest
            {
                Email = email,
                Password = password
            };

            var response = await _client.PostAsJsonAsync("api/auth/login", request);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }
    }
}
