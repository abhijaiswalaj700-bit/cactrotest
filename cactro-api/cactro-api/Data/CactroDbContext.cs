using cactro_api.Entities;
using Microsoft.EntityFrameworkCore;

namespace cactro_api.Data
{
    public class CactroDbContext : DbContext
    {
        public CactroDbContext(DbContextOptions<CactroDbContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        public DbSet<Release> Releases { get; set; }
        public DbSet<ReleaseStep> ReleaseSteps { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Release>().HasData(
                new Release { Id = 1, Name = "Version 1.0.1", Date = DateTime.SpecifyKind(new DateTime(2022, 9, 20), DateTimeKind.Utc), AdditionalInfo = "First stable release" },
                new Release { Id = 2, Name = "Version 1.0.2", Date = DateTime.SpecifyKind(new DateTime(2022, 9, 28), DateTimeKind.Utc), AdditionalInfo = "Bug fixes" },
                new Release { Id = 3, Name = "Version 1.1.0", Date = DateTime.SpecifyKind(new DateTime(2022, 10, 10), DateTimeKind.Utc), AdditionalInfo = "New features added" },
                new Release { Id = 4, Name = "Version 2 (beta)", Date = DateTime.SpecifyKind(new DateTime(2022, 11, 1), DateTimeKind.Utc), AdditionalInfo = "Beta release" }
            );

            var steps = new List<ReleaseStep>();
            int stepId = 1;

            // Release 1 - all completed (Done)
            for (int i = 0; i < 8; i++)
                steps.Add(new ReleaseStep { Id = stepId++, ReleaseId = 1, StepIndex = i, IsCompleted = true });

            // Release 2 - all completed (Done)
            for (int i = 0; i < 8; i++)
                steps.Add(new ReleaseStep { Id = stepId++, ReleaseId = 2, StepIndex = i, IsCompleted = true });

            // Release 3 - some completed (Ongoing)
            for (int i = 0; i < 8; i++)
                steps.Add(new ReleaseStep { Id = stepId++, ReleaseId = 3, StepIndex = i, IsCompleted = i < 4 });

            // Release 4 - none completed (Planned)
            for (int i = 0; i < 8; i++)
                steps.Add(new ReleaseStep { Id = stepId++, ReleaseId = 4, StepIndex = i, IsCompleted = false });

            modelBuilder.Entity<ReleaseStep>().HasData(steps);
        }
    }
}