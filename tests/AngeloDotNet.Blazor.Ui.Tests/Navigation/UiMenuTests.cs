using AngeloDotNet.Blazor.Ui.Navigation;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Navigation;

public sealed class UiMenuTests : ComponentTestContext
{
    [Theory]
    [InlineData("orders")]
    [InlineData("/orders/1?tab=a:b")]
    [InlineData("https://example.com/x")]
    [InlineData("HTTP://example.com")]
    public void Safe_addresses_are_accepted(string href) => Assert.Equal(href, UiLinkTarget.Accept(href));

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("  JaVaScRiPt:alert(1)")]
    [InlineData("java\tscript:alert(1)")]
    [InlineData("java\nscript:alert(1)")]
    [InlineData("data:text/html,x")]
    [InlineData("vbscript:x")]
    [InlineData("mailto:a@example.com")]
    [InlineData("//evil.example")]
    [InlineData("/\\evil.example")]
    [InlineData("\\\\evil.example")]
    [InlineData("")]
    [InlineData(null)]
    public void Hostile_or_ambiguous_addresses_are_rejected(string? href) => Assert.Null(UiLinkTarget.Accept(href));

    [Fact]
    public void Items_become_links_or_actions()
    {
        int clicks = 0;
        IRenderedComponent<IComponent> cut = RenderOpen(
        [
            new("Ordini") { Href = "orders" },
            new("Ostile") { Href = "javascript:alert(1)" },
            new("Aggiorna") { OnClick = EventCallback.Factory.Create(this, () => clicks++) },
        ]);

        Assert.Equal("orders", cut.Find("a.mud-menu-item").GetAttribute("href"));
        Assert.Single(cut.FindAll("a.mud-menu-item"));

        cut.FindAll(".mud-menu-item").Single(e => e.TextContent.Trim() == "Aggiorna").Click();

        cut.WaitForAssertion(() => Assert.Equal(1, clicks));
    }

    [Fact]
    public void Children_open_as_a_submenu()
    {
        IRenderedComponent<IComponent> cut = RenderOpen([new("Esporta") { Children = [new("CSV")] }]);

        Assert.Equal(2, cut.FindComponents<MudMenu>().Count);
        Assert.Contains("Esporta", cut.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void Icon_only_menu_requires_an_accessible_name() =>
        Assert.Throws<InvalidOperationException>(() => Render<UiMenu>(p => p.Add(m => m.Icon, "<path />")));

    [Fact]
    public void Context_menu_opens_on_right_click_and_from_the_keyboard()
    {
        IRenderedComponent<IComponent> cut = Render(builder =>
        {
            builder.OpenComponent<MudPopoverProvider>(0);
            builder.CloseComponent();
            builder.OpenComponent<UiContextMenu>(1);
            builder.AddComponentParameter(2, nameof(UiContextMenu.Label), "Azioni");
            builder.AddComponentParameter(3, nameof(UiContextMenu.Items), (IReadOnlyList<UiMenuItem>)[new("Rinomina")]);
            builder.CloseComponent();
        });

        Assert.Empty(cut.FindAll(".mud-menu-item"));
        cut.Find(".ui-context-menu").KeyDown(new KeyboardEventArgs { Key = "F10" });
        Assert.Empty(cut.FindAll(".mud-menu-item"));
        cut.Find(".ui-context-menu").KeyDown(new KeyboardEventArgs { Key = "F10", ShiftKey = true });

        cut.WaitForAssertion(() => Assert.Contains("Rinomina", cut.Find(".mud-menu-item").TextContent, StringComparison.Ordinal));
    }

    private IRenderedComponent<IComponent> RenderOpen(IReadOnlyList<UiMenuItem> items)
    {
        IRenderedComponent<IComponent> cut = Render(builder =>
        {
            builder.OpenComponent<MudPopoverProvider>(0);
            builder.CloseComponent();
            builder.OpenComponent<UiMenu>(1);
            builder.AddComponentParameter(2, nameof(UiMenu.Text), "Menu");
            builder.AddComponentParameter(3, nameof(UiMenu.Items), items);
            builder.CloseComponent();
        });
        cut.Find("button").Click();
        cut.WaitForElement(".mud-menu-item");

        return cut;
    }
}
