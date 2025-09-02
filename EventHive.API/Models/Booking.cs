namespace EventHive.Api.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public Event? Event { get; set; }
        public int UserId { get; set; }

        //public string UserName { get; set; }
        public User? User { get; set; }

        public int Quantity { get; set; }
        public decimal Amount { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // IMPORTANT: this must be Pass, not Ticket
        public List<Pass> Tickets { get; set; } = new();

       
    }
}
