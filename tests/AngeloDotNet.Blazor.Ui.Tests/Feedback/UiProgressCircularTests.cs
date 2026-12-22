using AngeloDotNet.Blazor.Ui.Feedback;
using AngleSharp.Dom;
using Bunit;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Feedback;

/// <summary>
/// Test di <see cref="UiProgressCircular"/>: arco proporzionale al valore, intervallo esposto, avanzamento indeterminato.
/// </summary>
public sealed class UiProgressCircularTests : ComponentTestContext
{
    [Fact]
    public void The_arc_length_follows_the_value_and_the_range_is_exposed()
    {
        IRenderedComponent<UiProgressCircular> cut = Render<UiProgressCircular>(p => p.Add(c => c.Value, 25));

        IElement bar = cut.Find("[role='progressbar']");
        Assert.Equal("0", bar.GetAttribute("aria-valuemin"));
        Assert.Equal("100", bar.GetAttribute("aria-valuemax"));
        Assert.Equal("25", bar.GetAttribute("aria-valuenow"));
        Assert.Equal("25 100", cut.Find(".ui-progress-circular__arc").GetAttribute("stroke-dasharray"));
    }

    [Theory]
    [InlineData(200, "100", "100 100")]
    [InlineData(-10, "0", "0 100")]
    public void Values_outside_the_range_are_limited(double value, string expectedNow, string expectedArc)
    {
        IRenderedComponent<UiProgressCircular> cut = Render<UiProgressCircular>(p => p.Add(c => c.Value, value));

        Assert.Equal(expectedNow, cut.Find("[role='progressbar']").GetAttribute("aria-valuenow"));
        Assert.Equal(expectedArc, cut.Find(".ui-progress-circular__arc").GetAttribute("stroke-dasharray"));
    }

    [Fact]
    public void Indeterminate_indicator_hides_its_values_and_shows_a_fixed_segment()
    {
        IRenderedComponent<UiProgressCircular> cut = Render<UiProgressCircular>(p => p
            .Add(c => c.Indeterminate, true)
            .Add(c => c.Value, 80));

        IElement bar = cut.Find("[role='progressbar']");
        Assert.Null(bar.GetAttribute("aria-valuenow"));
        Assert.True(bar.ClassList.Contains("ui-progress-circular--indeterminate"));
        Assert.Equal("25 100", cut.Find(".ui-progress-circular__arc").GetAttribute("stroke-dasharray"));
    }
}
