namespace AngeloDotNet.Blazor.Ui.Feedback;

/// <summary>
/// Notifiche dell'applicazione: si mostrano con <see cref="UiNotificationHost"/> e si chiudono dall'utente o alla scadenza.
/// </summary>
public interface IUiNotificationService
{
    /// <summary>Notifiche visibili, dalla più vecchia alla più recente.</summary>
    IReadOnlyList<UiNotification> Notifications { get; }

    /// <summary>Generato quando l'elenco delle notifiche cambia.</summary>
    event Action? Changed;

    /// <summary>
    /// Mostra una notifica e ne restituisce l'identificativo. Senza durata resta finché l'utente non la chiude.
    /// </summary>
    /// <param name="message">Testo della notifica; non può essere vuoto.</param>
    /// <param name="severity">Gravità della notifica.</param>
    /// <param name="duration">Durata facoltativa, positiva; allo scadere la notifica si chiude da sola.</param>
    Guid Show(string message, UiSeverity severity = UiSeverity.Info, TimeSpan? duration = null);

    /// <summary>Chiude una notifica. Un identificativo sconosciuto non fa nulla.</summary>
    /// <param name="id">Identificativo restituito da <see cref="Show"/>.</param>
    void Dismiss(Guid id);
}
