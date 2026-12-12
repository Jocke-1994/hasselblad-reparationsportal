using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reparationsportal.Application.Matvarden;
using Reparationsportal.Domain;

namespace Reparationsportal.Api.Controllers;

/// <summary>Mätvärdena M-1 och M-2 i 06, räknade ur databasen. Bara koordinatorn, eftersom de gäller alla verkstäder.</summary>
[ApiController]
[Route("api/matvarden")]
[Authorize(Roles = Roller.Koordinator)]
public class MatvardenController(MatvardeTjanst matvarden) : ControllerBase
{
    [HttpGet]
    public async Task<MatvardeRapport> Hamta() => await matvarden.RaknaAsync();
}
