using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Mine.StarterKit.EntityFramework.PostgreSQL
{
    public static class IServiceCollectionExtensions
    {
        public static DbContextOptionsBuilder UsePostgres<TDbContext>(this DbContextOptionsBuilder dbContextOptionsBuilder, string connectionString) where TDbContext : DbContext
        {
            return dbContextOptionsBuilder
                .UseNpgsql(connectionString, x => x
                    .MigrationsAssembly(typeof(TDbContext).Assembly.FullName))
                    .ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }
    }
}
