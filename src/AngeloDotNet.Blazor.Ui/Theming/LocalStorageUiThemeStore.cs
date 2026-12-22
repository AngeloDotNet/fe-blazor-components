using Microsoft.JSInterop;

namespace AngeloDotNet.Blazor.Ui.Theming;

internal sealed class LocalStorageUiThemeStore(IJSRuntime jsRuntime) : IUiThemeStore, IAsyncDisposable
{
    internal const string ModulePath = "./_content/AngeloDotNet.Blazor.Ui/ui-theme.js";

    private IJSObjectReference? _module;

    public async ValueTask<UiThemeMode?> GetAsync(CancellationToken cancellationToken = default)
    {
        IJSObjectReference module = await GetModuleAsync(cancellationToken);
        string? value = await module.InvokeAsync<string?>("read", cancellationToken);

        // Il valore letto dal browser è un input non fidato: si accettano solo quelli noti
        return value switch
        {
            "system" => UiThemeMode.System,
            "light" => UiThemeMode.Light,
            "dark" => UiThemeMode.Dark,
            _ => null
        };
    }

    public async ValueTask SetAsync(UiThemeMode mode, CancellationToken cancellationToken = default)
    {
        string value = mode switch
        {
            UiThemeMode.Light => "light",
            UiThemeMode.Dark => "dark",
            _ => "system"
        };

        IJSObjectReference module = await GetModuleAsync(cancellationToken);
        await module.InvokeVoidAsync("write", cancellationToken, value);
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is null)
        {
            return;
        }

        try
        {
            await _module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // Il circuito è già chiuso: il browser ha rilasciato il modulo insieme alla pagina
        }
    }

    private async ValueTask<IJSObjectReference> GetModuleAsync(CancellationToken cancellationToken) =>
        _module ??= await jsRuntime.InvokeAsync<IJSObjectReference>("import", cancellationToken, ModulePath);
}
