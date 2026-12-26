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
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<CatTypeSkill> CatTypeSkills => Set<CatTypeSkill>();
    public DbSet<Opponent> Opponents => Set<Opponent>();
    public DbSet<OpponentSkill> OpponentSkills => Set<OpponentSkill>();
    public DbSet<Battle> Battles => Set<Battle>();
    public DbSet<BattleAction> BattleActions => Set<BattleAction>();
    public DbSet<PlayerStat> PlayerStats => Set<PlayerStat>();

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
            user.HasOne<CatType>().WithMany().HasForeignKey(u => u.StarterCatTypeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CatType>(catType =>
        {
            catType.Property(t => t.Name).HasMaxLength(64);
            catType.Property(t => t.Description).HasMaxLength(500);
            catType.Property(t => t.ImagePath).HasMaxLength(255);
            catType.HasData(StarterCatSeeder.CatTypes);
        });

        modelBuilder.Entity<Cat>(cat =>
        {
            cat.Property(c => c.Name).HasMaxLength(32);
            // Deleting a user removes their cats. A cat type in use cannot be deleted.
            cat.HasOne(c => c.User).WithMany(u => u.Cats).OnDelete(DeleteBehavior.Cascade);
            cat.HasOne(c => c.CatType).WithMany().OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Skill>(skill =>
        {
            skill.Property(s => s.Name).HasMaxLength(64);
            skill.Property(s => s.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<CatTypeSkill>(catTypeSkill =>
        {
            catTypeSkill.HasKey(cs => new { cs.CatTypeId, cs.SkillId });
            catTypeSkill.HasOne(cs => cs.CatType).WithMany(t => t.Skills).OnDelete(DeleteBehavior.Cascade);
            catTypeSkill.HasOne(cs => cs.Skill).WithMany().OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Opponent>(opponent =>
        {
            opponent.Property(o => o.Name).HasMaxLength(64);
            opponent.Property(o => o.Description).HasMaxLength(500);
            opponent.Property(o => o.ImagePath).HasMaxLength(255);
            opponent.HasIndex(o => o.Stage).IsUnique();
        });

        modelBuilder.Entity<OpponentSkill>(opponentSkill =>
        {
            opponentSkill.HasKey(os => new { os.OpponentId, os.Position });
            opponentSkill.HasOne(os => os.Opponent).WithMany(o => o.Skills).OnDelete(DeleteBehavior.Cascade);
            opponentSkill.HasOne(os => os.Skill).WithMany().OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Battle>(battle =>
        {
            // Battles belong to the cat, so they go when the cat goes. Opponents in use cannot be deleted.
            battle.HasOne(b => b.Cat).WithMany().OnDelete(DeleteBehavior.Cascade);
            battle.HasOne(b => b.Opponent).WithMany().OnDelete(DeleteBehavior.Restrict);
            battle.HasIndex(b => new { b.CatId, b.Status });
        });

        modelBuilder.Entity<BattleAction>(action =>
        {
            action.HasOne(a => a.Battle).WithMany(b => b.Actions).OnDelete(DeleteBehavior.Cascade);
            action.HasOne(a => a.Skill).WithMany().OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PlayerStat>(stats =>
        {
            stats.HasNoKey();
            stats.ToView("PlayerStats");
            stats.Property(s => s.Username).HasMaxLength(32);
        });
    }
}
