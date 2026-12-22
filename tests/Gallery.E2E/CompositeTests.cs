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

    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Confirm_with_reason_rejects_spaces_and_gives_focus_back(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "composite");
        ILocator open = Button(page, "Annulla l'ordine");
        ILocator dialog = page.GetByRole(AriaRole.Dialog, new() { Name = "Conferma" });
        ILocator reason = dialog.GetByRole(AriaRole.Textbox, new() { Name = "Motivo" });

        // Da tastiera: WebKit non dà il focus a un pulsante cliccato, e non ci sarebbe un focus da restituire
        await open.PressAsync("Enter");
        await Expect(reason).ToBeFocusedAsync();
        await reason.PressSequentiallyAsync("   ");
        await Expect(Button(page, "Conferma")).ToBeDisabledAsync();
        await reason.PressSequentiallyAsync("doppione");
        await Button(page, "Conferma").ClickAsync();
        await Expect(page.GetByTestId("reason-result")).ToHaveTextAsync("Motivo: doppione");
        await Expect(open).ToBeFocusedAsync();

        await open.PressAsync("Enter");
        await Expect(reason).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("Escape");
        await Expect(page.GetByTestId("reason-result")).ToHaveTextAsync("Operazione annullata");
        await Expect(open).ToBeFocusedAsync();
        Assert.Empty(Problems);
    }

    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Form_from_a_schema_validates_and_binds_the_model(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "composite");
        ILocator result = page.GetByTestId("form-result");

        await Button(page, "Salva").ClickAsync();
        await Expect(page.GetByText("non può essere vuoto")).ToBeVisibleAsync();
        await page.GetByRole(AriaRole.Textbox, new() { Name = "Nome*", Exact = true }).FillAsync("Mela");
        await page.GetByRole(AriaRole.Spinbutton, new() { Name = "Quantità", Exact = true }).FillAsync("3");
        await page.GetByRole(AriaRole.Combobox, new() { Name = "Città", Exact = true }).SelectOptionAsync(new SelectOptionValue { Label = "Milano" });
        await page.GetByRole(AriaRole.Checkbox, new() { Name = "Accetto" }).CheckAsync();
        await page.GetByLabel("Allegati", new() { Exact = true }).SetInputFilesAsync(
            new FilePayload { Name = "nota.txt", MimeType = "text/plain", Buffer = [120] });
        await Expect(page.GetByText("nota.txt")).ToBeVisibleAsync();
        await Button(page, "Salva").ClickAsync();
        await Expect(result).ToHaveTextAsync("Salvato: Mela, 3, Milano, True, 1");
        Assert.Empty(Problems);
    }
}
