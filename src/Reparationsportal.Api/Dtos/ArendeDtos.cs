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
    string? Felorsak, string Kund, string Verkstad, IEnumerable<HandelseDto> Historik);

public record AnmaltArendeDto(Guid Id, string Arendenummer, string Status, string Verkstad, string Adress);
