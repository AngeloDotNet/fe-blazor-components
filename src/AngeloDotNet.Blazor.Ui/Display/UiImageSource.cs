namespace AngeloDotNet.Blazor.Ui.Display;

/// <summary>
/// Controllo degli indirizzi di immagine ricevuti come dati: l'indirizzo è usato in un attributo <c>src</c>, quindi solo
/// <c>http</c>, <c>https</c> o un percorso che parte dalla radice dell'applicazione.
/// </summary>
internal static class UiImageSource
{
    /// <summary>Restituisce l'indirizzo se è ammesso, altrimenti <c>null</c>.</summary>
    /// <param name="source">Indirizzo ricevuto dall'applicazione o dall'utente.</param>
    internal static string? Accept(string? source)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            return null;
        }

        string value = source.Trim();

        // Spazi e caratteri di controllo possono cambiare il significato dello schema: non si ammettono
        if (value.Any(char.IsControl))
        {
            return null;
        }

        // Percorso relativo alla radice: non deve essere «//host» o «/\host», che il browser legge come indirizzo esterno
        if (value.StartsWith('/'))
        {
            return value.Length > 1 && value[1] is '/' or '\\' ? null : value;
        }

        if (Uri.TryCreate(value, UriKind.Absolute, out Uri? uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            return value;
        }

        return null;
    }
}
