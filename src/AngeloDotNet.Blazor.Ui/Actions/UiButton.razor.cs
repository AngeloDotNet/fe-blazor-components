using AngeloDotNet.Blazor.Ui.Feedback;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Actions;

/// <summary>
/// Pulsante. Mentre il metodo di <see cref="OnClick"/> è in corso mostra il caricamento ed è disabilitato,
/// così un secondo clic non ripete l'azione.
/// </summary>
public sealed partial class UiButton : ComponentBase
{
    private bool _isRunning;

    /// <summary>Contenuto del pulsante, di norma il testo. Con la sola icona serve <c>aria-label</c>.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Ruolo visivo.</summary>
    [Parameter]
    public UiVariant Variant { get; set; } = UiVariant.Primary;

    /// <summary>Dimensione.</summary>
    [Parameter]
    public UiSize Size { get; set; } = UiSize.Medium;

    /// <summary>Icona in formato SVG, per esempio una costante di <c>Icons.Material</c>.</summary>
    [Parameter]
    public string? Icon { get; set; }

    /// <summary>Posizione dell'icona.</summary>
    [Parameter]
    public UiIconPosition IconPosition { get; set; } = UiIconPosition.Start;

    /// <summary>Mostra il caricamento per un'operazione gestita dall'applicazione.</summary>
    [Parameter]
    public bool Loading { get; set; }

    /// <summary>Mostra il caricamento mentre il metodo di <see cref="OnClick"/> è in corso.</summary>
    [Parameter]
    public bool AutoLoading { get; set; } = true;

    /// <summary>Disabilita il pulsante.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Occupa tutta la larghezza disponibile.</summary>
    [Parameter]
    public bool FullWidth { get; set; }

    /// <summary>Comportamento all'interno di un form.</summary>
    [Parameter]
    public UiButtonType Type { get; set; } = UiButtonType.Button;

    /// <summary>Azione eseguita al clic.</summary>
    [Parameter]
    public EventCallback<MouseEventArgs> OnClick { get; set; }

    /// <summary>Attributi HTML aggiuntivi, per esempio <c>class</c> o <c>aria-label</c>.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    /// <summary>Id del testo del <see cref="Feedback.UiTooltip"/> che contiene il pulsante, impostato dal tooltip: non va indicato dall'applicazione.</summary>
    [CascadingParameter(Name = UiTooltip.DescriptionCascadeName)]
    public string? TooltipTextId { get; set; }

    private bool IsLoading => Loading || _isRunning;

    // Gli attributi passano solo da UserAttributes: con @attributes un nome uguale a un parametro del controllo
    // (per esempio href o color) ne cambierebbe il comportamento. class e style hanno parametri dedicati.
    // Il dizionario va sempre assegnato, anche vuoto: altrimenti il controllo conserva quello precedente
    private Dictionary<string, object?> ForwardedAttributes
    {
        get
        {
            Dictionary<string, object?> attributes = AdditionalAttributes?
                .Where(a => a.Key is not ("class" or "style"))
                .ToDictionary(a => a.Key, a => (object?)a.Value) ?? [];

            // Il testo del tooltip descrive il pulsante, salvo una descrizione indicata dal chiamante
            if (TooltipTextId is not null && !attributes.ContainsKey("aria-describedby"))
            {
                attributes["aria-describedby"] = TooltipTextId;
            }

            if (IsLoading)
            {
                attributes["aria-busy"] = "true";
            }

            return attributes;
        }
    }

    private Variant ButtonVariant => Variant == UiVariant.Ghost ? MudBlazor.Variant.Text : MudBlazor.Variant.Filled;

    private Color ButtonColor => Variant switch
    {
        UiVariant.Secondary => Color.Secondary,
        UiVariant.Danger => Color.Error,
        UiVariant.Ghost => Color.Inherit,
        _ => Color.Primary
    };

    private Size ButtonSize => Size switch
    {
        UiSize.Small => MudBlazor.Size.Small,
        UiSize.Large => MudBlazor.Size.Large,
        _ => MudBlazor.Size.Medium
    };

    private ButtonType NativeType => Type switch
    {
        UiButtonType.Submit => ButtonType.Submit,
        UiButtonType.Reset => ButtonType.Reset,
        _ => ButtonType.Button
    };

    private string? Attribute(string name) =>
        AdditionalAttributes?.TryGetValue(name, out object? value) == true ? value.ToString() : null;

    private async Task HandleClickAsync(MouseEventArgs args)
    {
        // Un clic può arrivare prima che il browser riceva lo stato disabilitato
        if (Disabled || IsLoading)
        {
            return;
        }

        if (!AutoLoading)
        {
            await OnClick.InvokeAsync(args);
            return;
        }

        _isRunning = true;

        try
        {
            await OnClick.InvokeAsync(args);
        }
        finally
        {
            _isRunning = false;
        }
    }
}
