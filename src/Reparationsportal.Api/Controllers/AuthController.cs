using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reparationsportal.Api.Dtos;
using Reparationsportal.Application.Auth;
using Reparationsportal.Domain;

namespace Reparationsportal.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthTjanst auth) : ControllerBase
{
    /// <summary>US-4.1: loggar in och ger en token med rollen.</summary>
    [HttpPost("logga-in")]
    [AllowAnonymous]
    public async Task<ActionResult<InloggningDto>> LoggaIn(LoggaInDto dto)
    {
        Inloggning? inloggning;
        try
        {
            inloggning = await auth.LoggaInAsync(dto.Epost, dto.Losenord);
        }
        catch (ForMangaForsok fel)
        {
            // MB-5: samma svar för konton som finns och e-poster som inte finns.
            var minuter = (int)Math.Ceiling(fel.Vanta.TotalMinutes);
            Response.Headers.RetryAfter = ((int)Math.Ceiling(fel.Vanta.TotalSeconds)).ToString();
            return Problem(title: $"För många misslyckade försök. Vänta {minuter} min och försök igen.",
                statusCode: StatusCodes.Status429TooManyRequests);
        }
        if (inloggning is null)
        {
            // Samma svar för okänd e-post och fel lösenord.
            return Problem(title: "Fel e-post eller lösenord.", statusCode: StatusCodes.Status401Unauthorized);
        }
        return new InloggningDto(inloggning.Token, inloggning.GiltigTill, inloggning.Namn, inloggning.Roll);
    }

    /// <summary>US-4.2: skapar ett kundkonto och loggar in direkt (201).</summary>
    [HttpPost("registrera")]
    [AllowAnonymous]
    public async Task<ActionResult<InloggningDto>> Registrera(SkapaKontoDto dto)
    {
        try
        {
            var inloggning = await auth.SkapaKundkontoAsync(dto.Namn, dto.Epost, dto.Losenord);
            return StatusCode(StatusCodes.Status201Created,
                new InloggningDto(inloggning.Token, inloggning.GiltigTill, inloggning.Namn, inloggning.Roll));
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

    /// <summary>Vem är inloggad? Frontend använder den för att kontrollera att token fortfarande gäller.</summary>
    [HttpGet("jag")]
    [Authorize]
    public ActionResult<AnvandareDto> Jag() =>
        new AnvandareDto(User.FindFirst("name")?.Value ?? "", User.FindFirst("role")?.Value ?? "");
}
