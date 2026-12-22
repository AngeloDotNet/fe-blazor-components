using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Navigation;

/// <summary>
/// Percorso di navigazione: l'ultima voce è la pagina corrente e non è cliccabile.
/// La libreria non naviga da sé.
/// </summary>
public sealed partial class UiBreadcrumb
{
    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    /// <summary>Le voci, dalla radice alla pagina corrente.</summary>
    [Parameter, EditorRequired]
    public IReadOnlyList<UiBreadcrumbItem> Items { get; set; } = [];

    /// <summary>Nome accessibile del percorso; se manca si usa il testo della libreria.</summary>
    [Parameter]
    public string? AriaLabel { get; set; }
}
