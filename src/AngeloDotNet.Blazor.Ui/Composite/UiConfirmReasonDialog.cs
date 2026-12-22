using System.Linq.Expressions;
using AngeloDotNet.Blazor.Ui.Actions;
using AngeloDotNet.Blazor.Ui.Forms;
using AngeloDotNet.Blazor.Ui.Overlay;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace AngeloDotNet.Blazor.Ui.Composite;

// Contenuto della finestra di conferma con motivo. In C# per non diventare un componente pubblico
internal sealed class UiConfirmReasonDialog : ComponentBase
{
    private string? _reason;

    [CascadingParameter]
    private UiDialogContext<string> Dialog { get; set; } = null!;

    [Parameter]
    public string Message { get; set; } = string.Empty;

    [Parameter]
    public string ReasonLabel { get; set; } = string.Empty;

    [Parameter]
    public string ConfirmText { get; set; } = string.Empty;

    [Parameter]
    public string CancelText { get; set; } = string.Empty;

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenComponent<UiDialogContent>(0);
        builder.AddComponentParameter(1, nameof(UiDialogContent.ChildContent), (RenderFragment)Body);
        builder.AddComponentParameter(2, nameof(UiDialogContent.Footer), (RenderFragment)Footer);
        builder.CloseComponent();
    }

    private void Body(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "p");
        builder.AddContent(1, Message);
        builder.CloseElement();

        builder.OpenComponent<UiTextarea>(2);
        builder.AddComponentParameter(3, nameof(UiTextarea.Label), ReasonLabel);
        builder.AddComponentParameter(4, nameof(UiTextarea.Required), true);
        builder.AddComponentParameter(5, nameof(UiTextarea.UpdateOn), UiInputUpdate.Input);
        builder.AddComponentParameter(6, nameof(UiTextarea.Value), _reason);
        builder.AddComponentParameter(7, nameof(UiTextarea.ValueChanged),
            EventCallback.Factory.Create<string?>(this, value => _reason = value));
        builder.AddComponentParameter(8, nameof(UiTextarea.ValueExpression), (Expression<Func<string?>>)(() => _reason));
        builder.CloseComponent();
    }

    private void Footer(RenderTreeBuilder builder)
    {
        builder.OpenComponent<UiButton>(0);
        builder.AddComponentParameter(1, nameof(UiButton.Variant), UiVariant.Ghost);
        builder.AddComponentParameter(2, nameof(UiButton.OnClick),
            EventCallback.Factory.Create<MouseEventArgs>(this, () => Dialog.Cancel()));
        builder.AddComponentParameter(3, nameof(UiButton.ChildContent), (RenderFragment)(child => child.AddContent(0, CancelText)));
        builder.CloseComponent();

        builder.OpenComponent<UiButton>(4);
        builder.AddComponentParameter(5, nameof(UiButton.Disabled), string.IsNullOrWhiteSpace(_reason));
        builder.AddComponentParameter(6, nameof(UiButton.OnClick), EventCallback.Factory.Create<MouseEventArgs>(this, Confirm));
        builder.AddComponentParameter(7, nameof(UiButton.ChildContent), (RenderFragment)(child => child.AddContent(0, ConfirmText)));
        builder.CloseComponent();
    }

    // Il controllo si ripete qui: il pulsante disabilitato è solo un aiuto visivo
    private void Confirm()
    {
        if (!string.IsNullOrWhiteSpace(_reason))
        {
            Dialog.Close(_reason.Trim());
        }
    }
}
