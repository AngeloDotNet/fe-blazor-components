using AngeloDotNet.Blazor.Ui.Theming;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Theming;

/// <summary>
/// Test della validazione delle opzioni del tema, compresi gli input ostili.
/// </summary>
public sealed class UiThemeOptionsTests
{
    [Fact]
    public void Default_options_are_valid()
    {
        ServiceCollection services = new();

        services.AddAngeloUi();

        Assert.Contains(services, d => d.ServiceType == typeof(UiThemeOptions));
    }

    [Theory]
    [InlineData("")]
    [InlineData("red")]
    [InlineData("#FFF")]
    [InlineData("#GGGGGG")]
    [InlineData("#1D4ED8\n")]
    [InlineData("#1D4ED8;} body{display:none}")]
    [InlineData("</style><script>alert(1)</script>")]
    [InlineData("url(https://example.com/x)")]
    public void Invalid_color_stops_registration(string color)
    {
        ServiceCollection services = new();

        Assert.Throws<ArgumentException>(() => services.AddAngeloUi(o =>
            o.Theme.DarkPalette = UiColorPalette.DefaultDark with { Info = color }));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Arial; }")]
    [InlineData("Arial', serif")]
    [InlineData("</style>")]
    [InlineData("url(x)")]
    [InlineData("Arial\n")]
    public void Invalid_font_stops_registration(string font)
    {
        ServiceCollection services = new();

        Assert.Throws<ArgumentException>(() => services.AddAngeloUi(o => o.Theme.FontFamilies = [font]));
    }

    [Fact]
    public void Empty_font_list_stops_registration()
    {
        ServiceCollection services = new();

        Assert.Throws<ArgumentException>(() => services.AddAngeloUi(o => o.Theme.FontFamilies = []));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(33)]
    public void Border_radius_out_of_range_stops_registration(int radius)
    {
        ServiceCollection services = new();

        Assert.Throws<ArgumentOutOfRangeException>(() => services.AddAngeloUi(o => o.Theme.BorderRadius = radius));
    }

    [Fact]
    public void Unknown_default_mode_stops_registration()
    {
        ServiceCollection services = new();

        Assert.Throws<ArgumentException>(() => services.AddAngeloUi(o => o.Theme.DefaultMode = (UiThemeMode)99));
    }
}
