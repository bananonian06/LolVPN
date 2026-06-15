using LolVPN.Server.Dtos;
using Microsoft.EntityFrameworkCore;
using SOLIDTelegramBotTemplate.Data;

namespace LolVPN.Server.Services
{
    public class StatsService
    {
        private readonly AppDbContext _db;

        public StatsService(AppDbContext db) {  _db = db; }

        public async Task<StatsResult> GetStatsAsync(CancellationToken token = default)
        {
            var totalUsers = await _db.Users.CountAsync(token);

            var activeSubscriptions = await _db.Subscriptions
                .CountAsync(s=>s.EndDate>DateTime.UtcNow, token);

            var totalKeys = await _db.AccessKeys.CountAsync(token);

            return new StatsResult
            {
                TotalUsers = totalUsers,
                ActiveSubscription = activeSubscriptions,
                TotalKeys = totalKeys
            };
        }
    }
}
