namespace Reparationsportal.Domain.Entiteter;

/// <summary>Kundens svar på offerten (US-1.4).</summary>
public enum OffertSvar
{
    Obesvarad,
    Godkand,
    Nekad,
}

/// <summary>
/// Teknikerns offert (US-3.3, UC-3). Ett ärende har högst en. Skapas bara genom <see cref="Arende.SkickaOffert"/>,
/// så att offerten och statusen Offert skickad alltid följs åt.
/// </summary>
public class Offert
{
    public Guid Id { get; internal set; }
    public Guid ArendeId { get; internal set; }

    /// <summary>Vad verkstaden ska göra.</summary>
    public string Atgard { get; internal set; } = string.Empty;

    /// <summary>Hela kronor. 0 kr när garantin gäller eller när kameran inte går att laga och skickas tillbaka.</summary>
    public int BeloppKr { get; internal set; }

    /// <summary>Beräknad tid för reparationen i arbetsdagar, räknat från att kunden godkänner (US-1.5).</summary>
    public int BeraknadeDagar { get; internal set; }

    /// <summary>Teknikerns bedömning att garantin gäller. Kunden har bara sagt att den tror det (Arende.Garanti).</summary>
    public bool Garanti { get; internal set; }

    public DateTimeOffset Skickad { get; internal set; }
    public OffertSvar Svar { get; internal set; }
    public DateTimeOffset? Besvarad { get; internal set; }
}
