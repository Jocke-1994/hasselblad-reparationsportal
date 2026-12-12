namespace Reparationsportal.Application.Matvarden;

/// <summary>Ett ärende som har både Mottagen och Offert skickad i historiken (M-1).</summary>
public record MottagenTillOffert(DateTimeOffset Mottagen, DateTimeOffset OffertSkickad);

/// <summary>En skickad offert och när den besvarades, om den har besvarats (M-2).</summary>
public record OffertTider(DateTimeOffset Skickad, DateTimeOffset? Besvarad);

/// <summary>M-1: median i arbetsdagar från Mottagen till Offert skickad. Null när inget ärende har kommit så långt.</summary>
public record M1(int Antal, double? MedianArbetsdagar, int MalArbetsdagar);

/// <summary>M-2: andel offerter som besvaras inom 48 timmar, av dem som har kunnat besvaras i tid.</summary>
public record M2(int Raknade, int InomTid, double? Andel, double Mal);

public record MatvardeRapport(M1 M1, M2 M2, DateTimeOffset Beraknad);

/// <summary>
/// Räknar fram mätvärdena i 06 ur historiken och offerterna. Rena funktioner utan databas,
/// så att reglerna går att testa med egna tider.
/// </summary>
public static class MatvardeBerakning
{
    public const int MalM1Arbetsdagar = 3;
    public const double MalM2 = 0.8;
    public static readonly TimeSpan Svarstid = TimeSpan.FromHours(48);
    private static readonly TimeZoneInfo Sverige = TimeZoneInfo.FindSystemTimeZoneById("Europe/Stockholm");

    /// <summary>
    /// Arbetsdagar (måndag–fredag) från <paramref name="fran"/> till <paramref name="till"/>, räknat på svenska datum.
    /// Samma dag ger 0, och fredag till måndag ger 1. Helgdagar räknas inte bort: det kräver en kalender, och felet är litet.
    /// </summary>
    public static int Arbetsdagar(DateTimeOffset fran, DateTimeOffset till)
    {
        var start = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(fran, Sverige).DateTime);
        var slut = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(till, Sverige).DateTime);
        var dagar = 0;
        for (var d = start.AddDays(1); d <= slut; d = d.AddDays(1))
        {
            if (d.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)) dagar++;
        }
        return dagar;
    }

    public static M1 RaknaM1(IReadOnlyCollection<MottagenTillOffert> arenden)
    {
        var dagar = arenden.Select(a => Arbetsdagar(a.Mottagen, a.OffertSkickad)).Order().ToList();
        return new M1(dagar.Count, Median(dagar), MalM1Arbetsdagar);
    }

    /// <summary>
    /// Räknar offerter som är besvarade, eller som skickades för mer än 48 timmar sedan. En obesvarad offert
    /// som är yngre än så kan fortfarande hinna, så den räknas inte än. En obesvarad som är äldre räknas som för sen.
    /// </summary>
    public static M2 RaknaM2(IReadOnlyCollection<OffertTider> offerter, DateTimeOffset nu)
    {
        var raknade = offerter.Where(o => o.Besvarad is not null || nu - o.Skickad > Svarstid).ToList();
        var inomTid = raknade.Count(o => o.Besvarad is { } b && b - o.Skickad <= Svarstid);
        return new M2(raknade.Count, inomTid, raknade.Count == 0 ? null : (double)inomTid / raknade.Count, MalM2);
    }

    private static double? Median(List<int> sorterade) => sorterade.Count switch
    {
        0 => null,
        var n when n % 2 == 1 => sorterade[n / 2],
        var n => (sorterade[n / 2 - 1] + sorterade[n / 2]) / 2.0,
    };
}

public interface IMatvardeLager
{
    Task<List<MottagenTillOffert>> HamtaMottagenTillOffertAsync();
    Task<List<OffertTider>> HamtaOfferterAsync();
}

/// <summary>M-1 och M-2 för koordinatorn, över alla verkstäder.</summary>
public class MatvardeTjanst(IMatvardeLager lager, TimeProvider tid)
{
    public async Task<MatvardeRapport> RaknaAsync()
    {
        var nu = tid.GetUtcNow();
        return new MatvardeRapport(
            MatvardeBerakning.RaknaM1(await lager.HamtaMottagenTillOffertAsync()),
            MatvardeBerakning.RaknaM2(await lager.HamtaOfferterAsync(), nu),
            nu);
    }
}
