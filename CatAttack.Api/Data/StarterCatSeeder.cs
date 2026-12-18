using CatAttack.Api.Models;

namespace CatAttack.Api.Data;

/// <summary>Defines the starter cats installed by the database migrations.</summary>
internal static class StarterCatSeeder
{
    public static CatType[] CatTypes { get; } =
    [
        Starter(1001, "Robin Cathood", "A cat that knows the difference between right and wrong. It stands up for the less fortunate.", "Robin-cat-hero.png"),
        Starter(1002, "Shotleg Leo", "Shotleg claims he uses the pan for extra protection, but in reality it's to hide his bald spot.", "Shotleg-Cat_Hero.png"),
        Starter(1003, "Purrtein Max", "Look out! Here he comes.", "Purrtein_Cat_Hero.png"),
    ];

    private static CatType Starter(int id, string name, string description, string sprite) => new()
    {
        Id = id,
        Name = name,
        Description = description,
        Rarity = Rarity.Common,
        IsStarter = true,
        BaseHealth = 100,
        BaseAttack = 12,
        BaseDefense = 8,
        BaseSpeed = 10,
        BaseEnergy = 30,
        ImagePath = $"Heros/{name}/{sprite}",
    };
}
