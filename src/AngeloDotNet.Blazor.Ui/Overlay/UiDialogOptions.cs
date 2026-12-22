namespace AngeloDotNet.Blazor.Ui.Overlay;

/// <summary>Aspetto e modi di chiusura di una finestra di dialogo.</summary>
public sealed record UiDialogOptions
{
    /// <summary>Larghezza massima della finestra.</summary>
    public UiSize Size { get; init; } = UiSize.Medium;

    /// <summary>Se Esc chiude la finestra, annullandola.</summary>
    public bool CloseOnEscape { get; init; } = true;

    /// <summary>Se il clic sullo sfondo chiude la finestra, annullandola.</summary>
    public bool CloseOnBackdrop { get; init; } = true;

    /// <summary>Se la finestra ha il pulsante di chiusura.</summary>
    public bool ShowCloseButton { get; init; } = true;

    // Porta il focus sul primo controllo della finestra, per le finestre della libreria che chiedono un dato
    internal bool FocusFirstControl { get; init; }
}
