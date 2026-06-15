using System.Text.RegularExpressions;
using LolVPN.Bot.Adapters;
using LolVPN.Bot.Extensions;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Types;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace LolVPN.Bot.Services
{
    internal class UpdateHandlerService : IUpdateHandlerService, IHostedService
    {

        #region Fields

        private readonly ILogger<UpdateHandlerService> _logger;
        private readonly IBotService _botService;

        #endregion

        #region Properties

        private Dictionary<string, Func<MessageAdapter, CancellationToken, Task>> TextCommands { get; set; }
        private Dictionary<string, Func<CallbackQueryAdapter, CancellationToken, Task>> CallbackCommands { get; set; }

        #endregion

        #region Constructor

        public UpdateHandlerService(
            ILogger<UpdateHandlerService> logger,
            IBotService botService,
            IEnumerable<CommandHandler> messageHandlers,
            IEnumerable<CallbackHandler> callbackHandlers)
        {
            _logger = logger;
            _botService = botService;

            TextCommands = [];
            CallbackCommands = [];

            foreach (var command in messageHandlers)
                foreach (var commandHandler in command.Handlers)
                    TextCommands.Add(commandHandler.Key, commandHandler.Value);

            foreach (var callback in callbackHandlers)
                foreach (var callbackHandler in callback.Handlers)
                    CallbackCommands.Add(callbackHandler.Key, callbackHandler.Value);
        }

        #endregion

        #region IUpdateHandlerService implementation

        public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            switch (update.Type)
            {
                case UpdateType.Message:
                    if (update.Message is not null)
                    {
                        var message = update.Message;
                        await HandleCommandAsync(message, message.Text != null && message.Text.Contains(' '), cancellationToken);
                    }
                    break;

                case UpdateType.CallbackQuery:

                    if (update.CallbackQuery is not null)
                        await HandleCallbackAsync(update.CallbackQuery, update.CallbackQuery.Data!.Contains('-'), cancellationToken);
                    break;

                default:
                    _logger.LogWarning("Необработанный тип обновления: {UpdateType}", update.Type);
                    break;
            }
        }

        public async Task HandleCommandAsync(Message m, bool containsArgs, CancellationToken token = default)
        {
            if (m.Text != null)
            {
                _logger.LogInformation("=== {message} ===" +
                        $"\nId отправителя: {m.From?.Id}" +
                        $"\nUsername отправителя: {"@" + m.From?.Username}" +
                        $"\nИмя отправителя: {m.From?.FirstName}" +
                        $"\n" +
                        $"\nТекст сообщения: {m.Text}" +
                        $"\n" +
                        $"\nЧат: {m.Chat.Type}" +
                        $"\nId чата: {m.Chat.Id}" +
                        $"\n", "Входящее сообщение");

                if (containsArgs)
                    m.Text = Regex.Replace(m.Text, @"\s{2,}", " ").Trim();

                var commandData = (containsArgs ? m.Text.Split(' ').First() : m.Text).ToLower();

                if (TextCommands.TryGetValue(commandData, out var command))
                    await command(m.ToAdaper(), token);
            }
        }

        public async Task HandleCallbackAsync(CallbackQuery c, bool containsArgs, CancellationToken token = default)
        {
            _logger.LogInformation("=== {callback} ===" +
                        $"\nCallbackId: {c.Id}" +
                        $"\nCallbackData: {c.Data}" +
                        $"\n" +
                        $"\nId отправителя: {c.From.Id}" +
                        $"\nUsername отправителя: {"@" + c.From.Username}" +
                        $"\nИмя отправителя: {c.From.FirstName}" +
                        $"\n" +
                        $"\nЧат: {c.Message?.Chat.Type}" +
                        $"\nId чата: {c.Message?.Chat.Id}" +
                        $"\n", "Входящий Callback");

            foreach (var callback in c.Data!.Split('\n'))
            {
                if (callback == "...") return;

               var adapter = c.ToAdaper(callback);

                if (CallbackCommands.TryGetValue(adapter.CommandData, out var command))
                    await command(c.ToAdaper(callback), token);
            }
        }

        public async Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, HandleErrorSource source, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        #endregion

        #region IHostedService implementation

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _botService.StartReceiving(this, new ReceiverOptions
            {
                AllowedUpdates =
                    [
                        UpdateType.Message,
                        UpdateType.CallbackQuery
                    ]
            },
            cancellationToken);
            _logger.LogInformation("Бот запущен.");
            await Task.CompletedTask;
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Бот остановлен.");
            await Task.CompletedTask;
        }

        #endregion

    }
}
