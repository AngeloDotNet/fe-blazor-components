namespace AngeloDotNet.Blazor.Ui.Theming;

/// <summary>
/// Colori principali di un tema, in formato esadecimale <c>#RRGGBB</c>.
/// Il colore del testo sopra ciascuno di essi è calcolato per avere il contrasto maggiore.
/// </summary>
public sealed record UiColorPalette
{
    /// <summary>Colore primario.</summary>
    public required string Primary { get; init; }

    /// <summary>Colore secondario.</summary>
    public required string Secondary { get; init; }

    /// <summary>Colore di successo.</summary>
    public required string Success { get; init; }

    /// <summary>Colore di avviso.</summary>
    public required string Warning { get; init; }

    /// <summary>Colore di errore e di pericolo.</summary>
    public required string Danger { get; init; }

    /// <summary>Colore informativo.</summary>
    public required string Info { get; init; }

    /// <summary>Colori predefiniti del tema chiaro.</summary>
    public static UiColorPalette DefaultLight { get; } = new()
    {
        Primary = "#1D4ED8",
        Secondary = "#475569",
        Success = "#15803D",
        Warning = "#B45309",
        Danger = "#B91C1C",
        Info = "#0369A1"
    };

    /// <summary>Colori predefiniti del tema scuro.</summary>
    public static UiColorPalette DefaultDark { get; } = new()
    {
        Primary = "#60A5FA",
        Secondary = "#94A3B8",
        Success = "#4ADE80",
        Warning = "#FBBF24",
        Danger = "#FA8282",
        Info = "#38BDF8"
    };
}
