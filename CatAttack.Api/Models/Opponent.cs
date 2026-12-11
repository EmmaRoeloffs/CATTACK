namespace CatAttack.Api.Models;

/// <summary>
/// An enemy or boss in the Battle Arena. This is reference data.
/// Stage is the unique position in the arena. A stage unlocks once the player
/// has won a battle against the opponent of the stage before it.
/// Skills is the opponent's attack pattern, used in order of Position.
/// </summary>
public class Opponent
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public OpponentType OpponentType { get; set; }

    public int Stage { get; set; }

    public int Level { get; set; }

    public int Health { get; set; }

    public int Attack { get; set; }

    public int Defense { get; set; }

    public int Speed { get; set; }

    public int MaxEnergy { get; set; }

    public int XpReward { get; set; }

    public int CoinReward { get; set; }

    public string ImagePath { get; set; } = string.Empty;

    public List<OpponentSkill> Skills { get; set; } = [];
}
