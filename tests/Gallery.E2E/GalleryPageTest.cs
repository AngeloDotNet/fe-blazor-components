using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;

namespace Gallery.E2E;

/// <summary>
/// Base dei test nel browser: apre le pagine della galleria e raccoglie errori, avvisi e risposte fallite.
/// Il browser si sceglie con la variabile d'ambiente <c>BROWSER</c> (<c>chromium</c>, <c>firefox</c>, <c>webkit</c>).
/// </summary>
public abstract class GalleryPageTest(GalleryServers servers) : BrowserTest
{
    // Il primo avvio in WebAssembly scarica il runtime: richiede più del tempo di attesa predefinito
    private protected static readonly LocatorAssertionsToBeEnabledOptions Startup = new() { Timeout = 60_000 };

    private protected GalleryServers Servers => servers;

    private protected List<string> Problems { get; } = [];

    private protected static ILocator Button(IPage page, string name) =>
        page.GetByRole(AriaRole.Button, new() { Name = name, Exact = true });

    // Apre una pagina della galleria in un contesto nuovo
    private protected async Task<IPage> OpenAsync(string renderMode, string locale, ColorScheme scheme, string path = "")
    {
        string url = await Servers.GetUrlAsync(renderMode);
        IBrowserContext context = await NewContext(new() { Locale = locale, ColorScheme = scheme });
        IPage page = await NewPageAsync(context);
        await GoToAsync(page, $"{url.TrimEnd('/')}/{path}");

        return page;
    }

    private protected async Task<IPage> NewPageAsync(IBrowserContext context)
    {
        IPage page = await context.NewPageAsync();

        page.Console += (_, message) =>
        {
            if (message.Type is "error" or "warning")
            {
                Problems.Add($"console {message.Type}: {message.Text}");
            }
        };
        page.PageError += (_, error) => Problems.Add($"errore di pagina: {error}");
        page.Response += (_, response) =>
        {
            if (response.Status >= 400)
            {
                Problems.Add($"HTTP {response.Status}: {response.Url}");
            }
        };

        return page;
    }

    // Naviga e attende che la pagina sia interattiva: fino ad allora i pulsanti sono disattivati
    private protected async Task GoToAsync(IPage page, string url)
    {
        await page.GotoAsync(url);
        await Expect(page.Locator("main button").First).ToBeEnabledAsync(Startup);
        // FocusOnNavigate porta il focus sul titolo dopo il primo rendering interattivo: tasti e testo mandati prima andrebbero persi
        await Expect(page.GetByRole(AriaRole.Heading, new() { Level = 1 })).ToBeFocusedAsync();
    }
}
