namespace LolVPN.Bot.Interfaces
{
    public interface IMessagesProvider
    {
        string CreateMenuMessage();
        string CreateHelpMessage();
        string CreateInstructionMessage();
        string CreateKeyMessage();
        string CreatePayMeassage();
        string CreateSubActivatedMessage();


    }
    
}