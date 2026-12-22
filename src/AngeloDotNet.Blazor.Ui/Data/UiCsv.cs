using System.Globalization;
using System.Text;

namespace AngeloDotNet.Blazor.Ui.Data;

// CSV per le esportazioni: UTF-8 con BOM, fine riga CRLF, celle tra virgolette quando servono.
// Le celle che iniziano con un carattere che i fogli di calcolo leggono come formula vengono prefissate con un apostrofo.
internal static class UiCsv
{
    private const string LineEnding = "\r\n";

    private static readonly char[] FormulaPrefixes = ['=', '+', '-', '@', '\t', '\r'];

    // I valori sono scritti con la cultura invariante: il file è uno scambio, non un testo per l'utente
    internal static byte[] Build<TItem>(
        IEnumerable<TItem> rows,
        IReadOnlyList<(string Header, Func<TItem, object?> Value)> columns,
        char separator)
    {
        if (separator is '"' or '\r' or '\n')
        {
            throw new ArgumentException("Il separatore non può essere virgolette o un fine riga.", nameof(separator));
        }

        StringBuilder text = new();
        text.Append(string.Join(separator, columns.Select(column => Cell(column.Header, separator))));
        text.Append(LineEnding);

        foreach (TItem row in rows)
        {
            text.Append(string.Join(separator, columns.Select(column => Cell(Text(column.Value(row)), separator))));
            text.Append(LineEnding);
        }

        byte[] preamble = Encoding.UTF8.GetPreamble();
        byte[] body = Encoding.UTF8.GetBytes(text.ToString());
        return [.. preamble, .. body];
    }

    private static string Text(object? value) => value switch
    {
        null => string.Empty,
        IFormattable formattable => formattable.ToString(format: null, CultureInfo.InvariantCulture) ?? string.Empty,
        _ => value.ToString() ?? string.Empty,
    };

    private static string Cell(string text, char separator)
    {
        // La protezione prima delle virgolette: il prefisso non dipende dalla forma della cella
        string safe = text.Length > 0 && FormulaPrefixes.Contains(text[0]) ? "'" + text : text;
        bool needsQuotes = safe.IndexOfAny([separator, '"', '\r', '\n']) >= 0;
        return needsQuotes ? "\"" + safe.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"" : safe;
    }
}
