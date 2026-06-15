using LolVPN.Common.Models;
using Microsoft.EntityFrameworkCore;
using SOLIDTelegramBotTemplate.Data;

namespace LolVPN.Server.Services
{
    public class SubscriptionService
    {
        private readonly AppDbContext _db;

        public SubscriptionService(AppDbContext db)
        {
            _db = db;
        }

        public async Task BuySubscriptionAsync(long telegramId, int days, CancellationToken token = default)
        {
            var user = await _db.Users
                .Include(u => u.Subscription)
                .FirstOrDefaultAsync(u => u.TelegramId == telegramId, token);

            if (user == null)
            {
                user = new User { TelegramId = telegramId, Username = "" };
                await _db.Users.AddAsync(user, token);
                await _db.SaveChangesAsync(token);
            }

            if (user.Subscription == null)
            {
                _db.Subscriptions.Add(new Subscription
                {
                    UserId = user.Id,
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddDays(days)
                });
            }
            else
            {
                user.Subscription.EndDate = user.Subscription.EndDate.AddDays(days);
            }

           
            _db.AccessKeys.Add(new AccessKey
            {
                UserId = user.Id,
                Value = $"vless://{Guid.NewGuid()}",
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync(token);
        }
    }
}