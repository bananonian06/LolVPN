using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Services;
using LolVPN.Bot.Types;

namespace LolVPN.Bot.Callbacks
{
    public class GenerateKeyCallback : CallbackHandler
    {
        private readonly IKeyboardsProvider _keyboardsProvider;
        private readonly KeyApiService _keyApiService;

        public GenerateKeyCallback(IBotService botService, IKeyboardsProvider keyboardsProvider, KeyApiService keyApiService) : base(botService)
        {
            _keyboardsProvider = keyboardsProvider;
            _keyApiService = keyApiService;

            AddCommandHandler("generate_key", HandleCallbackAsync);
        }

        private async Task HandleCallbackAsync(CallbackQueryAdapter c, CancellationToken token)
        {
            var telegramId = c.From?.Id ?? 0;
            var result = await _keyApiService.GenerateKeyAsync(telegramId, token);

            var text = result != null
                ? $"🔑 Твой ключ доступа\n" +
                  $"━━━━━━━━━━━━━━━━━━━━\n\n" +
                  $"{result.Key}\n\n" +
                  $"━━━━━━━━━━━━━━━━━━━━\n" +
                  $"📋 Скопируй ключ и вставь в приложение Happ\n" +
                  $"❓ Нужна помощь? @LolVPN_Support"
                : "⚠️ Что-то пошло не так. Обратись в поддержку @LolVPN_Support";

            await BotService.EditOrSendNewMessageAsync(c.Chat, c.MessageId,
                new MessageParameters(text, _keyboardsProvider.CreateChangeKeyKeyboard()),
                token: token);
        }
    }
}