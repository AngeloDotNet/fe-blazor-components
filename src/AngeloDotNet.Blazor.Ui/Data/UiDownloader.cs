using Microsoft.JSInterop;

namespace AngeloDotNet.Blazor.Ui.Data;

// Scarica un file generato dalla libreria: il modulo JS crea un Blob nel browser, i dati non passano dalla pagina
internal sealed class UiDownloader(IJSRuntime jsRuntime) : IAsyncDisposable
{
    internal const string ModulePath = "./_content/AngeloDotNet.Blazor.Ui/ui-download.js";

    private IJSObjectReference? _module;

    internal async Task SaveAsync(string fileName, byte[] content, string mimeType, CancellationToken cancellationToken)
    {
        _module ??= await jsRuntime.InvokeAsync<IJSObjectReference>("import", cancellationToken, ModulePath);
        await _module.InvokeVoidAsync("save", cancellationToken, fileName, content, mimeType);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_module is not null)
        {
            await _module.DisposeAsync();
            _module = null;
        }
    }
}
