using Application;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace InfraStructure.Services
{
    public class EventRepository : IEventRepository
    {
        private readonly AppDbContext db;

        public EventRepository(AppDbContext context)
        {
            db = context;
        }

        public async Task AddAsync(Event ev)
        {
            db.Events.Add(ev);
            await db.SaveChangesAsync();
        }

        public async Task<List<Event>> GetAllAsync()
        {
            return await db.Events
                .Include(e => e.Registrations)
                .OrderBy(e => e.EventDate)
                .ToListAsync();
        }

        public async Task<Event?> GetByIdAsync(int id)
        {
            return await db.Events
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.Id == id);
        }
    }
}
