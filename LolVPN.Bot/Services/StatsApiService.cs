using LolVPN.Server.Dtos;

namespace LolVPN.Bot.Services
{
    public class StatsApiService
    {
        private readonly HttpClient _httpClient;

        public StatsApiService(HttpClient httpClient) { _httpClient = httpClient; }

        public async Task<StatsResult?> GetStatsAsync(CancellationToken token = default)
        {
            var response = await _httpClient.GetAsync("/api/stats", token);

            if(response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<StatsResult>();

            return null;
        }
    }
}
