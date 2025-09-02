using EventHive.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventHive.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Pass> Passes => Set<Pass>();       // <-- use Passes
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<User>().HasIndex(u => u.Email).IsUnique();
            b.Entity<Event>().Property(e => e.Price).HasColumnType("decimal(10,2)");
            b.Entity<Booking>().Property(x => x.Amount).HasColumnType("decimal(10,2)");

            // Booking -> Event : NO ACTION (no cascade)
            b.Entity<Booking>()
                .HasOne(x => x.Event)
                .WithMany()
                .HasForeignKey(x => x.EventId)
                .OnDelete(DeleteBehavior.NoAction);

            // Pass -> Booking : NO ACTION (avoid cycles)
            b.Entity<Pass>()
                .HasOne(p => p.Booking)
                .WithMany(bk => bk.Tickets)   // property name remains Tickets
                .HasForeignKey(p => p.BookingId)
                .OnDelete(DeleteBehavior.NoAction);

            // Pass -> Event : NO ACTION
            b.Entity<Pass>()
                .HasOne(p => p.Event)
                .WithMany()
                .HasForeignKey(p => p.EventId)
                .OnDelete(DeleteBehavior.NoAction);

            // Absolutely NO DbSet<Ticket>/mapping anywhere.
        }
    }
}