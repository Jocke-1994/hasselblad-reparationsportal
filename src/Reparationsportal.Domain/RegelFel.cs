namespace Reparationsportal.Domain;

/// <summary>
/// En regel i domänen är bruten, t.ex. garanti utan inköpsdatum.
/// Falt säger vilket fält felet gäller, så att API:t kan visa felet vid rätt fält.
/// </summary>
public class RegelFel(string falt, string meddelande) : Exception(meddelande)
{
    public string Falt { get; } = falt;
}
