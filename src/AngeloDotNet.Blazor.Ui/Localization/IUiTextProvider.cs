using System.Globalization;

namespace AngeloDotNet.Blazor.Ui.Localization;

/// <summary>
/// Sostituzione dei testi della libreria. L'applicazione la registra come servizio
/// e restituisce solo i testi che vuole cambiare.
/// </summary>
public interface IUiTextProvider
{
    /// <summary>Restituisce il testo sostitutivo di una chiave.</summary>
    /// <param name="key">Chiave del testo, per esempio <c>Dialog_Close</c>.</param>
    /// <param name="culture">Cultura dell'interfaccia richiesta.</param>
    /// <returns>
    /// Il testo, con gli eventuali segnaposto <c>{0}</c>, oppure <see langword="null"/> per usare quello predefinito.
    /// </returns>
    string? GetText(string key, CultureInfo culture);
}
