using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Application;
using Domain.Entities;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System;

namespace EventRegistration.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly Application.Interfaces.IRegistrationService _service;
        private readonly Microsoft.Extensions.Logging.ILogger<RegistrationController> _logger;

        public RegistrationController(Application.Interfaces.IRegistrationService service, Microsoft.Extensions.Logging.ILogger<RegistrationController> logger)
        {
            _service = service;
            _logger = logger;
        }

        public record RegisterRequest(string UserName, int EventId);

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.UserName))
            {
                _logger.LogWarning("Register failed: empty username");
                return BadRequest(Problem("UserName is required."));
            }

            try
            {
                var reg = await _service.RegisterAsync(req.UserName, req.EventId);
                _logger.LogInformation("User {User} registered for event {EventId} reg {RegId}", req.UserName, req.EventId, reg.Id);
                return CreatedAtAction(null, new { reg.Id }, new { reg.Id });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Registration failed for {User} event {EventId}", req.UserName, req.EventId);
                return BadRequest(Problem(ex.Message));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Registration input invalid");
                return BadRequest(Problem(ex.Message));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "DB update error during registration");
                return Conflict(Problem("Unable to register due to concurrent update. Please retry."));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                await _service.CancelAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
