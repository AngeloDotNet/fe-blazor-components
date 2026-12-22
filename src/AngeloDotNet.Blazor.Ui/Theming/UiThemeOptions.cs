using System.Text.RegularExpressions;

namespace AngeloDotNet.Blazor.Ui.Theming;

/// <summary>
/// Personalizzazioni del tema.
/// </summary>
public sealed partial class UiThemeOptions
{
    private const int MaxBorderRadius = 32;

    /// <summary>Preferenza usata quando l'utente non ne ha ancora salvata una.</summary>
    public UiThemeMode DefaultMode { get; set; } = UiThemeMode.System;

    /// <summary>Colori del tema chiaro.</summary>
    public UiColorPalette LightPalette { get; set; } = UiColorPalette.DefaultLight;

    /// <summary>Colori del tema scuro.</summary>
    public UiColorPalette DarkPalette { get; set; } = UiColorPalette.DefaultDark;

    /// <summary>Arrotondamento degli angoli in pixel, da 0 a 32.</summary>
    public int BorderRadius { get; set; } = 6;

    /// <summary>
    /// Famiglie di caratteri in ordine di preferenza, un nome per elemento e senza virgolette.
    /// Il valore predefinito usa i font del dispositivo, senza scaricare risorse esterne.
    /// </summary>
    public IReadOnlyList<string> FontFamilies { get; set; } =
        ["system-ui", "-apple-system", "Segoe UI", "Roboto", "Helvetica Neue", "Arial", "sans-serif"];

    // I valori finiscono in un foglio di stile: si accettano solo forme note, per escludere l'iniezione di CSS
    internal void Validate()
    {
        ArgumentOutOfRangeException.ThrowIfNegative(BorderRadius, nameof(BorderRadius));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(BorderRadius, MaxBorderRadius, nameof(BorderRadius));

        if (!Enum.IsDefined(DefaultMode))
        {
            throw new ArgumentException("Preferenza di tema non valida.", nameof(DefaultMode));
        }

        ValidatePalette(LightPalette, nameof(LightPalette));
        ValidatePalette(DarkPalette, nameof(DarkPalette));

        if (FontFamilies is not { Count: > 0 } || !FontFamilies.All(f => f is not null && FontFamilyPattern().IsMatch(f)))
        {
            throw new ArgumentException(
                "Indicare almeno un font; ogni nome ammette solo lettere, cifre, spazi, trattini e trattini bassi.",
                nameof(FontFamilies));
        }
    }

    private static void ValidatePalette(UiColorPalette palette, string name)
    {
        ArgumentNullException.ThrowIfNull(palette, name);

        string[] colors =
            [palette.Primary, palette.Secondary, palette.Success, palette.Warning, palette.Danger, palette.Info];

        if (!colors.All(c => c is not null && HexColorPattern().IsMatch(c)))
        {
            throw new ArgumentException("I colori devono avere il formato #RRGGBB.", name);
        }
    }

    [GeneratedRegex(@"\A#[0-9A-Fa-f]{6}\z", RegexOptions.None, matchTimeoutMilliseconds: 100)]
    private static partial Regex HexColorPattern();

    [GeneratedRegex(@"\A[A-Za-z0-9_\- ]{1,64}\z", RegexOptions.None, matchTimeoutMilliseconds: 100)]
    private static partial Regex FontFamilyPattern();
}
