using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using System.Data.Common;

namespace Mine.StarterKit.Tests
{
    public class TestWebApplicationFactory<TProgram, TApplicationDbContext> : WebApplicationFactory<TProgram> 
        where TProgram : class
        where TApplicationDbContext : DbContext
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                var dbContextDescriptor = services.SingleOrDefault(
                    d => d.ServiceType ==
                        typeof(DbContextOptions<TApplicationDbContext>));

                if(dbContextDescriptor is not null)
                    services.Remove(dbContextDescriptor);

                var dbConnectionDescriptor = services.SingleOrDefault(
                    d => d.ServiceType.IsAssignableFrom(typeof(IDbContextOptionsConfiguration<TApplicationDbContext>)));
                
                if(dbConnectionDescriptor is not null)
                    services.Remove(dbConnectionDescriptor);

                services.AddSingleton<DbConnection>(container =>
                {
                    var connection = new SqliteConnection("DataSource=:memory:");
                    connection.Open();

                    return connection;
                });

                services.AddDbContext<TApplicationDbContext>((container, options) =>
                {
                    var connection = container.GetRequiredService<DbConnection>();
                    options.UseSqlite(connection, 
                        x => x.MigrationsAssembly(typeof(TApplicationDbContext).Assembly.FullName));
                    options.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
                });
            });

            builder.UseEnvironment("Test");
        }
    }
}
