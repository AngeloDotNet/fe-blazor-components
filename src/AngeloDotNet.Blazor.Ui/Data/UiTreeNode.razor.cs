using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Data;

/// <summary>
/// Una voce dell'albero e, ricorsivamente, i suoi figli. Usato da <see cref="UiTree{TItem}"/>.
/// </summary>
/// <typeparam name="TItem">Tipo dell'elemento.</typeparam>
public partial class UiTreeNode<TItem>
{
    /// <summary>Elemento della voce.</summary>
    [Parameter, EditorRequired]
    public TItem Item { get; set; } = default!;

    /// <summary>Figli dell'elemento.</summary>
    [Parameter, EditorRequired]
    public Func<TItem, IEnumerable<TItem>?>? ChildrenSelector { get; set; }

    /// <summary>Contenuto della voce.</summary>
    [Parameter]
    public RenderFragment<TItem>? ItemTemplate { get; set; }

    /// <summary>Se <c>true</c>, la voce è aperta all'inizio.</summary>
    [Parameter]
    public bool ExpandAll { get; set; }

    private List<TItem> _children = [];

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (ChildrenSelector is null)
        {
            throw new InvalidOperationException("UiTreeNode richiede ChildrenSelector.");
        }

        _children = (ChildrenSelector(Item) ?? []).ToList();
    }
}
