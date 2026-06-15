namespace LolVPN.Common.Models
{
    public class AccessKey
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Value { get; set; } = string.Empty;
        public bool IsUsed { get; set; } = false;
        public DateTime CreatedAt { get; set; }= DateTime.UtcNow;

        public User User { get; set; } = null;
    }
}