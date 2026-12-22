using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Overlay;

// Finestra del controllo sottostante che ospita il componente dell'applicazione e gli passa il contesto
internal sealed class UiDialogShell<TResult> : ComponentBase
{
    private UiDialogContext<TResult>? _context;

    [CascadingParameter]
    private IMudDialogInstance Dialog { get; set; } = default!;

    [Parameter]
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    public Type ContentType { get; set; } = default!;

    [Parameter]
    public IDictionary<string, object>? ContentParameters { get; set; }

    /// <inheritdoc />
    protected override void OnInitialized() => _context = new UiDialogContext<TResult>(
        value => Dialog.Close(DialogResult.Ok(value)),
        () => Dialog.Cancel());

    /// <inheritdoc />
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenComponent<MudDialog>(0);
        builder.AddComponentParameter(1, nameof(MudDialog.DialogContent), (RenderFragment)Content);
        builder.CloseComponent();
    }

    private void Content(RenderTreeBuilder builder)
    {
        builder.OpenComponent<CascadingValue<UiDialogContext<TResult>>>(0);
        builder.AddComponentParameter(1, nameof(CascadingValue<UiDialogContext<TResult>>.Value), _context);
        builder.AddComponentParameter(2, nameof(CascadingValue<UiDialogContext<TResult>>.IsFixed), true);
        builder.AddComponentParameter(3, nameof(CascadingValue<UiDialogContext<TResult>>.ChildContent), (RenderFragment)(child =>
        {
            child.OpenComponent<DynamicComponent>(0);
            child.AddComponentParameter(1, nameof(DynamicComponent.Type), ContentType);
            child.AddComponentParameter(2, nameof(DynamicComponent.Parameters), ContentParameters);
            child.CloseComponent();
        }));
        builder.CloseComponent();
    }
}
