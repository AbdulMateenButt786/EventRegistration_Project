using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application;
using Domain.Entities;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System;

namespace EventRegistration.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly Application.Interfaces.IEventRepository _repo;
        private readonly Microsoft.Extensions.Logging.ILogger<EventController> _logger;

        public EventController(Application.Interfaces.IEventRepository repo, Microsoft.Extensions.Logging.ILogger<EventController> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public record CreateEventRequest(string Name, int TotalSeats, DateTime EventDate);

        public record EventDto(int Id, string Name, int TotalSeats, int AvailableSeats, int TotalRegistrations, DateTime EventDate);

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEventRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Name))
            {
                _logger.LogWarning("Create event failed: empty name");
                return BadRequest(Problem("Event name is required."));
            }

            if (req.TotalSeats <= 0)
            {
                _logger.LogWarning("Create event failed: invalid TotalSeats {TotalSeats}", req.TotalSeats);
                return BadRequest(Problem("Total seats must be greater than 0."));
            }

            if (req.EventDate <= DateTime.UtcNow)
            {
                _logger.LogWarning("Create event failed: EventDate not in future {EventDate}", req.EventDate);
                return BadRequest(Problem("Event date must be in the future."));
            }

            var all = await _repo.GetAllAsync();
            var exists = all.Any(e => e.Name == req.Name);
            if (exists)
            {
                _logger.LogWarning("Create event failed: duplicate name {Name}", req.Name);
                return Conflict(Problem("An event with the same name already exists."));
            }

            var ev = new Event
            {
                Name = req.Name.Trim(),
                TotalSeats = req.TotalSeats,
                EventDate = req.EventDate
            };

            await _repo.AddAsync(ev);

            _logger.LogInformation("Created event {EventId} {Name}", ev.Id, ev.Name);
            return CreatedAtAction(nameof(GetById), new { id = ev.Id }, new { ev.Id });
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] bool upcoming = false, [FromQuery] string sort = "asc")
        {
            var events = await _repo.GetAllAsync();
            if (upcoming)
                events = events.Where(e => e.EventDate > DateTime.UtcNow).ToList();

            events = sort?.ToLower() == "desc"
                ? events.OrderByDescending(e => e.EventDate).ToList()
                : events.OrderBy(e => e.EventDate).ToList();

            var dtos = events.Select(e => new EventDto(
                e.Id,
                e.Name ?? string.Empty,
                e.TotalSeats,
                e.TotalSeats - (e.Registrations?.Count(r => !r.IsCancelled) ?? 0),
                e.Registrations?.Count(r => !r.IsCancelled) ?? 0,
                e.EventDate)).ToList();

            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ev = await _repo.GetByIdAsync(id);
            if (ev == null) return NotFound();

            var totalRegs = ev.Registrations?.Count(r => !r.IsCancelled) ?? 0;
            var dto = new EventDto(ev.Id, ev.Name ?? string.Empty, ev.TotalSeats, ev.TotalSeats - totalRegs, totalRegs, ev.EventDate);
            return Ok(dto);
        }
    }
}
