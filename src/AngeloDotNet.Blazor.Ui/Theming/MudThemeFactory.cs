using System.Globalization;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Theming;

// Unico punto in cui le opzioni della libreria diventano il tema di MudBlazor
internal static class MudThemeFactory
{
    private const string LightText = "#FFFFFF";
    private const string DarkText = "#0F172A";

    public static MudTheme Create(UiThemeOptions options)
    {
        MudTheme theme = new()
        {
            PaletteLight = Fill(new PaletteLight(), options.LightPalette),
            PaletteDark = Fill(new PaletteDark(), options.DarkPalette)
        };

        // I valori predefiniti di MudBlazor non raggiungono le soglie di contrasto WCAG: 3:1 per i bordi
        // dei campi nei due temi e, nel tema scuro, 4,5:1 per il testo secondario (etichette e aiuti)
        theme.PaletteLight.LinesInputs = "#8C8C8C";
        theme.PaletteDark.LinesInputs = "rgba(255,255,255,0.4)";
        theme.PaletteDark.TextSecondary = "rgba(255,255,255,0.55)";

        theme.LayoutProperties.DefaultBorderRadius =
            string.Create(CultureInfo.InvariantCulture, $"{options.BorderRadius}px");
        theme.Typography.Default.FontFamily = [.. options.FontFamilies];
        // Il testo dei pulsanti resta come lo scrive l'applicazione, che così conserva sigle e nomi
        theme.Typography.Button.TextTransform = "none";

        return theme;
    }

    internal static string TextOn(string background) =>
        Contrast(background, LightText) >= Contrast(background, DarkText) ? LightText : DarkText;

    private static T Fill<T>(T target, UiColorPalette source)
        where T : Palette
    {
        target.Primary = source.Primary;
        target.PrimaryContrastText = TextOn(source.Primary);
        target.Secondary = source.Secondary;
        target.SecondaryContrastText = TextOn(source.Secondary);
        target.Success = source.Success;
        target.SuccessContrastText = TextOn(source.Success);
        target.Warning = source.Warning;
        target.WarningContrastText = TextOn(source.Warning);
        target.Error = source.Danger;
        target.ErrorContrastText = TextOn(source.Danger);
        target.Info = source.Info;
        target.InfoContrastText = TextOn(source.Info);

        return target;
    }

    // Rapporto di contrasto secondo la definizione WCAG
    private static double Contrast(string first, string second)
    {
        double a = Luminance(first);
        double b = Luminance(second);

        return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
    }

    private static double Luminance(string hex) =>
        (0.2126 * Channel(hex, 1)) + (0.7152 * Channel(hex, 3)) + (0.0722 * Channel(hex, 5));

    private static double Channel(string hex, int start)
    {
        double value = int.Parse(hex.AsSpan(start, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255d;

        return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
    }
}
