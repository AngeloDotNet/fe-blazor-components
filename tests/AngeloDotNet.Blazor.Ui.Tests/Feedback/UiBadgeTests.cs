using AngeloDotNet.Blazor.Ui.Feedback;
using AngleSharp.Dom;
using Bunit;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Feedback;

/// <summary>
/// Test di <see cref="UiBadge"/>: valori mostrati, massimo, zero e valori assenti, contenuto a cui è applicato.
/// </summary>
public sealed class UiBadgeTests : ComponentTestContext
{
    [Theory]
    [InlineData(3, "3")]
    [InlineData(120, "99+")]
    public void The_count_is_shown_and_capped_at_the_maximum(int value, string expected)
    {
        IRenderedComponent<UiBadge> cut = Render<UiBadge>(p => p.Add(c => c.Value, value));

        Assert.Equal(expected, cut.Find(".ui-badge").TextContent);
    }

    [Fact]
    public void A_custom_maximum_is_used()
    {
        IRenderedComponent<UiBadge> cut = Render<UiBadge>(p => p
            .Add(c => c.Value, 10)
            .Add(c => c.Max, 9));

        Assert.Equal("9+", cut.Find(".ui-badge").TextContent);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-4)]
    public void Zero_and_negative_values_are_hidden_by_default(int value)
    {
        IRenderedComponent<UiBadge> cut = Render<UiBadge>(p => p.Add(c => c.Value, value));

        Assert.Empty(cut.FindAll(".ui-badge"));
    }

    [Fact]
    public void Zero_is_shown_when_requested()
    {
        IRenderedComponent<UiBadge> cut = Render<UiBadge>(p => p
            .Add(c => c.Value, 0)
            .Add(c => c.ShowZero, true));

        Assert.Equal("0", cut.Find(".ui-badge").TextContent);
    }

    [Fact]
    public void A_missing_value_shows_no_badge()
    {
        IRenderedComponent<UiBadge> cut = Render<UiBadge>(p => p.Add(c => c.ShowZero, true));

        Assert.Empty(cut.FindAll(".ui-badge"));
    }

    [Fact]
    public void The_badge_is_applied_to_the_content()
    {
        IRenderedComponent<UiBadge> cut = Render<UiBadge>(p => p
            .Add(c => c.Value, 2)
            .AddChildContent("<span>Messaggi</span>"));

        IElement host = cut.Find(".ui-badge-host");
        Assert.Equal("Messaggi", host.QuerySelector("span")?.TextContent);
        Assert.NotNull(host.QuerySelector(".ui-badge"));
        Assert.DoesNotContain("ui-badge-host--alone", host.ClassName);
    }
}
