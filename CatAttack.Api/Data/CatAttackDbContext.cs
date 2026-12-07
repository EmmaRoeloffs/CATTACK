using CatAttack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CatAttack.Api.Data;

/*
 * Entity Framework Core database context for Cat Attack.
 * It exposes one DbSet per table and configures what the models cannot express by themselves:
 * composite keys, unique indexes, string lengths and delete behavior.
 * Enums are stored as readable strings instead of numbers.
 */
public class CatAttackDbContext(DbContextOptions<CatAttackDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<CatType> CatTypes => Set<CatType>();
    public DbSet<Cat> Cats => Set<Cat>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<Enum>().HaveConversion<string>().HaveMaxLength(32);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Username).HasMaxLength(32);
            user.Property(u => u.Email).HasMaxLength(255);
            user.Property(u => u.PasswordHash).HasMaxLength(255);
            user.HasIndex(u => u.Username).IsUnique();
            user.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<CatType>(catType =>
        {
            catType.Property(t => t.Name).HasMaxLength(64);
            catType.Property(t => t.Description).HasMaxLength(500);
            catType.Property(t => t.ImagePath).HasMaxLength(255);
        });

        modelBuilder.Entity<Cat>(cat =>
        {
            cat.Property(c => c.Name).HasMaxLength(32);
            // Deleting a user removes their cats. A cat type in use cannot be deleted.
            cat.HasOne(c => c.User).WithMany(u => u.Cats).OnDelete(DeleteBehavior.Cascade);
            cat.HasOne(c => c.CatType).WithMany().OnDelete(DeleteBehavior.Restrict);
        });
    }
}
