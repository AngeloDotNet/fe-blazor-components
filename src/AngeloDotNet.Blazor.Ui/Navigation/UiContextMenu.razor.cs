using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Navigation;

/// <summary>
/// Area con un menu contestuale: si apre col tasto destro, col tasto Menu o con Maiusc+F10.
/// </summary>
public sealed partial class UiContextMenu
{
    private ElementReference _area;
    private MudMenu? _menu;

    /// <summary>Le voci.</summary>
    [Parameter, EditorRequired]
    public IReadOnlyList<UiMenuItem> Items { get; set; } = [];

    /// <summary>Nome accessibile dell'area e del menu.</summary>
    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    /// <summary>Il contenuto su cui si apre il menu.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    private Task OpenAsync(EventArgs args) => _menu!.OpenMenuAsync(args);

    // Non tutti i browser trasformano questi tasti nell'evento del tasto destro
    private Task OnKeyDownAsync(KeyboardEventArgs args) =>
        args.Key == "ContextMenu" || (args.Key == "F10" && args.ShiftKey) ? OpenAsync(new MouseEventArgs()) : Task.CompletedTask;

    // Il menu non ha un pulsante proprio: alla chiusura il focus torna all'area
    private async Task OnOpenChangedAsync(bool open)
    {
        if (!open)
        {
            await _area.FocusAsync();
        }
    }
}
