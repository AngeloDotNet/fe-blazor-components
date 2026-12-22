using AngeloDotNet.Blazor.Ui.Data;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Data;

/// <summary>
/// Test di <see cref="UiTree{TItem}"/>: radici, figli chiusi e aperti, template, selezione, testo ostile.
/// I figli chiusi restano nel DOM, dentro un contenitore nascosto: il test controlla quel contenitore.
/// </summary>
public sealed class UiTreeTests : ComponentTestContext
{
    private const string Hostile = "<img src=x onerror=alert(1)>";

    [Fact]
    public void Children_are_collapsed_by_default()
    {
        IRenderedComponent<UiTree<Node>> cut = RenderTreeOf(Sample());

        Assert.Contains(HiddenContainers(cut), container => container.TextContent.Contains("Anna", StringComparison.Ordinal));
        Assert.Equal(["Reparto A", "Reparto B"], RootLabels(cut));
    }

    [Fact]
    public void Expand_all_opens_the_children()
    {
        IRenderedComponent<UiTree<Node>> cut = RenderTreeOf(Sample(), expandAll: true);

        Assert.DoesNotContain(HiddenContainers(cut), container => container.TextContent.Contains("Anna", StringComparison.Ordinal));
        Assert.Contains(cut.FindAll(".mud-collapse-container:not(.invisible)"), container => container.TextContent.Contains("Anna", StringComparison.Ordinal));
    }

    [Fact]
    public void The_item_template_renders_every_item()
    {
        IRenderedComponent<UiTree<Node>> cut = RenderTreeOf(Sample(), template: node => builder =>
        {
            builder.OpenElement(0, "strong");
            builder.AddContent(1, node.Name);
            builder.CloseElement();
        });

        // Due radici e due figli: anche i figli chiusi sono resi
        Assert.Equal(4, cut.FindAll("strong").Count);
    }

    [Fact]
    public void Selecting_an_item_reports_it()
    {
        Node? selected = null;
        IRenderedComponent<UiTree<Node>> cut = RenderTreeOf(Sample(), onSelection: node => selected = node);

        cut.Find(".mud-treeview-item-content").Click();

        Assert.NotNull(selected);
        Assert.Equal("Reparto A", selected.Name);
    }

    [Fact]
    public void Hostile_text_is_shown_as_text()
    {
        IRenderedComponent<UiTree<Node>> cut = RenderTreeOf(
            [new Node(Hostile, [])],
            template: node => builder => builder.AddContent(0, node.Name));

        Assert.Contains(Hostile, cut.Find(".mud-treeview-item-content").TextContent, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("img"));
    }

    [Fact]
    public void A_tree_without_a_children_selector_is_rejected() => Assert.Throws<InvalidOperationException>(() => Render<UiTree<Node>>(parameters =>
                                                                         {
                                                                             parameters.Add(tree => tree.Items, Sample());
                                                                         }));

    private static Node[] Sample() =>
    [
        new("Reparto A", [new("Anna", []), new("Luca", [])]),
        new("Reparto B", []),
    ];

    private static IEnumerable<IElement> HiddenContainers(IRenderedComponent<UiTree<Node>> cut) =>
        cut.FindAll(".mud-collapse-container.invisible");

    private static string[] RootLabels(IRenderedComponent<UiTree<Node>> cut) =>
        cut.FindAll("ul.mud-treeview:not(.mud-treeview-group) > li.mud-treeview-item > .mud-treeview-item-content")
            .Select(content => content.TextContent.Trim())
            .ToArray();

    private IRenderedComponent<UiTree<Node>> RenderTreeOf(
        IEnumerable<Node> items,
        bool expandAll = false,
        RenderFragment<Node>? template = null,
        Action<Node>? onSelection = null) =>
        Render<UiTree<Node>>(parameters =>
        {
            parameters.Add(tree => tree.Items, items);
            parameters.Add(tree => tree.ChildrenSelector, (Func<Node, IEnumerable<Node>?>)(node => node.Children));
            parameters.Add(tree => tree.ExpandAll, expandAll);
            parameters.Add(tree => tree.ItemTemplate, template ?? (node => builder => builder.AddContent(0, node.Name)));
            if (onSelection is not null)
            {
                parameters.Add(tree => tree.SelectedItemChanged, EventCallback.Factory.Create<Node?>(this, node => onSelection(node!)));
            }
        });

    private sealed record Node(string Name, IReadOnlyList<Node> Children);
}
