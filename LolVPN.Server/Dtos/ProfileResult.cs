namespace LolVPN.Server.Dtos
{
    public class ProfileResult
    {
        public string Username { get; set; } = string.Empty;
        public DateTime? SubscriptionEndDate { get; set; }
        public bool HasSubscription { get; set; }
        public string? Key { get; set; }
    }
}