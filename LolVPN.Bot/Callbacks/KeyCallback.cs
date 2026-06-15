using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Services;
using LolVPN.Bot.Types;

namespace LolVPN.Bot.Callbacks
{
    public class KeyCallback : CallbackHandler
    {
        private readonly IMessageParametersProvider _messageParametersProvider;
        private readonly IKeyboardsProvider _keyboardsProvider;
        private readonly KeyApiService _keyApiService;

        public KeyCallback(IBotService botService, IMessageParametersProvider messageParametersProvider, IKeyboardsProvider keyboardsProvider, KeyApiService keyApiService) : base(botService)
        {
            _messageParametersProvider = messageParametersProvider;
            _keyboardsProvider = keyboardsProvider;
            _keyApiService = keyApiService;

            AddCommandHandler("key", HandleCallbackAsync);
        }

        private async Task HandleCallbackAsync(CallbackQueryAdapter c, CancellationToken token)
        {
            var telegramId = c.From?.Id ?? 0;
            var status = await _keyApiService.GetKeyStatusAsync(telegramId, token);

            // Нет подписки
            if (status == null)
            {
                await BotService.EditOrSendNewMessageAsync(c.Chat, c.MessageId,
                    new MessageParameters(
                        "❌ Ключ доступа недоступен\n\n💳 Купите подписку для получения ключа",
                        _keyboardsProvider.CreatePayExitKeyboard()),
                    token: token);
                return;
            }

            // Есть подписка, нет ключа
            if (!status.HasKey)
            {
                await BotService.EditOrSendNewMessageAsync(c.Chat, c.MessageId,
                    new MessageParameters(
                        "✅ Подписка активна!\n\nНажмите кнопку чтобы сгенерировать ключ доступа 👇",
                        _keyboardsProvider.CreateGenerateKeyKeyboard()),
                    token: token);
                return;
            }

            // Есть подписка и ключ
            await BotService.EditOrSendNewMessageAsync(c.Chat, c.MessageId,
                new MessageParameters(
                    $"🔑 Твой ключ доступа\n" +
                    $"━━━━━━━━━━━━━━━━━━━━\n\n" +
                    $"{status.Key}\n\n" +
                    $"━━━━━━━━━━━━━━━━━━━━\n" +
                    $"📋 Скопируй ключ и вставь в приложение Happ\n" +
                    $"❓ Нужна помощь? @LolVPN_Support",
                    _keyboardsProvider.CreateChangeKeyKeyboard()),
                token: token);
        }
    }
}