namespace CatAttack.Api.Models;

/// <summary>
/// A single move in a battle, made by the cat or by the opponent.
/// Together these rows form the battle log. They are also used to work out
/// which skills are still on cooldown and which effects are still active.
/// </summary>
public class BattleAction
{
    public int Id { get; set; }

    public int BattleId { get; set; }

    public Battle Battle { get; set; } = null!;

    public int SkillId { get; set; }

    public Skill Skill { get; set; } = null!;

    public int TurnNumber { get; set; }

    public ActorType ActorType { get; set; }

    public int Damage { get; set; }

    public int Healing { get; set; }

    public int EnergyUsed { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
