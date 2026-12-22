using AngeloDotNet.Blazor.Ui.Theming;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Theming;

/// <summary>
/// Test del servizio del tema.
/// </summary>
public sealed class UiThemeServiceTests
{
    [Fact]
    public async Task Initialize_applies_saved_mode_once()
    {
        FakeThemeStore store = new() { Saved = UiThemeMode.Dark };
        await using AsyncServiceScope scope = CreateScope(store);
        IUiThemeService service = scope.ServiceProvider.GetRequiredService<IUiThemeService>();
        int changes = 0;
        service.ModeChanged += () => changes++;

        await service.InitializeAsync(TestContext.Current.CancellationToken);
        await service.InitializeAsync(TestContext.Current.CancellationToken);

        Assert.Equal(UiThemeMode.Dark, service.Mode);
        Assert.Equal(1, changes);
        Assert.Equal(1, store.Reads);
    }

    [Theory]
    [InlineData(null)]
    [InlineData((UiThemeMode)99)]
    public async Task Initialize_keeps_default_when_saved_value_is_missing_or_unknown(UiThemeMode? saved)
    {
        await using AsyncServiceScope scope = CreateScope(new FakeThemeStore { Saved = saved });
        IUiThemeService service = scope.ServiceProvider.GetRequiredService<IUiThemeService>();

        await service.InitializeAsync(TestContext.Current.CancellationToken);

        Assert.Equal(UiThemeMode.System, service.Mode);
    }

    [Fact]
    public async Task Choice_made_while_loading_is_not_overwritten()
    {
        TaskCompletionSource<UiThemeMode?> pending = new();
        FakeThemeStore store = new() { Pending = pending.Task };
        await using AsyncServiceScope scope = CreateScope(store);
        IUiThemeService service = scope.ServiceProvider.GetRequiredService<IUiThemeService>();

        ValueTask loading = service.InitializeAsync(TestContext.Current.CancellationToken);
        await service.SetModeAsync(UiThemeMode.Light, TestContext.Current.CancellationToken);
        pending.SetResult(UiThemeMode.Dark);
        await loading;

        Assert.Equal(UiThemeMode.Light, service.Mode);
        Assert.Equal(UiThemeMode.Light, store.Saved);
    }

    [Fact]
    public async Task SetMode_rejects_unknown_value_without_saving()
    {
        FakeThemeStore store = new();
        await using AsyncServiceScope scope = CreateScope(store);
        IUiThemeService service = scope.ServiceProvider.GetRequiredService<IUiThemeService>();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            async () => await service.SetModeAsync((UiThemeMode)99, TestContext.Current.CancellationToken));

        Assert.Null(store.Saved);
    }

    // La registrazione dell'applicazione, fatta prima di AddAngeloUi, deve avere la precedenza
    private static AsyncServiceScope CreateScope(IUiThemeStore store)
    {
        ServiceCollection services = new();
        services.AddScoped(_ => store);
        services.AddAngeloUi();

        return services.BuildServiceProvider().CreateAsyncScope();
    }
}
