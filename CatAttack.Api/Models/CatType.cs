namespace CatAttack.Api.Models;

/// <summary>
/// A kind of cat, such as one of the three Starter Cats. This is reference data.
/// It holds the base stats a new cat starts with. Starter types can be picked after
/// the first login, the others are unlocked later.
/// </summary>
public class CatType
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public Rarity Rarity { get; set; }

    public bool IsStarter { get; set; }

    public int BaseHealth { get; set; }

    public int BaseAttack { get; set; }

    public int BaseDefense { get; set; }

    public int BaseSpeed { get; set; }

    public int BaseEnergy { get; set; }

    public string ImagePath { get; set; } = string.Empty;

    public List<CatTypeSkill> Skills { get; set; } = [];
}
