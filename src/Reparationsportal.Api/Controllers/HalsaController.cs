using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reparationsportal.Infrastructure.Data;

namespace Reparationsportal.Api.Controllers;

/// <summary>Visar att API:t är uppe och når databasen. Används av frontend och vid driftsättning.</summary>
[ApiController]
[Route("api/halsa")]
public class HalsaController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<HalsaDto>> Get(CancellationToken ct)
    {
        var databasOk = await db.Database.CanConnectAsync(ct);
        return Ok(new HalsaDto(databasOk ? "ok" : "databas saknas"));
    }
}

public record HalsaDto(string Status);
