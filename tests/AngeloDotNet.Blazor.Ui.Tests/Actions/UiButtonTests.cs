using AngeloDotNet.Blazor.Ui.Actions;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Actions;

/// <summary>
/// Test di <see cref="UiButton"/>.
/// </summary>
public sealed class UiButtonTests : ComponentTestContext
{
    [Fact]
    public void Is_a_plain_button_by_default()
    {
        IElement button = Render<UiButton>(p => p.AddChildContent("Salva")).Find("button");

        Assert.Equal("button", button.GetAttribute("type"));
        Assert.Equal("Salva", button.TextContent.Trim());
        Assert.False(button.HasAttribute("disabled"));
        Assert.False(button.HasAttribute("aria-busy"));
    }

    [Theory]
    [InlineData(UiButtonType.Submit, "submit")]
    [InlineData(UiButtonType.Reset, "reset")]
    public void Type_sets_the_html_type(UiButtonType type, string expected) =>
        Assert.Equal(expected, Render<UiButton>(p => p.Add(c => c.Type, type)).Find("button").GetAttribute("type"));

    [Theory]
    [InlineData(UiVariant.Primary, Variant.Filled, Color.Primary)]
    [InlineData(UiVariant.Secondary, Variant.Filled, Color.Secondary)]
    [InlineData(UiVariant.Danger, Variant.Filled, Color.Error)]
    [InlineData(UiVariant.Ghost, Variant.Text, Color.Inherit)]
    public void Variant_selects_the_appearance(UiVariant variant, object expectedVariant, object expectedColor)
    {
        MudButton inner = Render<UiButton>(p => p.Add(c => c.Variant, variant)).FindComponent<MudButton>().Instance;

        Assert.Equal(expectedVariant, inner.Variant);
        Assert.Equal(expectedColor, inner.Color);
    }

    [Theory]
    [InlineData(UiSize.Small, Size.Small)]
    [InlineData(UiSize.Medium, Size.Medium)]
    [InlineData(UiSize.Large, Size.Large)]
    public void Size_selects_the_dimension(UiSize size, object expected) =>
        Assert.Equal(expected, Render<UiButton>(p => p.Add(c => c.Size, size)).FindComponent<MudButton>().Instance.Size);

    [Theory]
    [InlineData(UiIconPosition.Start, Icons.Material.Filled.Save, null)]
    [InlineData(UiIconPosition.End, null, Icons.Material.Filled.Save)]
    public void Icon_is_placed_where_requested(UiIconPosition position, string? start, string? end)
    {
        MudButton inner = Render<UiButton>(p => p
            .Add(c => c.Icon, Icons.Material.Filled.Save)
            .Add(c => c.IconPosition, position)).FindComponent<MudButton>().Instance;

        Assert.Equal(start, inner.StartIcon);
        Assert.Equal(end, inner.EndIcon);
    }

    [Fact]
    public void Full_width_and_disabled_have_effect()
    {
        IRenderedComponent<UiButton> cut = Render<UiButton>(p => p
            .Add(c => c.FullWidth, true)
            .Add(c => c.Disabled, true));

        Assert.True(cut.FindComponent<MudButton>().Instance.FullWidth);
        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void Extra_attributes_reach_the_button_without_replacing_its_classes()
    {
        IElement button = Render<UiButton>(p => p
            .AddUnmatched("class", "toolbar-action")
            .AddUnmatched("style", "margin:1px")
            .AddUnmatched("aria-label", "Salva il documento")).Find("button");

        Assert.Contains("toolbar-action", button.ClassList);
        Assert.Contains("mud-button-root", button.ClassList);
        Assert.Contains("margin:1px", button.GetAttribute("style"), StringComparison.Ordinal);
        Assert.Equal("Salva il documento", button.GetAttribute("aria-label"));
    }

    [Fact]
    public void Loading_disables_the_button_and_hides_the_indicator_from_assistive_technology()
    {
        IElement button = Render<UiButton>(p => p
            .Add(c => c.Loading, true)
            .Add(c => c.Icon, Icons.Material.Filled.Save)
            .AddChildContent("Salva")).Find("button");

        Assert.True(button.HasAttribute("disabled"));
        Assert.Equal("true", button.GetAttribute("aria-busy"));
        Assert.NotNull(button.QuerySelector("[aria-hidden='true'] [role='progressbar']"));
        Assert.Equal("Salva", button.TextContent.Trim());
    }

    [Fact]
    public async Task Stays_loading_while_the_click_handler_runs_and_ignores_further_clicks()
    {
        TaskCompletionSource completion = new();
        int calls = 0;
        IRenderedComponent<UiButton> cut = Render<UiButton>(p => p.Add(c => c.OnClick, async (MouseEventArgs _) =>
        {
            calls++;
            await completion.Task;
        }));

        Task first = cut.Find("button").ClickAsync(new MouseEventArgs());
        cut.WaitForAssertion(() => Assert.True(cut.Find("button").HasAttribute("disabled")));
        await cut.Find("button").ClickAsync(new MouseEventArgs());
        completion.SetResult();
        await first;

        Assert.Equal(1, calls);
        cut.WaitForAssertion(() => Assert.False(cut.Find("button").HasAttribute("disabled")));
    }

    [Fact]
    public async Task Without_auto_loading_the_button_stays_enabled()
    {
        TaskCompletionSource completion = new();
        IRenderedComponent<UiButton> cut = Render<UiButton>(p => p
            .Add(c => c.AutoLoading, false)
            .Add(c => c.OnClick, async (MouseEventArgs _) => await completion.Task));

        Task click = cut.Find("button").ClickAsync(new MouseEventArgs());

        Assert.False(cut.Find("button").HasAttribute("disabled"));
        completion.SetResult();
        await click;
    }

    [Fact]
    public async Task A_failing_handler_ends_the_loading_state_and_keeps_the_error()
    {
        IRenderedComponent<UiButton> cut = Render<UiButton>(p => p.Add(c => c.OnClick,
            (MouseEventArgs _) => Task.FromException(new InvalidOperationException("errore"))));

        await Assert.ThrowsAsync<InvalidOperationException>(() => cut.Find("button").ClickAsync(new MouseEventArgs()));

        cut.Render();
        Assert.False(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public async Task A_disabled_button_does_not_run_the_handler()
    {
        int calls = 0;
        IRenderedComponent<UiButton> cut = Render<UiButton>(p => p
            .Add(c => c.Disabled, true)
            .Add(c => c.OnClick, (MouseEventArgs _) => calls++));

        await cut.Find("button").ClickAsync(new MouseEventArgs());

        Assert.Equal(0, calls);
    }
}
