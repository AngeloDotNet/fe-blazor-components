using AngeloDotNet.Blazor.Ui.Navigation;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Navigation;

public sealed class UiTabsTests : ComponentTestContext
{
    [Fact]
    public void Choosing_a_tab_reports_its_index_and_keeps_the_other_content()
    {
        List<int> changes = [];
        IRenderedComponent<UiTabs> cut = Render<UiTabs>(p => p
            .Add(t => t.ActiveIndexChanged, changes.Add)
            .Add(t => t.ChildContent, Tabs()));

        cut.FindAll("[role='tab']")[1].Click();

        cut.WaitForAssertion(() => Assert.Equal([1], changes));
        Assert.Equal("true", cut.FindAll("[role='tab']")[1].GetAttribute("aria-selected"));
        Assert.Equal(2, cut.FindAll("[role='tabpanel']").Count);
    }

    private static RenderFragment Tabs() => builder =>
    {
        foreach (string title in new[] { "Uno", "Due" })
        {
            builder.OpenComponent<UiTab>(0);
            builder.SetKey(title);
            builder.AddComponentParameter(1, nameof(UiTab.Title), title);
            builder.AddComponentParameter(2, nameof(UiTab.ChildContent), (RenderFragment)(b => b.AddContent(0, $"Contenuto {title}")));
            builder.CloseComponent();
        }
    };
}
