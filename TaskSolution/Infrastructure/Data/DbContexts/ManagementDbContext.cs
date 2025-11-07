using Core.Model;
using Infrastructure.Data.ClassConfig;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.DbContexts
{
    public class ManagementDbContext : DbContext
    {
        public ManagementDbContext(DbContextOptions<ManagementDbContext> options) : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new TaskConfiguration());

        }
    }
}