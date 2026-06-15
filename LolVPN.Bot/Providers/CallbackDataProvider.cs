using LolVPN.Bot.Interfaces;
using System.Runtime.InteropServices;

namespace LolVPN.Bot.Providers
{
    public class CallbackDataProvider : ICallbackDataProvider
    {
        public string CreateBackToMenuCallback()
        {
            return "menu";
        }

        #region Create methods

        public string CreateHelloCallback()
            => $"hello";

        #endregion
    }
}
