using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Services;
using LolVPN.Bot.Types;

namespace LolVPN.Bot.Commands
{
    public class StartCommand : CommandHandler
    {
        private readonly IMessageParametersProvider _messageParametersProvider;
        private readonly UserApiService _userApiService;
        private readonly IBotService _botService;

        public StartCommand(
            IBotService botService,
            IMessageParametersProvider messageParametersProvider,
            UserApiService userApiService)
            : base(botService)
        {
            _messageParametersProvider = messageParametersProvider;
            _userApiService = userApiService;
            _botService = botService;

            AddCommandHandler("/start", HandleCommandAsync);
        }

        private async Task HandleCommandAsync(MessageAdapter m, CancellationToken token)
        {
            var telegramId = m.From?.Id ?? 0;
            var username = m.From?.Username ?? "";

            
            string? referralCode = null;
            if (m.Text != null && m.Text.Contains(' '))
            {
                var args = m.Text.Split(' ');
                if (args.Length > 1 && args[1].StartsWith("ref_"))
                    referralCode = args[1].Replace("ref_", "");
            }

            var result = await _userApiService.RegisterAsync(telegramId, username, referralCode, token);

            
            if (result != null && result.IsNew && result.ReferrerId != null)
            {
                await _botService.SendTextMessageAsync(
                    result.ReferrerId.Value,
                    "🎉 По твоей реферальной ссылке перешёл новый пользователь!\n\n" +
                    "✅ Тебе начислено +7 дней к подписке!",
                    token);
            }

            await BotService.SendMessageAsync(m.Chat, _messageParametersProvider.CreateMenuMessageParameters(), token: token);
        }
    }
}