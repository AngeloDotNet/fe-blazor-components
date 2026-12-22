using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Data;

/// <summary>
/// Colonna di <see cref="UiTable{TItem}"/>. Non ha markup: la tabella la legge per intestazione, ordinamento, filtro, esportazione e celle.
/// </summary>
/// <typeparam name="TItem">Tipo della riga.</typeparam>
public partial class UiTableColumn<TItem> : ComponentBase, IDisposable
{
    [CascadingParameter]
    private UiTable<TItem>? Table { get; set; }

    /// <summary>Intestazione della colonna.</summary>
    [Parameter, EditorRequired]
    public string Header { get; set; } = string.Empty;

    /// <summary>Se <c>true</c>, l'intestazione ordina la tabella.</summary>
    [Parameter]
    public bool Sortable { get; set; }

    /// <summary>
    /// Nome della colonna per l'ordinamento lato server. Senza valore si usa <see cref="Header"/>.
    /// </summary>
    [Parameter]
    public string? SortBy { get; set; }

    /// <summary>
    /// Valore della colonna per dati locali: serve a filtrare, ordinare e esportare. Con dati dal server serve solo per filtrare
    /// e esportare localmente, altrimenti può essere omesso.
    /// </summary>
    [Parameter]
    public Func<TItem, object?>? Value { get; set; }

    /// <summary>Contenuto della cella. Senza template la cella mostra il <see cref="Value"/> come testo.</summary>
    [Parameter]
    public RenderFragment<TItem>? Template { get; set; }

    internal string SortKey => SortBy ?? Header;

    internal bool NeedsValueForLocalData => Sortable && Value is null;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        if (Table is null)
        {
            throw new InvalidOperationException("UiTableColumn va usato dentro un UiTable.");
        }

        Table.Register(this);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Table?.Unregister(this);
        GC.SuppressFinalize(this);
    }

    internal RenderFragment RenderCell(TItem item) =>
        Template is not null
            ? Template(item)
            : builder => builder.AddContent(0, Value?.Invoke(item)?.ToString());
}
