using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Xunit;

namespace Gallery.E2E;

/// <summary>
/// Struttura dell'applicazione in un browser reale: sidebar su schermo largo e pannello su schermo stretto.
/// </summary>
public sealed class ShellTests(GalleryServers servers) : GalleryPageTest(servers)
{
    private const string Toggle = "Menu laterale";

    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Wide_sidebar_collapses_completely_and_marks_the_current_page(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "shell");
        await page.SetViewportSizeAsync(1280, 800);
        ILocator navigation = page.GetByRole(AriaRole.Navigation, new() { Name = "Navigazione principale" });
        ILocator toggle = Button(page, Toggle);

        await Expect(Link(page, "Panoramica")).ToHaveAttributeAsync("aria-current", "page");
        await toggle.ClickAsync();
        await Expect(navigation).ToBeHiddenAsync();
        await Expect(toggle).ToHaveAttributeAsync("aria-expanded", "false");
        await toggle.ClickAsync();
        await Expect(navigation).ToBeVisibleAsync();

        await navigation.Locator("summary").FocusAsync();
        await page.Keyboard.PressAsync("Enter");
        await Link(page, "Rapporto mensile").ClickAsync();
        await Expect(page).ToHaveURLAsync(new Regex("/shell/monthly$"));
        await Expect(Link(page, "Rapporto mensile")).ToHaveAttributeAsync("aria-current", "page");
        await Expect(Link(page, "Panoramica")).Not.ToHaveAttributeAsync("aria-current", "page");
        await Expect(Link(page, "Rapporto mensile")).ToBeVisibleAsync();
        Assert.Empty(Problems);
    }

    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Narrow_sidebar_opens_over_the_content_and_closes(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Dark, "shell");
        await page.SetViewportSizeAsync(360, 740);
        ILocator toggle = Button(page, Toggle);
        ILocator drawer = page.GetByRole(AriaRole.Dialog);

        await Expect(Link(page, "Panoramica")).ToBeHiddenAsync();
        Assert.True(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth <= window.innerWidth"));

        // Esc chiude e il focus torna al pulsante
        await toggle.FocusAsync();
        await page.Keyboard.PressAsync("Enter");
        await Expect(drawer).ToBeVisibleAsync();
        await Expect(page.Locator("[role='dialog'] :focus")).ToHaveCountAsync(1);
        await page.Keyboard.PressAsync("Escape");
        await Expect(drawer).ToBeHiddenAsync();
        await Expect(toggle).ToBeFocusedAsync();

        // Un'azione chiude il pannello
        await toggle.ClickAsync();
        await drawer.GetByRole(AriaRole.Button, new() { Name = "Rinomina" }).ClickAsync();
        await Expect(drawer).ToBeHiddenAsync();
        await Expect(page.GetByTestId("shell-result")).ToHaveTextAsync("Scelto: Rinomina");

        // Anche la scelta di una pagina
        await toggle.ClickAsync();
        await drawer.GetByText("Rapporti").ClickAsync();
        await drawer.GetByRole(AriaRole.Link, new() { Name = "Rapporto mensile" }).ClickAsync();
        await Expect(page).ToHaveURLAsync(new Regex("/shell/monthly$"));
        await Expect(drawer).ToBeHiddenAsync();

        // Allargando la finestra il pannello non resta sopra il contenuto
        await toggle.ClickAsync();
        await Expect(drawer).ToBeVisibleAsync();
        await page.SetViewportSizeAsync(1280, 800);
        await Expect(drawer).ToBeHiddenAsync();
        await Expect(Link(page, "Panoramica")).ToBeVisibleAsync();
        Assert.Empty(Problems);
    }

    private static ILocator Link(IPage page, string name) =>
        page.GetByRole(AriaRole.Link, new() { Name = name, Exact = true });
}
