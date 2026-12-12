namespace Reparationsportal.Domain;

/// <summary>
/// Åtgärden passar inte ärendets status, t.ex. att markera ett redan mottaget ärende mottaget igen.
/// API:t svarar 409 (06: "409 betyder att ärendet har fel status för åtgärden").
/// </summary>
public class StatusFel(string meddelande) : Exception(meddelande);
