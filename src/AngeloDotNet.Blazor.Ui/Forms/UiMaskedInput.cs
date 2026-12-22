using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Forms;

/// <summary>
/// Campo con maschera, per esempio un codice o un numero di telefono. Il controllo è MudBlazor, incapsulato;
/// il valore è solo ciò che l'utente digita, senza i caratteri fissi del modello.
/// </summary>
public sealed class UiMaskedInput : UiInputBase<string?>
{
    // Maschera di MudBlazor: gestisce i tasti, il cursore e i caratteri fissi
    private PatternMask? _mask;

    // Modello con cui è stata creata la maschera: cambiarlo la ricrea
    private string? _pattern;

    // Generazione del controllo: cambia solo quando il valore arriva dall'applicazione, così il controllo si ricrea
    // con il testo nuovo. Durante la digitazione resta uguale, e il cursore non salta
    private int _generation;

    // Testo iniziale del controllo: cambia solo quando il controllo si ricrea, così la digitazione non viene sovrascritta
    private string _initialText = string.Empty;

    // Generazione dell'ultimo render: se cambia, il controllo è nuovo e riceve il testo iniziale
    private int _renderedGeneration = -1;

    // Ultimo valore ricevuto come parametro e ultimo valore comunicato dal controllo. Il confronto avviene su questi
    // due, non sullo stato della maschera: durante la digitazione lo stato della maschera può essere in ritardo
    // rispetto al valore, e un confronto con quello ricreerebbe il controllo perdendo i tasti
    private string _lastParameter = string.Empty;
    private string _lastReported = string.Empty;

    /// <summary>
    /// Modello del campo: <c>#</c> accetta una cifra, <c>A</c> una lettera; gli altri caratteri sono fissi.
    /// Per esempio <c>###-####</c>.
    /// </summary>
    [Parameter, EditorRequired]
    public string Mask { get; set; } = string.Empty;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        string value = CurrentValue ?? string.Empty;

        if (_mask is null || _pattern != Mask)
        {
            _mask = CreateMask(Mask);
            _pattern = Mask;
            _mask.SetText(value);
            _initialText = _mask.Text ?? string.Empty;
            _lastParameter = value;
            _lastReported = value;
            _generation++;
            return;
        }

        // Un valore diverso sia dall'ultimo parametro sia dall'ultimo valore comunicato è un cambio dell'applicazione
        if (value == _lastParameter)
        {
            return;
        }

        _lastParameter = value;

        if (value != _lastReported)
        {
            _lastReported = value;
            _mask.SetText(value);
            _initialText = _mask.Text ?? string.Empty;
            _generation++;
        }
    }

    // Caratteri del modello: quelli predefiniti di MudBlazor sono altri, quindi si sostituiscono
    private static PatternMask CreateMask(string pattern)
    {
        PatternMask mask = new(pattern);
        mask.MaskChars = [new MaskChar('#', "[0-9]"), new MaskChar('A', "[A-Za-z]")];
        // Il valore è solo ciò che si digita: senza i delimitatori fissi del modello
        mask.CleanDelimiters = true;
        mask.SetText(string.Empty);
        return mask;
    }

    // Il modello si applica all'uscita dal campo, non a ogni tasto: su Server ogni tasto farebbe un giro nel circuito
    // e le cifre successive invertirebbero l'ordine (issue #33). Dopo il modello il controllo si ricrea con il testo formattato
    private void OnTextChanged(string text)
    {
        if (_mask is null)
        {
            return;
        }

        _mask.SetText(text);
        string value = _mask.GetCleanText() ?? string.Empty;
        _lastParameter = value;
        _lastReported = value;
        CurrentValue = value;
        _initialText = _mask.Text ?? string.Empty;
        _generation++;
    }

    // In C# anziché in Razor: il controllo sottostante è interno e il markup Razor non lo riconosce
    /// <inheritdoc />
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        string? error = ErrorMessage;

        // Il testo iniziale si passa solo al controllo appena creato: ripassarlo a ogni tasto riporta il cursore in testa
        bool recreated = _renderedGeneration != _generation;
        _renderedGeneration = _generation;

        // Il controllo si ricrea solo quando il valore cambia dall'applicazione: la chiave è dentro il componente aperto
        builder.OpenComponent<UiTextFieldControl>(0);
        builder.SetKey(_generation);
        builder.AddComponentParameter(1, nameof(UiTextFieldControl.UserAttributes), ForwardedAttributes);
        // ui-field individua i campi della libreria nel foglio di stile
        builder.AddComponentParameter(2, nameof(UiTextFieldControl.Class), $"ui-field ui-masked {CssClass}".TrimEnd());
        builder.AddComponentParameter(3, nameof(UiTextFieldControl.Style), Attribute("style"));
        builder.AddComponentParameter(4, nameof(UiTextFieldControl.Variant), Variant.Outlined);
        builder.AddComponentParameter(5, nameof(UiTextFieldControl.Margin),
            Size == UiSize.Small ? Margin.Dense : Margin.None);
        builder.AddComponentParameter(6, nameof(UiTextFieldControl.Typo),
            Size == UiSize.Large ? Typo.h6 : Typo.body1);
        builder.AddComponentParameter(7, nameof(UiTextFieldControl.InputId), InputId);
        builder.AddComponentParameter(8, nameof(UiTextFieldControl.Label), Label);
        builder.AddComponentParameter(9, nameof(UiTextFieldControl.HelperText), Hint);
        builder.AddComponentParameter(10, nameof(UiTextFieldControl.HelperId), $"{InputId}-hint");
        builder.AddComponentParameter(11, nameof(UiTextFieldControl.Disabled), Disabled);
        builder.AddComponentParameter(12, nameof(UiTextFieldControl.ReadOnly), ReadOnly);
        builder.AddComponentParameter(13, nameof(UiTextFieldControl.Required), Required);
        // Default di progetto: il valore si aggiorna all'uscita dal campo o con Invio, non a ogni tasto. Aggiornarlo a
        // ogni tasto su Server, con digitazione veloce, inverte le cifre (vedi la scelta sul passo 6 di F2)
        builder.AddComponentParameter(14, nameof(UiTextFieldControl.Immediate), false);
        // Il controllo non riceve la maschera: così il testo digitato non fa giri nel circuito (issue #33)
        builder.AddComponentParameter(16, nameof(UiTextFieldControl.TextChanged),
            EventCallback.Factory.Create<string>(this, OnTextChanged));
        builder.AddComponentParameter(17, nameof(UiTextFieldControl.Error), error is not null);
        builder.AddComponentParameter(18, nameof(UiTextFieldControl.ErrorText), error);
        builder.AddComponentParameter(19, nameof(UiTextFieldControl.ErrorId), $"{InputId}-error");
        builder.AddComponentParameter(20, nameof(UiTextFieldControl.OnBlur),
            EventCallback.Factory.Create<FocusEventArgs>(this, _ => MarkBlurred()));
        if (recreated)
        {
            builder.AddComponentParameter(21, nameof(UiTextFieldControl.Text), _initialText);
        }

        builder.CloseComponent();
    }

    /// <inheritdoc />
    protected override bool TryParseValueFromString(string? value, out string? result,
        [NotNullWhen(false)] out string? validationErrorMessage)
    {
        // Il valore arriva dalla maschera, non dal testo digitato
        result = value;
        validationErrorMessage = null;
        return true;
    }
}
