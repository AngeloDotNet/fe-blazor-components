using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Navigation;

// Voci di un menu, con i sottomenu: comune al menu e al menu contestuale
internal static class UiMenuContent
{
    internal static RenderFragment Focus => builder =>
    {
        builder.OpenComponent<UiMenuFocus>(0);
        builder.CloseComponent();
    };

    internal static RenderFragment Render(IReadOnlyList<UiMenuItem> items) => builder =>
    {
        foreach (UiMenuItem item in items)
        {
            if (item.Children.Count > 0)
            {
                builder.OpenComponent<MudMenu>(0);
                builder.SetKey(item);
                builder.AddComponentParameter(1, nameof(MudMenu.Label), item.Text);
                builder.AddComponentParameter(2, nameof(MudMenu.StartIcon), item.Icon);
                builder.AddComponentParameter(3, nameof(MudMenu.Disabled), item.Disabled);
                builder.AddComponentParameter(4, nameof(MudMenu.ChildContent), Render(item.Children));
                builder.CloseComponent();
                continue;
            }

            string? href = item.Disabled ? null : UiLinkTarget.Accept(item.Href);

            builder.OpenComponent<MudMenuItem>(5);
            builder.SetKey(item);
            builder.AddComponentParameter(6, nameof(MudMenuItem.Label), item.Text);
            builder.AddComponentParameter(7, nameof(MudMenuItem.Icon), item.Icon);
            builder.AddComponentParameter(8, nameof(MudMenuItem.Disabled), item.Disabled);
            builder.AddComponentParameter(9, nameof(MudMenuItem.Href), href);

            if (item.OnClick.HasDelegate)
            {
                builder.AddComponentParameter(10, nameof(MudMenuItem.OnClick),
                    EventCallback.Factory.Create<MouseEventArgs>(item, () => item.OnClick.InvokeAsync()));
            }

            builder.CloseComponent();
        }
    };
}
