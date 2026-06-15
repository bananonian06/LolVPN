using LolVPN.Bot.Types;

namespace LolVPN.Bot.Interfaces
{
    public interface IMessageParametersProvider
    {
        MessageParameters CreateHelpMessageParameters();
        MessageParameters CreateInstructionMessageParameters();
        MessageParameters CreateKeyMessageParameters(string? text = null);
        MessageParameters CreateMenuMessageParameters();
        MessageParameters CreatePayMessageParametrs();
        MessageParameters CreateSubActivatedMessageParameters();
    }
}