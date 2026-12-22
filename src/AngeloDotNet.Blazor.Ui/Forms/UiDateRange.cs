namespace AngeloDotNet.Blazor.Ui.Forms;

/// <summary>Intervallo di date. Inizio e fine sono facoltativi finché l'utente non li sceglie.</summary>
/// <param name="Start">Primo giorno dell'intervallo.</param>
/// <param name="End">Ultimo giorno dell'intervallo.</param>
public sealed record UiDateRange(DateOnly? Start, DateOnly? End);
