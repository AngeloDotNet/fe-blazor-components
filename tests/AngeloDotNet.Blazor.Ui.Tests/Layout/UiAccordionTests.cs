using AngeloDotNet.Blazor.Ui.Layout;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Layout;

/// <summary>
/// Sezioni richiudibili: stato, gruppo con una o più aperte, attributi di accessibilità.
/// </summary>
public sealed class UiAccordionTests : ComponentTestContext
{
    [Fact]
    public void Button_and_panel_are_linked_and_follow_the_state()
    {
        IRenderedComponent<UiAccordionItem> item = Render<UiAccordionItem>(p => p.Add(i => i.Title, "Dettagli").AddChildContent("corpo"));
        IElement button = item.Find("h3 > button");
        IElement panel = item.Find("[role=region]");

        Assert.Equal("false", button.GetAttribute("aria-expanded"));
        Assert.Equal(panel.Id, button.GetAttribute("aria-controls"));
        Assert.Equal(button.Id, panel.GetAttribute("aria-labelledby"));
        Assert.True(panel.HasAttribute("hidden"));

        item.Find("button").Click();

        Assert.Equal("true", item.Find("button").GetAttribute("aria-expanded"));
        Assert.False(item.Find("[role=region]").HasAttribute("hidden"));
    }

    [Fact]
    public void Opening_one_section_closes_the_others()
    {
        List<bool> first = [];
        IRenderedComponent<UiAccordion> group = Render<UiAccordion>(p => p.AddChildContent(Items(value => first.Add(value))));

        group.FindAll("button")[0].Click();
        group.FindAll("button")[1].Click();

        Assert.Equal(["false", "true"], group.FindAll("button").Select(b => b.GetAttribute("aria-expanded")));
        Assert.Equal([true, false], first);
    }

    [Fact]
    public void Multiple_group_keeps_sections_open()
    {
        IRenderedComponent<UiAccordion> group = Render<UiAccordion>(p => p.Add(a => a.Multiple, true).AddChildContent(Items(_ => { })));

        group.FindAll("button")[0].Click();
        group.FindAll("button")[1].Click();

        Assert.All(group.FindAll("button"), b => Assert.Equal("true", b.GetAttribute("aria-expanded")));
    }

    [Fact]
    public void Expanded_is_applied_when_the_parent_changes_it()
    {
        IRenderedComponent<UiAccordionItem> item = Render<UiAccordionItem>(p => p.Add(i => i.Title, "A").Add(i => i.Expanded, true));
        item.Find("button").Click();

        // Stesso valore di prima: resta la scelta dell'utente
        item.Render(p => p.Add(i => i.Expanded, true));
        Assert.Equal("false", item.Find("button").GetAttribute("aria-expanded"));

        item.Render(p => p.Add(i => i.Expanded, false));
        item.Render(p => p.Add(i => i.Expanded, true));
        Assert.Equal("true", item.Find("button").GetAttribute("aria-expanded"));
    }

    [Fact]
    public void Disabled_section_does_not_open()
    {
        IRenderedComponent<UiAccordionItem> item = Render<UiAccordionItem>(p => p.Add(i => i.Title, "A").Add(i => i.Disabled, true));

        item.Find("button").Click();

        Assert.True(item.Find("button").HasAttribute("disabled"));
        Assert.Equal("false", item.Find("button").GetAttribute("aria-expanded"));
    }

    [Fact]
    public void Two_instances_have_distinct_ids()
    {
        IRenderedComponent<UiAccordion> group = Render<UiAccordion>(p => p.AddChildContent(Items(_ => { })));

        Assert.Equal(2, group.FindAll("button").Select(b => b.Id).Distinct().Count());
    }

    private RenderFragment Items(Action<bool> firstChanged) => builder =>
    {
        builder.OpenComponent<UiAccordionItem>(0);
        builder.AddComponentParameter(1, nameof(UiAccordionItem.Title), "Uno");
        builder.AddComponentParameter(2, nameof(UiAccordionItem.ExpandedChanged),
            EventCallback.Factory.Create(this, firstChanged));
        builder.CloseComponent();
        builder.OpenComponent<UiAccordionItem>(3);
        builder.AddComponentParameter(4, nameof(UiAccordionItem.Title), "Due");
        builder.CloseComponent();
    };
}
