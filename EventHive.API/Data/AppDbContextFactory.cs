using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EventHive.API.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // ⚡ IMPORTANT: Put the same connection string as in appsettings.json
            optionsBuilder.UseSqlServer("Data Source=LP-PF28C18J\\SQLEXPRESS;Initial Catalog=Eventmanagedb;Integrated Security=True;Trust Server Certificate=True");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
