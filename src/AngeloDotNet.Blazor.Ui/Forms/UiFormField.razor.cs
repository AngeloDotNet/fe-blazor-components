using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Forms;

/// <summary>
/// Contenitore di un campo composto: etichetta, gruppo di controlli, aiuto o errore.
/// Non decide quando mostrare l'errore: lo riceve dal campo che lo usa, che applica le stesse regole di <see cref="UiInputBase{TValue}"/>.
/// </summary>
public partial class UiFormField
{
    // Id generato quando l'applicazione non ne indica uno: più campi sulla stessa pagina non si scambiano i collegamenti
    private readonly string _generatedId = $"ui-{Guid.NewGuid():N}";

    /// <summary>Etichetta del campo, collegata al gruppo dei controlli.</summary>
    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    /// <summary>Testo di aiuto; è sostituito dall'errore quando presente.</summary>
    [Parameter]
    public string? Hint { get; set; }

    /// <summary>Messaggio di errore; <c>null</c> se il campo è valido o non è ancora il momento di mostrarlo.</summary>
    [Parameter]
    public string? Error { get; set; }

    /// <summary>Id da cui derivano quelli di etichetta, aiuto ed errore; generato se assente.</summary>
    [Parameter]
    public string? Id { get; set; }

    /// <summary>Controlli del campo.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Attributi HTML aggiunti al contenitore del campo.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IDictionary<string, object>? AdditionalAttributes { get; set; }

    // Blazor sostituisce invece di unire la classe passata con @attributes: la si unisce qui alla classe della libreria
    private string RootClass
    {
        get
        {
            string? extra = AdditionalAttributes?.TryGetValue("class", out object? value) == true ? value?.ToString() : null;

            return string.IsNullOrWhiteSpace(extra) ? "ui-form-field" : $"ui-form-field {extra}";
        }
    }

    // Tutti gli attributi tranne la classe, che passa da RootClass
    private Dictionary<string, object> ForwardedAttributes =>
        AdditionalAttributes?
            .Where(a => a.Key != "class")
            .ToDictionary(a => a.Key, a => a.Value) ?? [];

    private string BaseId => Id ?? _generatedId;

    private string LabelId => $"{BaseId}-label";

    private string HintId => $"{BaseId}-hint";

    private string ErrorId => $"{BaseId}-error";

    // Il gruppo descrive il campo con l'errore, se presente, altrimenti con l'aiuto
    private string? DescribedBy =>
        !string.IsNullOrEmpty(Error) ? ErrorId : !string.IsNullOrEmpty(Hint) ? HintId : null;
}
