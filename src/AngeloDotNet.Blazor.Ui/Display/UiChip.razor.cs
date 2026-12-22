using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Display;

/// <summary>
/// Etichetta compatta, con icona facoltativa e, se chiudibile, un pulsante per rimuoverla.
/// La rimozione vera spetta all'applicazione: il componente segnala solo <see cref="OnClose"/>.
/// </summary>
public partial class UiChip
{
    // Testo della libreria per il nome del pulsante di rimozione, letto con la stessa risoluzione degli altri testi
    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    /// <summary>Testo dell'etichetta.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Icona facoltativa, nome di <c>Icons.Material</c>.</summary>
    [Parameter]
    public string? Icon { get; set; }

    /// <summary>Se <c>true</c>, l'etichetta ha un pulsante per rimuoverla.</summary>
    [Parameter]
    public bool Closable { get; set; }

    /// <summary>Generato quando l'utente chiede di rimuovere l'etichetta.</summary>
    [Parameter]
    public EventCallback OnClose { get; set; }

    /// <summary>
    /// Nome accessibile del pulsante di rimozione. Se manca, un testo generico della libreria;
    /// con più chip uguali conviene indicare anche il contenuto (per esempio la data).
    /// </summary>
    [Parameter]
    public string? CloseLabel { get; set; }

    private string RemoveLabel => CloseLabel ?? Interceptor.Handle("Chip_Remove").Value;

    private static string CloseIcon => Icons.Material.Filled.Close;
}
