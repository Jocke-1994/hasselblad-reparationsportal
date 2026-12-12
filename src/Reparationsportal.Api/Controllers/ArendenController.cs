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

    /// <summary>
    /// Ett ärende. Kunden får sin vy (US-1.3), tekniker och koordinator personalens vy med kund och verkstad (US-2.3).
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Hamta(Guid id)
    {
        if (!User.IsInRole(Roller.Kund))
        {
            if (Synlighet() is not { } synlighet) return Forbid();
            var p = await arenden.PersonalensAsync(id, synlighet);
            return p is null ? ArendetFinnsInte() : Ok(TillDto(p));
        }

        var a = await arenden.KundensAsync(id, KundId());
        // 404 även när ärendet finns men är någon annans, så att ingen kan pröva sig fram till andras ärenden (MB-1).
        return a is null ? ArendetFinnsInte() : Ok(TillDto(a));
    }

    /// <summary>US-2.3: kameran har kommit fram. Teknikern på verkstaden, eller koordinatorn som reserv (A-1).</summary>
    [HttpPost("{id:guid}/mottagen")]
    [Authorize(Roles = $"{Roller.Tekniker},{Roller.Koordinator}")]
    public async Task<ActionResult<PersonalArendeDto>> MarkeraMottagen(Guid id)
    {
        if (Synlighet() is not { } synlighet) return Forbid();
        try
        {
            var p = await arenden.MarkeraMottagenAsync(id, AnvandarId(), synlighet);
            // En annan verkstads ärende ger 404 och ändras inte (MB-2).
            return p is null ? ArendetFinnsInte() : TillDto(p);
        }
        catch (StatusFel fel)
        {
            return Problem(title: fel.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    /// <summary>
    /// US-3.2: teknikern på verkstaden flyttar ärendet ett steg och skriver en kommentar till kunden.
    /// Koordinatorn ändrar inte status i v1 (06), så bara Tekniker.
    /// </summary>
    [HttpPost("{id:guid}/status")]
    [Authorize(Roles = Roller.Tekniker)]
    public async Task<ActionResult<PersonalArendeDto>> UppdateraStatus(Guid id, NyStatusDto dto)
    {
        if (Synlighet() is not { } synlighet) return Forbid();
        // Bara namnen räknas. Enum.TryParse hade också tagit "6" eller "Avslutad, Mottagen".
        if (!Enum.GetNames<ArendeStatus>().Contains(dto.Status))
        {
            ModelState.AddModelError(nameof(dto.Status), "Okänd status.");
            return ValidationProblem(ModelState);
        }
        try
        {
            var p = await arenden.UppdateraStatusAsync(id, Enum.Parse<ArendeStatus>(dto.Status!), dto.Kommentar, AnvandarId(), synlighet);
            // En annan verkstads ärende ger 404 och ändras inte (MB-2).
            return p is null ? ArendetFinnsInte() : TillDto(p);
        }
        catch (RegelFel fel)
        {
            ModelState.AddModelError(fel.Falt, fel.Message);
            return ValidationProblem(ModelState);
        }
        catch (StatusFel fel)
        {
            return Problem(title: fel.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    /// <summary>
    /// US-1.4: kunden godkänner eller nekar offerten på sitt eget ärende. Bara rollen Kund, så att
    /// en tekniker inte kan godkänna sin egen offert (MB-4).
    /// </summary>
    [HttpPost("{id:guid}/offert/svar")]
    [Authorize(Roles = Roller.Kund)]
    public async Task<ActionResult<KundArendeDto>> SvaraPaOffert(Guid id, OffertSvarDto dto)
    {
        try
        {
            var a = await arenden.SvaraPaOffertAsync(id, KundId(), dto.Godkann!.Value);
            // 404 även för någon annans ärende (MB-1).
            return a is null ? ArendetFinnsInte() : TillDto(a);
        }
        catch (StatusFel fel)
        {
            return Problem(title: fel.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    /// <summary>US-3.3: teknikern på verkstaden skickar felorsak och offert. Ärendet får status Offert skickad.</summary>
    [HttpPost("{id:guid}/offert")]
    [Authorize(Roles = Roller.Tekniker)]
    public async Task<ActionResult<PersonalArendeDto>> SkickaOffert(Guid id, NyOffertDto dto)
    {
        if (Synlighet() is not { } synlighet) return Forbid();
        try
        {
            var p = await arenden.SkickaOffertAsync(id,
                new NyOffert(dto.Felorsak, dto.Atgard, dto.BeloppKr, dto.BeraknadeDagar, dto.Garanti), AnvandarId(), synlighet);
            // En annan verkstads ärende ger 404 och ändras inte (MB-2).
            return p is null ? ArendetFinnsInte() : TillDto(p);
        }
        catch (RegelFel fel)
        {
            ModelState.AddModelError(fel.Falt, fel.Message);
            return ValidationProblem(ModelState);
        }
        catch (StatusFel fel)
        {
            return Problem(title: fel.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    /// <summary>US-2.2: koordinatorn väljer eller byter verkstad, så länge kameran inte har kommit fram.</summary>
    [HttpPut("{id:guid}/verkstad")]
    [Authorize(Roles = Roller.Koordinator)]
    public async Task<ActionResult<PersonalArendeDto>> ValjVerkstad(Guid id, ValjVerkstadDto dto)
    {
        try
        {
            var p = await arenden.ValjVerkstadAsync(id, dto.VerkstadId!.Value);
            return p is null ? ArendetFinnsInte() : TillDto(p);
        }
        catch (RegelFel fel)
        {
            ModelState.AddModelError(fel.Falt, fel.Message);
            return ValidationProblem(ModelState);
        }
        catch (StatusFel fel)
        {
            return Problem(title: fel.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    /// <summary>US-2.2: verkstäderna att välja mellan, Göteborg först.</summary>
    [HttpGet("~/api/verkstader")]
    [Authorize(Roles = Roller.Koordinator)]
    public async Task<IEnumerable<VerkstadDto>> Verkstader() =>
        (await arenden.VerkstaderAsync()).Select(v => new VerkstadDto(v.Id, v.Namn, v.ArPartner));

    /// <summary>
    /// US-2.1: koordinatorns inkorg, anmälda ärenden som väntar på att verkstaden väljs, äldst först.
    /// Ärenden utan verkstad hör inte till någon tekniker, så bara koordinatorn får listan.
    /// </summary>
    [HttpGet("inkorg")]
    [Authorize(Roles = Roller.Koordinator)]
    public async Task<IEnumerable<VerkstadRadDto>> Inkorg()
    {
        var rader = await arenden.InkorgAsync();
        return rader.Select(TillDto);
    }

    /// <summary>
    /// US-3.1: verkstadens pågående ärenden, äldst först. Med <paramref name="nummer"/> blir det i stället
    /// sökningen på ärendenumret från lappen i paketet (US-2.3). Båda visar bara det användaren får se (MB-2).
    /// </summary>
    [HttpGet("~/api/verkstad/arenden")]
    [Authorize(Roles = $"{Roller.Tekniker},{Roller.Koordinator}")]
    public async Task<ActionResult<IEnumerable<VerkstadRadDto>>> Verkstadens([FromQuery] string? nummer)
    {
        if (Synlighet() is not { } synlighet) return Forbid();
        var rader = string.IsNullOrWhiteSpace(nummer)
            ? await arenden.PagaendeAsync(synlighet)
            : await arenden.SokAsync(nummer, synlighet);
        return Ok(rader.Select(TillDto));
    }

    /// <summary>US-1.1: kunden anmäler en kamera. Svarar med ärendenumret. Adressen kommer när koordinatorn valt verkstad.</summary>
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
                new AnmaltArendeDto(a.Id, a.Arendenummer, a.Status.ToString()));
        }
        catch (RegelFel fel)
        {
            // Samma format som när [Required] slår till, så att frontend visar felet vid fältet.
            ModelState.AddModelError(fel.Falt, fel.Message);
            return ValidationProblem(ModelState);
        }
    }

    /// <summary>Användaren tas ur token, aldrig ur formuläret eller adressen, så att ingen kan agera i någon annans namn.</summary>
    private Guid AnvandarId() => Guid.Parse(User.FindFirst("sub")!.Value);

    private Guid KundId() => AnvandarId();

    /// <summary>
    /// Koordinatorn ser alla verkstäder, en tekniker bara sin egen (verkstaden ligger i token, A-8).
    /// Null för en tekniker utan verkstad, så att det blir 403 i stället för att visa allt.
    /// </summary>
    private Synlighet? Synlighet()
    {
        if (User.IsInRole(Roller.Koordinator)) return Application.Arenden.Synlighet.AllaVerkstader;
        if (User.IsInRole(Roller.Tekniker) && Guid.TryParse(User.FindFirst("verkstad")?.Value, out var verkstad))
            return Application.Arenden.Synlighet.Verkstad(verkstad);
        return null;
    }

    private ObjectResult ArendetFinnsInte() =>
        Problem(title: "Ärendet finns inte.", statusCode: StatusCodes.Status404NotFound);

    private static VerkstadRadDto TillDto(VerkstadRad r) =>
        new(r.Id, r.Arendenummer, r.Modell, r.Serienummer, r.Status.ToString(), r.Skapad, r.KundNamn);

    private static PersonalArendeDto TillDto(PersonalArende p) =>
        new(p.Id, p.Arendenummer, p.Modell, p.Serienummer, p.Felbeskrivning, p.Garanti, p.Inkopsdatum,
            p.Status.ToString(), p.Skapad, p.Felorsak, p.KundNamn, p.Verkstad,
            p.Historik.Select(h => new HandelseDto(h.Status.ToString(), h.Kommentar, h.Tid)),
            p.NastaSteg.Select(s => s.ToString()), TillDto(p.Offert));

    private static KundArendeDto TillDto(KundArende a) =>
        new(a.Id, a.Arendenummer, a.Modell, a.Serienummer, a.Felbeskrivning,
            a.Garanti, a.Inkopsdatum, a.Status.ToString(), a.Skapad, a.Felorsak, a.SkickaTill,
            a.Historik.Select(h => new HandelseDto(h.Status.ToString(), h.Kommentar, h.Tid)), TillDto(a.Offert));

    private static OffertDto? TillDto(OffertVy? o) =>
        o is null ? null : new(o.Atgard, o.BeloppKr, o.BeraknadeDagar, o.Garanti, o.Skickad, o.Svar.ToString(), o.Besvarad);
}
