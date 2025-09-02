using EventHive.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventHive.Api.Data
{
    public static class SeedData
    {
        public static async Task InitAsync(AppDbContext db)
        {
            await db.Database.MigrateAsync();

            if (!db.Users.Any())
            {
                db.Users.AddRange(
                    new User { FullName = "Admin", Email = "admin@eventhive.net", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"), Role = UserRole.Admin },
                    new User { FullName = "Alice Attendee", Email = "alice@test.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Pass@123"), Role = UserRole.Attendee }
                );
            }

            if (!db.Events.Any())
            {
                db.Events.AddRange(
                    new Event
                    {
                        Title = "Tech Summit",
                        Category = "Technology",
                        Description = "Annual tech summit.",
                        Location = "Hall A",
                        StartUtc = DateTime.UtcNow.AddDays(14),
                        EndUtc = DateTime.UtcNow.AddDays(14).AddHours(4),
                        Price = 49.99m,
                        Capacity = 300,
                        IsPublished = true
                    },
                    new Event
                    {
                        Title = "Music Night",
                        Category = "Music",
                        Description = "Live band and DJ.",
                        Location = "Open Arena",
                        StartUtc = DateTime.UtcNow.AddDays(30),
                        EndUtc = DateTime.UtcNow.AddDays(30).AddHours(3),
                        Price = 19.99m,
                        Capacity = 500,
                        IsPublished = true
                    }
                );
            }
            await db.SaveChangesAsync();
        }
    }
}
