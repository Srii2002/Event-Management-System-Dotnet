namespace EventHive.API.DTOs
{
    public class PaymentDto
    {
        public int TicketId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentReference { get; set; } = string.Empty;
    }
}
