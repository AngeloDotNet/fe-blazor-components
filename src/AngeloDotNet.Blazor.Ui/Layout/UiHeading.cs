using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Layout;

/// <summary>
/// Titolo di livello scelto dall'applicazione (da <c>h1</c> a <c>h6</c>), usato dai componenti con intestazione.
/// </summary>
internal static class UiHeading
{
    // I valori fuori da 1-6 si riportano ai limiti: non esistono altri elementi di titolo
    internal static RenderFragment Render(int level, string cssClass, RenderFragment content) => builder =>
    {
        builder.OpenElement(0, $"h{Math.Clamp(level, 1, 6)}");
        builder.AddAttribute(1, "class", cssClass);
        builder.AddContent(2, content);
        builder.CloseElement();
    };
}
