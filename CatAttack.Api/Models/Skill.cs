namespace CatAttack.Api.Models;

/// <summary>
/// A move that cats and opponents can use in battle. This is reference data.
/// The basic attack and defend are skills too, with an energy cost of 0.
/// Accuracy is the hit chance in percent (0 to 100).
/// Cooldown and EffectDuration are counted in turns.
/// </summary>
public class Skill
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int Damage { get; set; }

    public int EnergyCost { get; set; }

    public int Cooldown { get; set; }

    public int Accuracy { get; set; } = 100;

    public EffectType EffectType { get; set; }

    public int EffectValue { get; set; }

    public int EffectDuration { get; set; }
}
