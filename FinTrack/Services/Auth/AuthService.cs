using Azure.Core;
using FinTrack.Data;
using FinTrack.Models;
using FinTrackLibrary.DTO.Auth;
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

        public async Task<AuthResponse?> Register(User user, string password)
        {
            var request = new AuthRequest
            {
                Name = user.Name,
                Surname = user.Surname,
                Password = password
            };

            var response = await _client.PostAsJsonAsync("api/auth/register", request);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }

        public async Task<AuthResponse?> Login(User user, string password)
        {
            var request = new AuthRequest
            {
                Name = user.Name,
                Surname = user.Surname,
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
