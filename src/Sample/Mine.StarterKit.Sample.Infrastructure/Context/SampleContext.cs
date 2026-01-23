using Mine.StarterKit.Sample.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mine.StarterKit.Sample.Infrastructure.Context
{
    public class SampleContext : DbContext
    {
        public SampleContext()
        {            
        }

        public SampleContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseAzureSql("Server=db;Port=5432;Database=postgres;User Id=postgres;Password=example");
            }
        }

        public DbSet<Pricer>? PricerDbSet { get; set; }

        public DbSet<Product>? ProductDbSet { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pricer>(e =>
            {
                e.HasKey(entity => entity.Id);
                e
                .HasMany(entity => entity.Products)
                .WithOne(child => child.Pricer)
                .HasForeignKey(p => p.PricerId)
                .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<Product>(e =>
            {
                e.HasKey(entity => entity.Id);
                e
                .HasOne(entity => entity.Pricer)
                .WithMany(entity => entity.Products)
                .HasPrincipalKey(pricer => pricer.Id)
                .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
