using EventHive.Api.Data;
using EventHive.Api.Models;
using EventHive.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventHive.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly AuditService _audit;

        public EventsController(AppDbContext db, AuditService audit)
        {
            _db = db;
            _audit = audit;
        }

        // GET: api/events
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? q, [FromQuery] string? category, [FromQuery] DateTime? date)
        {
            var query = _db.Events.AsQueryable();

            if (!string.IsNullOrEmpty(q))
                query = query.Where(e => e.Title.Contains(q) || e.Description.Contains(q));

            if (!string.IsNullOrEmpty(category))
                query = query.Where(e => e.Category == category);

            if (date.HasValue)
                query = query.Where(e => e.StartUtc.Date == date.Value.Date);

            var events = await query.ToListAsync();
            return Ok(events);
        }

        // GET: api/events/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound();
            return Ok(ev);
        }

        // POST: api/events
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(Event ev)
        {
            _db.Events.Add(ev);
            await _db.SaveChangesAsync();

            await _audit.WriteAsync("Event.Create", $"Event={ev.Id}, Title={ev.Title}");
            return Ok(ev);
        }

        // PUT: api/events/5   (✅ NEW: Update Event)
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, Event updatedEvent)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return NotFound("Event not found");

            ev.Title = updatedEvent.Title;
            ev.Description = updatedEvent.Description;
            ev.Category = updatedEvent.Category;
            ev.StartUtc = updatedEvent.StartUtc;
            ev.EndUtc = updatedEvent.EndUtc;
            ev.Location = updatedEvent.Location;
            ev.Price = updatedEvent.Price;
            ev.Capacity = updatedEvent.Capacity;
            ev.IsPublished = updatedEvent.IsPublished;

            await _db.SaveChangesAsync();
            await _audit.WriteAsync("Event.Update", $"Event={ev.Id}, Title={ev.Title}");

            return Ok(ev);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null)
                return NotFound(new { message = "Event not found" });

            var bookings = _db.Bookings.Where(b => b.EventId == id).ToList();
            if (bookings.Any())
            {
                _db.Bookings.RemoveRange(bookings);
            }

            _db.Events.Remove(ev);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Event and related bookings deleted successfully", eventId = id });
        }


    }
}
