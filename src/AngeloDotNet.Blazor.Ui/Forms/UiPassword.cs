using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Forms;

/// <summary>Campo della password, con pulsante per mostrarla e, se richiesto, indicatore di forza.</summary>
public sealed class UiPassword : UiInputBase<string?>
{
    // Testi della libreria per il pulsante di visibilità e per l'indicatore, letti con la stessa risoluzione degli altri
    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    // La password resta nascosta finché l'utente non chiede di vederla
    private bool _visible;

    /// <summary>Momento in cui il testo digitato arriva al valore.</summary>
    [Parameter]
    public UiInputUpdate UpdateOn { get; set; } = UiInputUpdate.Change;

    /// <summary>Testo di esempio mostrato nel campo vuoto; non sostituisce l'etichetta.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>
    /// Mostra la forza della password mentre si digita. Prende il posto dell'aiuto finché c'è una password;
    /// l'errore ha comunque la precedenza.
    /// </summary>
    [Parameter]
    public bool ShowStrength { get; set; }

    private Typo TextStyle => Size == UiSize.Large ? Typo.h6 : Typo.body1;

    private MudBlazor.InputType NativeType => _visible ? MudBlazor.InputType.Text : MudBlazor.InputType.Password;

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
        builder.AddComponentParameter(9, nameof(UiTextFieldControl.HelperText), StrengthText() ?? Hint);
        builder.AddComponentParameter(10, nameof(UiTextFieldControl.HelperId), $"{InputId}-hint");
        builder.AddComponentParameter(11, nameof(UiTextFieldControl.Placeholder), Placeholder);
        builder.AddComponentParameter(12, nameof(UiTextFieldControl.InputType), NativeType);
        builder.AddComponentParameter(13, nameof(UiTextFieldControl.Disabled), Disabled);
        builder.AddComponentParameter(14, nameof(UiTextFieldControl.ReadOnly), ReadOnly);
        builder.AddComponentParameter(15, nameof(UiTextFieldControl.Required), Required);
        builder.AddComponentParameter(16, nameof(UiTextFieldControl.Immediate), UpdateOn == UiInputUpdate.Input);
        builder.AddComponentParameter(17, nameof(UiTextFieldControl.Error), error is not null);
        builder.AddComponentParameter(18, nameof(UiTextFieldControl.ErrorText), error);
        builder.AddComponentParameter(19, nameof(UiTextFieldControl.ErrorId), $"{InputId}-error");
        // Pulsante di visibilità: l'etichetta dice l'azione che compie, icona e testo cambiano con lo stato
        builder.AddComponentParameter(20, nameof(UiTextFieldControl.Adornment), Adornment.End);
        builder.AddComponentParameter(21, nameof(UiTextFieldControl.AdornmentIcon),
            _visible ? Icons.Material.Filled.VisibilityOff : Icons.Material.Filled.Visibility);
        builder.AddComponentParameter(22, nameof(UiTextFieldControl.AdornmentAriaLabel),
            Interceptor.Handle(_visible ? "Password_Hide" : "Password_Show").Value);
        builder.AddComponentParameter(23, nameof(UiTextFieldControl.OnAdornmentClick),
            EventCallback.Factory.Create<MouseEventArgs>(this, () => _visible = !_visible));
        builder.AddComponentParameter(24, nameof(UiTextFieldControl.Value), CurrentValueAsString);
        builder.AddComponentParameter(25, nameof(UiTextFieldControl.ValueChanged),
            EventCallback.Factory.Create<string>(this, value => CurrentValueAsString = value));
        builder.AddComponentParameter(26, nameof(UiTextFieldControl.OnBlur),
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

    // Testo dell'indicatore di forza, o null se è disattivato o la password è vuota
    private string? StrengthText()
    {
        if (!ShowStrength)
        {
            return null;
        }

        string? key = PasswordStrengthRule.Evaluate(Value) switch
        {
            PasswordStrengthRule.Level.Weak => "Password_Strength_Weak",
            PasswordStrengthRule.Level.Fair => "Password_Strength_Fair",
            PasswordStrengthRule.Level.Good => "Password_Strength_Good",
            PasswordStrengthRule.Level.Strong => "Password_Strength_Strong",
            _ => null
        };

        if (key is null)
        {
            return null;
        }

        return Interceptor.Handle("Password_Strength", Interceptor.Handle(key).Value).Value;
    }
}
