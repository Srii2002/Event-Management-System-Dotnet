namespace EventHive.Api.Models
{
    public class AuditLog
    {
        public int Id { get; set; }
        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
        public string ActorEmail { get; set; } = "";
        public string Action { get; set; } = "";
        public string Details { get; set; } = "";
    }
}