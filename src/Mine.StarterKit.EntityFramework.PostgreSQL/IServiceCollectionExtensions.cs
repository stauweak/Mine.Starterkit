using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Microsoft.Extensions.DependencyInjection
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
