using EventHive.Api.Data;
using EventHive.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventHive.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public PaymentsController(AppDbContext db)
        {
            _db = db;
        }

        // POST: api/payments/pay/5
        [Authorize] // user must be logged in
        [HttpPost("pay/{bookingId}")]
        public async Task<IActionResult> Pay(int bookingId, [FromBody] PaymentRequest request)
        {
            var booking = await _db.Bookings
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null)
                return NotFound(new { message = "Booking not found" });

            if (request == null)
                return BadRequest(new { message = "Invalid payment request" });

            if (request.Success)
            {
                booking.Status = BookingStatus.Paid;
                await _db.SaveChangesAsync();

                return Ok(new
                {
                    message = "Payment successful",
                    bookingId = booking.Id,
                    status = booking.Status.ToString()
                });
            }
            else
            {
                booking.Status = BookingStatus.Pending;
                await _db.SaveChangesAsync();

                return Ok(new
                {
                    message = "Payment failed, booking pending",
                    bookingId = booking.Id,
                    status = booking.Status.ToString()
                });
            }
        }
    }

    // DTO for payment request
    public class PaymentRequest
    {
        public bool Success { get; set; }
        public string? PaymentMethod { get; set; } // e.g., Card/UPI/Wallet
        public string? TransactionId { get; set; }
    }
}
