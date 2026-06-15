using LolVPN.Bot.Interfaces;
using Telegram.Bot.Types;

namespace LolVPN.Bot.Adapters
{
    public class CallbackQueryAdapter : ICommandAdapter
    {
        private readonly CallbackQuery _callbackQuery;

        public CallbackQueryAdapter(CallbackQuery callbackQuery)
        {
            _callbackQuery = callbackQuery;
            var callbackArgs = CallbackData.Split('-');
            CommandData = callbackArgs.FirstOrDefault(string.Empty);

            Args = [.. callbackArgs.Skip(1)];
        }
        public string CommandData { get; } 
        public string[] Args { get; }

        public Chat Chat => _callbackQuery.Message != null
            ? _callbackQuery.Message.Chat
            : throw new NullReferenceException(nameof(_callbackQuery.Message.Chat));

        public string CallbackId => _callbackQuery.Id;

        public User? From => _callbackQuery.From;

        public string CallbackData => _callbackQuery.Data ?? string.Empty;

        public string MessageText => _callbackQuery.Message?.Text ?? string.Empty;

        public int MessageId => _callbackQuery.Message?.MessageId ?? 0;
    }
}
