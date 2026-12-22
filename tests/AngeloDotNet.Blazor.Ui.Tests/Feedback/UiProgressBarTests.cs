using AngeloDotNet.Blazor.Ui.Feedback;
using AngleSharp.Dom;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Feedback;

/// <summary>
/// Test di <see cref="UiProgressBar"/>: intervallo e valori esposti, avanzamento indeterminato, nome accessibile.
/// </summary>
public sealed class UiProgressBarTests : ComponentTestContext
{
    [Fact]
    public void The_value_is_exposed_as_a_progressbar_range_and_drives_the_fill()
    {
        IRenderedComponent<UiProgressBar> cut = Render<UiProgressBar>(p => p.Add(c => c.Value, 40));

        IElement bar = cut.Find("[role='progressbar']");
        Assert.Equal("0", bar.GetAttribute("aria-valuemin"));
        Assert.Equal("100", bar.GetAttribute("aria-valuemax"));
        Assert.Equal("40", bar.GetAttribute("aria-valuenow"));
        Assert.Contains("width: 40%", cut.Find(".ui-progress__fill").GetAttribute("style"));
    }

    [Theory]
    [InlineData(150, "100")]
    [InlineData(-5, "0")]
    [InlineData(double.NaN, "0")]
    public void Values_outside_the_range_are_limited(double value, string expected)
    {
        IRenderedComponent<UiProgressBar> cut = Render<UiProgressBar>(p => p.Add(c => c.Value, value));

        Assert.Equal(expected, cut.Find("[role='progressbar']").GetAttribute("aria-valuenow"));
    }

    [Fact]
    public void Indeterminate_bar_hides_its_values_and_animates_a_segment()
    {
        IRenderedComponent<UiProgressBar> cut = Render<UiProgressBar>(p => p.Add(c => c.Indeterminate, true));

        IElement bar = cut.Find("[role='progressbar']");
        Assert.Null(bar.GetAttribute("aria-valuenow"));
        Assert.Null(bar.GetAttribute("aria-valuemin"));
        Assert.Null(bar.GetAttribute("aria-valuemax"));
        Assert.True(bar.ClassList.Contains("ui-progress--indeterminate"));
        Assert.Equal(string.Empty, cut.Find(".ui-progress__fill").GetAttribute("style") ?? string.Empty);
    }

    [Fact]
    public void The_name_is_the_label_or_the_localized_default()
    {
        IRenderedComponent<UiProgressBar> byDefault = Render<UiProgressBar>();
        IRenderedComponent<UiProgressBar> named = Render<UiProgressBar>(p => p.Add(c => c.Label, "Caricamento file"));

        string expected = Services.GetRequiredService<ILocalizationInterceptor>()
            .Handle("Progress_Label").Value;
        Assert.Equal(expected, byDefault.Find("[role='progressbar']").GetAttribute("aria-label"));
        Assert.Equal("Caricamento file", named.Find("[role='progressbar']").GetAttribute("aria-label"));
    }
}
