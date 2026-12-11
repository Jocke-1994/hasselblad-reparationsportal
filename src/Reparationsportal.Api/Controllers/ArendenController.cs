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
    /// <summary>US-1.2: den inloggade kundens ärenden, nyaste först.</summary>
    [HttpGet("mina")]
    [Authorize(Roles = Roller.Kund)]
    public async Task<IEnumerable<ArendeRadDto>> Mina()
    {
        // Ingen kund-id i adressen: listan gäller alltid den som är inloggad, så det finns inget att byta ut.
        var rader = await arenden.MinaAsync(KundId());
        return rader.Select(r => new ArendeRadDto(r.Id, r.Arendenummer, r.Modell, r.Serienummer, r.Status.ToString(), r.Skapad));
    }

    /// <summary>US-1.3: ett av kundens ärenden med status, historik och felorsak.</summary>
    /// <remarks>Tekniker och koordinator får sina egna vyer i US-3.1 och US-2.1.</remarks>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = Roller.Kund)]
    public async Task<ActionResult<KundArendeDto>> Hamta(Guid id)
    {
        var a = await arenden.KundensAsync(id, KundId());
        // 404 även när ärendet finns men är någon annans, så att ingen kan pröva sig fram till andras ärenden (MB-1).
        if (a is null) return Problem(title: "Ärendet finns inte.", statusCode: StatusCodes.Status404NotFound);

        return new KundArendeDto(a.Id, a.Arendenummer, a.Modell, a.Serienummer, a.Felbeskrivning,
            a.Garanti, a.Inkopsdatum, a.Status.ToString(), a.Skapad, a.Felorsak, a.SkickaTill,
            a.Historik.Select(h => new HandelseDto(h.Status.ToString(), h.Kommentar, h.Tid)));
    }

    /// <summary>US-1.1: kunden anmäler en kamera. Svarar med ärendenumret och adressen dit kameran ska.</summary>
    [HttpPost]
    [Authorize(Roles = Roller.Kund)]
    public async Task<ActionResult<AnmaltArendeDto>> Anmal(NyAnmalanDto dto)
    {
        try
        {
            var a = await arenden.AnmalAsync(KundId(),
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

    /// <summary>Kunden tas ur token, aldrig ur formuläret eller adressen, så att ingen kan agera i någon annans namn.</summary>
    private Guid KundId() => Guid.Parse(User.FindFirst("sub")!.Value);
}
