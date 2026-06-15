using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Services;
using LolVPN.Bot.Types;

namespace LolVPN.Bot.Callbacks
{
    public class Pay1MonthCallback : CallbackHandler
    {
        private readonly IMessageParametersProvider _messageParametersProvider;
        private readonly SubApiService _subApiService;
        public Pay1MonthCallback(IBotService botService, IMessageParametersProvider messageParametersProvider, SubApiService subApiService) : base(botService)
        {
            _messageParametersProvider = messageParametersProvider;
            _subApiService = subApiService;
            
            AddCommandHandler("pay_1month", HandleCallbackAsync);
        }

        private async Task HandleCallbackAsync(CallbackQueryAdapter c, CancellationToken token)
        {
            var telegramId = c.From?.Id ?? 0;
            await _subApiService.BuySubcriptionAsync(telegramId, 30, token);

            await BotService.EditOrSendNewMessageAsync(c.Chat, c.MessageId, _messageParametersProvider.CreateSubActivatedMessageParameters(), token: token);
        }
    }
}
