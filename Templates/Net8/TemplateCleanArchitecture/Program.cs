using Mine.StarterKit.Extensions;
using Mine.StaterKit.EntityFramework.Extensions;
using $ext_safeprojectname$.Infrastructure.Context;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddStarterKitContracts();

var connectionString = builder.Configuration.GetConnectionString("SampleContext") 
    ?? throw new InvalidOperationException("Impossible de lire la connectionString");

builder.Services.AddEntityFramework<DomainContext>(
    connectionString: connectionString);

builder.Services
                .AddHealthChecks()
                .AddDbContextCheck<DomainContext>();

var app = builder.Build();

 app.Services.SetupDatabase<DomainContext>();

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

public partial class Program { }
