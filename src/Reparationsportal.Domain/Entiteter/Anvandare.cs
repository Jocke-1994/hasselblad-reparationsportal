using Microsoft.AspNetCore.Identity;

namespace Reparationsportal.Domain.Entiteter;

/// <summary>
/// En användare. Identity sköter e-post, lösenordshash och låsning.
/// En tekniker hör alltid till en verkstad (A-8), andra roller har ingen.
/// </summary>
public class Anvandare : IdentityUser<Guid>
{
    public string Namn { get; set; } = string.Empty;
    public Guid? VerkstadId { get; set; }
    public Verkstad? Verkstad { get; set; }
}
