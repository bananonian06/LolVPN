using LolVPN.Common.Models;
using LolVPN.Server.Dtos;
using Microsoft.EntityFrameworkCore;
using SOLIDTelegramBotTemplate.Data;

namespace LolVPN.Server.Services
{
    public class UserService
    {
        private readonly AppDbContext _db;

        public UserService(AppDbContext db) { _db = db; }

        public async Task<ServiceResult<RegisterResult>> RegisterUserAsync(long telegramId, string username, string? referralCode, CancellationToken token = default)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.TelegramId == telegramId, token);

            if (user != null)
            {
                if (string.IsNullOrEmpty(user.ReferralCode))
                {
                    user.ReferralCode = Guid.NewGuid().ToString("N")[..8].ToUpper();
                    await _db.SaveChangesAsync(token);
                }
                return new(StatusCodes.Status200OK, new() { IsNew = false, ReferralCode = user.ReferralCode });
            }

            var newReferralCode = Guid.NewGuid().ToString("N")[..8].ToUpper();

            user = new User
            {
                TelegramId = telegramId,
                Username = username,
                ReferralCode = newReferralCode
            };

            
            User? referrer = null;

            if (!string.IsNullOrEmpty(referralCode))
            {
                referrer = await _db.Users
                    .Include(u => u.Subscription)
                    .FirstOrDefaultAsync(u => u.ReferralCode == referralCode, token);

                if (referrer != null)
                {
                    user.ReferredBy = referrer.TelegramId;

                    if (referrer.Subscription == null)
                    {
                        _db.Subscriptions.Add(new Subscription
                        {
                            UserId = referrer.Id,
                            StartDate = DateTime.UtcNow,
                            EndDate = DateTime.UtcNow.AddDays(7)
                        });
                    }
                    else
                    {
                        referrer.Subscription.EndDate = referrer.Subscription.EndDate.AddDays(7);
                    }
                }
            }

            await _db.Users.AddAsync(user, token);
            await _db.SaveChangesAsync(token);

            return new(StatusCodes.Status201Created, new()
            {
                IsNew = true,
                ReferralCode = newReferralCode,
                ReferrerId = referrer?.TelegramId
            });
        }

        public async Task<string?> GetReferralCodeAsync(long telegramId, CancellationToken token = default)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.TelegramId == telegramId, token);

            return user?.ReferralCode;
        }
        
        public async Task<List<long>> GerAllTelegramIdAsync(CancellationToken token = default)
        {
            return await _db.Users
                .Select(u => u.TelegramId)
                .ToListAsync(token);
        }

        public async Task<bool> BanUserAsync(long telegramId, CancellationToken token = default)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u=>u.TelegramId==telegramId, token);

            if(user == null) return false;

            user.IsBanned = !user.IsBanned;

            await _db.SaveChangesAsync(token);

            return user.IsBanned;
        }
    }
}