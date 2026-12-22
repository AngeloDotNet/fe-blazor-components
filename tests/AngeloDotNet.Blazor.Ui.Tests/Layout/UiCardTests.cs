using AngeloDotNet.Blazor.Ui.Layout;
using Bunit;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Layout;

/// <summary>
/// Riquadro e intestazione di pagina: parti facoltative, livello del titolo e contenuti ostili.
/// </summary>
public sealed class UiCardTests : ComponentTestContext
{
    [Fact]
    public void Card_shows_only_the_parts_it_receives()
    {
        IRenderedComponent<UiCard> card = Render<UiCard>(p => p.AddChildContent("testo"));

        Assert.Empty(card.FindAll(".ui-card__header"));
        Assert.Empty(card.FindAll(".ui-card__footer"));
        Assert.Equal("testo", card.Find(".ui-card__content").TextContent);
    }

    [Fact]
    public void Card_renders_header_actions_and_footer()
    {
        IRenderedComponent<UiCard> card = Render<UiCard>(p => p.Add(c => c.Title, "Titolo").Add(c => c.Subtitle, "Sotto")
            .Add(c => c.Actions, "<span>azione</span>").Add(c => c.Footer, "<span>piede</span>"));

        Assert.Equal("Titolo", card.Find("h3").TextContent);
        Assert.Equal("Sotto", card.Find(".ui-card__subtitle").TextContent);
        Assert.Equal("azione", card.Find(".ui-card__actions").TextContent);
        Assert.Equal("piede", card.Find(".ui-card__footer").TextContent);
    }

    [Theory]
    [InlineData(2, "h2")]
    [InlineData(0, "h1")]
    [InlineData(9, "h6")]
    public void Card_title_uses_the_requested_level(int level, string tag)
    {
        IRenderedComponent<UiCard> card = Render<UiCard>(p => p.Add(c => c.Title, "Titolo").Add(c => c.HeadingLevel, level));

        Assert.Single(card.FindAll(tag));
    }

    [Fact]
    public void Page_header_has_one_main_title_with_subtitle_and_actions()
    {
        IRenderedComponent<UiPageHeader> header = Render<UiPageHeader>(p => p.Add(h => h.Title, "Ordini").Add(h => h.Subtitle, "Elenco")
            .Add(h => h.Actions, "<span>nuovo</span>"));

        Assert.Equal("Ordini", header.Find("header h1").TextContent);
        Assert.Equal("Elenco", header.Find(".ui-page-header__subtitle").TextContent);
        Assert.Equal("nuovo", header.Find(".ui-page-header__actions").TextContent);
    }

    [Fact]
    public void Titles_are_shown_as_text()
    {
        const string hostile = "<img src=x onerror=alert(1)>";

        IRenderedComponent<UiCard> card = Render<UiCard>(p => p.Add(c => c.Title, hostile).Add(c => c.Subtitle, hostile));
        IRenderedComponent<UiPageHeader> header = Render<UiPageHeader>(p => p.Add(h => h.Title, hostile));

        Assert.Empty(card.FindAll("img"));
        Assert.Empty(header.FindAll("img"));
        Assert.Equal(hostile, header.Find("h1").TextContent);
    }
}
