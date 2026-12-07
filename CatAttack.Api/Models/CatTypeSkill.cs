namespace CatAttack.Api.Models;

/// <summary>
/// Links a skill to a cat type. A cat can use every skill of its type
/// once its level is at least UnlockLevel.
/// </summary>
public class CatTypeSkill
{
    public int CatTypeId { get; set; }

    public CatType CatType { get; set; } = null!;

    public int SkillId { get; set; }

    public Skill Skill { get; set; } = null!;

    public int UnlockLevel { get; set; } = 1;
}
