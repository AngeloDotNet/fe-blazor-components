using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Layout;

/// <summary>
/// Sezione richiudibile: un pulsante nel titolo apre e chiude il contenuto. Si usa da sola o in un <see cref="UiAccordion"/>.
/// Il contenuto chiuso resta nella pagina, nascosto: ciò che l'utente ha scritto non si perde.
/// </summary>
public partial class UiAccordionItem : IDisposable
{
    private readonly string _id = $"ui-accordion-{Guid.NewGuid():N}";
    private bool _expanded;

    // Ultimo valore ricevuto dal genitore: un nuovo render con lo stesso valore non annulla la scelta dell'utente
    private bool? _received;

    [CascadingParameter]
    private UiAccordion? Accordion { get; set; }

    /// <summary>Titolo della sezione.</summary>
    [Parameter]
    [EditorRequired]
    public string Title { get; set; } = null!;

    /// <summary>Se la sezione è aperta.</summary>
    [Parameter]
    public bool Expanded { get; set; }

    /// <summary>Generato quando la sezione si apre o si chiude.</summary>
    [Parameter]
    public EventCallback<bool> ExpandedChanged { get; set; }

    /// <summary>Se <c>true</c>, l'utente non può aprire né chiudere la sezione.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Livello del titolo, da 1 a 6, secondo la struttura della pagina.</summary>
    [Parameter]
    public int HeadingLevel { get; set; } = 3;

    /// <summary>Contenuto della sezione.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    private string ButtonId => $"{_id}-button";

    private string PanelId => $"{_id}-panel";

    private string Chevron => _expanded ? Icons.Material.Filled.ExpandLess : Icons.Material.Filled.ExpandMore;

    /// <inheritdoc />
    protected override void OnInitialized() => Accordion?.Add(this);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_received != Expanded)
        {
            _received = Expanded;
            _expanded = Expanded;
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Accordion?.Remove(this);
        GC.SuppressFinalize(this);
    }

    internal async Task CloseAsync()
    {
        if (!_expanded)
        {
            return;
        }

        _expanded = false;
        StateHasChanged();
        await ExpandedChanged.InvokeAsync(false);
    }

    private async Task ToggleAsync()
    {
        // Il clic può arrivare prima che il browser riceva il nuovo stato disabilitato
        if (Disabled)
        {
            return;
        }

        _expanded = !_expanded;
        await ExpandedChanged.InvokeAsync(_expanded);

        if (_expanded && Accordion is not null)
        {
            await Accordion.OpenedAsync(this);
        }
    }
}
