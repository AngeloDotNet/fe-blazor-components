namespace AngeloDotNet.Blazor.Ui.Composite;

/// <summary>
/// Chiede conferma di un'operazione insieme al motivo, in una finestra di dialogo. Richiede <c>UiProviders</c>.
/// </summary>
public interface IUiConfirmReasonService
{
    /// <summary>
    /// Chiede la conferma e attende la risposta. Il motivo è obbligatorio e i soli spazi non valgono.
    /// </summary>
    /// <param name="message">Domanda da mostrare; non può essere vuota.</param>
    /// <param name="title">Titolo della finestra; se manca, quello predefinito della libreria.</param>
    /// <param name="reasonLabel">Etichetta del campo del motivo; se manca, quella predefinita.</param>
    /// <param name="confirmText">Testo del pulsante di conferma; se manca, quello predefinito.</param>
    /// <param name="cancelText">Testo del pulsante di annullamento; se manca, quello predefinito.</param>
    /// <param name="cancellationToken">Chiude la finestra; l'attesa termina con <see cref="OperationCanceledException"/>.</param>
    /// <returns>Il motivo senza spazi ai bordi, oppure <c>null</c> se l'utente annulla.</returns>
    Task<string?> ConfirmAsync(string message, string? title = null, string? reasonLabel = null, string? confirmText = null,
        string? cancelText = null, CancellationToken cancellationToken = default);
}
