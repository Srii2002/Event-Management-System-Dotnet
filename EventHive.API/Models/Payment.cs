namespace EventHive.API.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.UtcNow;
        public string PaymentStatus { get; set; } = "Pending"; // Pending/Completed/Failed
        public string? PaymentReference { get; set; } // optional
    }
}
