using Microsoft.Extensions.Options;
using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Providers;
using LolVPN.Bot.Settings;
using LolVPN.Bot.Types;

namespace LolVPN.Bot.Callbacks
{
    public class AdminFindUseCallback : CallbackHandler
    {
        private readonly IKeyboardsProvider _keyboardsProvider;
        private readonly AdminSettings _adminSettings;

        public AdminFindUseCallback(
              IBotService botService,
              IKeyboardsProvider keyboardsProvider,
              IOptions<AdminSettings> adminSettings) : base(botService)
        {
            _keyboardsProvider = keyboardsProvider;
            _adminSettings = adminSettings.Value;

           
            AddCommandHandler("admin_find_user", HandleCallbackAsync);
        }

        private async Task HandleCallbackAsync(CallbackQueryAdapter c, CancellationToken token)
        {
  
            var telegramId = c.From?.Id ?? 0;
            if (telegramId != _adminSettings.AdminId)
            {
                await BotService.SendMessageAsync(c.Chat, "⛔ У тебя нет доступа!", token: token);
                return;
            }

            await BotService.EditOrSendNewMessageAsync(c.Chat, c.MessageId,
                new MessageParameters(
                    "👤 Найти пользователя\n\n" +
                    "Введи Telegram ID пользователя:",
                    _keyboardsProvider.CreateBackToAdminKeyboard()),
                token: token);
        }
    }
}