using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Feedback;

/// <summary>
/// Segnaposto di caricamento a righe o a forme. Non ha animazioni quando il sistema chiede movimento ridotto.
/// Il contenitore è annunciato come stato di caricamento; le forme sono nascoste ai lettori di schermo.
/// </summary>
public partial class UiSkeleton
{
    // Testo della libreria per l'annuncio di caricamento, letto con la stessa risoluzione degli altri testi
    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    /// <summary>Forma del segnaposto: righe, rettangolo o cerchio.</summary>
    [Parameter]
    public UiSkeletonShape Shape { get; set; } = UiSkeletonShape.Line;

    /// <summary>Numero di righe, usato solo con la forma <see cref="UiSkeletonShape.Line"/>. Il minimo è 1.</summary>
    [Parameter]
    public int Lines { get; set; } = 3;

    // Un segnaposto senza righe non si vede: il minimo è sempre una riga
    private int LineCount => Math.Max(1, Lines);

    private string LoadingText => Interceptor.Handle("Skeleton_Loading").Value;

    // La forma diventa una classe, perché le dimensioni e i colori stiano nel CSS
    private string RootClass => $"ui-skeleton ui-skeleton--{Shape.ToString().ToLowerInvariant()}";
}
