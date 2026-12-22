using Bunit;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests;

/// <summary>
/// Base dei test dei componenti: libreria registrata e chiamate JavaScript simulate.
/// </summary>
public abstract class ComponentTestContext : BunitContext, IAsyncLifetime
{
    protected ComponentTestContext()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddAngeloUi();
    }

    /// <inheritdoc />
    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    // MudBlazor registra servizi solo IAsyncDisposable: il contesto va eliminato in modo asincrono
    async ValueTask IAsyncDisposable.DisposeAsync()
    {
        await DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
