using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Composite;

/// <summary>
/// Stato vuoto di un elenco o di una pagina: icona, titolo, descrizione e azioni.
/// </summary>
public partial class UiEmptyState
{
    /// <summary>Titolo, per esempio «Nessun ordine».</summary>
    [Parameter]
    [EditorRequired]
    public string Title { get; set; } = null!;

    /// <summary>Spiegazione facoltativa.</summary>
    [Parameter]
    public string? Description { get; set; }

    /// <summary>Icona decorativa in formato SVG, per esempio una costante di <c>Icons.Material</c>.</summary>
    [Parameter]
    public string? Icon { get; set; }

    /// <summary>Livello del titolo, da 1 a 6, secondo la struttura della pagina.</summary>
    [Parameter]
    public int HeadingLevel { get; set; } = 3;

    /// <summary>Comandi proposti all'utente, per esempio il pulsante per creare il primo elemento.</summary>
    [Parameter]
    public RenderFragment? Actions { get; set; }
}
