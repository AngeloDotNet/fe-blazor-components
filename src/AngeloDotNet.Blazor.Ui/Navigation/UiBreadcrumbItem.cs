using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Navigation;

/// <summary>
/// Voce di un percorso di navigazione. Con <see cref="Href"/> è un collegamento vero; senza, esegue <see cref="OnClick"/>.
/// </summary>
/// <param name="Text">Testo della voce.</param>
public sealed record UiBreadcrumbItem(string Text)
{
    /// <summary>
    /// Indirizzo del collegamento. Sono ammessi solo <c>http</c>, <c>https</c> e percorsi dell'applicazione:
    /// con un altro indirizzo la voce non diventa un collegamento.
    /// </summary>
    public string? Href { get; init; }

    /// <summary>Azione eseguita al clic, per una voce senza collegamento.</summary>
    public EventCallback OnClick { get; init; }

    /// <summary>Icona in formato SVG, per esempio una costante di <c>Icons.Material</c>.</summary>
    public string? Icon { get; init; }
}
