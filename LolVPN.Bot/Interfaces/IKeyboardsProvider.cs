using Telegram.Bot.Types.ReplyMarkups;

namespace LolVPN.Bot.Interfaces
{
    public interface IKeyboardsProvider
    {
        InlineKeyboardMarkup CreatBackHelpKeyboard();
        InlineKeyboardMarkup CreateBackToMenuKeyboard();
        InlineKeyboardMarkup CreateHelloKeyboard();
        InlineKeyboardMarkup CreateMainMenuKeyboard();
        InlineKeyboardMarkup CreatePayExitKeyboard();
        InlineKeyboardMarkup CreateGenerateKeyKeyboard();
        InlineKeyboardMarkup CreateChangeKeyKeyboard();
        InlineKeyboardMarkup CreateAdminMenuKeyboard();

        InlineKeyboardMarkup CreateBackToAdminKeyboard();
    }
}