using Microsoft.EntityFrameworkCore;
using $ext_safeprojectname$.Domain;

namespace $ext_safeprojectname$.Infrastructure.Context
{
    public class DomainContext : DbContext
    {
        public DomainContext()
        {
        }

        public DomainContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<DomainEntity> DomainEntities { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseAzureSql("Data Source=host.docker.internal,1433;Initial Catalog=Sample;User ID=sa;Password=Dev1234!*;TrustServerCertificate=True");
            }
        }
    }
}
