using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Feedback;

/// <summary>
/// Messaggio in linea con gravità, titolo facoltativo e contenuto.
/// Gli errori e gli avvisi si annunciano subito (<c>alert</c>); le informazioni e i successi in modo non invasivo (<c>status</c>).
/// </summary>
public partial class UiMessage
{
    // Testo della libreria per il nome della gravità, letto con la stessa risoluzione degli altri testi
    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    /// <summary>Gravità del messaggio.</summary>
    [Parameter]
    public UiSeverity Severity { get; set; } = UiSeverity.Info;

    /// <summary>Titolo facoltativo, mostrato prima del contenuto.</summary>
    [Parameter]
    public string? Title { get; set; }

    /// <summary>Testo del messaggio.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    // Nome della gravità, letto dalla libreria: "Errore", "Avviso", ...
    private string SeverityName => Interceptor.Handle($"Message_Severity_{Severity}").Value;

    // Icona scelta per gravità; le icone sono nomi di Icons.Material, come nei pulsanti
    private string Icon => Severity switch
    {
        UiSeverity.Success => Icons.Material.Filled.CheckCircle,
        UiSeverity.Warning => Icons.Material.Filled.Warning,
        UiSeverity.Error => Icons.Material.Filled.Error,
        _ => Icons.Material.Filled.Info
    };

    private string Role => Severity is UiSeverity.Error or UiSeverity.Warning ? "alert" : "status";

    // La gravità diventa una classe, perché il colore venga dal tema
    private string RootClass => $"ui-message ui-message--{Severity.ToString().ToLowerInvariant()}";
}
