using Microsoft.Extensions.Options;
using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Services;
using LolVPN.Bot.Settings;
using LolVPN.Bot.Types;

namespace LolVPN.Bot.Commands
{
    public class BanCommand : CommandHandler
    {
  
        private readonly UserApiService _userApiService;

      
        private readonly AdminSettings _adminSettings;

      
        private readonly IBotService _botService;

        public BanCommand(
            IBotService botService,
            UserApiService userApiService,
            IOptions<AdminSettings> adminSettings) : base(botService)
        {
            _userApiService = userApiService;
            _adminSettings = adminSettings.Value;
            _botService = botService;

           
            AddCommandHandler("/ban", HandleCommandAsync);
        }

        private async Task HandleCommandAsync(MessageAdapter m, CancellationToken token)
        {
            
            var telegramId = m.From?.Id ?? 0;

            
            if (telegramId != _adminSettings.AdminId)
            {
                await BotService.SendMessageAsync(m.Chat, "⛔ У тебя нет доступа!", token: token);
                return;
            }

            
            var parts = m.Text.Split(' ');

          
            if (parts.Length < 2 || !long.TryParse(parts[1], out var userId))
            {
                await BotService.SendMessageAsync(m.Chat, "❌ Используй: /ban <ID пользователя>", token: token);
                return;
            }

           
            var isBanned = await _userApiService.BanUserAsync(userId, token);

            if (isBanned == null)
            {
                await BotService.SendMessageAsync(m.Chat, "❌ Пользователь не найден!", token: token);
                return;
            }

            if (isBanned == true)
                await _botService.SendTextMessageAsync(userId, "🚫 Ты заблокирован в боте!", token);
            else
                await _botService.SendTextMessageAsync(userId, "✅ Твой бан снят!", token);

           
            var status = isBanned == true ? "🚫 Забанен" : "✅ Разбанен";
            await BotService.SendMessageAsync(m.Chat, $"{status} пользователь {userId}", token: token);
        }
    }
}