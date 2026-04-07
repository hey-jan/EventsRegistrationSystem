using EventsRegistrationSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EventsRegistrationSystem.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<Participant> Participants => Set<Participant>();
        public DbSet<Event> Event => Set<Event>();
        public DbSet<Registration> Registration => Set<Registration>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Participant>()
                .HasOne(p => p.Event)
                .WithMany(e => e.Participants)
                .HasForeignKey(p => p.evCode)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Participant)
                .WithMany(p => p.Registrations)
                .HasForeignKey(r => r.partID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
