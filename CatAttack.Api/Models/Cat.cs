namespace CatAttack.Api.Models;

/// <summary>
/// A cat owned by a player. Its stats are copied from its CatType when it is created
/// and grow when the player spends skill points after a level-up.
/// The skills it can use come from its CatType and depend on its level.
/// </summary>
public class Cat
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int CatTypeId { get; set; }

    public CatType CatType { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    public int Level { get; set; } = 1;

    public int Xp { get; set; }

    public int SkillPoints { get; set; }

    public int Health { get; set; }

    public int Attack { get; set; }

    public int Defense { get; set; }

    public int Speed { get; set; }

    public int MaxEnergy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
