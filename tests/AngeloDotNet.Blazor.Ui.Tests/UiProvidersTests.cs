using AngeloDotNet.Blazor.Ui.Tests.Theming;
using AngeloDotNet.Blazor.Ui.Theming;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using MudBlazor;
using MudBlazor.Extensions;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests;

/// <summary>
/// Test di <see cref="UiProviders"/> e dello store predefinito del tema.
/// </summary>
public sealed class UiProvidersTests : BunitContext, IAsyncLifetime
{
    private const string ModulePath = "./_content/AngeloDotNet.Blazor.Ui/ui-theme.js";

    private readonly FakeThemeStore _store = new();

    public ValueTask InitializeAsync()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        return ValueTask.CompletedTask;
    }

    // MudBlazor registra servizi solo IAsyncDisposable: il contesto va eliminato in modo asincrono
    ValueTask IAsyncDisposable.DisposeAsync() => DisposeAsync();

    [Fact]
    public void Renders_a_single_instance_of_each_provider()
    {
        UseFakeStore();

        IRenderedComponent<UiProviders> cut = Render<UiProviders>();

        Assert.Single(cut.FindComponents<MudThemeProvider>());
        Assert.Single(cut.FindComponents<MudPopoverProvider>());
        Assert.Single(cut.FindComponents<MudDialogProvider>());
        Assert.Single(cut.FindComponents<MudSnackbarProvider>());
    }

    [Fact]
    public void Applies_saved_mode_and_follows_later_changes()
    {
        _store.Saved = UiThemeMode.Dark;
        UseFakeStore();

        IRenderedComponent<UiProviders> cut = Render<UiProviders>();
        MudThemeProvider provider = cut.FindComponent<MudThemeProvider>().Instance;

        cut.WaitForAssertion(() => Assert.True(provider.GetState(x => x.IsDarkMode)));

        IUiThemeService service = Services.GetRequiredService<IUiThemeService>();
        cut.InvokeAsync(async () => await service.SetModeAsync(UiThemeMode.Light));

        cut.WaitForAssertion(() => Assert.False(cut.FindComponent<MudThemeProvider>().Instance.GetState(x => x.IsDarkMode)));
    }

    // L'ascolto di MudBlazor inizia tardi e sovrascriverebbe una scelta esplicita: resta sempre spento
    [Theory]
    [InlineData(UiThemeMode.System)]
    [InlineData(UiThemeMode.Light)]
    [InlineData(UiThemeMode.Dark)]
    public void Never_uses_the_underlying_device_theme_watcher(UiThemeMode saved)
    {
        _store.Saved = saved;
        UseFakeStore();

        IRenderedComponent<UiProviders> cut = Render<UiProviders>();

        cut.WaitForAssertion(() =>
            Assert.False(cut.FindComponent<MudThemeProvider>().Instance.GetState(x => x.ObserveSystemDarkModeChange)));
    }

    // Il tema già attivo all'avvio arriva insieme all'iscrizione: nessun cambio può andare perso
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Uses_the_device_theme_returned_when_watching_starts(bool deviceIsDark)
    {
        SetupDeviceModule(deviceIsDark);
        UseFakeStore();

        IRenderedComponent<UiProviders> cut = Render<UiProviders>();

        cut.WaitForAssertion(() => Assert.Equal(deviceIsDark, IsDark(cut)));
    }

    [Fact]
    public async Task In_system_mode_follows_the_device_theme_while_open()
    {
        BunitJSModuleInterop module = SetupDeviceModule(isDark: false);
        UseFakeStore();
        IRenderedComponent<UiProviders> cut = Render<UiProviders>();

        await cut.InvokeAsync(() => Watcher(module).OnDeviceThemeChanged(true));

        cut.WaitForAssertion(() => Assert.True(IsDark(cut)));
    }

    [Fact]
    public async Task Explicit_choice_ignores_the_device_and_system_uses_its_latest_theme()
    {
        _store.Saved = UiThemeMode.Light;
        BunitJSModuleInterop module = SetupDeviceModule(isDark: false);
        UseFakeStore();
        IRenderedComponent<UiProviders> cut = Render<UiProviders>();
        IUiThemeService service = Services.GetRequiredService<IUiThemeService>();
        cut.WaitForAssertion(() => Assert.Equal(UiThemeMode.Light, service.Mode));

        await cut.InvokeAsync(() => Watcher(module).OnDeviceThemeChanged(true));

        Assert.False(IsDark(cut));

        await cut.InvokeAsync(async () => await service.SetModeAsync(UiThemeMode.System));

        cut.WaitForAssertion(() => Assert.True(IsDark(cut)));
    }

    [Fact]
    public async Task Stops_watching_the_device_when_disposed()
    {
        BunitJSModuleInterop module = SetupDeviceModule(isDark: false);
        UseFakeStore();
        Render<UiProviders>();

        await DisposeComponentsAsync();

        Assert.Equal(7, Assert.Single(module.Invocations["unwatchDevice"]).Arguments[0]);
    }

    [Fact]
    public void Uses_configured_colors_radius_and_fonts()
    {
        UseFakeStore(o =>
        {
            o.Theme.LightPalette = UiColorPalette.DefaultLight with { Primary = "#FFFF00" };
            o.Theme.BorderRadius = 12;
            o.Theme.FontFamilies = ["Brand Sans", "sans-serif"];
        });

        IRenderedComponent<UiProviders> cut = Render<UiProviders>();
        string css = cut.Markup;

        Assert.Contains("--mud-palette-primary: rgba(255,255,0,1)", css);
        // Su un primario chiaro il testo deve diventare scuro
        Assert.Contains("--mud-palette-primary-text: rgba(15,23,42,1)", css);
        Assert.Contains("--mud-default-borderradius: 12px", css);
        Assert.Contains("--mud-typography-default-family: 'Brand Sans', sans-serif", css);
    }

    [Theory]
    [InlineData("light", UiThemeMode.Light)]
    [InlineData("dark", UiThemeMode.Dark)]
    [InlineData("system", UiThemeMode.System)]
    public async Task Default_store_reads_known_values(string stored, UiThemeMode expected)
    {
        JSInterop.SetupModule(ModulePath).Setup<string?>("read").SetResult(stored);
        Services.AddAngeloUi();

        UiThemeMode? mode = await Services.GetRequiredService<IUiThemeStore>().GetAsync(Xunit.TestContext.Current.CancellationToken);

        Assert.Equal(expected, mode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("DARK")]
    [InlineData("2")]
    [InlineData("<script>alert(1)</script>")]
    public async Task Default_store_ignores_untrusted_values(string? stored)
    {
        JSInterop.SetupModule(ModulePath).Setup<string?>("read").SetResult(stored);
        Services.AddAngeloUi();

        UiThemeMode? mode = await Services.GetRequiredService<IUiThemeStore>().GetAsync(Xunit.TestContext.Current.CancellationToken);

        Assert.Null(mode);
    }

    [Fact]
    public async Task Default_store_writes_the_chosen_value()
    {
        BunitJSModuleInterop module = JSInterop.SetupModule(ModulePath);
        module.Mode = JSRuntimeMode.Loose;
        Services.AddAngeloUi();

        await Services.GetRequiredService<IUiThemeStore>().SetAsync(UiThemeMode.Dark, Xunit.TestContext.Current.CancellationToken);

        Assert.Equal("dark", Assert.Single(module.Invocations["write"]).Arguments[0]);
    }

    private BunitJSModuleInterop SetupDeviceModule(bool isDark)
    {
        BunitJSModuleInterop module = JSInterop.SetupModule(ModulePath);
        module.Mode = JSRuntimeMode.Loose;
        module.Setup<DeviceThemeSubscription>("watchDevice", _ => true)
            .SetResult(new DeviceThemeSubscription(7, isDark));

        return module;
    }

    // L'oggetto che il componente consegna a JavaScript per ricevere le notifiche
    private static DeviceThemeWatcher Watcher(BunitJSModuleInterop module) =>
        ((DotNetObjectReference<DeviceThemeWatcher>)Assert.Single(module.Invocations["watchDevice"]).Arguments[0]!).Value;

    private static bool IsDark(IRenderedComponent<UiProviders> cut) =>
        cut.FindComponent<MudThemeProvider>().Instance.GetState(x => x.IsDarkMode);

    private void UseFakeStore(Action<UiOptions>? configure = null)
    {
        Services.AddSingleton<IUiThemeStore>(_store);
        Services.AddAngeloUi(configure);
    }
}
