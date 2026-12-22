using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.JSInterop;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Layout;

/// <summary>
/// Struttura dell'applicazione: barra in alto, sidebar richiudibile, contenuto principale e piè di pagina.
/// Su schermo largo la sidebar sta accanto al contenuto; su schermo stretto si apre sopra, come pannello laterale,
/// e si chiude alla scelta di una voce o al cambio di pagina. Richiede <see cref="UiProviders"/>.
/// </summary>
public sealed partial class UiAppShell : IAsyncDisposable
{
    private readonly string _sidebarId = $"ui-sidebar-{Guid.NewGuid():N}";

    private bool _sidebarOpen = true;
    private bool _drawerOpen;

    // Ultimo valore ricevuto: un nuovo render con lo stesso valore non annulla la scelta dell'utente
    private bool? _received;
    private DotNetObjectReference<UiAppShell>? _reference;
    private IJSObjectReference? _module;
    private int? _watcherId;
    private bool _disposed;

    [Inject]
    private NavigationManager Navigation { get; set; } = null!;

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = null!;

    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    /// <summary>Nome dell'applicazione, nella barra in alto e in testa al pannello laterale.</summary>
    [Parameter]
    [EditorRequired]
    public string Title { get; set; } = null!;

    /// <summary>Contenuto della sidebar, di norma una <see cref="UiSidebar"/>. Senza, non c'è né sidebar né pulsante.</summary>
    [Parameter]
    public RenderFragment? Sidebar { get; set; }

    /// <summary>Se la sidebar è aperta su schermo largo.</summary>
    [Parameter]
    public bool SidebarOpen { get; set; } = true;

    /// <summary>Generato quando l'utente apre o richiude la sidebar su schermo largo.</summary>
    [Parameter]
    public EventCallback<bool> SidebarOpenChanged { get; set; }

    /// <summary>Larghezza della sidebar su schermo largo, in pixel.</summary>
    [Parameter]
    public int SidebarWidth { get; set; } = 256;

    /// <summary>Comandi a destra nella barra in alto.</summary>
    [Parameter]
    public RenderFragment? Actions { get; set; }

    /// <summary>Contenuto della pagina, dentro l'elemento <c>main</c>.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Piè di pagina.</summary>
    [Parameter]
    public RenderFragment? Footer { get; set; }

    private string ToggleLabel => Interceptor.Handle("UiAppShell_ToggleSidebar").Value;

    /// <summary>Chiude il pannello quando la finestra diventa larga: la sidebar è già accanto al contenuto.</summary>
    [JSInvokable]
    public Task OnWideScreen() => CloseDrawerAsync();

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        _disposed = true;
        Navigation.LocationChanged -= OnLocationChanged;

        try
        {
            if (_module is not null)
            {
                if (_watcherId is int id)
                {
                    await _module.InvokeVoidAsync("unwatchWide", id);
                }

                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // Il circuito è già chiuso: il browser ha rilasciato l'ascolto insieme alla pagina
        }
        finally
        {
            _reference?.Dispose();
        }
    }

    internal Task CloseDrawerAsync() => InvokeAsync(() =>
    {
        if (_drawerOpen && !_disposed)
        {
            _drawerOpen = false;
            StateHasChanged();
        }
    });

    /// <inheritdoc />
    protected override void OnInitialized() => Navigation.LocationChanged += OnLocationChanged;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_received != SidebarOpen)
        {
            _received = SidebarOpen;
            _sidebarOpen = SidebarOpen;
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender || Sidebar is null)
        {
            return;
        }

        try
        {
            _module = await JSRuntime.InvokeAsync<IJSObjectReference>("import", "./_content/AngeloDotNet.Blazor.Ui/ui-shell.js");
            _reference = DotNetObjectReference.Create(this);
            _watcherId = await _module.InvokeAsync<int>("watchWide", _reference);
        }
        catch (JSDisconnectedException)
        {
            // L'utente ha lasciato la pagina durante il caricamento
        }
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs args) => _ = CloseDrawerAsync();

    private async Task ToggleSidebarAsync()
    {
        _sidebarOpen = !_sidebarOpen;
        await SidebarOpenChanged.InvokeAsync(_sidebarOpen);
    }
}
