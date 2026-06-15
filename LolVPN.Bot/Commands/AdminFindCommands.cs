using Microsoft.Extensions.Options;
using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Services;
using LolVPN.Bot.Settings;
using LolVPN.Bot.Types;

namespace LolVPN.Bot.Commands
{
    public class AdminFindCommand : CommandHandler
    {
        private readonly IKeyboardsProvider _keyboardsProvider;
        private readonly ProfileApiService _profileApiService;
        private readonly AdminSettings _adminSettings;

        public AdminFindCommand(
            IBotService botService,
            IKeyboardsProvider keyboardsProvider,
            ProfileApiService profileApiService,
            IOptions<AdminSettings> adminSettings) : base(botService)
        {
            _keyboardsProvider = keyboardsProvider;
            _profileApiService = profileApiService;
            _adminSettings = adminSettings.Value;

            
            AddCommandHandler("/find", HandleCommandAsync);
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
                await BotService.SendMessageAsync(m.Chat, "❌ Используй: /find <ID пользователя>", token: token);
                return;
            }


            var profile = await _profileApiService.GetProfileAsync(userId, token);

            if (profile == null)
            {
                await BotService.SendMessageAsync(m.Chat, "❌ Пользователь не найден!", token: token);
                return;
            }

            var subStatus = profile.HasSubscription
                ? $"✅ Активна до {profile.SubscriptionEndDate:dd.MM.yyyy}"
                : "❌ Нет подписки";

            var keyInfo = profile.Key != null
                ? $"🔑 Ключ:\n{profile.Key}"
                : "🔑 Ключ не сгенерирован";

            var text = $"👤 Информация о пользователе\n" +
                       $"━━━━━━━━━━━━━━━━━━━━\n\n" +
                       $"🆔 ID: {userId}\n" +
                       $"💳 Подписка: {subStatus}\n\n" +
                       $"{keyInfo}\n\n" +
                       $"━━━━━━━━━━━━━━━━━━━━";

            await BotService.SendMessageAsync(m.Chat,
                new MessageParameters(text, _keyboardsProvider.CreateBackToAdminKeyboard()),
                token: token);
        }
    }
}