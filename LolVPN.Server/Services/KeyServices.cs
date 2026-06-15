using LolVPN.Common.Models;
using LolVPN.Server.Dtos;
using Microsoft.EntityFrameworkCore;
using SOLIDTelegramBotTemplate.Data;

namespace LolVPN.Server.Services
{
    public class KeyService
    {
        private readonly AppDbContext _db;

        public KeyService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ServiceResult<KeyStatusResult>> GetKeyStatusAsync(long telegramId, CancellationToken token = default)
        {
            var user = await _db.Users
                .Include(u => u.Subscription)
                .Include(u => u.Keys)
                .FirstOrDefaultAsync(u => u.TelegramId == telegramId, token);

            if (user == null || user.Subscription == null || !user.Subscription.IsActive)
                return new(StatusCodes.Status401Unauthorized, null, "no subscription");

            var key = user.Keys.FirstOrDefault();

            return new(StatusCodes.Status200OK, new()
            {
                HasKey = key != null,
                Key = key?.Value
            });
        }

        public async Task<ServiceResult<KeyResult>> GenerateKeyAsync(long telegramId, CancellationToken token = default)
        {
            var user = await _db.Users
                .Include(u => u.Subscription)
                .Include(u => u.Keys)
                .FirstOrDefaultAsync(u => u.TelegramId == telegramId, token);

            if (user == null)
                return new(StatusCodes.Status404NotFound, null, "user not found");

            if (user.Subscription == null || !user.Subscription.IsActive)
                return new(StatusCodes.Status401Unauthorized, null, "no subscription");

            // Удаляем все старые ключи
            _db.AccessKeys.RemoveRange(user.Keys);

            // Генерируем новый ключ
            var key = new AccessKey
            {
                UserId = user.Id,
                Value = $"vless://{Guid.NewGuid()}",
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            _db.AccessKeys.Add(key);
            await _db.SaveChangesAsync(token);

            return new(StatusCodes.Status200OK, new() { Key = key.Value });
        }

        public async Task<ServiceResult<KeyResult>> CreateKeyAsync(long telegramId, string keyValue, CancellationToken token = default)
        {
            var user = await GetOrCreateUserAsync(telegramId, "", token);

            var key = new AccessKey
            {
                UserId = user.Id,
                Value = keyValue,
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            _db.AccessKeys.Add(key);
            await _db.SaveChangesAsync(token);

            return new(StatusCodes.Status201Created, new() { Key = key.Value });
        }

        private async Task<User> GetOrCreateUserAsync(long telegramId, string username, CancellationToken token)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.TelegramId == telegramId, token);

            if (user == null)
            {
                user = new User { TelegramId = telegramId, Username = username };
                await _db.Users.AddAsync(user, token);
                await _db.SaveChangesAsync(token);
            }

            return user;
        }
    }
}