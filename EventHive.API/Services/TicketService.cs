using EventHive.API.Data;
using EventHive.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EventHive.API.Services
{
    public class TicketService
    {
        private readonly AppDbContext _db;
        public TicketService(AppDbContext db) => _db = db;

        public async Task<Ticket?> BookTicketAsync(int userId, int eventId)
        {
            var ev = await _db.Events.FindAsync(eventId);
            if (ev == null) return null;
            if (ev.AvailableTickets <= 0) return null;

            ev.AvailableTickets -= 1;

            var ticket = new Ticket
            {
                EventId = eventId,
                UserId = userId,
                TicketCode = Guid.NewGuid().ToString()
            };

            _db.Tickets.Add(ticket);
            await _db.SaveChangesAsync();

            return ticket;
        }

        public async Task<Ticket?> GetTicketByIdAsync(int id) => await _db.Tickets.Include(t => t.Event).Include(t => t.User).FirstOrDefaultAsync(t => t.Id == id);
    }
}
