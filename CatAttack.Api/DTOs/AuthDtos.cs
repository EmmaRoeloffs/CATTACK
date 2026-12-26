using System.ComponentModel.DataAnnotations;

namespace CatAttack.Api.DTOs;

/*
 * Request and response shapes for registration, login and the current user.
 * Validation attributes run automatically through [ApiController] and return 400 on failure.
 * Length limits match the column sizes in CatAttackDbContext.
 */

public record RegisterRequest(
    [Required, StringLength(32, MinimumLength = 3), RegularExpression("^[A-Za-z0-9_]+$", ErrorMessage = "Username may only contain letters, digits and underscores.")]
    string Username,
    [Required, StringLength(128, MinimumLength = 8)] string Password,
    [Required, EmailAddress, StringLength(255)] string Email);

// Username also accepts an email address; preserve the existing request field for clients.
public record LoginRequest([Required, StringLength(255)] string Username, [Required, StringLength(128)] string Password);

public record UserResponse(int Id, string Username, int Coins, bool NeedsStarter);

public record AuthResponse(string Token, UserResponse User);
