using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Navigation;

/// <summary>
/// Schede (<see cref="UiTab"/>). Il contenuto delle schede non attive resta nella pagina, nascosto:
/// ciò che l'utente ha scritto non si perde.
/// </summary>
public sealed partial class UiTabs
{
    private int _active;

    // Ultimo valore ricevuto dal genitore: un nuovo render con lo stesso valore non annulla la scelta dell'utente
    private int? _received;

    /// <summary>Posizione della scheda attiva, da 0.</summary>
    [Parameter]
    public int ActiveIndex { get; set; }

    /// <summary>Generato quando l'utente cambia scheda.</summary>
    [Parameter]
    public EventCallback<int> ActiveIndexChanged { get; set; }

    /// <summary>Le schede.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_received != ActiveIndex)
        {
            _received = ActiveIndex;
            _active = ActiveIndex;
        }
    }

    private async Task OnActiveChangedAsync(int index)
    {
        if (_active != index)
        {
            _active = index;
            await ActiveIndexChanged.InvokeAsync(index);
        }
    }
}
