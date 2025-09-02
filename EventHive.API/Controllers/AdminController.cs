using EventHive.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventHive.Api.Controllers
{
    [ApiController, Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db) { _db = db; }

        [HttpGet("analytics")]
        public async Task<ActionResult<object>> Analytics()
        {
            var totalRevenue = await _db.Bookings.Where(b => b.Status == Models.BookingStatus.Paid).SumAsync(b => (decimal?)b.Amount) ?? 0m;
            var totalBookings = await _db.Bookings.CountAsync();
            var attendees = await _db.Users.CountAsync(u => u.Role == Models.UserRole.Attendee);
            var eventsCount = await _db.Events.CountAsync();
            return new { totalRevenue, totalBookings, attendees, events = eventsCount };
        }

        [HttpGet("audit")]
        public async Task<ActionResult<IEnumerable<object>>> Audit()
        {
            var logs = await _db.AuditLogs.OrderByDescending(a => a.TimestampUtc).Take(100)
                .Select(a => new { a.TimestampUtc, a.ActorEmail, a.Action, a.Details })
                .ToListAsync();
            return logs;
        }
    }
}