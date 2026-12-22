using AngeloDotNet.Blazor.Ui.Display;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Display;

/// <summary>
/// Test di <see cref="UiChip"/>: testo, icona, pulsante di rimozione con nome e segnale di chiusura.
/// </summary>
public sealed class UiChipTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public void The_label_is_shown_without_a_remove_button_when_not_closable()
    {
        IRenderedComponent<UiChip> cut = Render<UiChip>(p => p.AddChildContent("Blazor"));

        Assert.Equal("Blazor", cut.Find(".ui-chip__label").TextContent);
        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void The_icon_is_shown_when_set()
    {
        IRenderedComponent<UiChip> cut = Render<UiChip>(p => p
            .Add(c => c.Icon, Icons.Material.Filled.Label)
            .AddChildContent("Tag"));

        Assert.Single(cut.FindAll(".mud-icon-root"));
    }

    [Fact]
    public void A_closable_chip_has_a_named_remove_button_that_raises_close()
    {
        bool closed = false;
        IRenderedComponent<UiChip> cut = Render<UiChip>(p => p
            .Add(c => c.Closable, true)
            .Add(c => c.OnClose, EventCallback.Factory.Create(this, () => closed = true))
            .AddChildContent("Blazor"));

        string expected = Services.GetRequiredService<ILocalizationInterceptor>().Handle("Chip_Remove").Value;
        IElement button = cut.Find("button.ui-chip__close");
        Assert.Equal(expected, button.GetAttribute("aria-label"));

        button.Click();

        Assert.True(closed);
    }

    [Fact]
    public void Hostile_text_is_shown_as_text()
    {
        IRenderedComponent<UiChip> cut = Render<UiChip>(p => p
            .Add(c => c.Closable, true)
            .AddChildContent(builder => builder.AddContent(0, Hostile)));

        Assert.Equal(Hostile, cut.Find(".ui-chip__label").TextContent.Trim());
        Assert.Empty(cut.FindAll("img, script"));
    }
}
