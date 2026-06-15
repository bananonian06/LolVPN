using LolVPN.Server.Dtos;
using Microsoft.EntityFrameworkCore;
using SOLIDTelegramBotTemplate.Data;

namespace LolVPN.Server.Services
{
    public class ProfileService
    {
        private readonly AppDbContext _db;

        public ProfileService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ServiceResult<ProfileResult>> GetProfileAsync(long telegramId, CancellationToken token = default)
        {
            var user = await _db.Users
                .Include(u => u.Subscription)
                .Include(u => u.Keys)
                .FirstOrDefaultAsync(u => u.TelegramId == telegramId, token);

            if (user == null)
                return new(StatusCodes.Status404NotFound, null, "user not found");

            var key = user.Keys.FirstOrDefault();
            var sub = user.Subscription;

            return new(StatusCodes.Status200OK, new()
            {
                Username = user.Username ?? "Неизвестно",
                HasSubscription = sub != null && sub.IsActive,
                SubscriptionEndDate = sub?.EndDate,
                Key = key?.Value
            });
        }
    }
}