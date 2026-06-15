using Microsoft.Extensions.Options;
using LolVPN.Bot.Builder;
using LolVPN.Bot.Interfaces;
using Telegram.Bot.Types.ReplyMarkups;

namespace LolVPN.Bot.Providers
{
    public class KeyboardsProvider : IKeyboardsProvider
    {

        private readonly ICallbackDataProvider _callbackDataProvider;

        public KeyboardsProvider(ICallbackDataProvider callbackDataProvider)
        {
            _callbackDataProvider = callbackDataProvider;
        }

        #region IKeyboardsProvider Implementation

        public InlineKeyboardMarkup CreateHelloKeyboard()
        {
            return new InlineKeyboardMarkup(InlineKeyboardButton.WithCallbackData(_callbackDataProvider.CreateHelloCallback()));
        }

        public InlineKeyboardMarkup CreateMainMenuKeyboard()
        {
            var result = new InlineKeyboardMarkup();
            result.AddNewRow(
                new InlineKeyboardButtonBuilder()
                .WithText("🔑 Получить ключ доступа")
                .WithCallbackData("key")
                .Build(),
                 new InlineKeyboardButtonBuilder()
                .WithText("💳 Купить подписку")
                .WithCallbackData("buysub")
                .Build());
                result.AddNewRow(
                 new InlineKeyboardButtonBuilder()
                .WithText("👤 Личный кабинет")
                .WithCallbackData("account")
                .Build(),
                 new InlineKeyboardButtonBuilder()
                .WithText("📖 Инструкция")
                .WithCallbackData("insruction")
                .Build());
            result.AddNewRow(CreateHelpButton());

            return result;
        }
        
        public InlineKeyboardMarkup CreateBackToMenuKeyboard()
        {
            var result = new InlineKeyboardMarkup();
            result.AddNewRow(CreatBackToMenuButton());

            return result;
        }
        private InlineKeyboardButton CreateHelpButton()
        {
            return new InlineKeyboardButtonBuilder()
                            .WithText("❓ Помощь")
                            .WithCallbackData("help")
                            .Build();
           
        }
        private InlineKeyboardButton CreatBackToMenuButton()
        {
            return new InlineKeyboardButtonBuilder()
                .WithText("« Назад")
                .WithCallbackData(_callbackDataProvider.CreateBackToMenuCallback())
                .Build();

        }
        public InlineKeyboardMarkup CreatBackHelpKeyboard()
        {
            var result = new InlineKeyboardMarkup();
            result.AddNewRow(CreatBackToMenuButton());
            result.AddNewRow(CreateHelpButton());

            return result;
        }
        private InlineKeyboardButton CreatePayButton()
        {
            return new InlineKeyboardButtonBuilder()
                .WithText("🗓 1 месяц")
                .WithCallbackData("pay_1month")
                .Build();
        }
        private InlineKeyboardButton CreatePay3Button()
        {
            return new InlineKeyboardButtonBuilder()
                .WithText("📅 3 месяца")
                .WithCallbackData("pay_3month")
                .Build();
        }
        public InlineKeyboardMarkup CreatePayExitKeyboard()
        {
            var result=new InlineKeyboardMarkup();
            result.AddNewRow(CreatePayButton());
            result.AddNewRow(CreatePay3Button());
            result.AddNewRow(CreatBackToMenuButton());
            return result;
        }
        public InlineKeyboardMarkup CreateGenerateKeyKeyboard()
        {
            var result = new InlineKeyboardMarkup();
            result.AddNewRow(
                new InlineKeyboardButtonBuilder()
                    .WithText("🔑 Сгенерировать ключ")
                    .WithCallbackData("generate_key")
                    .Build());
            result.AddNewRow(CreatBackToMenuButton());
            return result;
        }

        public InlineKeyboardMarkup CreateChangeKeyKeyboard()
        {
            var result = new InlineKeyboardMarkup();
            result.AddNewRow(
                new InlineKeyboardButtonBuilder()
                    .WithText("🔄 Изменить ключ")
                    .WithCallbackData("generate_key")
                    .Build());
            result.AddNewRow(CreatBackToMenuButton());
            return result;
        }
        public InlineKeyboardMarkup CreateAdminMenuKeyboard()
        {
            var result = new InlineKeyboardMarkup();

            result.AddNewRow(
                new InlineKeyboardButtonBuilder()
                .WithText("📊 Статистика")
                .WithCallbackData("admin_stats")
                .Build());
            return result;
        }
        public InlineKeyboardMarkup CreateBackToAdminKeyboard()
        {
            var result = new InlineKeyboardMarkup();
            result.AddNewRow(
                new InlineKeyboardButtonBuilder()
                    .WithText("« Назад")
                    .WithCallbackData("admin_menu")
                    .Build());
            return result;
        }
        #endregion
    }

}