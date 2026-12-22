using AngeloDotNet.Blazor.Ui.Theming;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui;

/// <summary>
/// Componente da inserire una sola volta nell'applicazione, in un contesto interattivo:
/// applica il tema e ospita popover, dialog e notifiche.
/// </summary>
public sealed partial class UiProviders : ComponentBase, IAsyncDisposable
{
    private readonly CancellationTokenSource _disposal = new();

    private DeviceThemeWatcher? _deviceTheme;
    private MudTheme? _theme;
    private bool _systemIsDark;
    private bool _releaseBoot;

    [Inject]
    private IUiThemeService ThemeService { get; set; } = default!;

    [Inject]
    private UiThemeOptions ThemeOptions { get; set; } = default!;

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    // Il tema del dispositivo si segue sempre, ma conta solo in modalità "Sistema"
    private bool IsDarkMode => ThemeService.Mode switch
    {
        UiThemeMode.Dark => true,
        UiThemeMode.Light => false,
        _ => _systemIsDark
    };

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        ThemeService.ModeChanged -= OnModeChanged;
        await _disposal.CancelAsync();

        if (_deviceTheme is not null)
        {
            await _deviceTheme.DisposeAsync();
        }

        _disposal.Dispose();
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        _theme = MudThemeFactory.Create(ThemeOptions);
        ThemeService.ModeChanged += OnModeChanged;
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // JavaScript è disponibile solo dopo il rendering interattivo, mai durante il prerendering.
        // Il tema di avvio si toglie un rendering dopo quello che ha applicato la preferenza, o si vedrebbe un lampo
        if (_releaseBoot && _deviceTheme is not null)
        {
            _releaseBoot = false;

            try
            {
                await _deviceTheme.ReleaseBootAsync(_disposal.Token);
            }
            catch (JSDisconnectedException)
            {
                // L'utente ha lasciato la pagina: l'attributo sparisce con lei
            }

            return;
        }

        if (!firstRender)
        {
            return;
        }

        CancellationToken cancellationToken = _disposal.Token;

        try
        {
            _deviceTheme = new DeviceThemeWatcher(JSRuntime, OnDeviceThemeChangedAsync);
            _systemIsDark = await _deviceTheme.StartAsync(cancellationToken);
            await ThemeService.InitializeAsync(cancellationToken);
            _releaseBoot = true;
            StateHasChanged();
        }
        catch (JSDisconnectedException)
        {
            // L'utente ha lasciato la pagina durante il caricamento: non c'è più nulla da aggiornare
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Il componente è stato eliminato durante il caricamento
        }
    }

    private Task OnDeviceThemeChangedAsync(bool isDark) => InvokeAsync(() =>
    {
        _systemIsDark = isDark;
        StateHasChanged();
    });

    // L'evento può arrivare fuori dal contesto di sincronizzazione del componente
    private void OnModeChanged() => _ = InvokeAsync(StateHasChanged);
}
