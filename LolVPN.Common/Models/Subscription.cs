using System.ComponentModel.DataAnnotations;

namespace LolVPN.Common.Models
{
    public class Subscription
    {
        [Key]
        public int Id { get; set; }
        public int  UserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive => DateTime.UtcNow < EndDate;

        public User User { get; set; } = null!;
    }
}