using AngeloDotNet.Blazor.Ui.Theming;
using MudBlazor;
using MudBlazor.Utilities;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Theming;

/// <summary>
/// Test delle soglie di contrasto WCAG del tema predefinito.
/// </summary>
public sealed class ThemeContrastTests
{
    private const double TextThreshold = 4.5;
    private const double BoundaryThreshold = 3;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Default_text_colors_are_readable_on_background_and_surface(bool dark)
    {
        Palette palette = DefaultPalette(dark);

        AssertContrast(TextThreshold, palette,
            (nameof(palette.TextPrimary), palette.TextPrimary),
            (nameof(palette.TextSecondary), palette.TextSecondary),
            (nameof(palette.Primary), palette.Primary),
            (nameof(palette.Secondary), palette.Secondary),
            (nameof(palette.Success), palette.Success),
            (nameof(palette.Warning), palette.Warning),
            (nameof(palette.Error), palette.Error),
            (nameof(palette.Info), palette.Info));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Default_field_borders_are_visible_on_background_and_surface(bool dark)
    {
        Palette palette = DefaultPalette(dark);

        AssertContrast(BoundaryThreshold, palette, (nameof(palette.LinesInputs), palette.LinesInputs));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Default_text_on_role_colors_is_readable(bool dark)
    {
        Palette palette = DefaultPalette(dark);
        (MudColor Back, MudColor Text)[] pairs =
        [
            (palette.Primary, palette.PrimaryContrastText),
            (palette.Secondary, palette.SecondaryContrastText),
            (palette.Success, palette.SuccessContrastText),
            (palette.Warning, palette.WarningContrastText),
            (palette.Error, palette.ErrorContrastText),
            (palette.Info, palette.InfoContrastText)
        ];

        Assert.All(pairs, p => Assert.True(
            Contrast(p.Text, p.Back) >= TextThreshold, $"{p.Text} su {p.Back}: {Contrast(p.Text, p.Back):0.00}"));
    }

    private static Palette DefaultPalette(bool dark)
    {
        MudTheme theme = MudThemeFactory.Create(new UiThemeOptions());

        return dark ? theme.PaletteDark : theme.PaletteLight;
    }

    private static void AssertContrast(double threshold, Palette palette, params (string Name, MudColor Color)[] colors)
    {
        List<string> failures = [];

        foreach ((string name, MudColor color) in colors)
        {
            foreach (MudColor under in new[] { palette.Background, palette.Surface })
            {
                double ratio = Contrast(color, under);

                if (ratio < threshold)
                {
                    failures.Add($"{name} su {under}: {ratio:0.00}");
                }
            }
        }

        Assert.True(failures.Count == 0, string.Join("; ", failures));
    }

    // Un colore trasparente si vede fuso con lo sfondo, che qui è sempre opaco
    private static double Contrast(MudColor over, MudColor under)
    {
        double alpha = over.A / 255d;
        double top = Luminance(Blend(over.R, under.R), Blend(over.G, under.G), Blend(over.B, under.B));
        double bottom = Luminance(under.R, under.G, under.B);

        return (Math.Max(top, bottom) + 0.05) / (Math.Min(top, bottom) + 0.05);

        double Blend(byte front, byte back) => (front * alpha) + (back * (1 - alpha));
    }

    private static double Luminance(double red, double green, double blue)
    {
        return (0.2126 * Linear(red)) + (0.7152 * Linear(green)) + (0.0722 * Linear(blue));

        static double Linear(double channel)
        {
            double value = channel / 255d;

            return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }
    }
}
