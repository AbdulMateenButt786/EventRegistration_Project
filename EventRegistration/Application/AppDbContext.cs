using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        public DbSet<Event> Events { get; set; }
        public DbSet<Registration> Registrations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Event>().HasIndex(p => p.Name).IsUnique();
            modelBuilder.Entity<Registration>().HasIndex(p => new { p.UserName, p.EventId }).IsUnique();
        }
    }
}
