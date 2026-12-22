using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Feedback;

/// <summary>
/// Contatore sopra un contenuto, per esempio il numero di messaggi non letti.
/// Zero e valori assenti non si mostrano, salvo <see cref="ShowZero"/>; i valori oltre <see cref="Max"/> diventano «Max+».
/// </summary>
public partial class UiBadge
{
    /// <summary>Valore del contatore. Assente o negativo: nessun contatore.</summary>
    [Parameter]
    public int? Value { get; set; }

    /// <summary>Valore massimo mostrato; sopra, il contatore riporta il massimo seguito da «+».</summary>
    [Parameter]
    public int Max { get; set; } = 99;

    /// <summary>Se <c>true</c>, anche lo zero si mostra.</summary>
    [Parameter]
    public bool ShowZero { get; set; }

    /// <summary>Contenuto a cui il contatore è applicato; senza contenuto il contatore è da solo.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    private bool ShowBadge => Value is { } count && count >= 0 && (count > 0 || ShowZero);

    private string Display => Value is not { } count
        ? string.Empty
        : count > Max
            ? $"{Math.Max(0, Max).ToString(CultureInfo.InvariantCulture)}+"
            : count.ToString(CultureInfo.InvariantCulture);

    private string HostClass => ChildContent is null ? "ui-badge-host ui-badge-host--alone" : "ui-badge-host";
}
