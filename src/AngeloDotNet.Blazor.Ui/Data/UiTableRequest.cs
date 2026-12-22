namespace AngeloDotNet.Blazor.Ui.Data;

/// <summary>
/// Richiesta di una pagina di dati al server, con i nomi di paginazione del contratto API.
/// </summary>
/// <param name="PageNumber">Numero della pagina, a partire da 1.</param>
/// <param name="PageSize">Dimensione della pagina.</param>
/// <param name="SortBy">Colonna di ordinamento, o <see langword="null"/>.</param>
/// <param name="SortDirection">Verso dell'ordinamento.</param>
/// <param name="Filter">Testo del filtro, o <see langword="null"/> se assente.</param>
public sealed record UiTableRequest(int PageNumber, int PageSize, string? SortBy, UiSortDirection SortDirection, string? Filter);
