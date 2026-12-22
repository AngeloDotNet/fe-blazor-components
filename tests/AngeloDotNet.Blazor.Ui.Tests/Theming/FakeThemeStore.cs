using AngeloDotNet.Blazor.Ui.Theming;

namespace AngeloDotNet.Blazor.Ui.Tests.Theming;

internal sealed class FakeThemeStore : IUiThemeStore
{
    public UiThemeMode? Saved { get; set; }

    public Task<UiThemeMode?>? Pending { get; set; }

    public int Reads { get; private set; }

    public async ValueTask<UiThemeMode?> GetAsync(CancellationToken cancellationToken = default)
    {
        Reads++;

        return Pending is null ? Saved : await Pending;
    }

    public ValueTask SetAsync(UiThemeMode mode, CancellationToken cancellationToken = default)
    {
        Saved = mode;

        return ValueTask.CompletedTask;
    }
}
