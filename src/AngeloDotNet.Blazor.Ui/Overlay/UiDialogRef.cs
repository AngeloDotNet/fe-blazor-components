namespace AngeloDotNet.Blazor.Ui.Overlay;

/// <summary>Riferimento a una finestra di dialogo aperta.</summary>
/// <typeparam name="TResult">Tipo del risultato.</typeparam>
public sealed class UiDialogRef<TResult>
{
    private readonly Action _cancel;

    internal UiDialogRef(Task<UiDialogResult<TResult>> result, Action cancel)
    {
        Result = result;
        _cancel = cancel;
    }

    /// <summary>Si completa quando la finestra si chiude, in qualunque modo.</summary>
    public Task<UiDialogResult<TResult>> Result { get; }

    /// <summary>Chiude la finestra annullandola.</summary>
    public void Cancel() => _cancel();
}
