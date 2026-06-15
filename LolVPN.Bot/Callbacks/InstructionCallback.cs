using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Services;
using LolVPN.Bot.Types;

public class InstructionCallback : CallbackHandler
{
    private readonly IMessagesProvider _messagesProvider;
    private readonly IMessageParametersProvider _messageParametersProvider;

    public InstructionCallback(IBotService botService, IMessagesProvider messagesProvider, IMessageParametersProvider messageParametersProvider) : base(botService)
    {
        _messagesProvider = messagesProvider;
        _messageParametersProvider = messageParametersProvider;

        AddCommandHandler("insruction", HandleCallbackAsync);
    }

    private async Task HandleCallbackAsync(CallbackQueryAdapter c, CancellationToken token)
    {
        await BotService.EditOrSendNewMessageAsync(c.Chat, c.MessageId, _messageParametersProvider.CreateInstructionMessageParameters(), token: token);
    }
}
