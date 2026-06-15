namespace LolVPN.Server.Dtos
{
    public class RegisterResult
    {
        public bool IsNew {  get; set; }
        public string? ReferralCode { get; set; }
        public long? ReferrerId { get; set; }
    }
}
