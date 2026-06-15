using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Providers;
using LolVPN.Bot.Types;

namespace LolVPN.Bot.Callbacks
{
    public class MenuCallback : CallbackHandler
    {
        private readonly IMessagesProvider _messagesProvider;
        private readonly IMessageParametersProvider _messageParametersProvider;

        public MenuCallback(IBotService botService, IMessagesProvider messagesProvider, IMessageParametersProvider messageParametersProvider) : base(botService)
        {
            _messagesProvider = messagesProvider;
            _messageParametersProvider = messageParametersProvider;


            AddCommandHandler("menu", HandleCallbackAsync);
        }

        private async Task HandleCallbackAsync(CallbackQueryAdapter c, CancellationToken token)
        {
            await BotService.EditOrSendNewMessageAsync(c.Chat, c.MessageId, _messageParametersProvider.CreateMenuMessageParameters(), token: token);
        }
    }
}