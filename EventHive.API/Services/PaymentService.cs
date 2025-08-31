using EventHive.API.Data;
using EventHive.API.Models;


namespace EventHive.API.Services
{
    public class PaymentService
    {
        private readonly AppDbContext _db;
        public PaymentService(AppDbContext db) => _db = db;

        public async Task<Payment> RecordPaymentAsync(int ticketId, decimal amount, string reference)
        {
            var payment = new Payment
            {
                TicketId = ticketId,
                Amount = amount,
                PaymentReference = reference,
                PaymentStatus = "Completed",
                PaidAt = DateTime.UtcNow
            };
            _db.Payments.Add(payment);
            await _db.SaveChangesAsync();
            return payment;
        }
    }
}
