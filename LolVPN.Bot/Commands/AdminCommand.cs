using Microsoft.Extensions.Options;
using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Settings;
using LolVPN.Bot.Types;

namespace LolVPN.Bot.Commands
{
    public class AdminCommand : CommandHandler
    {
        private readonly IKeyboardsProvider _keyboardsProvider;
        private readonly AdminSettings _adminSettings;

        public AdminCommand(
            IBotService botService,
            IKeyboardsProvider keyboardsProvider,
            IOptions<AdminSettings> adminSettings) : base(botService)
        {
            _keyboardsProvider = keyboardsProvider;
            _adminSettings = adminSettings.Value;

            AddCommandHandler("/admin", HandleCommandAsync);
        }

        private async Task HandleCommandAsync(MessageAdapter m, CancellationToken token)
        {
            var telegramId = m.From?.Id ?? 0;

          
            if (telegramId != _adminSettings.AdminId)
            {
                await BotService.SendMessageAsync(m.Chat, "⛔ У тебя нет доступа!", token: token);
                return;
            }

          
            await BotService.SendMessageAsync(m.Chat,
                new MessageParameters(
                    "👑 Админ панель LolVPN\n" +
                    "━━━━━━━━━━━━━━━━━━━━\n\n" +
                    "📋 Доступные команды:\n\n" +
                    "🔍 /find <ID> — найти пользователя\n" +
                    "🚫 /ban <ID> — забанить/разбанить\n" +
                    "📢 /broadcast <текст> — рассылка всем\n\n" +
                    "━━━━━━━━━━━━━━━━━━━━",
                    _keyboardsProvider.CreateAdminMenuKeyboard()),
                token: token);
        }
    }
}