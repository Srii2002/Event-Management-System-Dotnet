using System.Security.Claims;
using EventHive.Api.Data;
using EventHive.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventHive.Api.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    public class BookingsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public BookingsController(AppDbContext db)
        {
            _db = db;
        }

        // ✅ Create a booking
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] BookingRequest req)
        {
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == req.EventId && e.IsPublished);
            if (ev == null)
                return NotFound(new { message = "Event not found" });

            if (req.Quantity <= 0)
                return BadRequest(new { message = "Quantity must be greater than 0" });

            if (ev.TicketsSold + req.Quantity > ev.Capacity)
                return BadRequest(new { message = "Not enough capacity available" });

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
       
            var booking = new Booking
            {
                EventId = ev.Id,
                UserId = userId,
             // 👈 save username here
                Quantity = req.Quantity,
                Amount = ev.Price * req.Quantity,
                Status = BookingStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            ev.TicketsSold += req.Quantity;
            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            return Ok(new { bookingId = booking.Id, message = "Booking created successfully" });
        }
        // GET: api/bookings/{id}
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookingById(int id)
        {
            var booking = await _db.Bookings
                .Include(b => b.Event)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                return NotFound(new { message = "Booking not found" });

            return Ok(booking);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Booking>>> SearchBookings([FromQuery] string? user, [FromQuery] string? ev)
        {
            var query = _db.Bookings
                .Include(b => b.Event)
                .Include(b => b.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(user))
                query = query.Where(b => b.User.Email.Contains(user) || b.User.FullName.Contains(user));

            if (!string.IsNullOrEmpty(ev))
                query = query.Where(b => b.Event.Title.Contains(ev));

            var results = await query
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return Ok(results);
        }


        // ✅ Get bookings of the logged-in user
        [Authorize]
        [HttpGet("mine")]
        public async Task<ActionResult<IEnumerable<Booking>>> Mine()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var bookings = await _db.Bookings
                .Include(b => b.Event)
                .Include(b=>b.User)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return Ok(bookings);
        }
        // PUT: api/bookings/{id}/pay
        [Authorize]
        [HttpPut("{id}/pay")]
        public async Task<IActionResult> MarkAsPaid(int id)
        {
            var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                return NotFound(new { message = "Booking not found" });

            if (booking.Status == BookingStatus.Paid)
                return BadRequest(new { message = "Booking is already paid" });

            booking.Status = BookingStatus.Paid;
            await _db.SaveChangesAsync();

            return Ok(new { message = "Payment successful", bookingId = booking.Id });
        }

        // ✅ Get all bookings (only admin)
        [Authorize(Roles = "Admin")]
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Booking>>> GetAll()
        {
            var bookings = await _db.Bookings
                .Include(b => b.Event)
                .Include(b => b.User)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return Ok(bookings);
        }
    }

    // ✅ DTO for creating bookings
    public record BookingRequest(int EventId, int Quantity);
}
