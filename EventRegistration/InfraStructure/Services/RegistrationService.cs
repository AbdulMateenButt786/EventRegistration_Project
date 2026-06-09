using Application;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace InfraStructure.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly AppDbContext _db;
        private readonly Microsoft.Extensions.Logging.ILogger<RegistrationService> _logger;

        public RegistrationService(AppDbContext db, Microsoft.Extensions.Logging.ILogger<RegistrationService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<Registration> RegisterAsync(string userName, int eventId)
        {
            if (string.IsNullOrWhiteSpace(userName)) throw new ArgumentException("userName");

            using var tx = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            try
            {
                var ev = await _db.Events.FirstOrDefaultAsync(e => e.Id == eventId);
                if (ev == null) throw new InvalidOperationException("Event not found");

                var activeCount = await _db.Registrations.CountAsync(r => r.EventId == eventId && !r.IsCancelled);
                if (activeCount >= ev.TotalSeats) throw new InvalidOperationException("Event is full");

                var already = await _db.Registrations.AnyAsync(r => r.EventId == eventId && r.UserName == userName && !r.IsCancelled);
                if (already) throw new InvalidOperationException("User already registered");

                var reg = new Registration
                {
                    UserName = userName.Trim(),
                    EventId = eventId,
                    RegisteredAt = DateTime.UtcNow,
                    IsCancelled = false
                };

                _db.Registrations.Add(reg);
                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                return reg;
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task CancelAsync(int registrationId)
        {
            var reg = await _db.Registrations.FirstOrDefaultAsync(r => r.Id == registrationId);
            if (reg == null) throw new InvalidOperationException("Registration not found");
            if (reg.IsCancelled) throw new InvalidOperationException("Already cancelled");

            reg.IsCancelled = true;
            await _db.SaveChangesAsync();
        }

        public async Task<bool> IsRegisteredAsync(string userName, int eventId)
        {
            return await _db.Registrations.AnyAsync(r => r.EventId == eventId && r.UserName == userName && !r.IsCancelled);
        }
    }
}
