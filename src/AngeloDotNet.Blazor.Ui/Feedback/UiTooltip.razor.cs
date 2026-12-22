using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace AngeloDotNet.Blazor.Ui.Feedback;

/// <summary>
/// Testo di aiuto che compare al passaggio del mouse e al focus, e si chiude con Esc.
/// Il testo è collegato all'elemento con <c>aria-describedby</c>. Il contenuto deve essere focusabile per essere raggiunto da tastiera.
/// </summary>
public partial class UiTooltip
{
    // Nome del valore a cascata con l'id del testo: i controlli Ui* che ne hanno bisogno lo leggono da soli
    internal const string DescriptionCascadeName = "UiTooltipTextId";

    private readonly string _textId = $"ui-tooltip-{Guid.NewGuid():N}";
    private bool _open;

    /// <summary>Testo dell'aiuto, mostrato come testo semplice.</summary>
    [Parameter]
    [EditorRequired]
    public string Text { get; set; } = string.Empty;

    /// <summary>Elemento a cui si riferisce l'aiuto, di solito un pulsante.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    private void Show() => _open = true;

    private void Hide() => _open = false;

    // Esc chiude l'aiuto senza spostare il focus (WCAG 1.4.13)
    private void OnKeyDown(KeyboardEventArgs args)
    {
        if (args.Key is "Escape" or "Esc")
        {
            _open = false;
        }
    }
}
