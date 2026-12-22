using AngeloDotNet.Blazor.Ui.Data;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Data;

/// <summary>
/// Test di <see cref="UiPaginator"/>: pagine a partire da 1, comandi disabilitati ai bordi, dimensione della pagina e valori non validi.
/// </summary>
public sealed class UiPaginatorTests : ComponentTestContext
{
    [Fact]
    public void Shows_the_current_page_and_the_total_pages()
    {
        IRenderedComponent<UiPaginator> cut = RenderPaginator(pageNumber: 2, totalCount: 25, pageSize: 10);

        Assert.Contains("Pagina 2 di 3", cut.Find(".ui-paginator__info").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void An_empty_list_has_one_page()
    {
        IRenderedComponent<UiPaginator> cut = RenderPaginator(pageNumber: 1, totalCount: 0, pageSize: 10);

        Assert.Contains("Pagina 1 di 1", cut.Find(".ui-paginator__info").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void A_page_beyond_the_total_is_shown_as_the_last_page()
    {
        IRenderedComponent<UiPaginator> cut = RenderPaginator(pageNumber: 99, totalCount: 25, pageSize: 10);

        Assert.Contains("Pagina 3 di 3", cut.Find(".ui-paginator__info").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void Next_asks_for_the_following_page()
    {
        int? requested = null;
        IRenderedComponent<UiPaginator> cut = RenderPaginator(
            pageNumber: 1, totalCount: 25, pageSize: 10, onPageNumberChanged: page => requested = page);

        Buttons(cut)[2].Click();

        Assert.Equal(2, requested);
    }

    [Fact]
    public void First_and_previous_are_disabled_on_the_first_page()
    {
        IRenderedComponent<UiPaginator> cut = RenderPaginator(pageNumber: 1, totalCount: 25, pageSize: 10);

        IElement[] buttons = Buttons(cut);

        Assert.True(buttons[0].HasAttribute("disabled"));
        Assert.True(buttons[1].HasAttribute("disabled"));
        Assert.False(buttons[2].HasAttribute("disabled"));
    }

    [Fact]
    public void Next_and_last_are_disabled_on_the_last_page()
    {
        IRenderedComponent<UiPaginator> cut = RenderPaginator(pageNumber: 3, totalCount: 25, pageSize: 10);

        IElement[] buttons = Buttons(cut);

        Assert.True(buttons[2].HasAttribute("disabled"));
        Assert.True(buttons[3].HasAttribute("disabled"));
        Assert.False(buttons[1].HasAttribute("disabled"));
    }

    [Fact]
    public void Changing_the_page_size_asks_for_the_new_size_and_the_first_page()
    {
        int? size = null;
        int? page = null;
        IRenderedComponent<UiPaginator> cut = RenderPaginator(
            pageNumber: 2, totalCount: 60, pageSize: 10,
            onPageSizeChanged: value => size = value, onPageNumberChanged: value => page = value);

        cut.Find("select").Change("25");

        Assert.Equal(25, size);
        Assert.Equal(1, page);
    }

    [Fact]
    public void Disabled_disables_every_command()
    {
        IRenderedComponent<UiPaginator> cut = RenderPaginator(pageNumber: 2, totalCount: 60, pageSize: 10, disabled: true);

        Assert.All(Buttons(cut), button => Assert.True(button.HasAttribute("disabled")));
        Assert.True(cut.Find("select").HasAttribute("disabled"));
    }

    [Fact]
    public void Navigation_has_a_label_and_the_info_is_announced()
    {
        IRenderedComponent<UiPaginator> cut = RenderPaginator(pageNumber: 1, totalCount: 25, pageSize: 10);

        Assert.Equal("Paginazione", cut.Find("nav").GetAttribute("aria-label"));
        Assert.Equal("polite", cut.Find(".ui-paginator__info").GetAttribute("aria-live"));
    }

    [Fact]
    public void A_page_size_below_one_is_rejected() => Assert.Throws<ArgumentOutOfRangeException>(() => RenderPaginator(pageNumber: 1, totalCount: 25, pageSize: 0));

    [Fact]
    public void A_negative_total_is_rejected() => Assert.Throws<ArgumentOutOfRangeException>(() => RenderPaginator(pageNumber: 1, totalCount: -1, pageSize: 10));

    private static IElement[] Buttons(IRenderedComponent<UiPaginator> cut) => [.. cut.FindAll("button")];

    private IRenderedComponent<UiPaginator> RenderPaginator(
        int pageNumber,
        int totalCount,
        int pageSize,
        bool disabled = false,
        Action<int>? onPageNumberChanged = null,
        Action<int>? onPageSizeChanged = null) =>
        Render<UiPaginator>(parameters =>
        {
            parameters.Add(component => component.PageNumber, pageNumber);
            parameters.Add(component => component.PageSize, pageSize);
            parameters.Add(component => component.TotalCount, totalCount);
            parameters.Add(component => component.Disabled, disabled);
            if (onPageNumberChanged is not null)
            {
                parameters.Add(component => component.PageNumberChanged, EventCallback.Factory.Create(this, onPageNumberChanged));
            }

            if (onPageSizeChanged is not null)
            {
                parameters.Add(component => component.PageSizeChanged, EventCallback.Factory.Create(this, onPageSizeChanged));
            }
        });
}
