using Assign_EF02;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign_EF02
{
    public class EventHubDbContext : DbContext
    {
        public EventHubDbContext(DbContextOptions<EventHubDbContext> options)
            : base(options)
        {
        }

        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<Registration> Registrations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply Fluent API Configurations
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EventHubDbContext).Assembly);

            // Shadow Properties (Audit Fields)
            modelBuilder.Entity<Event>()
                .Property<DateTime>("CreatedAt");

            modelBuilder.Entity<Event>()
                .Property<DateTime>("LastModified");

            base.OnModelCreating(modelBuilder);
        }

    }
}