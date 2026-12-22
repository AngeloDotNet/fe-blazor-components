namespace AngeloDotNet.Blazor.Ui.Navigation;

/// <summary>
/// Controllo degli indirizzi di collegamento ricevuti come dati: <c>http</c>, <c>https</c> o un percorso dell'applicazione.
/// </summary>
internal static class UiLinkTarget
{
    /// <summary>Restituisce l'indirizzo se è ammesso, altrimenti <c>null</c>.</summary>
    /// <param name="href">Indirizzo ricevuto dall'applicazione.</param>
    internal static string? Accept(string? href)
    {
        if (string.IsNullOrWhiteSpace(href))
        {
            return null;
        }

        string value = href.Trim();

        // Il browser ignora tabulazioni e a capo dentro un indirizzo e legge «\» come «/»: non si ammettono
        if (value.Any(c => char.IsControl(c) || c == '\\') || value.StartsWith("//", StringComparison.Ordinal))
        {
            return null;
        }

        // Uno schema è ciò che precede «:» quando i due punti vengono prima di «/», «?» e «#»
        int colon = value.IndexOf(':');
        int delimiter = value.IndexOfAny(['/', '?', '#']);

        if (colon < 0 || (delimiter >= 0 && delimiter < colon))
        {
            return value;
        }

        string scheme = value[..colon];

        return scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase)
            || scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
                ? value
                : null;
    }
}
