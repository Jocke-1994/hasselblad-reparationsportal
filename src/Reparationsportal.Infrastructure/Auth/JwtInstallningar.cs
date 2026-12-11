namespace Reparationsportal.Infrastructure.Auth;

/// <summary>Inställningarna under "Jwt". Nyckeln kommer från user-secrets eller en miljövariabel, aldrig från repot.</summary>
public class JwtInstallningar
{
    public const string Sektion = "Jwt";

    public string Utfardare { get; set; } = "reparationsportal";
    public string Mottagare { get; set; } = "reparationsportal";
    public string Nyckel { get; set; } = string.Empty;
    public int MinuterGiltig { get; set; } = 60;
}
