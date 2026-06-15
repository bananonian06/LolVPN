namespace LolVPN.Bot.Interfaces
{
    public interface ICallbackDataProvider
    {
        string CreateBackToMenuCallback();
        string CreateHelloCallback();
    }
}