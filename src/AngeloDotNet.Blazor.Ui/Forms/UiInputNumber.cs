using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Forms;

/// <summary>Campo numerico: interi, decimali e i loro equivalenti annullabili.</summary>
/// <typeparam name="TValue">Tipo numerico del valore, per esempio <c>int</c>, <c>decimal?</c> o <c>double</c>.</typeparam>
public sealed class UiInputNumber<TValue> : UiInputBase<TValue>
{
    // Il controllo HTML di tipo numero vuole il punto decimale: il valore si legge e si scrive sempre in cultura invariante
    private static readonly CultureInfo NumberCulture = CultureInfo.InvariantCulture;

    // Testo della libreria per un valore non numerico, letto con la stessa risoluzione degli altri testi
    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    /// <summary>Momento in cui il numero digitato arriva al valore.</summary>
    [Parameter]
    public UiInputUpdate UpdateOn { get; set; } = UiInputUpdate.Change;

    /// <summary>Testo di esempio mostrato nel campo vuoto; non sostituisce l'etichetta.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    // Con un tipo non annullabile un limite non indicato varrebbe 0: si applica solo se l'applicazione lo passa
    private bool _hasMin;
    private bool _hasMax;

    /// <summary>Valore minimo suggerito al controllo; non sostituisce la validazione.</summary>
    [Parameter]
    public TValue? Min { get; set; }

    /// <summary>Valore massimo suggerito al controllo; non sostituisce la validazione.</summary>
    [Parameter]
    public TValue? Max { get; set; }

    /// <inheritdoc />
    public override Task SetParametersAsync(ParameterView parameters)
    {
        _hasMin |= parameters.TryGetValue<TValue>(nameof(Min), out _);
        _hasMax |= parameters.TryGetValue<TValue>(nameof(Max), out _);

        return base.SetParametersAsync(parameters);
    }

    // La dimensione piccola si ottiene con i soli spazi ridotti, come per il campo di testo
    private Typo TextStyle => Size == UiSize.Large ? Typo.h6 : Typo.body1;

    // Il valore testuale dell'input segue la cultura invariante, come per gli attributi HTML
    /// <inheritdoc />
    protected override string? FormatValueAsString(TValue? value) => Convert.ToString(value, NumberCulture);

    // In C# anziché in Razor: il controllo sottostante è interno e il markup Razor non lo riconosce.
    // Diventarlo pubblico esporrebbe un tipo della libreria sottostante nelle API
    /// <inheritdoc />
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        string? error = ErrorMessage;

        // Il controllo sottostante è di testo: i limiti e il tipo numerico passano come attributi HTML
        Dictionary<string, object?> attributes = ForwardedAttributes;
        if (_hasMin && Min is not null)
        {
            attributes["min"] = Convert.ToString(Min, NumberCulture);
        }

        if (_hasMax && Max is not null)
        {
            attributes["max"] = Convert.ToString(Max, NumberCulture);
        }
        // Senza step="any" il browser rifiuterebbe i decimali
        attributes["step"] = "any";

        builder.OpenComponent<UiTextFieldControl>(0);
        builder.AddComponentParameter(1, nameof(UiTextFieldControl.UserAttributes), attributes);
        // ui-field individua i campi della libreria nel foglio di stile
        builder.AddComponentParameter(2, nameof(UiTextFieldControl.Class), $"ui-field {CssClass}".TrimEnd());
        builder.AddComponentParameter(3, nameof(UiTextFieldControl.Style), Attribute("style"));
        builder.AddComponentParameter(4, nameof(UiTextFieldControl.Variant), Variant.Outlined);
        builder.AddComponentParameter(5, nameof(UiTextFieldControl.Margin),
            Size == UiSize.Small ? Margin.Dense : Margin.None);
        builder.AddComponentParameter(6, nameof(UiTextFieldControl.Typo), TextStyle);
        builder.AddComponentParameter(7, nameof(UiTextFieldControl.InputId), InputId);
        builder.AddComponentParameter(8, nameof(UiTextFieldControl.Label), Label);
        builder.AddComponentParameter(9, nameof(UiTextFieldControl.HelperText), Hint);
        builder.AddComponentParameter(10, nameof(UiTextFieldControl.HelperId), $"{InputId}-hint");
        builder.AddComponentParameter(11, nameof(UiTextFieldControl.Placeholder), Placeholder);
        builder.AddComponentParameter(12, nameof(UiTextFieldControl.InputType), MudBlazor.InputType.Number);
        builder.AddComponentParameter(13, nameof(UiTextFieldControl.Disabled), Disabled);
        builder.AddComponentParameter(14, nameof(UiTextFieldControl.ReadOnly), ReadOnly);
        builder.AddComponentParameter(15, nameof(UiTextFieldControl.Required), Required);
        builder.AddComponentParameter(16, nameof(UiTextFieldControl.Immediate), UpdateOn == UiInputUpdate.Input);
        builder.AddComponentParameter(17, nameof(UiTextFieldControl.Error), error is not null);
        builder.AddComponentParameter(18, nameof(UiTextFieldControl.ErrorText), error);
        builder.AddComponentParameter(19, nameof(UiTextFieldControl.ErrorId), $"{InputId}-error");
        builder.AddComponentParameter(20, nameof(UiTextFieldControl.Value), CurrentValueAsString);
        builder.AddComponentParameter(21, nameof(UiTextFieldControl.ValueChanged),
            EventCallback.Factory.Create<string>(this, value => CurrentValueAsString = value));
        builder.AddComponentParameter(22, nameof(UiTextFieldControl.OnBlur),
            EventCallback.Factory.Create<FocusEventArgs>(this, _ => MarkBlurred()));
        builder.CloseComponent();
    }

    /// <inheritdoc />
    protected override bool TryParseValueFromString(string? value, out TValue result,
        [NotNullWhen(false)] out string? validationErrorMessage)
    {
        // Vuoto: valido solo se il tipo lo ammette (annullabile o di riferimento)
        if (string.IsNullOrWhiteSpace(value))
        {
            result = default!;
            validationErrorMessage = null;

            if (AllowsNull)
            {
                return true;
            }
        }
        else if (BindConverter.TryConvertTo(value, NumberCulture, out TValue? parsed))
        {
            result = parsed!;
            validationErrorMessage = null;

            return true;
        }

        // Testo non convertito: è comunque una modifica del campo. Senza questa notifica, con il valore che non cambia,
        // l'errore non comparirebbe dopo il blur
        EditContext?.NotifyFieldChanged(FieldIdentifier);
        result = default!;
        validationErrorMessage = Interceptor.Handle("Converter_InvalidNumber").Value;

        return false;
    }

    // Il tipo ammette il vuoto se è annullabile o è un tipo di riferimento
    private static bool AllowsNull =>
        !typeof(TValue).IsValueType || Nullable.GetUnderlyingType(typeof(TValue)) is not null;
}
