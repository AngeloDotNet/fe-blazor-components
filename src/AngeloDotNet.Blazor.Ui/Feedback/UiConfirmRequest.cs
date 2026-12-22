namespace AngeloDotNet.Blazor.Ui.Feedback;

/// <summary>
/// Richiesta di conferma in attesa di risposta, con i testi già risolti nella lingua della libreria.
/// </summary>
/// <param name="Id">Identificativo, per riconoscere la richiesta mostrata.</param>
/// <param name="Message">Domanda da mostrare.</param>
/// <param name="Title">Titolo facoltativo.</param>
/// <param name="ConfirmText">Testo del pulsante di conferma.</param>
/// <param name="CancelText">Testo del pulsante di annullamento.</param>
/// <param name="Completion">Completa l'attesa di <see cref="IUiConfirmService.ConfirmAsync"/>.</param>
internal sealed record UiConfirmRequest(
    Guid Id,
    string Message,
    string? Title,
    string ConfirmText,
    string CancelText,
    TaskCompletionSource<bool> Completion);
