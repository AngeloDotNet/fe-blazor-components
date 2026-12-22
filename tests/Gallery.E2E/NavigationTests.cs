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

    private static ILocator Item(IPage page, string name) =>
        page.GetByRole(AriaRole.Menuitem, new() { Name = name, Exact = true });
}
