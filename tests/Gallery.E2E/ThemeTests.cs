using Microsoft.Playwright;
using Xunit;

namespace Gallery.E2E;

/// <summary>
/// Tema, lingua e prerendering della galleria in un browser reale, nelle tre modalità di rendering.
/// </summary>
public sealed class ThemeTests(GalleryServers servers) : GalleryPageTest(servers)
{
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    [InlineData("Auto")]
    public async Task Chosen_theme_is_applied_and_survives_a_reload(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light);
        string light = await BackgroundAsync(page);

        await Button(page, "Scuro").ClickAsync();

        await Expect(Button(page, "Scuro")).ToHaveAttributeAsync("aria-pressed", "true");
        await Expect(page.Locator("body")).Not.ToHaveCSSAsync("background-color", light);
        string dark = await BackgroundAsync(page);

        // L'interfaccia si aggiorna prima che il salvataggio sia concluso: si ricarica solo a preferenza scritta
        await page.WaitForFunctionAsync("() => localStorage.getItem('angelo-ui.theme') === 'dark'");
        // In Auto i file di WebAssembly si scaricano in sottofondo: ricaricare prima li interromperebbe
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        await page.ReloadAsync();
        await Expect(Button(page, "Scuro")).ToBeEnabledAsync(Startup);

        await Expect(Button(page, "Scuro")).ToHaveAttributeAsync("aria-pressed", "true");
        await Expect(page.Locator("body")).ToHaveCSSAsync("background-color", dark);
        Assert.Empty(Problems);
    }

    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    [InlineData("Auto")]
    public async Task System_theme_follows_the_device_while_the_page_is_open(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light);
        string light = await BackgroundAsync(page);

        await page.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Dark });
        await Expect(page.Locator("body")).Not.ToHaveCSSAsync("background-color", light);

        await page.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Light });
        await Expect(page.Locator("body")).ToHaveCSSAsync("background-color", light);
        Assert.Empty(Problems);
    }

    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    [InlineData("Auto")]
    public async Task Returning_to_system_uses_the_current_device_theme(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light);
        string light = await BackgroundAsync(page);

        await Button(page, "Chiaro").ClickAsync();
        await Expect(Button(page, "Chiaro")).ToHaveAttributeAsync("aria-pressed", "true");
        await page.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Dark });

        await Button(page, "Sistema").ClickAsync();

        await Expect(page.Locator("body")).Not.ToHaveCSSAsync("background-color", light);
        Assert.Empty(Problems);
    }

    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Saved_light_theme_wins_over_a_dark_device(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light);
        string light = await BackgroundAsync(page);
        await Button(page, "Chiaro").ClickAsync();
        await Expect(Button(page, "Chiaro")).ToHaveAttributeAsync("aria-pressed", "true");
        await page.WaitForFunctionAsync("() => localStorage.getItem('angelo-ui.theme') === 'light'");

        // Pagina nuova nello stesso contesto (stessa preferenza salvata), con il dispositivo scuro già all'avvio.
        // Cambiare il tema mentre una pagina si ricarica invierebbe la notifica su un collegamento in chiusura
        IPage reopened = await NewPageAsync(page.Context);
        await reopened.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Dark });
        await GoToAsync(reopened, page.Url);

        Assert.True(await reopened.EvaluateAsync<bool>("() => matchMedia('(prefers-color-scheme: dark)').matches"));
        await Expect(Button(reopened, "Chiaro")).ToHaveAttributeAsync("aria-pressed", "true");
        await Expect(reopened.Locator("body")).ToHaveCSSAsync("background-color", light);
        Assert.Empty(Problems);
    }

    [Theory]
    [InlineData("it-IT", "Galleria dei componenti")]
    [InlineData("en-US", "Component gallery")]
    [InlineData("fr-FR", "Galleria dei componenti")]
    public async Task Texts_follow_the_browser_language_in_both_runtimes(string locale, string title)
    {
        foreach (string renderMode in new[] { "Server", "WebAssembly" })
        {
            IPage page = await OpenAsync(renderMode, locale, ColorScheme.Light);

            await Expect(page.GetByRole(AriaRole.Heading, new() { Level = 1 })).ToHaveTextAsync(title);
            await Expect(page.GetByTestId("platform")).ToHaveTextAsync(renderMode);
        }

        Assert.Empty(Problems);
    }

    [Fact]
    public async Task Auto_moves_from_server_to_webassembly()
    {
        IPage page = await OpenAsync("Auto", "it-IT", ColorScheme.Light);
        await Expect(page.GetByTestId("platform")).ToHaveTextAsync("Server");

        // I file di WebAssembly si scaricano in sottofondo: la rete ferma indica che sono arrivati
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await page.ReloadAsync();

        await Expect(page.GetByTestId("platform")).ToHaveTextAsync("WebAssembly", new() { Timeout = 60_000 });
        Assert.Empty(Problems);
    }

    [Fact]
    public async Task Prerendered_buttons_are_disabled_until_interactive()
    {
        string url = await Servers.GetUrlAsync("Server");
        IBrowserContext context = await NewContext(new() { JavaScriptEnabled = false, Locale = "it-IT" });
        IPage page = await context.NewPageAsync();

        await page.GotoAsync(url);

        await Expect(Button(page, "Scuro")).ToBeDisabledAsync();
    }

    // Prima che la pagina diventi interattiva (qui il runtime di Blazor è bloccato) i colori sono già quelli giusti
    [Theory]
    [InlineData(ColorScheme.Dark, null, true)]
    [InlineData(ColorScheme.Light, null, false)]
    [InlineData(ColorScheme.Light, "dark", true)]
    [InlineData(ColorScheme.Dark, "light", false)]
    [InlineData(ColorScheme.Dark, "<script>", true)]
    public async Task Prerendered_page_already_uses_the_right_theme(ColorScheme device, string? saved, bool expectDark)
    {
        string url = await Servers.GetUrlAsync("Server");
        IBrowserContext context = await NewContext(new() { ColorScheme = device, Locale = "it-IT" });
        await context.RouteAsync("**/_framework/blazor.web*.js", route => route.AbortAsync());
        if (saved is not null)
        {
            await context.AddInitScriptAsync($"localStorage.setItem('angelo-ui.theme', '{saved}')");
        }

        IPage page = await context.NewPageAsync();
        await page.GotoAsync(url);

        // Il tema scuro ha lo sfondo più scuro di metà della scala, quello chiaro più chiaro
        int[] channels = await page.EvaluateAsync<int[]>(
            "() => getComputedStyle(document.body).backgroundColor.match(/\\d+/g).slice(0, 3).map(Number)");
        Assert.Equal(expectDark, channels.Average() < 128);
        await Expect(Button(page, "Scuro")).ToBeDisabledAsync();
    }

    private static Task<string> BackgroundAsync(IPage page) =>
        page.EvaluateAsync<string>("() => getComputedStyle(document.body).backgroundColor");
}
