using AngeloDotNet.Blazor.Ui.Actions;
using AngeloDotNet.Blazor.Ui.Feedback;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Feedback;

/// <summary>
/// Test di <see cref="UiTooltip"/>: testo collegato all'ancoraggio, apertura con mouse e focus, chiusura con Esc.
/// </summary>
public sealed class UiTooltipTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public void The_text_is_hidden_until_focus()
    {
        IRenderedComponent<UiTooltip> cut = Render<UiTooltip>(p => p
            .Add(c => c.Text, "Salva")
            .AddChildContent("<button>Ok</button>"));

        IElement text = cut.Find("[role='tooltip']");
        Assert.True(text.HasAttribute("hidden"));

        cut.Find(".ui-tooltip").TriggerEvent("onfocusin", new FocusEventArgs());

        Assert.False(cut.Find("[role='tooltip']").HasAttribute("hidden"));
    }

    [Fact]
    public void A_button_inside_the_tooltip_is_described_by_its_text()
    {
        RenderFragment button = builder =>
        {
            builder.OpenComponent<UiButton>(0);
            builder.AddAttribute(1, nameof(UiButton.ChildContent), (RenderFragment)(inner => inner.AddContent(2, "Salva")));
            builder.CloseComponent();
        };
        IRenderedComponent<UiTooltip> cut = Render<UiTooltip>(p => p
            .Add(c => c.Text, "Salva le modifiche")
            .Add(c => c.ChildContent, button));

        Assert.Equal(cut.Find("[role='tooltip']").Id, cut.Find("button").GetAttribute("aria-describedby"));
    }

    [Fact]
    public void The_mouse_shows_and_leaving_hides_it()
    {
        IRenderedComponent<UiTooltip> cut = Render<UiTooltip>(p => p.Add(c => c.Text, "Aiuto"));

        cut.Find(".ui-tooltip").TriggerEvent("onmouseenter", new MouseEventArgs());
        Assert.False(cut.Find("[role='tooltip']").HasAttribute("hidden"));

        cut.Find(".ui-tooltip").TriggerEvent("onmouseleave", new MouseEventArgs());
        Assert.True(cut.Find("[role='tooltip']").HasAttribute("hidden"));
    }

    [Fact]
    public void Escape_hides_it_and_other_keys_do_not()
    {
        IRenderedComponent<UiTooltip> cut = Render<UiTooltip>(p => p.Add(c => c.Text, "Aiuto"));
        cut.Find(".ui-tooltip").TriggerEvent("onmouseenter", new MouseEventArgs());

        cut.Find(".ui-tooltip").TriggerEvent("onkeydown", new KeyboardEventArgs { Key = "a" });
        Assert.False(cut.Find("[role='tooltip']").HasAttribute("hidden"));

        cut.Find(".ui-tooltip").TriggerEvent("onkeydown", new KeyboardEventArgs { Key = "Escape" });
        Assert.True(cut.Find("[role='tooltip']").HasAttribute("hidden"));
    }

    [Fact]
    public void Hostile_text_is_shown_as_text()
    {
        IRenderedComponent<UiTooltip> cut = Render<UiTooltip>(p => p.Add(c => c.Text, Hostile));

        Assert.Equal(Hostile, cut.Find("[role='tooltip']").TextContent.Trim());
        Assert.Empty(cut.FindAll("img, script"));
    }
}
