using System.Diagnostics.CodeAnalysis;
using Microsoft.JSInterop;

namespace AngeloDotNet.Blazor.Ui.Theming;

// Stato restituito dal modulo JavaScript all'avvio dell'ascolto
internal readonly record struct DeviceThemeSubscription(int Id, bool IsDark);

// Segue il tema del dispositivo; ha un solo proprietario, che lo avvia una volta e poi lo elimina
internal sealed class DeviceThemeWatcher : IAsyncDisposable
{
    private readonly IJSRuntime _jsRuntime;
    private readonly Func<bool, Task> _onChange;

    private DotNetObjectReference<DeviceThemeWatcher>? _reference;
    private IJSObjectReference? _module;
    private int? _subscriptionId;
    private bool _disposed;

    // Il metodo è richiamato solo da JavaScript: va preservato dal trimming di WebAssembly
    [DynamicDependency(nameof(OnDeviceThemeChanged))]
    public DeviceThemeWatcher(IJSRuntime jsRuntime, Func<bool, Task> onChange)
    {
        _jsRuntime = jsRuntime;
        _onChange = onChange;
    }

    /// <summary>Inizia l'ascolto e restituisce il tema attuale del dispositivo.</summary>
    public async ValueTask<bool> StartAsync(CancellationToken cancellationToken)
    {
        _module = await _jsRuntime.InvokeAsync<IJSObjectReference>(
            "import", cancellationToken, LocalStorageUiThemeStore.ModulePath);
        _reference = DotNetObjectReference.Create(this);

        DeviceThemeSubscription subscription =
            await _module.InvokeAsync<DeviceThemeSubscription>("watchDevice", cancellationToken, _reference);
        _subscriptionId = subscription.Id;

        return subscription.IsDark;
    }

    /// <summary>Toglie il tema scelto dallo script di avvio; ha effetto solo dopo <see cref="StartAsync"/>.</summary>
    public ValueTask ReleaseBootAsync(CancellationToken cancellationToken) =>
        _module?.InvokeVoidAsync("releaseBoot", cancellationToken) ?? ValueTask.CompletedTask;

    [JSInvokable]
    public Task OnDeviceThemeChanged(bool isDark) => _disposed ? Task.CompletedTask : _onChange(isDark);

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        try
        {
            if (_module is not null)
            {
                if (_subscriptionId is int id)
                {
                    await _module.InvokeVoidAsync("unwatchDevice", id);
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
}
