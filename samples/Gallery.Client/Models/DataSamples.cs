using AngeloDotNet.Blazor.Ui;

namespace Gallery.Client.Models;

/// <summary>
/// Riga di esempio per le tabelle e l'elenco della galleria.
/// </summary>
public sealed record DataPerson(string Name, string City, int Age);

/// <summary>
/// Voce di esempio per l'albero della galleria.
/// </summary>
public sealed record DataDepartment(string Name, IReadOnlyList<DataDepartment> Children);

/// <summary>
/// Dati fissi della galleria, con filtro, ordinamento e pagina come li farebbe un server.
/// </summary>
public static class SampleData
{
    /// <summary>Quindici persone, in ordine di inserimento.</summary>
    public static IReadOnlyList<DataPerson> People { get; } =
    [
        new("Anna Bianchi", "Milano", 34),
        new("Luca Rossi", "Roma", 27),
        new("Giulia Verdi", "Torino", 45),
        new("Marco Neri", "Napoli", 31),
        new("Sara Gialli", "Bologna", 29),
        new("Paolo Blu", "Firenze", 52),
        new("Chiara Viola", "Genova", 38),
        new("Davide Marrone", "Palermo", 23),
        new("Elena Grigi", "Venezia", 41),
        new("Federico Arancio", "Bari", 36),
        new("Laura Rosa", "Verona", 48),
        new("Matteo Celeste", "Trieste", 25),
        new("Silvia Oro", "Parma", 33),
        new("Simone Argento", "Cagliari", 58),
        new("Valentina Smeraldo", "Ancona", 30),
    ];

    /// <summary>Un reparto con due sotto-reparti, per l'albero.</summary>
    public static IReadOnlyList<DataDepartment> Departments { get; } =
    [
        new("Vendite", [new("Nord", []), new("Sud", [])]),
        new("Amministrazione", [new("Contabilità", []), new("Personale", [])]),
    ];

    /// <summary>Righe il cui nome o la cui città contengono il testo, senza distinguere maiuscole e minuscole.</summary>
    public static IReadOnlyList<DataPerson> Filtered(string? filter) =>
        string.IsNullOrWhiteSpace(filter)
            ? People
            : People.Where(person => person.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)
                || person.City.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();

    /// <summary>Ordina per la colonna indicata; senza colonna le righe restano nell'ordine di partenza.</summary>
    public static IReadOnlyList<DataPerson> Sorted(IReadOnlyList<DataPerson> rows, string? sortBy, UiSortDirection direction)
    {
        bool descending = direction == UiSortDirection.Descending;
        return (sortBy, descending) switch
        {
            ("Name", false) => rows.OrderBy(person => person.Name).ToList(),
            ("Name", true) => rows.OrderByDescending(person => person.Name).ToList(),
            ("City", false) => rows.OrderBy(person => person.City).ToList(),
            ("City", true) => rows.OrderByDescending(person => person.City).ToList(),
            ("Age", false) => rows.OrderBy(person => person.Age).ToList(),
            ("Age", true) => rows.OrderByDescending(person => person.Age).ToList(),
            _ => rows,
        };
    }
}
