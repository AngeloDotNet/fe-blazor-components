namespace AngeloDotNet.Blazor.Ui.Feedback;

/// <summary>
/// Richiesta di conferma: l'applicazione attende la risposta dell'utente, mostrata da <see cref="UiConfirmHost"/>.
/// </summary>
public interface IUiConfirmService
{
    /// <summary>
    /// Chiede una conferma e attende la risposta. Restituisce <c>true</c> se l'utente conferma, <c>false</c> se annulla o chiude la finestra con Esc.
    /// Le richieste si mostrano una alla volta, nell'ordine di arrivo.
    /// </summary>
    /// <param name="message">Domanda da mostrare; non può essere vuota.</param>
    /// <param name="title">Titolo facoltativo della finestra.</param>
    /// <param name="confirmText">Testo del pulsante di conferma; se manca, quello predefinito della libreria.</param>
    /// <param name="cancelText">Testo del pulsante di annullamento; se manca, quello predefinito della libreria.</param>
    /// <param name="cancellationToken">Annulla la richiesta se non ancora mostrata o ancora aperta; l'attesa termina con <see cref="OperationCanceledException"/>.</param>
    Task<bool> ConfirmAsync(string message, string? title = null, string? confirmText = null, string? cancelText = null, CancellationToken cancellationToken = default);
}
