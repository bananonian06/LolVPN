using Telegram.Bot.Types;

namespace LolVPN.Bot.Interfaces
{
    public interface ICommandAdapter
    {
        public Chat Chat { get; }
        public User? From { get; }
    }
}
