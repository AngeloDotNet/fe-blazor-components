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
}
