namespace AngeloDotNet.Blazor.Ui.Feedback;

/// <summary>
/// Notifica visibile: identificativo, testo e gravità.
/// </summary>
/// <param name="Id">Identificativo, usato per chiuderla.</param>
/// <param name="Message">Testo mostrato come testo semplice.</param>
/// <param name="Severity">Gravità, che decide il ruolo accessibile.</param>
public sealed record UiNotification(Guid Id, string Message, UiSeverity Severity);
