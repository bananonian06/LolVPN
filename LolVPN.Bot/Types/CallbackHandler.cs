using Microsoft.Extensions.Options;
using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;

namespace LolVPN.Bot.Types
{
    public class CallbackHandler
    {
        protected IBotService BotService { get; }

        public CallbackHandler(IBotService botService)
        {
            BotService = botService;
        }

        private readonly Dictionary<string, Func<CallbackQueryAdapter, CancellationToken, Task>> _handlers = [];

        public IReadOnlyDictionary<string, Func<CallbackQueryAdapter, CancellationToken, Task>> Handlers => _handlers;

        protected void AddCommandHandler(string command, Func<CallbackQueryAdapter, CancellationToken, Task> handler)
        {
            if (!_handlers.TryAdd(command, handler))
                throw new InvalidOperationException($"Обработчик команды '{command}' уже зарегистрирован!");
        }
    }
}
