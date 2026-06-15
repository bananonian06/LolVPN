using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Types;
using System.Security.Cryptography.X509Certificates;

namespace LolVPN.Bot.Callbacks
{
    public class PayCallback : CallbackHandler
    {
        private readonly IMessageParametersProvider _messageParametersProvider;
        public PayCallback(IBotService botService, IMessageParametersProvider messageParametersProvider) : base(botService)
        {
            _messageParametersProvider = messageParametersProvider;
            AddCommandHandler("buysub", HandleCallbackAsync);
        }

        private async Task HandleCallbackAsync(CallbackQueryAdapter c, CancellationToken token)
        {
            await BotService.EditOrSendNewMessageAsync(c.Chat, c.MessageId, _messageParametersProvider.CreatePayMessageParametrs(), token: token);
        }
    }
}
