using EventHive.API.DTOs;
using EventHive.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventHive.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly TicketService _ticketService;

        public TicketsController(TicketService ticketService) => _ticketService = ticketService;

        [Authorize]
        [HttpPost("book")]
        public async Task<IActionResult> Book([FromBody] TicketBookingDto dto)
        {
            // get user id from token claims
            var userIdClaim = User.FindFirst("userId")?.Value;
            if (userIdClaim == null) return Unauthorized();

            if (!int.TryParse(userIdClaim, out var userId)) return Unauthorized();

            var ticket = await _ticketService.BookTicketAsync(userId, dto.EventId);
            if (ticket == null) return BadRequest(new { message = "Cannot book ticket (event not found or sold out)." });

            return Ok(ticket);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicket(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null) return NotFound();
            return Ok(ticket);
        }
    }
}
