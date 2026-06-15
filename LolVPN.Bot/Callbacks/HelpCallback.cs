using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Services;
using LolVPN.Bot.Types;

public class HelpCallback : CallbackHandler
{
    private readonly IMessagesProvider _messagesProvider;
    private readonly IMessageParametersProvider _messageParametersProvider;

    public HelpCallback(IBotService botService, IMessagesProvider messagesProvider, IMessageParametersProvider messageParametersProvider) : base(botService)
    {
        _messagesProvider = messagesProvider;
        _messageParametersProvider = messageParametersProvider;

        AddCommandHandler("help", HandleCallbackAsync);
    }

    private async Task HandleCallbackAsync(CallbackQueryAdapter c, CancellationToken token)
    {
        await BotService.EditOrSendNewMessageAsync(c.Chat, c.MessageId, _messageParametersProvider.CreateHelpMessageParameters(), token: token);
    }
}
