using AngeloDotNet.Blazor.Ui.Data;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Data;

/// <summary>
/// Test di <see cref="UiCsv"/>: separatore, virgolette, protezione dalla formula injection, BOM e fine riga.
/// </summary>
public sealed class UiCsvTests
{
    private static readonly (string Header, Func<Row, object?> Value)[] Columns =
    [
        ("Nome", row => row.Name),
        ("Importo", row => row.Amount),
    ];

    [Fact]
    public void The_file_starts_with_the_utf8_byte_order_mark()
    {
        byte[] content = UiCsv.Build([new Row("Anna", 3.5m)], Columns, ';');

        Assert.Equal([0xEF, 0xBB, 0xBF], content.Take(3));
    }

    [Fact]
    public void Headers_and_rows_use_the_separator_and_crlf_endings()
    {
        string text = Text(UiCsv.Build([new Row("Anna", 3.5m), new Row("Luca", 10m)], Columns, ';'));

        Assert.Equal("Nome;Importo\r\nAnna;3.5\r\nLuca;10\r\n", text);
    }

    [Fact]
    public void Numbers_use_the_invariant_culture()
    {
        string text = Text(UiCsv.Build([new Row("Anna", 1234.5m)], Columns, ';'));

        Assert.Contains(";1234.5\r\n", text, StringComparison.Ordinal);
    }

    [Fact]
    public void A_cell_with_the_separator_or_a_line_break_is_quoted_and_quotes_are_doubled()
    {
        string text = Text(UiCsv.Build([new Row("Rossi; \"Mario\"\nVia", 1m)], Columns, ';'));

        Assert.Contains("\"Rossi; \"\"Mario\"\"\nVia\";1\r\n", text, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("=1+1")]
    [InlineData("+cmd")]
    [InlineData("-2")]
    [InlineData("@SUM(A1)")]
    [InlineData("\tfoo")]
    public void Cells_that_a_spreadsheet_reads_as_formulas_are_prefixed(string value)
    {
        string text = Text(UiCsv.Build([new Row(value, 1m)], Columns, ';'));

        Assert.StartsWith("'" + value, text.Split("\r\n")[1], StringComparison.Ordinal);
    }

    [Fact]
    public void A_header_is_protected_from_formulas_too()
    {
        (string Header, Func<Row, object?> Value)[] columns = [("=HYPERLINK()", row => row.Name)];

        string text = Text(UiCsv.Build<Row>([], columns, ';'));

        Assert.Equal("'=HYPERLINK()\r\n", text);
    }

    [Fact]
    public void A_null_value_is_an_empty_cell()
    {
        string text = Text(UiCsv.Build([new Row(null!, 1m)], Columns, ';'));

        Assert.Equal("Nome;Importo\r\n;1\r\n", text);
    }

    [Fact]
    public void Text_that_looks_like_markup_is_kept_as_plain_text()
    {
        string text = Text(UiCsv.Build([new Row("<img src=x onerror=alert(1)>", 1m)], Columns, ';'));

        Assert.Contains("<img src=x onerror=alert(1)>;1", text, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData('"')]
    [InlineData('\n')]
    [InlineData('\r')]
    public void A_separator_that_breaks_the_file_is_rejected(char separator) => Assert.Throws<ArgumentException>(() => UiCsv.Build<Row>([], Columns, separator));

    private static string Text(byte[] content) => System.Text.Encoding.UTF8.GetString(content, 3, content.Length - 3);

    private sealed record Row(string Name, decimal Amount);
}
