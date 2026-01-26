using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Mine.StarterKit.EntityFramework.SqlServer;

namespace Mine.StarterKit.EntityFramework.SqlServer
{
    public static class IServiceCollectionExtensions
    {
        public static DbContextOptionsBuilder UseAzureSql<TDbContext>(this DbContextOptionsBuilder dbContextOptionsBuilder, string connectionString) where TDbContext : DbContext
        {
            return dbContextOptionsBuilder
                .UseAzureSql(connectionString, x => x
                    .MigrationsAssembly(typeof(TDbContext).Assembly.FullName))
                    .ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }
    }
}
