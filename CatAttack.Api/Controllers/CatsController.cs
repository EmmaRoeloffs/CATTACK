using CatAttack.Api.Data;
using CatAttack.Api.DTOs;
using CatAttack.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;

namespace CatAttack.Api.Controllers;

/// <summary>Lists the player's cats and awards one starter per account.</summary>
[Authorize]
[ApiController]
[Route("api/cats")]
public class CatsController(CatAttackDbContext db) : ControllerBase
{
    private int PlayerId => int.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);

    [HttpGet]
    public async Task<OwnedCatResponse[]> GetCollection(CancellationToken cancellationToken) =>
        await db.Cats
            .Where(cat => cat.UserId == PlayerId)
            .OrderBy(cat => cat.Id)
            .Select(cat => new OwnedCatResponse(cat.Id, cat.Name, cat.Level, cat.CatType.ImagePath))
            .ToArrayAsync(cancellationToken);

    [HttpGet("starters")]
    public async Task<StarterCatResponse[]> GetStarters(CancellationToken cancellationToken) =>
        await db.CatTypes
            .Where(type => type.IsStarter)
            .OrderBy(type => type.Id)
            .Select(type => new StarterCatResponse(type.Id, type.Name, type.Description, type.ImagePath))
            .ToArrayAsync(cancellationToken);

    [HttpGet("catalog")]
    public async Task<CatCharacterResponse[]> GetCatalog(CancellationToken cancellationToken)
    {
        var playerId = PlayerId;
        var types = await db.CatTypes.AsNoTracking()
            .Where(type => type.ImagePath != "")
            .OrderBy(type => type.Id)
            .ToArrayAsync(cancellationToken);
        var owned = await db.Cats.AsNoTracking()
            .Where(cat => cat.UserId == playerId)
            .OrderByDescending(cat => cat.Level)
            .ThenBy(cat => cat.Id)
            .ToArrayAsync(cancellationToken);
        var ownedByType = owned.ToLookup(cat => cat.CatTypeId);

        // Every owned instance gets a card. Types not owned yet get one locked entry.
        return types.SelectMany(type =>
        {
            var matches = ownedByType[type.Id].ToArray();
            return matches.Length == 0
                ? [ToCatalogEntry(type, null)]
                : matches.Select(cat => ToCatalogEntry(type, cat)).ToArray();
        }).ToArray();
    }

    private static CatCharacterResponse ToCatalogEntry(CatType type, Cat? cat) => new(
        type.Id, cat?.Name ?? type.Name, type.ImagePath, cat?.Level, type.Description,
        new CatStatsResponse(
            cat?.Health ?? type.BaseHealth, cat?.Attack ?? type.BaseAttack,
            cat?.Defense ?? type.BaseDefense, cat?.Speed ?? type.BaseSpeed,
            cat?.MaxEnergy ?? type.BaseEnergy),
        cat?.Id);

    [HttpPost("starter")]
    public async Task<ActionResult<OwnedCatResponse>> ChooseStarter(ChooseStarterRequest request, CancellationToken cancellationToken)
    {
        var type = await db.CatTypes.SingleOrDefaultAsync(
            type => type.Id == request.CatTypeId && type.IsStarter, cancellationToken);
        if (type is null)
        {
            return BadRequest(new ProblemDetails { Title = "Choose one of the starter cats." });
        }

        var playerId = PlayerId;
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        // The conditional update claims the starter slot and locks the player row until the cat is saved.
        var claimed = await db.Users
            .Where(user => user.Id == playerId && user.StarterCatTypeId == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(user => user.StarterCatTypeId, type.Id), cancellationToken);

        if (claimed == 0)
        {
            return Conflict(new ProblemDetails { Title = "A starter cat has already been selected." });
        }

        var cat = new Cat
        {
            UserId = playerId,
            CatTypeId = type.Id,
            Name = type.Name,
            Health = type.BaseHealth,
            Attack = type.BaseAttack,
            Defense = type.BaseDefense,
            Speed = type.BaseSpeed,
            MaxEnergy = type.BaseEnergy,
        };
        db.Cats.Add(cat);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return StatusCode(StatusCodes.Status201Created, new OwnedCatResponse(cat.Id, cat.Name, cat.Level, type.ImagePath));
    }
}
