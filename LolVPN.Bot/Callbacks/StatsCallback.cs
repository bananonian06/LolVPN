using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Services;
using LolVPN.Bot.Settings;
using LolVPN.Bot.Types;
using Microsoft.Extensions.Options;

namespace LolVPN.Bot.Callbacks
{
    public class AdminStatsCallback : CallbackHandler
    {
        private readonly IKeyboardsProvider _keyboardsProvider;
        private readonly StatsApiService _statsApiService;
        private readonly AdminSettings _adminSettings;

        public AdminStatsCallback(
            IBotService botService,
            IKeyboardsProvider keyboardsProvider,
            StatsApiService statsApiService,
            IOptions<AdminSettings> adminSettings) : base(botService)
        {
            _keyboardsProvider = keyboardsProvider;
            _statsApiService = statsApiService;

       
            _adminSettings = adminSettings.Value;

       
            AddCommandHandler("admin_stats", HandleCallbackAsync);
        }

        private async Task HandleCallbackAsync(CallbackQueryAdapter c, CancellationToken token)
        {
 
            var telegramId = c.From?.Id ?? 0;
            if (telegramId != _adminSettings.AdminId)
            {
                await BotService.SendMessageAsync(c.Chat, "⛔ У тебя нет доступа!", token: token);
                return;
            }


            var stats = await _statsApiService.GetStatsAsync(token);
            Console.WriteLine($"Stats: {stats?.TotalUsers} users, {stats?.ActiveSubscription} subs");

            if (stats == null)
            {
                await BotService.EditOrSendNewMessageAsync(c.Chat, c.MessageId,
                    new MessageParameters("⚠️ Не удалось получить статистику", _keyboardsProvider.CreateAdminMenuKeyboard()),
                    token: token);
                return;
            }


            var text = $"📊 Статистика LolVPN\n" +
                       $"━━━━━━━━━━━━━━━━━━━━\n\n" +
                       $"👤 Всего пользователей: {stats.TotalUsers}\n" +
                       $"💳 Активных подписок: {stats.ActiveSubscription}\n" +
                       $"🔑 Всего ключей: {stats.TotalKeys}\n\n" +
                       $"━━━━━━━━━━━━━━━━━━━━";
            

            await BotService.EditOrSendNewMessageAsync(c.Chat, c.MessageId,
                new MessageParameters(text, _keyboardsProvider.CreateAdminMenuKeyboard()),
                token: token);
            
        }
    }
}