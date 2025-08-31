namespace EventHive.API.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public Event? Event { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;
        public string? TicketCode { get; set; } // e.g., GUID or QR code value
    }
}
