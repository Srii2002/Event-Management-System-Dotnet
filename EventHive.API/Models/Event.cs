using System.ComponentModel.DataAnnotations;

namespace EventHive.Api.Models
{
    public class Event
    {
        public int Id { get; set; }
        [MaxLength(160)] public string Title { get; set; } = string.Empty;
        [MaxLength(2000)] public string Description { get; set; } = string.Empty;
        [MaxLength(120)] public string Category { get; set; } = "General";
        public DateTime StartUtc { get; set; }
        public DateTime EndUtc { get; set; }
        [MaxLength(200)] public string Location { get; set; } = string.Empty;

        public decimal Price { get; set; }
        public int Capacity { get; set; } = 100;
        public int TicketsSold { get; set; } = 0;

        public bool IsPublished { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}