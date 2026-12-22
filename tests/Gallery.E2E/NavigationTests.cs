using Microsoft.Playwright;
using Xunit;

namespace Gallery.E2E;

/// <summary>
/// Menu, sottomenu e menu contestuale in un browser reale: tastiera, focus e scelta delle voci.
/// </summary>
public sealed class NavigationTests(GalleryServers servers) : GalleryPageTest(servers)
{
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Menu_and_submenu_work_from_the_keyboard_and_give_focus_back(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "navigation");
        ILocator open = Button(page, "Azioni");

        await open.FocusAsync();
        await page.Keyboard.PressAsync("Enter");
        await Expect(Item(page, "Rinomina")).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("Enter");
        await Expect(page.GetByTestId("menu-result")).ToHaveTextAsync("Scelto: Rinomina");
        await Expect(open).ToBeFocusedAsync();

        await page.Keyboard.PressAsync("Enter");
        await Expect(Item(page, "Rinomina")).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("ArrowDown");
        await Expect(Item(page, "Esporta")).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("ArrowRight");
        await Expect(Item(page, "In CSV")).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("Enter");
        await Expect(page.GetByTestId("menu-result")).ToHaveTextAsync("Scelto: In CSV");
        await Expect(Item(page, "Rinomina")).ToBeHiddenAsync();

        // Una voce con Href è un collegamento vero
        await open.ClickAsync();
        await Item(page, "Vai al layout").ClickAsync();
        await Expect(page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/layout$"));
        Assert.Empty(Problems);
    }

    [Theory]
    [InlineData("Server", "Shift+F10")]
    [InlineData("WebAssembly", "Shift+F10")]
    public async Task Context_menu_opens_from_the_keyboard_and_gives_focus_back(string renderMode, string key)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "navigation");
        ILocator area = page.GetByRole(AriaRole.Group, new() { Name = "Area con menu" });

        await area.FocusAsync();
        await page.Keyboard.PressAsync(key);
        await Expect(Item(page, "Rinomina")).ToBeVisibleAsync();
        await Expect(page.Locator(".ui-menu-focus")).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("ArrowDown");
        await Expect(Item(page, "Rinomina")).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("Escape");
        await Expect(Item(page, "Rinomina")).ToBeHiddenAsync();
        await Expect(area).ToBeFocusedAsync();

        await area.ClickAsync(new() { Button = MouseButton.Right });
        await Item(page, "Rinomina").ClickAsync();
        await Expect(page.GetByTestId("menu-result")).ToHaveTextAsync("Scelto: Rinomina");
        Assert.Empty(Problems);
    }

    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Tabs_and_breadcrumb_work_from_the_keyboard(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "navigation");
        ILocator details = page.GetByRole(AriaRole.Tab, new() { Name = "Dettagli" });
        ILocator history = page.GetByRole(AriaRole.Tab, new() { Name = "Cronologia" });
        ILocator note = page.GetByLabel("Nota");

        await Expect(details).ToHaveCSSAsync("text-transform", "none");
        await note.FillAsync("da rivedere");
        await details.FocusAsync();
        await page.Keyboard.PressAsync("ArrowRight");
        await Expect(history).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("Enter");
        await Expect(history).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(page.GetByText("Nessuna modifica registrata.")).ToBeVisibleAsync();
        await Expect(note).ToBeHiddenAsync();
        await details.ClickAsync();
        await Expect(note).ToHaveValueAsync("da rivedere");

        ILocator path = page.GetByRole(AriaRole.Navigation, new() { Name = "Percorso" });
        await Expect(path.Locator("[aria-current=page]")).ToHaveTextAsync("Menu e navigazione");
        await path.GetByRole(AriaRole.Link, new() { Name = "Disposizione" }).PressAsync("Enter");
        await Expect(page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/layout$"));
        Assert.Empty(Problems);
    }

    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Stepper_advances_only_when_allowed_and_keeps_what_was_written(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "navigation");
        ILocator result = page.GetByTestId("stepper-result");
        ILocator name = page.GetByLabel("Nome");

        await Button(page, "Avanti").ClickAsync();
        await Expect(result).ToHaveTextAsync("Il nome è obbligatorio.");
        await name.FillAsync("Anna");
        await name.PressAsync("Tab");
        await Button(page, "Avanti").ClickAsync();
        await Expect(page.GetByRole(AriaRole.Group, new() { Name = "Conferma" })).ToBeFocusedAsync();
        await Button(page, "Completa").ClickAsync();
        await Expect(result).ToHaveTextAsync("Completato: Anna");
        await Button(page, "Indietro").ClickAsync();
        await Expect(name).ToHaveValueAsync("Anna");
        Assert.Empty(Problems);
    }

    private static ILocator Item(IPage page, string name) =>
        page.GetByRole(AriaRole.Menuitem, new() { Name = name, Exact = true });
}
