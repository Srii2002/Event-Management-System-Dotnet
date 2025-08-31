using EventHive.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventHive.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db) => _db = db;

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers() => Ok(await _db.Users.ToListAsync());

        [HttpGet("tickets")]
        public async Task<IActionResult> GetTickets() => Ok(await _db.Tickets.Include(t => t.Event).Include(t => t.User).ToListAsync());
    }
}
