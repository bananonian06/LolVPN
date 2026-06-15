using LolVPN.Server.Dtos;
using System.Net.Http.Json;

namespace LolVPN.Bot.Services
{
    public class KeyApiService
    {
        private readonly HttpClient _httpClient;

        public KeyApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<KeyStatusResult?> GetKeyStatusAsync(long telegramId, CancellationToken token = default)
        {
            var response = await _httpClient.GetAsync($"/api/key/status/{telegramId}", token);

            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<KeyStatusResult>(token);

            return null;
        }

        public async Task<KeyResult?> GenerateKeyAsync(long telegramId, CancellationToken token = default)
        {
            var response = await _httpClient.PostAsync($"/api/key/generate/{telegramId}", null, token);

            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<KeyResult>(token);

            return null;
        }
    }
}