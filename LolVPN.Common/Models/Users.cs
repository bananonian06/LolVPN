namespace LolVPN.Common.Models
{
    public class User
    {
        public int Id { get; set; }
        public long TelegramId {  get; set; }
        public string Username { get; set; } = string.Empty;
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        public string ReferralCode{ get; set; } = string.Empty;
        public long? ReferredBy { get; set; }

        public Subscription? Subscription { get; set; }
        public List<AccessKey> Keys { get; set; } = new();

        public bool IsBanned { get; set; } = false;
    }
}