using Microsoft.EntityFrameworkCore;
using WebApplication1.Entity;

namespace WebApplication1.Config
{
    public class DB : DbContext
    {
        public DbSet<Employees> Employees { get; set; }

        public DB(DbContextOptions<DB> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Employees>().ToTable("Employees");
        }
    }
}