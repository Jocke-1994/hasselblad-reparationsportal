using System.ComponentModel.DataAnnotations;

namespace Reparationsportal.Api.Dtos;

/// <summary>US-1.1: det kunden fyller i (A-2). Garantiregeln kontrolleras i domänen, inte här.</summary>
public class NyAnmalanDto
{
    [Required(ErrorMessage = "Ange modell."), MaxLength(50, ErrorMessage = "Högst 50 tecken.")]
    public string Modell { get; init; } = string.Empty;

    [Required(ErrorMessage = "Ange serienummer."), MaxLength(50, ErrorMessage = "Högst 50 tecken.")]
    public string Serienummer { get; init; } = string.Empty;

    [Required(ErrorMessage = "Beskriv felet."), MaxLength(2000, ErrorMessage = "Högst 2000 tecken.")]
    public string Felbeskrivning { get; init; } = string.Empty;

    public bool Garanti { get; init; }

    public DateOnly? Inkopsdatum { get; init; }
}

/// <summary>US-2.2: verkstaden koordinatorn väljer. Nullbar, så att ett tomt val ger 400 i stället för ett tomt id.</summary>
public class ValjVerkstadDto
{
    [Required(ErrorMessage = "Välj en verkstad.")]
    public Guid? VerkstadId { get; init; }
}

/// <summary>US-3.2: ny status och en frivillig kommentar till kunden. Statusen kontrolleras i controllern och domänen.</summary>
public class NyStatusDto
{
    [Required(ErrorMessage = "Välj en status.")]
    public string? Status { get; init; }

    [MaxLength(1000, ErrorMessage = "Högst 1000 tecken.")]
    public string? Kommentar { get; init; }
}

public record VerkstadDto(Guid Id, string Namn, bool ArPartner);

public record ArendeRadDto(Guid Id, string Arendenummer, string Modell, string Serienummer, string Status, DateTimeOffset Skapad);

public record HandelseDto(string Status, string Kommentar, DateTimeOffset Tid);

public record KundArendeDto(
    Guid Id, string Arendenummer, string Modell, string Serienummer, string Felbeskrivning,
    bool Garanti, DateOnly? Inkopsdatum, string Status, DateTimeOffset Skapad,
    string? Felorsak, string? SkickaTill, IEnumerable<HandelseDto> Historik);

public record VerkstadRadDto(Guid Id, string Arendenummer, string Modell, string Serienummer, string Status, DateTimeOffset Skapad, string Kund);

public record PersonalArendeDto(
    Guid Id, string Arendenummer, string Modell, string Serienummer, string Felbeskrivning,
    bool Garanti, DateOnly? Inkopsdatum, string Status, DateTimeOffset Skapad,
    string? Felorsak, string Kund, string? Verkstad, IEnumerable<HandelseDto> Historik,
    IEnumerable<string> NastaSteg);

public record AnmaltArendeDto(Guid Id, string Arendenummer, string Status);
