using LolVPN.Server.Dtos;
using System.Net.Http.Json;

namespace LolVPN.Bot.Services
{
    public class ProfileApiService
    {
        private readonly HttpClient _httpClient;

        public ProfileApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ProfileResult?> GetProfileAsync(long telegramId, CancellationToken token = default)
        {
            var response = await _httpClient.GetAsync($"/api/profile/{telegramId}", token);

            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<ProfileResult>(token);

            return null;
        }
    }
}