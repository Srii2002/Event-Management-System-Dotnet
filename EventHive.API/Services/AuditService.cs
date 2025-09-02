using System.Security.Claims;
using EventHive.Api.Data;
using EventHive.Api.Models;
using Microsoft.AspNetCore.Http;

namespace EventHive.Api.Services
{
    public class AuditService
    {
        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _http;
        public AuditService(AppDbContext db, IHttpContextAccessor http) { _db = db; _http = http; }

        public async Task WriteAsync(string action, string details)
        {
            var email = _http.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value ?? "anonymous";
            _db.AuditLogs.Add(new AuditLog { ActorEmail = email, Action = action, Details = details });
            await _db.SaveChangesAsync();
        }

        internal async Task WriteAsync(string v)
        {
            throw new NotImplementedException();
        }
    }
}
