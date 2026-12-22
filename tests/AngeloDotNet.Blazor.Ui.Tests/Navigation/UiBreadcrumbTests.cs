using AngeloDotNet.Blazor.Ui.Navigation;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Navigation;

public sealed class UiBreadcrumbTests : ComponentTestContext
{
    [Fact]
    public void Items_become_links_or_actions_and_the_last_one_is_the_current_page()
    {
        int clicks = 0;
        IRenderedComponent<UiBreadcrumb> cut = Render<UiBreadcrumb>(p => p.Add(b => b.Items,
        [
            new UiBreadcrumbItem("Radice") { Href = "orders" },
            new UiBreadcrumbItem("Ostile") { Href = "javascript:alert(1)" },
            new UiBreadcrumbItem("Azione") { OnClick = EventCallback.Factory.Create(this, () => clicks++) },
            new UiBreadcrumbItem("Qui") { Href = "orders/1" },
        ]));

        cut.Find("button").Click();

        Assert.Equal("orders", Assert.Single(cut.FindAll("a")).GetAttribute("href"));
        Assert.Equal("Qui", cut.Find("[aria-current='page']").TextContent.Trim());
        Assert.Equal(1, clicks);
        Assert.False(string.IsNullOrWhiteSpace(cut.Find("nav").GetAttribute("aria-label")));
    }
}
