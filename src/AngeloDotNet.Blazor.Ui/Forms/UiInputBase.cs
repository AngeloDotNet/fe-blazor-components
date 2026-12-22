using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace AngeloDotNet.Blazor.Ui.Forms;

/// <summary>
/// Base dei campi: etichetta, aiuto, dimensione, id ed errori di validazione.
/// Funziona dentro un <see cref="EditForm"/> e anche da sola; in entrambi i casi serve <c>@bind-Value</c>.
/// L'attributo <c>class</c> va sul contenitore del campo, <c>style</c> sul riquadro; gli altri sull'elemento del campo.
/// </summary>
public abstract class UiInputBase<TValue> : InputBase<TValue>, IDisposable
{
    private readonly string _generatedId = $"ui-{Guid.NewGuid():N}";

    // Contesto a cui è agganciata la gestione dell'invio; serve per sganciarla quando cambia o il componente si chiude
    private EditContext? _subscribedContext;

    // Il campo ha perso il focus almeno una volta
    private bool _blurred;

    // Il form ha tentato l'invio: da quel momento gli errori compaiono su tutti i campi
    private bool _validationRequested;

    /// <summary>Etichetta collegata al campo.</summary>
    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    /// <summary>Testo di aiuto mostrato sotto il campo; è sostituito dall'errore quando presente.</summary>
    [Parameter]
    public string? Hint { get; set; }

    /// <summary>Dimensione.</summary>
    [Parameter]
    public UiSize Size { get; set; } = UiSize.Medium;

    /// <summary>Disabilita il campo.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Il valore si può leggere e selezionare, ma non modificare.</summary>
    [Parameter]
    public bool ReadOnly { get; set; }

    /// <summary>
    /// Indica il campo come obbligatorio, a video e ai lettori di schermo.
    /// Non aggiunge controlli: la validazione resta quella del form.
    /// </summary>
    [Parameter]
    public bool Required { get; set; }

    /// <summary>Id dell'elemento del campo: quello indicato con l'attributo <c>id</c>, altrimenti uno generato.</summary>
    protected string InputId => Attribute("id") ?? _generatedId;

    /// <summary>
    /// Messaggi di validazione del campo, uniti; <c>null</c> se non ce ne sono, se manca il form
    /// o se non è ancora il momento di mostrarli.
    /// </summary>
    protected string? ErrorMessage
    {
        get
        {
            // Fuori da un EditForm il contesto non c'è, anche se la proprietà non è dichiarata annullabile
            EditContext? context = EditContext;

            if (context is null || !ShowErrors(context))
            {
                return null;
            }

            string message = string.Join(" ", context.GetValidationMessages(FieldIdentifier));

            return message.Length == 0 ? null : message;
        }
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        if (ReferenceEquals(EditContext, _subscribedContext))
        {
            return;
        }

        Unsubscribe();

        if (EditContext is not null)
        {
            EditContext.OnValidationRequested += HandleValidationRequested;
            _subscribedContext = EditContext;
        }
    }

    /// <summary>Sgancia la gestione dell'invio dal form.</summary>
    public void Dispose()
    {
        Unsubscribe();
        GC.SuppressFinalize(this);
    }

    /// <summary>Segna che il campo ha perso il focus; va chiamato dal controllo sottostante.</summary>
    protected void MarkBlurred() => _blurred = true;

    // Errori dopo il blur, solo se il campo è stato modificato; oppure sempre dopo un tentativo di invio
    private bool ShowErrors(EditContext context) =>
        _validationRequested || (_blurred && context.IsModified(FieldIdentifier));

    private void HandleValidationRequested(object? sender, ValidationRequestedEventArgs args)
    {
        _validationRequested = true;

        // Il render parte dal componente stesso: l'invio non lo ridisegna da solo
        _ = InvokeAsync(StateHasChanged);
    }

    private void Unsubscribe()
    {
        if (_subscribedContext is not null)
        {
            _subscribedContext.OnValidationRequested -= HandleValidationRequested;
            _subscribedContext = null;
        }
    }

    // Gli attributi passano solo da UserAttributes, per non essere scambiati per parametri del controllo.
    // id, class e style hanno un percorso proprio; aria-invalid, aggiunto da InputBase, è già gestito dal
    // controllo in base all'errore. Il dizionario va sempre assegnato, anche vuoto: altrimenti il controllo
    // conserva quello precedente
    private protected Dictionary<string, object?> ForwardedAttributes => AdditionalAttributes?
        .Where(a => a.Key is not ("id" or "class" or "style" or "aria-invalid"))
        .ToDictionary(a => a.Key, a => (object?)a.Value) ?? [];

    private protected string? Attribute(string name) =>
        AdditionalAttributes?.TryGetValue(name, out object? value) == true ? value.ToString() : null;
}
