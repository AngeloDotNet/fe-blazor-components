using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Theming;

// Colori dei due temi, scritti in testa alla pagina e scelti dall'attributo che imposta lo script di avvio.
// Deriva dal fornitore del tema per generare le stesse variabili che userà la pagina interattiva
internal sealed partial class UiThemeBootStyles : MudThemeProvider
{
    // La stessa scelta di IsDarkMode, che dal componente non si può rileggere
    [Parameter]
    public bool Dark { get; set; }

    /// <inheritdoc />
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        Match variables = RootBlock().Match(BuildTheme());
        string theme = Dark ? "dark" : "light";

        // Il selettore pesa più di «:root», usato dal fornitore del tema nel corpo della pagina.
        // Il contenuto viene solo dalle opzioni, convalidate all'avvio
        builder.AddMarkupContent(0, $"<style>html:root[data-ui-theme=\"{theme}\"]{variables.Groups["body"].Value}</style>");
    }

    [GeneratedRegex(@":root\s*(?<body>\{[^}]*\})", RegexOptions.None, matchTimeoutMilliseconds: 500)]
    private static partial Regex RootBlock();
}
