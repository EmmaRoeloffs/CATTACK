using System.Text;
using CatAttack.Api.Data;
using CatAttack.Api.Models;
using CatAttack.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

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

// The JWT signing key comes from configuration only (env var Jwt__Key or user-secrets). HMAC-SHA256 needs at least 32 bytes.
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException("Jwt:Key is not configured or shorter than 32 bytes.");
}

builder.Services.AddSingleton<TokenService>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Keep claim names as issued ("sub"), so User.FindFirst(JwtRegisteredClaimNames.Sub) works.
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        };
    });

// Allowed origins come from configuration (Cors:AllowedOrigins); none are allowed unless configured.
var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

if (args.Contains("--seed-leaderboard", StringComparer.Ordinal))
{
    if (!app.Environment.IsDevelopment())
    {
        throw new InvalidOperationException("The leaderboard seeder is available in Development only.");
    }

    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<CatAttackDbContext>();
    await db.Database.MigrateAsync();
    await LeaderboardSeeder.SeedAsync(db, scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>());
    return;
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    using var scope = app.Services.CreateScope();

    var dbContext = scope.ServiceProvider
        .GetRequiredService<CatAttackDbContext>();

    await dbContext.Database.MigrateAsync();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
