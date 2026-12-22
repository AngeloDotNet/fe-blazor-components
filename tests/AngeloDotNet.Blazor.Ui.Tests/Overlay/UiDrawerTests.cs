using AngeloDotNet.Blazor.Ui.Overlay;
using Bunit;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Overlay;

/// <summary>
/// Pannello laterale: apertura, chiusura, lato e piè.
/// </summary>
public sealed class UiDrawerTests : ComponentTestContext
{
    [Theory]
    [InlineData(UiDrawerPosition.Left, "ui-drawer--left")]
    [InlineData(UiDrawerPosition.Right, "ui-drawer--right")]
    public void Open_drawer_shows_title_content_and_footer(UiDrawerPosition position, string css)
    {
        Render<MudPopoverProvider>();
        IRenderedComponent<MudDialogProvider> provider = Render<MudDialogProvider>();

        Render<UiDrawer>(p => p.Add(d => d.Title, "Filtri").Add(d => d.Position, position).Add(d => d.Open, true)
            .AddChildContent("corpo").Add(d => d.Footer, "<span class=\"foot\">piede</span>"));

        provider.WaitForAssertion(() => Assert.Equal("Filtri", provider.Find("h2").TextContent));
        Assert.Single(provider.FindAll($".{css}"));
        Assert.Contains("corpo", provider.Markup, StringComparison.Ordinal);
        Assert.Single(provider.FindAll(".foot"));
    }

    [Fact]
    public void Closing_reports_it_and_the_same_parameter_does_not_reopen()
    {
        Render<MudPopoverProvider>();
        IRenderedComponent<MudDialogProvider> provider = Render<MudDialogProvider>();
        List<bool> changes = [];
        IRenderedComponent<UiDrawer> drawer = Render<UiDrawer>(p => p.Add(d => d.Title, "Filtri").Add(d => d.Open, true)
            .Add(d => d.OpenChanged, value => changes.Add(value)));

        provider.WaitForElement("button[aria-label]").Click();
        provider.WaitForAssertion(() => Assert.Empty(provider.FindAll("h2")));
        drawer.Render(p => p.Add(d => d.Open, true));

        Assert.Equal([false], changes);
        Assert.Empty(provider.FindAll("h2"));
    }
}
