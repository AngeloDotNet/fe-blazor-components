namespace AngeloDotNet.Blazor.Ui.Data;

/// <summary>
/// Pagina di dati restituita dal server: righe, totale complessivo e pagina con la dimensione effettive.
/// </summary>
/// <typeparam name="T">Tipo della riga.</typeparam>
/// <param name="Items">Righe della pagina.</param>
/// <param name="TotalCount">Numero totale di righe che corrispondono al filtro.</param>
/// <param name="PageNumber">Numero della pagina, a partire da 1.</param>
/// <param name="PageSize">Dimensione della pagina.</param>
public sealed record UiPage<T>(IReadOnlyList<T> Items, int TotalCount, int PageNumber, int PageSize);
