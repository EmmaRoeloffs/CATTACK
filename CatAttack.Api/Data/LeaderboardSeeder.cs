using System.Security.Cryptography;
using CatAttack.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CatAttack.Api.Data;

/// <summary>Creates sample players and battle histories for the development leaderboard.</summary>
public static class LeaderboardSeeder
{
    public static async Task SeedAsync(CatAttackDbContext db, IPasswordHasher<User> passwordHasher)
    {
        var players = new (string Username, int Wins, int Losses, int XpPerWin)[]
        {
            ("tommy_shark", 8, 2, 100),
            ("dean_wonder32", 6, 1, 100),
            ("emmadepemma", 6, 3, 80),
            ("megatronyurp", 3, 1, 100),
        };
        const string catTypeName = "Leaderboard Demo Cat";
        const int demoStage = -1;
        var catType = await db.CatTypes.FirstOrDefaultAsync(type => type.Name == catTypeName)
            ?? new CatType { Name = catTypeName };
        var opponent = await db.Opponents.SingleOrDefaultAsync(entry => entry.Stage == demoStage)
            ?? new Opponent { Name = "Leaderboard Demo Opponent", Stage = demoStage };

        foreach (var (username, wins, losses, xpPerWin) in players)
        {
            var email = $"{username}@leaderboard.example";
            if (await db.Users.AnyAsync(user => user.Username == username || user.Email == email))
            {
                continue;
            }

            var player = new User { Username = username, Email = email };
            player.PasswordHash = passwordHasher.HashPassword(player, Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
            var cat = new Cat { Name = "Demo Cat", User = player, CatType = catType };

            var finishedAt = DateTime.UtcNow;
            for (var index = 0; index < wins + losses; index++)
            {
                var won = index < wins;
                db.Battles.Add(new Battle
                {
                    Cat = cat,
                    Opponent = opponent,
                    Status = won ? BattleStatus.Won : BattleStatus.Lost,
                    XpEarned = won ? xpPerWin : 0,
                    StartedAt = finishedAt.AddMinutes(-1),
                    FinishedAt = finishedAt,
                });
            }
        }

        await db.SaveChangesAsync();
    }
}
