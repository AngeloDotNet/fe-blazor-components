using Microsoft.Playwright;
using Xunit;

namespace Gallery.E2E;

/// <summary>
/// Componenti compositi in un browser reale.
/// </summary>
public sealed class CompositeTests(GalleryServers servers) : GalleryPageTest(servers)
{
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Empty_state_shows_a_heading_and_runs_its_action(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "composite");

        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Nessun ordine", Level = 3 })).ToBeVisibleAsync();
        await Button(page, "Crea un ordine").ClickAsync();
        await Expect(page.GetByTestId("empty-result")).ToHaveTextAsync("Ordine creato");
        Assert.Empty(Problems);
    }

    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Search_bar_filters_and_clears_keeping_the_focus(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "composite");
        ILocator search = page.GetByRole(AriaRole.Search).GetByLabel("Cerca", new() { Exact = true });
        ILocator result = page.GetByTestId("search-result");

        await search.PressSequentiallyAsync("mel");
        await Expect(result).ToHaveTextAsync("Trovati: Mela, Melone");
        await search.FillAsync("xyz");
        await search.PressAsync("Enter");
        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Nessun risultato" })).ToBeVisibleAsync();
        await Button(page, "Cancella la ricerca").ClickAsync();
        await Expect(search).ToHaveValueAsync(string.Empty);
        await Expect(search).ToBeFocusedAsync();
        await Expect(result).ToHaveTextAsync("Trovati: Mela, Pera, Melone, Fico, Uva");
        Assert.Empty(Problems);
    }
}
