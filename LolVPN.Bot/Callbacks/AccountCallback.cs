using LolVPN.Bot.Adapters;
using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Services;
using LolVPN.Bot.Types;

namespace LolVPN.Bot.Callbacks
{
    public class AccountCallback : CallbackHandler
    {
        private readonly IKeyboardsProvider _keyboardsProvider;
        private readonly ProfileApiService _profileApiService;
        private readonly UserApiService _userApiService;

        public AccountCallback(IBotService botService, IKeyboardsProvider keyboardsProvider, ProfileApiService profileApiService, UserApiService userApiService) : base(botService)
        {
            _keyboardsProvider = keyboardsProvider;
            _profileApiService = profileApiService;
            _userApiService = userApiService;

            AddCommandHandler("account", HandleCallbackAsync);
        }

        private async Task HandleCallbackAsync(CallbackQueryAdapter c, CancellationToken token)
        {
            var telegramId = c.From?.Id ?? 0;
            var profile = await _profileApiService.GetProfileAsync(telegramId, token);
            var referralCode = await _userApiService.GetReferralCodeAsync(telegramId, token);
            var referralLink = $"t.me/UseLolVPNbot?start=ref_{referralCode}";

            string text;

            if (profile == null)
            {
                text = "❌ Пользователь не найден. Напиши /start";
            }
            else
            {
                var subStatus = profile.HasSubscription
                    ? $"✅ Активна до {profile.SubscriptionEndDate:dd.MM.yyyy} ({(int)(profile.SubscriptionEndDate!.Value - DateTime.UtcNow).TotalDays} дней)"
                    : "❌ Нет подписки";

                var keyInfo = profile.Key != null
                    ? $"🔑 Ключ доступа:\n`{profile.Key}`"
                    : "🔑 Ключ не сгенерирован";

                text = $"👤 Личный кабинет\n" +
                       $"━━━━━━━━━━━━━━━━━━━━\n\n" +
                       $"👤 Имя: {c.From?.FirstName}\n" +
                       $"💳 Подписка: {subStatus}\n\n" +
                       $"{keyInfo}\n\n" +
                       $"━━━━━━━━━━━━━━━━━━━━\n\n" +
                       $"👥 Реферальная ссылка:\n" +
                       $"{referralLink}\n\n" +
                       $"🎁 Приглашай друзей и получай +7 дней подписки за каждого!";
            }

            await BotService.EditOrSendNewMessageAsync(c.Chat, c.MessageId,
                new MessageParameters(text, _keyboardsProvider.CreateBackToMenuKeyboard()),
                token: token);
        }
    }
}