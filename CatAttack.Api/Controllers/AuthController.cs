using CatAttack.Api.Data;
using CatAttack.Api.DTOs;
using CatAttack.Api.Models;
using CatAttack.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;

namespace CatAttack.Api.Controllers;

/*
 * Account endpoints.
 * POST /api/auth/register creates a user and returns a JWT.
 * POST /api/auth/login checks username or email and password and returns a JWT.
 * GET  /api/auth/me returns the user that the bearer token belongs to.
 * Passwords are stored only as hashes from ASP.NET Core's PasswordHasher (PBKDF2).
 */
[ApiController]
[Route("api/[controller]")]
public class AuthController(CatAttackDbContext db, IPasswordHasher<User> passwordHasher, TokenService tokenService)
    : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Username == request.Username || u.Email == email, cancellationToken))
        {
            return Conflict(new ProblemDetails { Title = "Username or email is already in use." });
        }

        var user = new User { Username = request.Username, Email = email };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // The unique indexes also protect two simultaneous registrations.
            if (await db.Users.AnyAsync(u => u.Username == request.Username || u.Email == email, cancellationToken))
                return Conflict(new ProblemDetails { Title = "Username or email is already in use." });
            throw;
        }

        return CreatedAtAction(nameof(Me), ToAuthResponse(user));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var identifier = request.Username.Trim();
        var email = identifier.ToLowerInvariant();
        var user = identifier.Contains('@')
            ? await db.Users.SingleOrDefaultAsync(u => u.Email == email, cancellationToken)
            : await db.Users.SingleOrDefaultAsync(u => u.Username == identifier, cancellationToken);
        var result = user is null
            ? PasswordVerificationResult.Failed
            : passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

        // Same answer for an unknown user and a wrong password, so login does not reveal which usernames exist.
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new ProblemDetails { Title = "Invalid username or password." });
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user!.PasswordHash = passwordHasher.HashPassword(user, request.Password);
            user.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(cancellationToken);
        }

        return Ok(ToAuthResponse(user!));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserResponse>> Me(CancellationToken cancellationToken)
    {
        var userId = int.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);
        var user = await db.Users.FindAsync([userId], cancellationToken);

        // A valid token can outlive its account, for example after the user is deleted.
        return user is null ? Unauthorized() : Ok(ToUserResponse(user));
    }

    private AuthResponse ToAuthResponse(User user) => new(tokenService.CreateToken(user), ToUserResponse(user));

    private static UserResponse ToUserResponse(User user) =>
        new(user.Id, user.Username, user.Coins, user.StarterCatTypeId is null);
}
