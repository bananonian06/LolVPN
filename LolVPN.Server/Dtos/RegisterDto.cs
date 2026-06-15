namespace LolVPN.Server.Dtos
{
    public class RegisterDto
    {
        public long TelegramId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? ReferralCode { get; set; }
    }
}
