using System.Text.RegularExpressions;
using Bunit;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests;

/// <summary>
/// Test dei componenti che includono i file statici richiesti dalla libreria.
/// </summary>
public sealed class UiAssetsTests : BunitContext
{
    [Fact]
    public void Styles_link_the_required_stylesheets_with_the_library_one_last()
    {
        IRenderedComponent<UiStyles> cut = Render<UiStyles>();

        // L'ordine conta: le regole della libreria devono prevalere su quelle di base
        Assert.Equal(
            ["_content/MudBlazor/MudBlazor.min.css", "_content/AngeloDotNet.Blazor.Ui/ui.css"],
            cut.FindAll("link[rel=stylesheet]").Select(link => link.GetAttribute("href")));
    }

    // Una graffa mancante annida tutte le regole successive, che smettono di valere senza alcun errore
    [Fact]
    public void Library_stylesheet_has_no_unclosed_blocks()
    {
        DirectoryInfo? folder = new(AppContext.BaseDirectory);
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "AngeloDotNet.Blazor.Ui.slnx")))
        {
            folder = folder.Parent;
        }

        string css = File.ReadAllText(Path.Combine(
            folder!.FullName, "src", "AngeloDotNet.Blazor.Ui", "wwwroot", "ui.css"));
        css = Regex.Replace(css, @"/\*.*?\*/", string.Empty, RegexOptions.Singleline, TimeSpan.FromSeconds(1));
        int depth = 0;

        foreach (char character in css)
        {
            depth += character switch { '{' => 1, '}' => -1, _ => 0 };
            // Il foglio non usa regole annidate né @media: un secondo livello è un blocco non chiuso
            Assert.InRange(depth, 0, 1);
        }

        Assert.Equal(0, depth);
    }

    [Fact]
    public void Scripts_load_an_external_file_without_inline_code()
    {
        IRenderedComponent<UiScripts> cut = Render<UiScripts>();

        AngleSharp.Dom.IElement script = cut.Find("script");

        // Niente codice inline: la pagina resta compatibile con una CSP restrittiva
        Assert.Equal("_content/MudBlazor/MudBlazor.min.js", script.GetAttribute("src"));
        Assert.Empty(script.TextContent);
    }
}
