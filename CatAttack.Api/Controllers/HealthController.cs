using CatAttack.Api.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CatAttack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public ActionResult<HealthResponse> Get() => Ok(new HealthResponse("ok"));
}
