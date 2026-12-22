using AngeloDotNet.Blazor.Ui.Composite;
using Bunit;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Composite;

/// <summary>
/// Stato vuoto: parti facoltative, livello del titolo, icona decorativa e contenuti ostili.
/// </summary>
public sealed class UiEmptyStateTests : ComponentTestContext
{
    [Fact]
    public void Only_the_received_parts_are_shown()
    {
        IRenderedComponent<UiEmptyState> state = Render<UiEmptyState>(p => p.Add(s => s.Title, "Nessun ordine"));

        Assert.Equal("Nessun ordine", state.Find("h3").TextContent);
        Assert.Empty(state.FindAll("svg"));
        Assert.Empty(state.FindAll(".ui-empty-state__description"));
        Assert.Empty(state.FindAll(".ui-empty-state__actions"));
    }

    [Fact]
    public void Icon_is_decorative_and_description_and_actions_are_shown()
    {
        IRenderedComponent<UiEmptyState> state = Render<UiEmptyState>(p => p.Add(s => s.Title, "Nessun ordine")
            .Add(s => s.Description, "Creane uno").Add(s => s.Icon, "<path />").Add(s => s.Actions, "<button>Nuovo</button>"));

        Assert.Equal("true", state.Find("svg").GetAttribute("aria-hidden"));
        Assert.Equal("Creane uno", state.Find(".ui-empty-state__description").TextContent);
        Assert.Equal("Nuovo", state.Find(".ui-empty-state__actions button").TextContent);
    }

    [Theory]
    [InlineData(2, "h2")]
    [InlineData(0, "h1")]
    [InlineData(9, "h6")]
    public void Title_uses_the_requested_level(int level, string tag)
    {
        IRenderedComponent<UiEmptyState> state = Render<UiEmptyState>(p => p.Add(s => s.Title, "Titolo").Add(s => s.HeadingLevel, level));

        Assert.Equal("Titolo", state.Find(tag).TextContent);
    }

    [Fact]
    public void Hostile_texts_are_shown_as_text()
    {
        const string hostile = "<img src=x onerror=alert(1)>";

        IRenderedComponent<UiEmptyState> state = Render<UiEmptyState>(p => p.Add(s => s.Title, hostile).Add(s => s.Description, hostile));

        Assert.Empty(state.FindAll("img"));
        Assert.Equal(hostile, state.Find("h3").TextContent);
    }
}
