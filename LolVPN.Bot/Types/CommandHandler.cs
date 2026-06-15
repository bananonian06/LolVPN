using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;

namespace LolVPN.Bot.Types
{
    public abstract class CommandHandler
    {
        protected IBotService BotService { get; }

        public CommandHandler(IBotService botService)
        {
            BotService = botService;
        }

        private readonly Dictionary<string, Func<MessageAdapter, CancellationToken, Task>> _handlers = [];

        public IReadOnlyDictionary<string, Func<MessageAdapter, CancellationToken, Task>> Handlers => _handlers;

        protected void AddCommandHandler(string command, Func<MessageAdapter, CancellationToken, Task> handler)
        {
            if (!_handlers.TryAdd(command, handler))
                throw new InvalidOperationException($"Обработчик команды '{command}' уже зарегистрирован!");
        }
    }
}
