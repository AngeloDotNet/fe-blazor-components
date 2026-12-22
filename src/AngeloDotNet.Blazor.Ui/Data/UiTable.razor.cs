using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Data;

/// <summary>
/// Tabella con colonne figlie: filtro, ordinamento, paginazione e selezione. Lavora su dati locali (<see cref="Items"/>)
/// o dal server (<see cref="ServerData"/>), che riceve filtro, ordinamento e pagina e annulla le richieste superate.
/// </summary>
/// <typeparam name="TItem">Tipo della riga.</typeparam>
[CascadingTypeParameter(nameof(TItem))]
public partial class UiTable<TItem> : IDisposable, IAsyncDisposable
{
    // Attesa dopo l'ultimo tasto nel filtro: evita una richiesta a ogni lettera
    private const int FilterDelayMilliseconds = 300;

    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    [Inject]
    private IJSRuntime JsRuntime { get; set; } = null!;

    /// <summary>Colonne della tabella.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Righe locali. Ignorate se è presente <see cref="ServerData"/>.</summary>
    [Parameter]
    public IEnumerable<TItem>? Items { get; set; }

    /// <summary>
    /// Pagina di dati dal server. Riceve filtro, ordinamento e pagina, e il <see cref="CancellationToken"/> annullato
    /// quando una richiesta più recente la rende superata.
    /// </summary>
    [Parameter]
    public Func<UiTableRequest, CancellationToken, Task<UiPage<TItem>>>? ServerData { get; set; }

    /// <summary>Righe per pagina iniziali.</summary>
    [Parameter]
    public int PageSize { get; set; } = 10;

    /// <summary>Modo di selezione delle righe.</summary>
    [Parameter]
    public UiSelectionMode SelectionMode { get; set; } = UiSelectionMode.None;

    /// <summary>Righe selezionate. Si usa con <c>@bind-SelectedItems</c>.</summary>
    [Parameter]
    public IReadOnlyList<TItem>? SelectedItems { get; set; }

    /// <summary>Notifica la nuova selezione.</summary>
    [Parameter]
    public EventCallback<IReadOnlyList<TItem>> SelectedItemsChanged { get; set; }

    /// <summary>Mostra il pulsante per esportare in CSV le righe che corrispondono al filtro, in tutte le pagine.</summary>
    [Parameter]
    public bool Exportable { get; set; }

    /// <summary>Nome del file CSV esportato.</summary>
    [Parameter]
    public string ExportFileName { get; set; } = "export.csv";

    /// <summary>Separatore delle colonne nel CSV. Il default è il punto e virgola.</summary>
    [Parameter]
    public char CsvSeparator { get; set; } = ';';

    /// <summary>
    /// Con dati dal server, restituisce tutte le righe che corrispondono a filtro e ordinamento, per l'esportazione.
    /// La richiesta ha <see cref="UiTableRequest.PageNumber"/> 1 e <see cref="UiTableRequest.PageSize"/> <see cref="int.MaxValue"/>.
    /// Senza questa funzione con dati dal server l'esportazione non è disponibile.
    /// </summary>
    [Parameter]
    public Func<UiTableRequest, CancellationToken, Task<IReadOnlyList<TItem>>>? ServerExport { get; set; }

    private readonly List<UiTableColumn<TItem>> _columns = [];
    private readonly List<TItem> _selected = [];

    // Righe locali dopo filtro e ordinamento, prima della pagina: sono quelle che l'esportazione scrive
    private List<TItem> _filteredRows = [];

    // Annullato alla dismissione: un'esportazione in corso dal server non sopravvive al componente
    private readonly CancellationTokenSource _lifetime = new();
    private UiDownloader? _downloader;

    private IReadOnlyList<TItem> _pageItems = [];
    private int _totalCount;
    private int _pageNumber = 1;
    private int _pageSize = 10;
    private int? _lastPageSizeParameter;

    private UiTableColumn<TItem>? _sortColumn;
    private UiSortDirection _sortDirection = UiSortDirection.None;
    private string? _filter;

    private bool _loading;
    private bool _loaded;
    private IReadOnlyList<TItem>? _selectedParameter;

    // Ogni richiesta dal server ha un numero: una risposta non più attuale non sovrascrive quella nuova
    private int _version;
    private CancellationTokenSource? _requestCancellation;
    private CancellationTokenSource? _filterCancellation;

    private bool AllPageSelected => _pageItems.Count > 0 && _pageItems.All(IsSelected);

    /// <inheritdoc />
    protected override async Task OnParametersSetAsync()
    {
        if (PageSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(PageSize), PageSize, "La dimensione della pagina è almeno 1.");
        }

        if (_lastPageSizeParameter != PageSize)
        {
            _lastPageSizeParameter = PageSize;
            _pageSize = PageSize;
        }

        // La selezione del genitore sostituisce quella interna solo quando il genitore la cambia
        if (SelectedItems is not null && !ReferenceEquals(SelectedItems, _selectedParameter))
        {
            _selectedParameter = SelectedItems;
            _selected.Clear();
            _selected.AddRange(SelectedItems);
        }

        if (ServerData is null)
        {
            ApplyLocal();
        }
        else if (!_loaded)
        {
            _loaded = true;
            await ReloadAsync();
        }
    }

    /// <summary>Annulla le richieste e il filtro in corso.</summary>
    public void Dispose()
    {
        _lifetime.Cancel();
        _lifetime.Dispose();
        _requestCancellation?.Cancel();
        _requestCancellation?.Dispose();
        _filterCancellation?.Cancel();
        _filterCancellation?.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        Dispose();
        if (_downloader is not null)
        {
            await _downloader.DisposeAsync();
        }

        GC.SuppressFinalize(this);
    }

    // Il pulsante c'è solo se l'esportazione può avere tutte le righe: con dati dal server serve ServerExport
    private bool CanExport => Exportable && (ServerData is null || ServerExport is not null);

    // Esporta le righe filtrate e ordinate di tutte le pagine, con le colonne che hanno un valore
    private async Task ExportAsync()
    {
        IReadOnlyList<TItem> rows = ServerData is null
            ? _filteredRows
            : await ServerExport!(CreateExportRequest(), _lifetime.Token);

        List<(string Header, Func<TItem, object?> Value)> columns = [];
        foreach (UiTableColumn<TItem> column in _columns)
        {
            if (column.Value is { } value)
            {
                columns.Add((column.Header, value));
            }
        }

        byte[] content = UiCsv.Build(rows, columns, CsvSeparator);
        _downloader ??= new UiDownloader(JsRuntime);
        await _downloader.SaveAsync(ExportFileName, content, "text/csv;charset=utf-8", _lifetime.Token);
    }

    private UiTableRequest CreateExportRequest() => new(
        1,
        int.MaxValue,
        _sortColumn is null || _sortDirection == UiSortDirection.None ? null : _sortColumn.SortKey,
        _sortDirection,
        string.IsNullOrWhiteSpace(_filter) ? null : _filter);

    internal void Register(UiTableColumn<TItem> column)
    {
        if (column.NeedsValueForLocalData && ServerData is null)
        {
            throw new InvalidOperationException($"La colonna «{column.Header}» ordina i dati locali e ha bisogno di Value.");
        }

        if (!_columns.Contains(column))
        {
            _columns.Add(column);
            StateHasChanged();
        }
    }

    internal void Unregister(UiTableColumn<TItem> column) => _columns.Remove(column);

    // Filtro, ordinamento e paginazione sulle righe locali: si lavora su copie, i dati dell'applicazione non cambiano
    private void ApplyLocal()
    {
        IEnumerable<TItem> rows = Items ?? [];

        if (!string.IsNullOrWhiteSpace(_filter))
        {
            rows = rows.Where(MatchesFilter);
        }

        if (_sortColumn?.Value is { } key && _sortDirection != UiSortDirection.None)
        {
            rows = _sortDirection == UiSortDirection.Ascending
                ? rows.OrderBy(key, UiValueComparer.Instance)
                : rows.OrderByDescending(key, UiValueComparer.Instance);
        }

        List<TItem> all = rows.ToList();
        _filteredRows = all;
        _totalCount = all.Count;
        int pageCount = Math.Max(1, (int)Math.Ceiling(all.Count / (double)_pageSize));
        _pageNumber = Math.Clamp(_pageNumber, 1, pageCount);
        _pageItems = all.Skip((_pageNumber - 1) * _pageSize).Take(_pageSize).ToList();
    }

    private bool MatchesFilter(TItem item) =>
        _columns.Any(column => column.Value is { } value
            && (value(item)?.ToString() ?? string.Empty).Contains(_filter!, StringComparison.CurrentCultureIgnoreCase));

    // Dati dal server: la richiesta più recente annulla quella precedente, una risposta superata viene scartata
    private async Task ReloadAsync()
    {
        if (ServerData is null)
        {
            return;
        }

        _requestCancellation?.Cancel();
        _requestCancellation?.Dispose();
        CancellationTokenSource cancellation = _requestCancellation = new CancellationTokenSource();
        int version = ++_version;
        _loading = true;

        try
        {
            UiPage<TItem> page = await ServerData(CreateRequest(), cancellation.Token);
            if (version != _version)
            {
                return;
            }

            _pageItems = page.Items;
            _totalCount = page.TotalCount;
            _pageNumber = page.PageNumber;
            _pageSize = page.PageSize;
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            return;
        }
        finally
        {
            if (version == _version)
            {
                _loading = false;
            }
        }
    }

    private UiTableRequest CreateRequest() => new(
        _pageNumber,
        _pageSize,
        _sortColumn is null || _sortDirection == UiSortDirection.None ? null : _sortColumn.SortKey,
        _sortDirection,
        string.IsNullOrWhiteSpace(_filter) ? null : _filter);

    private async Task ApplyAsync()
    {
        if (ServerData is null)
        {
            ApplyLocal();
        }
        else
        {
            await ReloadAsync();
        }
    }

    // Il filtro si legge senza legarlo al valore dell'input: ogni tasto ridisegnerebbe il campo e sposterebbe il cursore
    private async Task OnFilterInputAsync(ChangeEventArgs args)
    {
        _filterCancellation?.Cancel();
        _filterCancellation?.Dispose();
        CancellationTokenSource cancellation = _filterCancellation = new CancellationTokenSource();
        string? text = args.Value?.ToString();

        try
        {
            await Task.Delay(TimeSpan.FromMilliseconds(FilterDelayMilliseconds), cancellation.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        _filter = text;
        _pageNumber = 1;
        await ApplyAsync();
        StateHasChanged();
    }

    private async Task ToggleSortAsync(UiTableColumn<TItem> column)
    {
        if (!column.Sortable)
        {
            return;
        }

        // Crescente, poi decrescente, poi nessun ordinamento
        if (_sortColumn == column && _sortDirection == UiSortDirection.Ascending)
        {
            _sortDirection = UiSortDirection.Descending;
        }
        else if (_sortColumn == column && _sortDirection == UiSortDirection.Descending)
        {
            _sortColumn = null;
            _sortDirection = UiSortDirection.None;
        }
        else
        {
            _sortColumn = column;
            _sortDirection = UiSortDirection.Ascending;
        }

        _pageNumber = 1;
        await ApplyAsync();
    }

    private async Task OnPageChangedAsync(int page)
    {
        _pageNumber = page;
        await ApplyAsync();
    }

    private async Task OnPageSizeChangedAsync(int size)
    {
        _pageSize = size;
        _pageNumber = 1;
        await ApplyAsync();
    }

    private async Task OnRowClickAsync(TableRowClickEventArgs<TItem> args)
    {
        if (SelectionMode != UiSelectionMode.One)
        {
            return;
        }

        if (args.Item is { } item)
        {
            _selected.Clear();
            _selected.Add(item);
        }

        await NotifySelectionAsync();
    }

    private async Task ToggleRowAsync(TItem item, bool selected)
    {
        SetSelected(item, selected);
        await NotifySelectionAsync();
    }

    private async Task TogglePageAsync(bool selected)
    {
        foreach (TItem item in _pageItems)
        {
            SetSelected(item, selected);
        }

        await NotifySelectionAsync();
    }

    private void SetSelected(TItem item, bool selected)
    {
        if (selected && !_selected.Contains(item))
        {
            _selected.Add(item);
        }
        else if (!selected)
        {
            _selected.Remove(item);
        }
    }

    private async Task NotifySelectionAsync() => await SelectedItemsChanged.InvokeAsync(_selected.ToList());

    private bool IsSelected(TItem item) => _selected.Contains(item);

    private static bool IsChecked(ChangeEventArgs args) => args.Value is true;

    private string SortLabel(UiTableColumn<TItem> column) => Interceptor.Handle("UiTable_SortBy", column.Header).Value;
}
