namespace CatAttack.Api.Models;

/// <summary>
/// A player account. Holds the login data and the coins the player has earned.
/// A user owns one or more cats, which take part in battles.
/// </summary>
public class User
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public int Coins { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<Cat> Cats { get; set; } = [];
}
