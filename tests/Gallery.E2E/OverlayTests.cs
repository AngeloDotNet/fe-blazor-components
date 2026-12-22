using Microsoft.Playwright;
using Xunit;

namespace Gallery.E2E;

/// <summary>
/// Dialog e pannello laterale in un browser reale: nome accessibile, focus, Esc e risultato.
/// </summary>
public sealed class OverlayTests(GalleryServers servers) : GalleryPageTest(servers)
{
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Dialog_returns_a_value_and_gives_focus_back(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "overlay");
        ILocator open = Button(page, "Apri la finestra");
        ILocator dialog = page.GetByRole(AriaRole.Dialog, new() { Name = "Nuovo nome" });

        await open.FocusAsync();
        await page.Keyboard.PressAsync("Enter");
        await Expect(dialog).ToBeVisibleAsync();
        await Expect(page.Locator("[role='dialog'] :focus")).ToHaveCountAsync(1);

        await page.Keyboard.PressAsync("Escape");
        await Expect(dialog).ToBeHiddenAsync();
        await Expect(page.GetByTestId("dialog-result")).ToHaveTextAsync("Annullato");
        await Expect(open).ToBeFocusedAsync();

        await page.Keyboard.PressAsync("Enter");
        await page.GetByLabel("Nome del progetto").FillAsync("Atlante");
        await Button(page, "Salva").ClickAsync();

        await Expect(dialog).ToBeHiddenAsync();
        await Expect(page.GetByTestId("dialog-result")).ToHaveTextAsync("Salvato: Atlante");
        Assert.Empty(Problems);
    }

    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Drawer_sits_on_the_side_closes_with_escape_and_gives_focus_back(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "overlay");
        ILocator open = Button(page, "Apri il pannello");
        ILocator drawer = page.GetByRole(AriaRole.Dialog, new() { Name = "Filtri" });

        await open.FocusAsync();
        await page.Keyboard.PressAsync("Enter");
        await Expect(drawer).ToBeVisibleAsync();
        await Expect(page.Locator("[role='dialog'] :focus")).ToHaveCountAsync(1);

        // Appena visibile il pannello è ancora in animazione: si attende che tocchi il bordo destro e il fondo
        await page.WaitForFunctionAsync("""
            () => {
                const box = document.querySelector('.ui-drawer').getBoundingClientRect();
                return Math.abs(box.right - window.innerWidth) < 2 && Math.abs(box.height - window.innerHeight) < 2;
            }
            """);

        await page.Keyboard.PressAsync("Escape");
        await Expect(drawer).ToBeHiddenAsync();
        await Expect(open).ToBeFocusedAsync();
        // Il dialog sparisce prima di notificare la chiusura: si attende che la pagina lo sappia, o il clic non ha effetto
        await Expect(page.GetByTestId("drawer-state")).ToHaveTextAsync("closed");

        await page.Keyboard.PressAsync("Enter");
        await Button(page, "Fatto").ClickAsync();
        await Expect(drawer).ToBeHiddenAsync();
        Assert.Empty(Problems);
    }
}
