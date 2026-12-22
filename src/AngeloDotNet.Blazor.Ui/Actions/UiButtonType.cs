namespace AngeloDotNet.Blazor.Ui.Actions;

/// <summary>Comportamento del pulsante all'interno di un form.</summary>
public enum UiButtonType
{
    /// <summary>Pulsante semplice: non invia il form.</summary>
    Button,

    /// <summary>Invia il form.</summary>
    Submit,

    /// <summary>Ripristina i campi del form HTML.</summary>
    Reset
}
