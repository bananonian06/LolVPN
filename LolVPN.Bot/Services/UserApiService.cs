using LolVPN.Server.Dtos;
using System.Net.Http.Json;

namespace LolVPN.Bot.Services
{
    public class UserApiService
    {
        private readonly HttpClient _httpClient;

        public UserApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<RegisterResult?> RegisterAsync(long telegramId, string username, string? referralCode, CancellationToken token = default)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/user/register", new RegisterDto
            {
                TelegramId = telegramId,
                Username = username,
                ReferralCode = referralCode
            }, token);

            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<RegisterResult>(token);

            return null;
        }

        public async Task<string?> GetReferralCodeAsync(long telegramId, CancellationToken token = default)
        {
            var response = await _httpClient.GetAsync($"/api/user/referral/{telegramId}", token);

            if (response.IsSuccessStatusCode)
            {
                var raw = await response.Content.ReadAsStringAsync(token);
                return raw.Trim('"');
            }

            return null;
        }
        public async Task<List<long>?> GetAllUsersAsync(CancellationToken token = default)
        { var response = await _httpClient.GetAsync("/api/user/all", token);

            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<long>>(token);

            return null;
        }

        public async Task<bool?> BanUserAsync(long telegramId, CancellationToken token = default)
        {
            var response = await _httpClient.PostAsync($"/api/user/ban/{telegramId}", null, token);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<BanResult>(token);
                return result?.IsBanned;
            }
            return null;
        }
    }
}