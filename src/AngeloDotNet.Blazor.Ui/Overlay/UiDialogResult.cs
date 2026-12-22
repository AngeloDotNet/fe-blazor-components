namespace AngeloDotNet.Blazor.Ui.Overlay;

/// <summary>Esito di una finestra di dialogo.</summary>
/// <typeparam name="TResult">Tipo del valore restituito.</typeparam>
/// <param name="Canceled"><c>true</c> se chiusa senza un valore: annullo, Esc, sfondo, pulsante di chiusura o cambio pagina.</param>
/// <param name="Value">Valore restituito dal contenuto; ha significato solo se non annullata.</param>
public sealed record UiDialogResult<TResult>(bool Canceled, TResult? Value);
