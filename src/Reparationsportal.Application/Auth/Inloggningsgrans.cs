using System.Collections.Concurrent;

namespace Reparationsportal.Application.Auth;

/// <summary>
/// MB-5: högst fem misslyckade inloggningar per e-post inom 15 minuter. Den sjätte nekas, även med
/// rätt lösenord, tills den äldsta misslyckade inloggningen är 15 minuter gammal.
/// Räknas per e-post och inte per konto, så att en e-post som inte finns spärras på samma sätt
/// och svaren inte avslöjar vilka konton som finns.
/// Hålls i minnet: en omstart nollställer räkningen, vilket räcker med en instans av API:t.
/// </summary>
public class Inloggningsgrans(TimeProvider tid)
{
    public const int MaxForsok = 5;
    public static readonly TimeSpan Fonster = TimeSpan.FromMinutes(15);

    private const int MaxEposter = 10_000;
    private readonly ConcurrentDictionary<string, List<DateTimeOffset>> _misslyckade = new();

    /// <summary>Hur länge e-posten är spärrad, eller null om ett nytt försök får göras.</summary>
    public TimeSpan? Sparrad(string epost)
    {
        if (!_misslyckade.TryGetValue(Nyckel(epost), out var tider)) return null;
        var nu = tid.GetUtcNow();
        lock (tider)
        {
            tider.RemoveAll(t => nu - t >= Fonster);
            return tider.Count >= MaxForsok ? tider[0] + Fonster - nu : null;
        }
    }

    public void Misslyckad(string epost)
    {
        var nu = tid.GetUtcNow();
        if (_misslyckade.Count >= MaxEposter) Rensa(nu);
        var tider = _misslyckade.GetOrAdd(Nyckel(epost), _ => []);
        lock (tider)
        {
            tider.RemoveAll(t => nu - t >= Fonster);
            tider.Add(nu);
        }
    }

    /// <summary>En lyckad inloggning nollställer räkningen för e-posten.</summary>
    public void Lyckad(string epost) => _misslyckade.TryRemove(Nyckel(epost), out _);

    /// <summary>Tar bort e-poster utan försök de senaste 15 minuterna, så att minnet inte växer utan gräns.</summary>
    private void Rensa(DateTimeOffset nu)
    {
        foreach (var (nyckel, tider) in _misslyckade)
        {
            bool gamla;
            lock (tider) gamla = tider.All(t => nu - t >= Fonster);
            if (gamla) _misslyckade.TryRemove(nyckel, out _);
        }
    }

    private static string Nyckel(string epost) => epost.Trim().ToUpperInvariant();
}
