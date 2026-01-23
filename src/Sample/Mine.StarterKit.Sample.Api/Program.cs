using Mine.StarterKit.Sample.Infrastructure.Context;

namespace Mine.StarterKit.Sample.Api
{
    public partial class Program
    {
        private static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Configuration
                .AddEnvironmentVariables();

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();

            builder.Services.AddStarterKitContracts();

            var connectionString = builder.Configuration.GetConnectionString("SampleContext") 
                ?? throw new InvalidOperationException("Impossible de lire la connectionString");

            builder.Services.AddEntityFramework<SampleContext>(opt => opt.UseAzureSql<SampleContext>(connectionString: connectionString));

            builder.Services
                .AddHealthChecks()
                .AddDbContextCheck<SampleContext>();

            var app = builder.Build();

            app.Services.SetupDatabase<SampleContext>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.MapHealthChecks("/health");

            app.Run();
        }
    }
}
