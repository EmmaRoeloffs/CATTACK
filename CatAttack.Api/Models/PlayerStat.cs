namespace CatAttack.Api.Models;

/// <summary>Totals from a player's completed battles across all of their cats.</summary>
public class PlayerStat
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public long Wins { get; set; }
    public long Losses { get; set; }
    public long Experience { get; set; }
}
