namespace AngeloDotNet.Blazor.Ui.Overlay;

/// <summary>
/// Parametro a cascata ricevuto dal componente mostrato in una finestra, per chiuderla.
/// </summary>
/// <typeparam name="TResult">Tipo del risultato.</typeparam>
public sealed class UiDialogContext<TResult>
{
    private readonly Action<TResult> _close;
    private readonly Action _cancel;

    internal UiDialogContext(Action<TResult> close, Action cancel)
    {
        _close = close;
        _cancel = cancel;
    }

    /// <summary>Chiude la finestra restituendo un valore.</summary>
    /// <param name="value">Risultato della finestra.</param>
    public void Close(TResult value) => _close(value);

    /// <summary>Chiude la finestra annullandola.</summary>
    public void Cancel() => _cancel();
}
