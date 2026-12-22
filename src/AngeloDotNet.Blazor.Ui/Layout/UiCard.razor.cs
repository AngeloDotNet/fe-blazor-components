using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Layout;

/// <summary>
/// Riquadro con intestazione facoltativa (titolo, sottotitolo, azioni), contenuto e piè di pagina.
/// </summary>
public partial class UiCard
{
    /// <summary>Titolo facoltativo.</summary>
    [Parameter]
    public string? Title { get; set; }

    /// <summary>Sottotitolo facoltativo.</summary>
    [Parameter]
    public string? Subtitle { get; set; }

    /// <summary>Livello del titolo, da 1 a 6, secondo la struttura della pagina.</summary>
    [Parameter]
    public int HeadingLevel { get; set; } = 3;

    /// <summary>Comandi mostrati accanto al titolo.</summary>
    [Parameter]
    public RenderFragment? Actions { get; set; }

    /// <summary>Contenuto del riquadro.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Piè di pagina facoltativo, per esempio con i pulsanti di conferma.</summary>
    [Parameter]
    public RenderFragment? Footer { get; set; }

    private bool HasHeader => !string.IsNullOrEmpty(Title) || !string.IsNullOrEmpty(Subtitle) || Actions is not null;
}
