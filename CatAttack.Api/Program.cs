using CatAttack.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Connection string comes from configuration only (env var ConnectionStrings__Default or user-secrets); never hardcode it.
var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<CatAttackDbContext>(options => options.UseMySql(
    string.IsNullOrWhiteSpace(connectionString)
        ? throw new InvalidOperationException("ConnectionStrings:Default is not configured.")
        : connectionString,
    // Keep in sync with the mariadb image tag in docker-compose*.yml. Fixed (not AutoDetect) so startup needs no DB.
    new MariaDbServerVersion(new Version(11, 8))));

// Allowed origins come from configuration (Cors:AllowedOrigins); none are allowed unless configured.
var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();
app.UseAuthorization();

app.MapControllers();

app.Run();
