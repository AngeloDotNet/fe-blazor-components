using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Layout;

/// <summary>
/// Intestazione di pagina: titolo principale (<c>h1</c>), sottotitolo e azioni.
/// </summary>
public partial class UiPageHeader
{
    /// <summary>Titolo della pagina.</summary>
    [Parameter]
    [EditorRequired]
    public string Title { get; set; } = null!;

    /// <summary>Sottotitolo facoltativo.</summary>
    [Parameter]
    public string? Subtitle { get; set; }

    /// <summary>Comandi della pagina, accanto al titolo.</summary>
    [Parameter]
    public RenderFragment? Actions { get; set; }
}
