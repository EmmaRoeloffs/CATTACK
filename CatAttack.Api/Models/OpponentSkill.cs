namespace CatAttack.Api.Models;

/// <summary>
/// One step in an opponent's attack pattern.
/// The opponent uses its skills in order of Position and starts over after the last one.
/// The same skill can appear more than once in a pattern.
/// </summary>
public class OpponentSkill
{
    public int OpponentId { get; set; }

    public Opponent Opponent { get; set; } = null!;

    public int Position { get; set; }

    public int SkillId { get; set; }

    public Skill Skill { get; set; } = null!;
}
