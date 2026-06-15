using LolVPN.Common.Models;
using Microsoft.Extensions.Options;
using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Services;
using LolVPN.Bot.Settings;
using LolVPN.Bot.Types;

namespace LolVPN.Bot.Commands
{
    public class BroadcastCommand : CommandHandler
    {
        private readonly UserApiService _userApiService;
        private readonly AdminSettings _adminSettings;
        public BroadcastCommand(IBotService botService,
            UserApiService userApiService,
            IOptions<AdminSettings> adminSettings) : base(botService)
        {
            _adminSettings = adminSettings.Value;

            _userApiService = userApiService;

            AddCommandHandler("/broadcast", HandleCommandAsync);
        }

        private async Task HandleCommandAsync(MessageAdapter m, CancellationToken token)
        {
           var telegramId = m.From?.Id ?? 0;

            if (telegramId != _adminSettings.AdminId) {
                await BotService.SendMessageAsync(m.Chat, "⛔ У тебя нет доступа!", token: token);
                return;
            }

            var parts = m.Text.Split(' ', 2);

            if (parts.Length < 2 || string.IsNullOrEmpty(parts[1]))
            {
                await BotService.SendMessageAsync(m.Chat, "❌ Используй: /broadcast <текст>", token: token);
                return;
            }

            var text = parts[1];

            var users = await _userApiService.GetAllUsersAsync(token);

            if (users == null || users.Count == 0)
            {
                await BotService.SendMessageAsync(m.Chat, "❌ Нет пользователей!", token: token);
                return;
            }

            var success = 0;

            foreach (var userId in users) 
            {
                try
                {
                    await BotService.SendTextMessageAsync(userId, $"📢 Сообщение от администратора:\n\n{text}", token);
                    success++;
                }
                catch
                {

                }
            }
            await BotService.SendMessageAsync(m.Chat, $"✅ Рассылка завершена!\n\n📨 Отправлено: {success}/{users.Count}",
                token: token);
        }
    }
}
