namespace Reparationsportal.Domain;

/// <summary>De tre rollerna från 01 Företaget. Namnen används i token och i [Authorize].</summary>
public static class Roller
{
    public const string Kund = "Kund";
    public const string Tekniker = "Tekniker";
    public const string Koordinator = "Koordinator";

    public static readonly string[] Alla = [Kund, Tekniker, Koordinator];
}
