namespace LolVPN.Server.Dtos
{
    public class CreateKeyDto
    {
        public long TelegramId {  get; set; }
        public string KeyValue { get; set; } = string.Empty;
    }
}
