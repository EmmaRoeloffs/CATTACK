using CatAttack.Api.Data;
using CatAttack.Api.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CatAttack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController(ILogger<HealthController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<HealthResponse>> Get(CancellationToken cancellationToken)
    {
        return Ok(new HealthResponse("ok", await CanReachDatabase(cancellationToken) ? "ok" : "unavailable"));
    }

    private async Task<bool> CanReachDatabase(CancellationToken cancellationToken)
    {
        try
        {
            // Resolved here (not injected) so a missing connection string reports "unavailable" instead of a 500.
            var db = HttpContext.RequestServices.GetRequiredService<CatAttackDbContext>();
            return await db.Database.CanConnectAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Database health check failed");
            return false;
        }
    }
}
