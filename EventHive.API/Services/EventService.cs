using EventHive.API.Data;
using EventHive.API.Models;

using Microsoft.EntityFrameworkCore;

namespace EventHive.API.Services
{
    public class EventService
    {
        private readonly AppDbContext _db;
        public EventService(AppDbContext db) => _db = db;

        public async Task<List<Event>> GetAllAsync() => await _db.Events.OrderBy(e => e.Date).ToListAsync();
        public async Task<Event?> GetByIdAsync(int id) => await _db.Events.FindAsync(id);
        public async Task<Event> CreateAsync(Event ev)
        {
            _db.Events.Add(ev);
            await _db.SaveChangesAsync();
            return ev;
        }
        public async Task<bool> UpdateAsync(Event ev)
        {
            var existing = await _db.Events.FindAsync(ev.Id);
            if (existing == null) return false;
            existing.Title = ev.Title;
            existing.Description = ev.Description;
            existing.Date = ev.Date;
            existing.Location = ev.Location;
            existing.TicketPrice = ev.TicketPrice;
            existing.AvailableTickets = ev.AvailableTickets;
            await _db.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var ev = await _db.Events.FindAsync(id);
            if (ev == null) return false;
            _db.Events.Remove(ev);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
