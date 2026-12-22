using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Navigation;

/// <summary>
/// Menu a discesa aperto da un pulsante, con sottomenu. La libreria non naviga da sé: le voci con
/// <see cref="UiMenuItem.Href"/> sono collegamenti, le altre eseguono la loro azione.
/// </summary>
public sealed partial class UiMenu
{
    /// <summary>Le voci.</summary>
    [Parameter, EditorRequired]
    public IReadOnlyList<UiMenuItem> Items { get; set; } = [];

    /// <summary>Testo del pulsante. Senza testo il pulsante mostra la sola icona.</summary>
    [Parameter]
    public string? Text { get; set; }

    /// <summary>Icona del pulsante.</summary>
    [Parameter]
    public string? Icon { get; set; }

    /// <summary>Nome accessibile del pulsante: obbligatorio con la sola icona.</summary>
    [Parameter]
    public string? AriaLabel { get; set; }

    /// <summary>Disabilita il menu.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (string.IsNullOrWhiteSpace(Text) && (Icon is null || string.IsNullOrWhiteSpace(AriaLabel)))
        {
            throw new InvalidOperationException("UiMenu richiede Text, oppure Icon e AriaLabel.");
        }
    }
}
