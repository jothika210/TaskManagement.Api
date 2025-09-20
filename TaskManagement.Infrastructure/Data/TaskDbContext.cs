using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;
using TaskManagement.Domain.Entities;
namespace TaskManagement.Infrastructure.Data
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options) { }

        public DbSet<TaskEntity> Tasks { get; set; } = null!;
        public DbSet<ActivityTask> Activities { get; set; } = null!;


    }
}
