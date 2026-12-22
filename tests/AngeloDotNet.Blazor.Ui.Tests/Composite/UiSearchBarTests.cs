using AngeloDotNet.Blazor.Ui.Composite;
using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Composite;

/// <summary>
/// Barra di ricerca: ritardo, Invio, cancellazione, annullamento delle ricerche superate e valore dall'applicazione.
/// </summary>
public sealed class UiSearchBarTests : ComponentTestContext
{
    private readonly List<UiSearchRequest> _requests = [];

    private IRenderedComponent<UiSearchBar> RenderBar(string? value = null) => Render<UiSearchBar>(p => p
        .Add(s => s.Value, value)
        .Add(s => s.OnSearch, request => _requests.Add(request)));

    [Fact]
    public void Typing_searches_once_after_the_delay()
    {
        IRenderedComponent<UiSearchBar> bar = RenderBar();

        bar.Find("input").Input("ma");
        bar.Find("input").Input("mar");

        Assert.Empty(_requests);
        bar.WaitForAssertion(() => Assert.Equal("mar", Assert.Single(_requests).Text), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Enter_searches_at_once_and_replaces_the_pending_search()
    {
        IRenderedComponent<UiSearchBar> bar = RenderBar();

        bar.Find("input").Input("mar");
        bar.Find("input").KeyDown(new KeyboardEventArgs { Key = "Enter" });

        Assert.Equal("mar", Assert.Single(_requests).Text);
    }

    [Fact]
    public void A_new_search_cancels_the_previous_one()
    {
        IRenderedComponent<UiSearchBar> bar = RenderBar("a");

        bar.Find("input").KeyDown(new KeyboardEventArgs { Key = "Enter" });
        bar.Find("input").KeyDown(new KeyboardEventArgs { Key = "Enter" });

        Assert.True(_requests[0].CancellationToken.IsCancellationRequested);
        Assert.False(_requests[1].CancellationToken.IsCancellationRequested);
    }

    [Fact]
    public void Clear_button_appears_with_text_and_searches_the_empty_string()
    {
        string? bound = "mar";
        IRenderedComponent<UiSearchBar> bar = Render<UiSearchBar>(p => p
            .Add(s => s.Value, bound)
            .Add(s => s.ValueChanged, value => bound = value)
            .Add(s => s.OnSearch, request => _requests.Add(request)));

        bar.Find("button[aria-label='Cancella la ricerca']").Click();

        Assert.Equal(string.Empty, bound);
        Assert.Equal(string.Empty, Assert.Single(_requests).Text);
        Assert.Empty(bar.FindAll("button"));
    }

    [Fact]
    public void Field_has_a_default_label_and_is_a_search_landmark()
    {
        IRenderedComponent<UiSearchBar> bar = RenderBar();

        Assert.Equal("Cerca", bar.Find("[role='search'] label").TextContent);
        Assert.Empty(bar.FindAll("button"));
    }

    [Fact]
    public void Value_from_the_application_replaces_the_text()
    {
        IRenderedComponent<UiSearchBar> bar = RenderBar("uno");

        bar.Render(p => p.Add(s => s.Value, "due"));

        Assert.Equal("due", bar.Find("input").GetAttribute("value"));
        Assert.Empty(_requests);
    }
}
