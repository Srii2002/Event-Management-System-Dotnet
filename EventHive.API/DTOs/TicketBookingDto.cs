namespace EventHive.API.DTOs
{

    public class TicketBookingDto
    {
        public int EventId { get; set; }
        public int Quantity { get; set; } = 1; // simple single-ticket flow, can be extended
    }
}
