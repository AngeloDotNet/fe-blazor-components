using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Forms;

/// <summary>Campo di testo su una riga.</summary>
public sealed class UiInputText : UiInputBase<string?>
{
    // Valore del controllo sottostante quando l'applicazione non indica un limite
    private const int NoMaxLength = 524_288;

    /// <summary>Momento in cui il testo digitato arriva al valore.</summary>
    [Parameter]
    public UiInputUpdate UpdateOn { get; set; } = UiInputUpdate.Change;

    /// <summary>Testo di esempio mostrato nel campo vuoto; non sostituisce l'etichetta.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>Numero massimo di caratteri digitabili; <c>null</c> per nessun limite. Non sostituisce la validazione.</summary>
    [Parameter]
    public int? MaxLength { get; set; }

    /// <summary>Genere di testo.</summary>
    [Parameter]
    public UiInputTextType InputType { get; set; } = UiInputTextType.Text;

    private MudBlazor.InputType NativeType => InputType switch
    {
        UiInputTextType.Email => MudBlazor.InputType.Email,
        UiInputTextType.Telephone => MudBlazor.InputType.Telephone,
        UiInputTextType.Url => MudBlazor.InputType.Url,
        _ => MudBlazor.InputType.Text
    };

    // La dimensione piccola si ottiene con i soli spazi ridotti: rimpicciolire il testo sposta l'etichetta
    private Typo TextStyle => Size == UiSize.Large ? Typo.h6 : Typo.body1;

    // In C# anziché in Razor: il controllo sottostante è interno e il markup Razor non lo riconosce.
    // Diventarlo pubblico esporrebbe un tipo della libreria sottostante nelle API
    /// <inheritdoc />
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        string? error = ErrorMessage;

        builder.OpenComponent<UiTextFieldControl>(0);
        builder.AddComponentParameter(1, nameof(UiTextFieldControl.UserAttributes), ForwardedAttributes);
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
        builder.AddComponentParameter(12, nameof(UiTextFieldControl.MaxLength), MaxLength ?? NoMaxLength);
        builder.AddComponentParameter(13, nameof(UiTextFieldControl.InputType), NativeType);
        builder.AddComponentParameter(14, nameof(UiTextFieldControl.Disabled), Disabled);
        builder.AddComponentParameter(15, nameof(UiTextFieldControl.ReadOnly), ReadOnly);
        builder.AddComponentParameter(16, nameof(UiTextFieldControl.Required), Required);
        builder.AddComponentParameter(17, nameof(UiTextFieldControl.Immediate), UpdateOn == UiInputUpdate.Input);
        builder.AddComponentParameter(18, nameof(UiTextFieldControl.Error), error is not null);
        builder.AddComponentParameter(19, nameof(UiTextFieldControl.ErrorText), error);
        builder.AddComponentParameter(20, nameof(UiTextFieldControl.ErrorId), $"{InputId}-error");
        builder.AddComponentParameter(21, nameof(UiTextFieldControl.Value), CurrentValueAsString);
        builder.AddComponentParameter(22, nameof(UiTextFieldControl.ValueChanged),
            EventCallback.Factory.Create<string>(this, value => CurrentValueAsString = value));
        builder.AddComponentParameter(23, nameof(UiTextFieldControl.OnBlur),
            EventCallback.Factory.Create<FocusEventArgs>(this, _ => MarkBlurred()));
        builder.CloseComponent();
    }

    /// <inheritdoc />
    protected override bool TryParseValueFromString(string? value, out string? result,
        [NotNullWhen(false)] out string? validationErrorMessage)
    {
        result = value;
        validationErrorMessage = null;

        return true;
    }
}
