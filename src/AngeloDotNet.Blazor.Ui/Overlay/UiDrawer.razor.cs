using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Overlay;

/// <summary>
/// Pannello laterale sovrapposto alla pagina. Il focus resta nel pannello e torna al controllo di partenza alla chiusura.
/// </summary>
public partial class UiDrawer
{
    private bool _open;

    // Ultimo valore ricevuto: un nuovo render con lo stesso valore non riapre un pannello chiuso dall'utente
    private bool? _received;

    /// <summary>Se il pannello è aperto.</summary>
    [Parameter]
    public bool Open { get; set; }

    /// <summary>Generato quando l'utente chiude il pannello.</summary>
    [Parameter]
    public EventCallback<bool> OpenChanged { get; set; }

    /// <summary>Titolo del pannello.</summary>
    [Parameter]
    [EditorRequired]
    public string Title { get; set; } = null!;

    /// <summary>Lato da cui compare.</summary>
    [Parameter]
    public UiDrawerPosition Position { get; set; } = UiDrawerPosition.Right;

    /// <summary>Contenuto del pannello.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Piè del pannello, per esempio con i pulsanti.</summary>
    [Parameter]
    public RenderFragment? Footer { get; set; }

    private DialogOptions DialogOptions => new()
    {
        Position = Position == UiDrawerPosition.Left ? DialogPosition.CenterLeft : DialogPosition.CenterRight,
        CloseButton = true,
        CloseOnEscapeKey = true
    };

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_received != Open)
        {
            _received = Open;
            _open = Open;
        }
    }

    private async Task OnVisibleChangedAsync(bool visible)
    {
        if (_open == visible)
        {
            return;
        }

        _open = visible;
        await OpenChanged.InvokeAsync(visible);
    }
}
