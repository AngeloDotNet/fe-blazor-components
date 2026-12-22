using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace AngeloDotNet.Blazor.Ui.Navigation;

// Porta il focus dentro un menu appena compare. MudBlazor lo fa solo per i menu aperti dal proprio pulsante:
// senza, Esc e frecce non raggiungono un menu contestuale
internal sealed class UiMenuFocus : ComponentBase
{
    private ElementReference _element;

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "span");
        builder.AddAttribute(1, "class", "ui-menu-focus");
        builder.AddAttribute(2, "tabindex", "-1");
        builder.AddElementReferenceCapture(3, element => _element = element);
        builder.CloseElement();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await _element.FocusAsync(preventScroll: true);
        }
    }
}
