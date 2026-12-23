using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TodoServerApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<ScheduleEvent> ScheduleEvents { get; set; }
        public DbSet<TimeSlot> TimeSlots { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Начальные временные слоты, чтобы сразу было из чего выбирать
            builder.Entity<TimeSlot>().HasData(
                new TimeSlot { Id = 1, Name = "1 пара / Утро", StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(9, 35, 0) },
                new TimeSlot { Id = 2, Name = "2 пара", StartTime = new TimeSpan(9, 45, 0), EndTime = new TimeSpan(11, 20, 0) },
                new TimeSlot { Id = 3, Name = "3 пара / День", StartTime = new TimeSpan(11, 30, 0), EndTime = new TimeSpan(13, 5, 0) },
                new TimeSlot { Id = 4, Name = "4 пара / Вечер", StartTime = new TimeSpan(13, 45, 0), EndTime = new TimeSpan(15, 20, 0) }
            );
        }
    }
}