using LolVPN.Bot.Interfaces;
using LolVPN.Bot.Types;

namespace LolVPN.Bot.Providers
{
    public class MessageParametersProvider : IMessageParametersProvider
    {
        private readonly IMessagesProvider _messagesProvider;
        private readonly IKeyboardsProvider _keyboardsProvider;

        public MessageParametersProvider(
            IMessagesProvider messagesProvider,
            IKeyboardsProvider keyboardsProvider)
        {
            _messagesProvider = messagesProvider;
            _keyboardsProvider = keyboardsProvider;
        }

        public MessageParameters CreateMenuMessageParameters()
        {
            return new MessageParameters(
                _messagesProvider.CreateMenuMessage(),
                _keyboardsProvider.CreateMainMenuKeyboard());
        }

        public MessageParameters CreateKeyMessageParameters(string? text = null)
        {
            return new MessageParameters(
                text ?? _messagesProvider.CreateKeyMessage(),
                _keyboardsProvider.CreateBackToMenuKeyboard());
        }

        public MessageParameters CreateInstructionMessageParameters()
        {
            return new MessageParameters(
                _messagesProvider.CreateInstructionMessage(),
                _keyboardsProvider.CreatBackHelpKeyboard());
        }

        public MessageParameters CreateHelpMessageParameters()
        {
            return new MessageParameters(
                _messagesProvider.CreateHelpMessage(),
                _keyboardsProvider.CreateBackToMenuKeyboard());
        }
        public MessageParameters CreatePayMessageParametrs()
        {
            return new MessageParameters(
                _messagesProvider.CreatePayMeassage(),
                _keyboardsProvider.CreatePayExitKeyboard());
        }
        public MessageParameters CreateSubActivatedMessageParameters()
        {
            return new MessageParameters(
                _messagesProvider.CreateSubActivatedMessage(),
                _keyboardsProvider.CreateMainMenuKeyboard());
        }
    }
}