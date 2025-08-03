namespace Task.Data
{

    using Microsoft.EntityFrameworkCore;
    using Task.Models;
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options)
            : base(options)
        {
        }

        public DbSet<TaskItem> TaskItems { get; set; }
        public DbSet<TaskSchedule> TaskSchedules { get; set; }
    }
}
