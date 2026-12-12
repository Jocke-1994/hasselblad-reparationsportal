using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.UnitTests;

/// <summary>US-2.2: koordinatorn väljer verkstad innan kunden skickar kameran.</summary>
public class ValjVerkstadTester
{
    private static readonly Guid Goteborg = Guid.NewGuid();
    private static readonly Guid Partner = Guid.NewGuid();
    private static readonly DateTimeOffset Nu = new(2026, 12, 12, 9, 0, 0, TimeSpan.Zero);

    private static Arende NyttArende() =>
        Arende.Anmal(Guid.NewGuid(), 7, "X2D 100C", "XX-000123", "Slutaren fastnar.", false, null, Nu, new DateOnly(2026, 12, 12));

    [Fact]
    public void Vald_verkstad_sparas_och_statusen_ar_kvar_Anmald()
    {
        var a = NyttArende();

        a.ValjVerkstad(Partner);

        Assert.Equal(Partner, a.VerkstadId);
        Assert.Equal(ArendeStatus.Anmald, a.Status);
        Assert.Single(a.Historik); // ingen ny status, alltså ingen ny rad
    }

    [Fact]
    public void Verkstaden_kan_bytas_innan_kameran_ar_mottagen()
    {
        var a = NyttArende();
        a.ValjVerkstad(Goteborg);

        a.ValjVerkstad(Partner);

        Assert.Equal(Partner, a.VerkstadId);
    }

    [Fact]
    public void Verkstaden_kan_inte_bytas_efter_mottagen()
    {
        var a = NyttArende();
        a.ValjVerkstad(Goteborg);
        a.MarkeraMottagen(Guid.NewGuid(), Nu.AddDays(2));

        Assert.Throws<StatusFel>(() => a.ValjVerkstad(Partner));
        Assert.Equal(Goteborg, a.VerkstadId);
    }
}
