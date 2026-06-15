namespace LolVPN.Bot.Services
{
    public class SubApiService
    {
        private readonly HttpClient _httpClient;

        public SubApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task BuySubcriptionAsync(long telegramId, int days, CancellationToken token = default)
        {
            await _httpClient.PostAsJsonAsync("/api/subcription", new { telegramId, days }, token);
            var response = await _httpClient.PostAsJsonAsync("/api/subcription", new { telegramId, days }, token);
            Console.WriteLine($"BuySubscription response: {response.StatusCode}");
        }

    }
}
