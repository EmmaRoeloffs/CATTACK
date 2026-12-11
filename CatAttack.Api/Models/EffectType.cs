namespace CatAttack.Api.Models;

/// <summary>
/// The temporary effect a skill applies on top of its damage.
/// Heal is instant. The others last for the skill's EffectDuration in turns.
/// </summary>
public enum EffectType
{
    None,
    Heal,
    Poison,
    Stun,
    AttackBoost,
    DefenseBoost,
}
