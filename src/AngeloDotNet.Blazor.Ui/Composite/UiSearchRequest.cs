namespace AngeloDotNet.Blazor.Ui.Composite;

/// <summary>
/// Ricerca chiesta da <see cref="UiSearchBar"/>.
/// </summary>
/// <param name="Text">Testo da cercare; vuoto quando la ricerca è stata cancellata.</param>
/// <param name="CancellationToken">Annullato quando una ricerca più recente rende superata questa o quando il componente si chiude.</param>
public sealed record UiSearchRequest(string Text, CancellationToken CancellationToken);
