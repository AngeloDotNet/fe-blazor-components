using AngeloDotNet.Blazor.Ui.Data;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Data;

/// <summary>
/// Test di <see cref="UiDataView{TItem}"/>: righe con template, paginazione locale, stato vuoto e testo ostile.
/// </summary>
public sealed class UiDataViewTests : ComponentTestContext
{
    private const string Hostile = "<img src=x onerror=alert(1)>";

    [Fact]
    public void A_page_shows_ten_rows_and_the_next_page_the_rest()
    {
        IRenderedComponent<UiDataView<string>> cut = RenderView(Enumerable.Range(1, 12).Select(i => $"Riga {i}").ToArray());

        Assert.Equal(10, cut.FindAll("li.ui-data-view__item").Count);

        NextButton(cut).Click();

        Assert.Equal(2, cut.FindAll("li.ui-data-view__item").Count);
    }

    [Fact]
    public void The_item_template_renders_each_row()
    {
        RenderFragment<string> template = text => builder =>
        {
            builder.OpenElement(0, "strong");
            builder.AddContent(1, text);
            builder.CloseElement();
        };

        IRenderedComponent<UiDataView<string>> cut = RenderView(["Anna", "Luca"], template);

        Assert.Equal(2, cut.FindAll("li strong").Count);
    }

    [Fact]
    public void Without_a_template_each_row_shows_its_text()
    {
        IRenderedComponent<UiDataView<string>> cut = RenderView(["Anna"]);

        Assert.Equal("Anna", cut.Find("li.ui-data-view__item").TextContent);
    }

    [Fact]
    public void Without_rows_the_empty_message_is_shown()
    {
        IRenderedComponent<UiDataView<string>> cut = RenderView([]);

        Assert.Equal("Nessun elemento", cut.Find(".ui-data-view__empty").TextContent);
        Assert.Empty(cut.FindAll("li"));
    }

    [Fact]
    public void Hostile_text_is_shown_as_text()
    {
        IRenderedComponent<UiDataView<string>> cut = RenderView([Hostile]);

        Assert.Contains(Hostile, cut.Find("li").TextContent, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("li img"));
    }

    [Fact]
    public void A_page_size_below_one_is_rejected() => Assert.Throws<ArgumentOutOfRangeException>(() => RenderView(["Anna"], pageSize: 0));

    private static IElement NextButton(IRenderedComponent<UiDataView<string>> cut) =>
        cut.FindAll("nav.ui-paginator button")[2];

    private IRenderedComponent<UiDataView<string>> RenderView(
        IEnumerable<string> items,
        RenderFragment<string>? template = null,
        int pageSize = 10) =>
        Render<UiDataView<string>>(parameters =>
        {
            parameters.Add(view => view.Items, items);
            parameters.Add(view => view.ItemTemplate, template);
            parameters.Add(view => view.PageSize, pageSize);
        });
}
