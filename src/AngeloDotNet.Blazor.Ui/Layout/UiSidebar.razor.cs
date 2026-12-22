using AngeloDotNet.Blazor.Ui.Navigation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Layout;

/// <summary>
/// Voci di navigazione di una sidebar. Le voci con <see cref="UiMenuItem.Href"/> ammesso sono collegamenti, con quella
/// della pagina corrente evidenziata; le altre eseguono la loro azione; quelle con sottovoci sono gruppi richiudibili.
/// La libreria non naviga da sé.
/// </summary>
public sealed partial class UiSidebar : IDisposable
{
    [Inject]
    private NavigationManager Navigation { get; set; } = null!;

    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    [CascadingParameter]
    private UiAppShell? Shell { get; set; }

    /// <summary>Le voci.</summary>
    [Parameter]
    [EditorRequired]
    public IReadOnlyList<UiMenuItem> Items { get; set; } = [];

    /// <summary>Nome accessibile della navigazione; se manca si usa il testo della libreria.</summary>
    [Parameter]
    public string? AriaLabel { get; set; }

    /// <inheritdoc />
    public void Dispose() => Navigation.LocationChanged -= OnLocationChanged;

    /// <inheritdoc />
    protected override void OnInitialized() => Navigation.LocationChanged += OnLocationChanged;

    // È corrente una sola voce: fra quelle il cui indirizzo è la pagina o un suo antenato, la più lunga.
    // La radice dell'applicazione vale solo per sé stessa, altrimenti sarebbe corrente ovunque
    private UiMenuItem? CurrentItem()
    {
        string page = PathOf(Navigation.Uri);
        string root = PathOf(Navigation.BaseUri);

        return Flatten(Items)
            .Where(item => !item.Disabled && UiLinkTarget.Accept(item.Href) is not null)
            .Select(item => (Item: item, Path: TargetPath(UiLinkTarget.Accept(item.Href)!)))
            .Where(link => link.Path is not null)
            .Where(link => page == link.Path || (link.Path != root && page.StartsWith(link.Path! + "/", StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(link => link.Path!.Length)
            .Select(link => link.Item)
            .FirstOrDefault();
    }

    // Un indirizzo scritto male resta un collegamento, ma non può essere la pagina corrente
    private string? TargetPath(string href) =>
        Uri.TryCreate(new Uri(Navigation.BaseUri), href, out Uri? target) && target.IsAbsoluteUri ? PathOf(target.AbsoluteUri) : null;

    // Indirizzo senza query, frammento e barra finale
    private static string PathOf(string address) => new Uri(address).GetLeftPart(UriPartial.Path).TrimEnd('/');

    private static IEnumerable<UiMenuItem> Flatten(IEnumerable<UiMenuItem> items) =>
        items.SelectMany(item => item.Disabled ? [item] : Flatten(item.Children).Prepend(item));

    // Il gruppo che contiene la pagina corrente si mostra aperto
    private static bool Contains(UiMenuItem group, UiMenuItem? current) =>
        current is not null && Flatten(group.Children).Any(item => ReferenceEquals(item, current));

    private void OnLocationChanged(object? sender, LocationChangedEventArgs args) => _ = InvokeAsync(StateHasChanged);

    private Task CloseDrawerAsync() => Shell?.CloseDrawerAsync() ?? Task.CompletedTask;

    private async Task SelectAsync(UiMenuItem item)
    {
        await CloseDrawerAsync();
        await item.OnClick.InvokeAsync();
    }
}
