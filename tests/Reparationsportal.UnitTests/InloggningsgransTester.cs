using Reparationsportal.Application.Auth;

namespace Reparationsportal.UnitTests;

/// <summary>MB-5: spärren efter fem misslyckade inloggningar inom 15 minuter.</summary>
public class InloggningsgransTester
{
    private sealed class Klocka : TimeProvider
    {
        public DateTimeOffset Nu { get; set; } = new(2026, 12, 12, 9, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Nu;
    }

    private readonly Klocka _klocka = new();
    private readonly Inloggningsgrans _grans;

    public InloggningsgransTester() => _grans = new Inloggningsgrans(_klocka);

    private void Misslyckas(int ganger, string epost = "elin@exempel.se", TimeSpan? mellan = null)
    {
        for (var i = 0; i < ganger; i++)
        {
            _grans.Misslyckad(epost);
            _klocka.Nu += mellan ?? TimeSpan.FromSeconds(10);
        }
    }

    [Fact]
    public void Fyra_misslyckade_spärrar_inte()
    {
        Misslyckas(4);
        Assert.Null(_grans.Sparrad("elin@exempel.se"));
    }

    [Fact]
    public void Fem_misslyckade_sparrar_tills_den_forsta_ar_15_minuter_gammal()
    {
        var forsta = _klocka.Nu;
        Misslyckas(5);

        Assert.NotNull(_grans.Sparrad("elin@exempel.se"));
        _klocka.Nu = forsta + Inloggningsgrans.Fonster - TimeSpan.FromSeconds(1);
        Assert.Equal(TimeSpan.FromSeconds(1), _grans.Sparrad("elin@exempel.se"));
        _klocka.Nu = forsta + Inloggningsgrans.Fonster;
        Assert.Null(_grans.Sparrad("elin@exempel.se"));
    }

    [Fact]
    public void Misslyckade_som_ar_utspridda_over_mer_an_15_minuter_sparrar_inte()
    {
        Misslyckas(5, mellan: TimeSpan.FromMinutes(4));
        Assert.Null(_grans.Sparrad("elin@exempel.se"));
    }

    [Fact]
    public void Lyckad_inloggning_nollstaller_rakningen()
    {
        Misslyckas(4);
        _grans.Lyckad("elin@exempel.se");
        Misslyckas(4);
        Assert.Null(_grans.Sparrad("elin@exempel.se"));
    }

    [Fact]
    public void Raknas_per_epost_utan_hansyn_till_stora_bokstaver()
    {
        Misslyckas(3, "elin@exempel.se");
        Misslyckas(2, " ELIN@exempel.se ");

        Assert.NotNull(_grans.Sparrad("Elin@Exempel.se"));
        Assert.Null(_grans.Sparrad("kalle@exempel.se"));
    }
}
