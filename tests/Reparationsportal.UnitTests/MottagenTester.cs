using Reparationsportal.Domain;
using Reparationsportal.Domain.Entiteter;

namespace Reparationsportal.UnitTests;

/// <summary>US-2.3: markera mottagen och tolka ärendenumret från lappen.</summary>
public class MottagenTester
{
    private static readonly Guid Tekniker = Guid.NewGuid();
    private static readonly DateTimeOffset Nu = new(2026, 12, 11, 9, 0, 0, TimeSpan.Zero);

    private static Arende NyttArende(bool medVerkstad = true)
    {
        var a = Arende.Anmal(Guid.NewGuid(), 43, "X1D II 50C", "XX-000311", "Startar inte.", false, null,
            Nu.AddDays(-3), new DateOnly(2026, 12, 8));
        // Att välja verkstad hör till US-2.2, som inte är byggd än. Tills dess sätts verkstaden direkt.
        if (medVerkstad) typeof(Arende).GetProperty(nameof(Arende.VerkstadId))!.SetValue(a, (Guid?)Guid.NewGuid());
        return a;
    }

    [Fact]
    public void Anmalt_arende_blir_mottaget_och_hamnar_i_historiken()
    {
        var a = NyttArende();

        a.MarkeraMottagen(Tekniker, Nu);

        Assert.Equal(ArendeStatus.Mottagen, a.Status);
        var senaste = a.Historik[^1];
        Assert.Equal(ArendeStatus.Mottagen, senaste.Status);
        Assert.Equal(Tekniker, senaste.AndradAv);
        Assert.Equal(Nu, senaste.Tid);
    }

    [Fact]
    public void Redan_mottaget_arende_kan_inte_tas_emot_igen()
    {
        var a = NyttArende();
        a.MarkeraMottagen(Tekniker, Nu);

        Assert.Throws<StatusFel>(() => a.MarkeraMottagen(Tekniker, Nu.AddMinutes(1)));
        Assert.Equal(2, a.Historik.Count); // ingen ny rad
    }

    [Fact]
    public void Arende_utan_verkstad_kan_inte_tas_emot()
    {
        var a = NyttArende(medVerkstad: false);

        var fel = Assert.Throws<StatusFel>(() => a.MarkeraMottagen(Tekniker, Nu));
        Assert.Contains("ingen verkstad", fel.Message);
        Assert.Equal(ArendeStatus.Anmald, a.Status);
        Assert.Single(a.Historik);
    }

    [Theory]
    [InlineData("R-2026-0043", 2026, 43)]
    [InlineData("  r-2026-0043 ", 2026, 43)]
    [InlineData("R-2026-43", 2026, 43)]
    public void Ett_avskrivet_nummer_gar_att_tolka(string text, int ar, int lopnummer)
    {
        Assert.True(Arende.TolkaNummer(text, out var a, out var l));
        Assert.Equal((ar, lopnummer), (a, l));
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("2026-0043")]
    [InlineData("R-26-0043")]
    [InlineData("R-2026-")]
    [InlineData("R-2026-0000")]
    [InlineData("X-2026-0043")]
    public void Annat_an_ett_arendenummer_tolkas_inte(string? text)
    {
        Assert.False(Arende.TolkaNummer(text, out _, out _));
    }
}
