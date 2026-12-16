using Customers.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Customers.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext (DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Customer> Customers { get; set; } = null!;
        // public DbSet <Custemer> Customers = > Set<Customer> ();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e=> e.FirstName).HasMaxLength(100).IsRequired();
                entity.Property(e=> e.LastName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(200).IsRequired();
                entity.Property(e => e.RowVersion).IsRowVersion();
                entity.HasIndex(e => e.Email).IsUnique();

            }


            );
        }
    }
}
//        public AppDbContext (DbContext dbContext) : base() { } 
