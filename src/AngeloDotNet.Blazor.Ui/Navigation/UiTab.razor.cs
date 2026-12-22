using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Navigation;

/// <summary>Scheda di un <see cref="UiTabs"/>.</summary>
public sealed partial class UiTab
{
    /// <summary>Titolo della scheda.</summary>
    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    /// <summary>Icona in formato SVG, per esempio una costante di <c>Icons.Material</c>.</summary>
    [Parameter]
    public string? Icon { get; set; }

    /// <summary>Se <c>true</c>, la scheda non si può scegliere.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Contenuto della scheda.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
