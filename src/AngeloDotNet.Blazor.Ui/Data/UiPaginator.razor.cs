using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Data;

/// <summary>
/// Paginatore: sposta la pagina e sceglie la dimensione. Le pagine partono da 1.
/// Il componente non cambia i parametri: l'applicazione li aggiorna con <c>@bind-PageNumber</c> e <c>@bind-PageSize</c>.
/// </summary>
public partial class UiPaginator
{
    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    /// <summary>Pagina corrente, a partire da 1.</summary>
    [Parameter]
    public int PageNumber { get; set; } = 1;

    /// <summary>Notifica il cambio di pagina.</summary>
    [Parameter]
    public EventCallback<int> PageNumberChanged { get; set; }

    /// <summary>Righe per pagina.</summary>
    [Parameter]
    public int PageSize { get; set; } = 10;

    /// <summary>Notifica il cambio di dimensione della pagina.</summary>
    [Parameter]
    public EventCallback<int> PageSizeChanged { get; set; }

    /// <summary>Dimensioni proposte nel selettore.</summary>
    [Parameter]
    public IReadOnlyList<int> PageSizeOptions { get; set; } = [10, 25, 50];

    /// <summary>Numero totale di righe.</summary>
    [Parameter, EditorRequired]
    public int TotalCount { get; set; }

    /// <summary>Disabilita i comandi.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    private int PageCount => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));

    private int CurrentPage => Math.Clamp(PageNumber, 1, PageCount);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (PageSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(PageSize), PageSize, "La dimensione della pagina è almeno 1.");
        }

        if (TotalCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(TotalCount), TotalCount, "Il totale non può essere negativo.");
        }
    }

    private Task FirstAsync() => GoToAsync(1);

    private Task PreviousAsync() => GoToAsync(CurrentPage - 1);

    private Task NextAsync() => GoToAsync(CurrentPage + 1);

    private Task LastAsync() => GoToAsync(PageCount);

    private Task GoToAsync(int page)
    {
        int target = Math.Clamp(page, 1, PageCount);
        return target == CurrentPage ? Task.CompletedTask : PageNumberChanged.InvokeAsync(target);
    }

    // Cambiare la dimensione riporta alla prima pagina, così la pagina non esce dal totale
    private async Task OnPageSizeChangedAsync(ChangeEventArgs args)
    {
        if (int.TryParse(args.Value?.ToString(), out int size) && size > 0 && size != PageSize)
        {
            await PageSizeChanged.InvokeAsync(size);
            await PageNumberChanged.InvokeAsync(1);
        }
    }
}
