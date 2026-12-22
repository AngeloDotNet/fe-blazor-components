using AngeloDotNet.Blazor.Ui.Overlay;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace AngeloDotNet.Blazor.Ui.Tests.Overlay;

// Contenuto di prova: un pulsante conferma il nome ricevuto, l'altro annulla
internal sealed class NameDialog : ComponentBase
{
    [CascadingParameter]
    private UiDialogContext<string> Dialog { get; set; } = default!;

    [Parameter]
    public string Name { get; set; } = "Ada";

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "button");
        builder.AddAttribute(1, "class", "ok");
        builder.AddAttribute(2, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, () => Dialog.Close(Name)));
        builder.AddContent(3, Name);
        builder.CloseElement();
        builder.OpenElement(4, "button");
        builder.AddAttribute(5, "class", "no");
        builder.AddAttribute(6, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, Dialog.Cancel));
        builder.CloseElement();
    }
}
