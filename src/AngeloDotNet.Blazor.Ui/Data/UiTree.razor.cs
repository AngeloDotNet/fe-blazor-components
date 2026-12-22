using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Data;

/// <summary>
/// Albero di elementi gerarchici, con una voce selezionabile alla volta. I figli di ogni elemento vengono da <see cref="ChildrenSelector"/>.
/// Il componente non modifica gli elementi ricevuti.
/// </summary>
/// <typeparam name="TItem">Tipo dell'elemento.</typeparam>
public partial class UiTree<TItem>
{
    /// <summary>Elementi radice dell'albero.</summary>
    [Parameter, EditorRequired]
    public IEnumerable<TItem>? Items { get; set; }

    /// <summary>Figli di un elemento. Restituisce <see langword="null"/> o una lista vuota per una foglia.</summary>
    [Parameter, EditorRequired]
    public Func<TItem, IEnumerable<TItem>?>? ChildrenSelector { get; set; }

    /// <summary>Contenuto di un elemento. Senza template l'elemento mostra il testo di <c>ToString()</c>.</summary>
    [Parameter]
    public RenderFragment<TItem>? ItemTemplate { get; set; }

    /// <summary>Se <c>true</c>, gli elementi sono aperti all'inizio. Non cambia lo stato delle voci aperte dopo il caricamento.</summary>
    [Parameter]
    public bool ExpandAll { get; set; }

    /// <summary>Voce selezionata. Si usa con <c>@bind-SelectedItem</c>.</summary>
    [Parameter]
    public TItem? SelectedItem { get; set; }

    /// <summary>Notifica la voce selezionata.</summary>
    [Parameter]
    public EventCallback<TItem?> SelectedItemChanged { get; set; }

    private IEnumerable<TItem> _roots = [];

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (ChildrenSelector is null)
        {
            throw new InvalidOperationException("UiTree richiede ChildrenSelector.");
        }

        _roots = Items ?? [];
    }

    private Task OnSelectedValueChangedAsync(TItem? value) => SelectedItemChanged.InvokeAsync(value);
}
