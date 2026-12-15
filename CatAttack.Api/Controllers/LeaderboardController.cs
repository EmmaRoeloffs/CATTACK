using CatAttack.Api.Data;
using CatAttack.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatAttack.Api.Controllers;

/// <summary>Returns the four highest-ranked players for the public start screen.</summary>
[ApiController]
[Route("api/[controller]")]
public class LeaderboardController(CatAttackDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<LeaderboardEntry[]> Get(CancellationToken cancellationToken) =>
        await db.PlayerStats
            .OrderByDescending(player => player.Wins)
            .ThenByDescending(player => player.Experience)
            .ThenBy(player => player.UserId)
            .Take(4)
            .Select(player => new LeaderboardEntry(player.Username, player.Wins, player.Losses, player.Experience))
            .ToArrayAsync(cancellationToken);
}
