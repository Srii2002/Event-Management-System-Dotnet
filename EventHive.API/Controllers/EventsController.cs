using EventHive.API.DTOs;
using EventHive.API.Models;
using EventHive.API.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHive.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly EventService _events;

        public EventsController(EventService events) => _events = events;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _events.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var ev = await _events.GetByIdAsync(id);
            if (ev == null) return NotFound();
            return Ok(ev);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EventDto dto)
        {
            var ev = new Event
            {
                Title = dto.Title,
                Description = dto.Description,
                Date = dto.Date,
                Location = dto.Location,
                TicketPrice = dto.TicketPrice,
                AvailableTickets = dto.AvailableTickets
            };
            var created = await _events.CreateAsync(ev);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EventDto dto)
        {
            var existing = await _events.GetByIdAsync(id);
            if (existing == null) return NotFound();
            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.Date = dto.Date;
            existing.Location = dto.Location;
            existing.TicketPrice = dto.TicketPrice;
            existing.AvailableTickets = dto.AvailableTickets;

            var ok = await _events.UpdateAsync(existing);
            if (!ok) return BadRequest();
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _events.DeleteAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}
