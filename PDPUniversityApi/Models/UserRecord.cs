namespace PdpUniversityApi.Models
{
    public class UserRecord
    {
        public int Id { get; set; }
        public long TelegramId { get; set; }
        public string? Username { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Code { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}