using AtharWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AtharWebApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Each DbSet becomes a table in the database
        public DbSet<Volunteer> Volunteers { get; set; } = default!;
        public DbSet<Opportunity> Opportunities { get; set; } = default!;
        public DbSet<Registration> Registrations { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Two accounts cannot share the same email
            modelBuilder.Entity<Volunteer>()
                .HasIndex(v => v.Email)
                .IsUnique();

            // A volunteer can sign up for the same opportunity only once
            modelBuilder.Entity<Registration>()
                .HasIndex(r => new { r.VolunteerId, r.OpportunityId })
                .IsUnique();

            // Starting data: the opportunities that were in the Assignment 1 table
            modelBuilder.Entity<Opportunity>().HasData(
                new Opportunity { Id = 1, Title = "Distribute iftar meals", Organization = "Al-Birr Association", City = "Jeddah", Date = new DateTime(2026, 12, 20), Hours = 3, Seats = 5, Description = "Pack and hand out hot meals to families before sunset." },
                new Opportunity { Id = 2, Title = "Beach clean-up", Organization = "Our Environment Team", City = "Jeddah", Date = new DateTime(2026, 12, 22), Hours = 4, Seats = 8, Description = "Collect plastic and litter along the Corniche beach." },
                new Opportunity { Id = 3, Title = "Teach reading to children", Organization = "Neighborhood Library", City = "Makkah", Date = new DateTime(2026, 12, 25), Hours = 2, Seats = 3, Description = "Read stories with children aged 6 to 9 and help them practise letters." },
                new Opportunity { Id = 4, Title = "Organize the charity book fair", Organization = "Insan Association", City = "Riyadh", Date = new DateTime(2026, 12, 28), Hours = 5, Seats = 6, Description = "Set up stands, sort donated books and welcome visitors." },
                new Opportunity { Id = 5, Title = "Help seniors with appointments", Organization = "Care Home", City = "Makkah", Date = new DateTime(2027, 1, 3), Hours = 3, Seats = 2, Description = "Accompany elderly residents to their clinic appointments." },
                new Opportunity { Id = 6, Title = "Design awareness posts", Organization = "Insan Association", City = "Remote", Date = new DateTime(2027, 1, 6), Hours = 2, Seats = 10, Description = "Create social media posts that encourage people to volunteer." },
                new Opportunity { Id = 7, Title = "Tech support for the platform", Organization = "Al-Birr Association", City = "Remote", Date = new DateTime(2027, 1, 10), Hours = 4, Seats = 4, Description = "Help the charity's staff use the Athar platform and answer volunteer questions." }
            );
        }
    }
}
