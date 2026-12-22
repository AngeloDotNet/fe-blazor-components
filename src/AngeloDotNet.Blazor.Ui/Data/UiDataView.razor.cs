using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Data;

/// <summary>
/// Elenco di righe impaginato, con un template per ogni riga. Lavora su dati locali: per dati dal server si usa <see cref="UiTable{TItem}"/>.
/// </summary>
/// <typeparam name="TItem">Tipo della riga.</typeparam>
public partial class UiDataView<TItem>
{
    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    /// <summary>Righe da mostrare. Il componente non le modifica.</summary>
    [Parameter, EditorRequired]
    public IEnumerable<TItem>? Items { get; set; }

    /// <summary>Contenuto di una riga. Senza template la riga mostra il testo di <c>ToString()</c>.</summary>
    [Parameter]
    public RenderFragment<TItem>? ItemTemplate { get; set; }

    /// <summary>Righe per pagina iniziali.</summary>
    [Parameter]
    public int PageSize { get; set; } = 10;

    private List<TItem> _items = [];
    private List<TItem> _pageItems = [];
    private int _pageNumber = 1;
    private int _pageSize = 10;
    private int? _lastPageSizeParameter;
    private IEnumerable<TItem>? _lastItems;

    /// <inheritdoc />
    protected override void OnParametersSet()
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

        // Le righe si leggono solo: la pagina corrente viene riportata nei limiti se il numero di righe cambia
        if (!ReferenceEquals(Items, _lastItems))
        {
            _lastItems = Items;
            _items = (Items ?? []).ToList();
        }

        Paginate();
    }

    private void Paginate()
    {
        int pageCount = Math.Max(1, (int)Math.Ceiling(_items.Count / (double)_pageSize));
        _pageNumber = Math.Clamp(_pageNumber, 1, pageCount);
        _pageItems = _items.Skip((_pageNumber - 1) * _pageSize).Take(_pageSize).ToList();
    }

    private RenderFragment RenderItem(TItem item) =>
        ItemTemplate is not null
            ? ItemTemplate(item)
            : builder => builder.AddContent(0, item?.ToString());

    private Task OnPageChangedAsync(int page)
    {
        _pageNumber = page;
        Paginate();
        return Task.CompletedTask;
    }

    private Task OnPageSizeChangedAsync(int size)
    {
        _pageSize = size;
        _pageNumber = 1;
        Paginate();
        return Task.CompletedTask;
    }
}
