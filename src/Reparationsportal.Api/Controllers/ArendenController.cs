using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reparationsportal.Api.Dtos;
using Reparationsportal.Application.Arenden;
using Reparationsportal.Domain;

namespace Reparationsportal.Api.Controllers;

[ApiController]
[Route("api/arenden")]
public class ArendenController(ArendeTjanst arenden) : ControllerBase
{
    /// <summary>US-1.1: kunden anmäler en kamera. Svarar med ärendenumret och adressen dit kameran ska.</summary>
    [HttpPost]
    [Authorize(Roles = Roller.Kund)]
    public async Task<ActionResult<AnmaltArendeDto>> Anmal(NyAnmalanDto dto)
    {
        // Kunden tas ur token, aldrig ur formuläret, så att ingen kan anmäla i någon annans namn.
        var kundId = Guid.Parse(User.FindFirst("sub")!.Value);
        try
        {
            var a = await arenden.AnmalAsync(kundId,
                new NyAnmalan(dto.Modell, dto.Serienummer, dto.Felbeskrivning, dto.Garanti, dto.Inkopsdatum));
            // GET /api/arenden/{id} byggs i US-1.3.
            return Created($"/api/arenden/{a.Id}",
                new AnmaltArendeDto(a.Id, a.Arendenummer, a.Status.ToString(), a.VerkstadNamn, a.VerkstadAdress));
        }
        catch (RegelFel fel)
        {
            // Samma format som när [Required] slår till, så att frontend visar felet vid fältet.
            ModelState.AddModelError(fel.Falt, fel.Message);
            return ValidationProblem(ModelState);
        }
    }
}
