using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Layout;

/// <summary>
/// Gruppo di sezioni richiudibili (<see cref="UiAccordionItem"/>). Di norma ne resta aperta una sola.
/// </summary>
public partial class UiAccordion
{
    private readonly List<UiAccordionItem> _items = [];

    /// <summary>Se <c>true</c>, più sezioni possono restare aperte insieme.</summary>
    [Parameter]
    public bool Multiple { get; set; }

    /// <summary>Le sezioni del gruppo.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    internal void Add(UiAccordionItem item) => _items.Add(item);

    internal void Remove(UiAccordionItem item) => _items.Remove(item);

    // Chiude le altre sezioni quando se ne apre una, se il gruppo ne ammette una sola
    internal async Task OpenedAsync(UiAccordionItem opened)
    {
        if (Multiple)
        {
            return;
        }

        foreach (UiAccordionItem item in _items.Where(item => item != opened).ToList())
        {
            await item.CloseAsync();
        }
    }
}
