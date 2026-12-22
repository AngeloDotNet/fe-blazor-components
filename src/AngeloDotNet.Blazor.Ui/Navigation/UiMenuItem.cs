using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Navigation;

/// <summary>
/// Voce di un menu. Con <see cref="Href"/> è un collegamento vero; senza, esegue <see cref="OnClick"/>.
/// Con <see cref="Children"/> apre un sottomenu.
/// </summary>
/// <param name="Text">Testo della voce.</param>
public sealed record UiMenuItem(string Text)
{
    /// <summary>
    /// Indirizzo del collegamento. Sono ammessi solo <c>http</c>, <c>https</c> e percorsi dell'applicazione:
    /// con un altro indirizzo la voce non diventa un collegamento.
    /// </summary>
    public string? Href { get; init; }

    /// <summary>Azione eseguita alla scelta della voce.</summary>
    public EventCallback OnClick { get; init; }

    /// <summary>Icona in formato SVG, per esempio una costante di <c>Icons.Material</c>.</summary>
    public string? Icon { get; init; }

    /// <summary>Disabilita la voce.</summary>
    public bool Disabled { get; init; }

    /// <summary>Voci del sottomenu. Se presenti, <see cref="Href"/> e <see cref="OnClick"/> non si usano.</summary>
    public IReadOnlyList<UiMenuItem> Children { get; init; } = [];
}
