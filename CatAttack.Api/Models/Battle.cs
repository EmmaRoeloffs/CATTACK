namespace CatAttack.Api.Models;

/// <summary>
/// One fight between a player's cat and an opponent.
/// It stores the live state (health, energy and turn) so the API stays in control of the battle.
/// The owner of the battle is the owner of the cat.
/// Active cooldowns and effects are not stored here. They follow from the Actions history.
/// </summary>
public class Battle
{
    public int Id { get; set; }

    public int CatId { get; set; }

    public Cat Cat { get; set; } = null!;

    public int OpponentId { get; set; }

    public Opponent Opponent { get; set; } = null!;

    public BattleStatus Status { get; set; } = BattleStatus.InProgress;

    public int CurrentTurn { get; set; } = 1;

    public int CatHealth { get; set; }

    public int CatEnergy { get; set; }

    public int OpponentHealth { get; set; }

    public int OpponentEnergy { get; set; }

    public int XpEarned { get; set; }

    public int CoinsEarned { get; set; }

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;

    public DateTime? FinishedAt { get; set; }

    public List<BattleAction> Actions { get; set; } = [];
}
