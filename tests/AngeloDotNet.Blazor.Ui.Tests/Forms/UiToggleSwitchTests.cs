using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiToggleSwitch"/>: ruolo switch, etichetta collegata, valore e sola lettura.
/// </summary>
public sealed class UiToggleSwitchTests : ComponentTestContext
{
    [Fact]
    public void The_input_has_the_switch_role_and_a_linked_label()
    {
        IRenderedComponent<UiToggleSwitch> cut = RenderSwitch(new Box<bool>());

        IElement input = cut.Find("input");
        Assert.Equal("switch", input.GetAttribute("role"));
        Assert.Equal(input.Id, cut.Find("label").GetAttribute("for"));
    }

    [Fact]
    public void A_change_updates_the_bound_value_and_the_state_is_shown()
    {
        Box<bool> box = new();
        IRenderedComponent<UiToggleSwitch> cut = RenderSwitch(box);

        cut.Find("input").Change(true);

        Assert.True(box.Value);
        Assert.True(cut.Find("input").HasAttribute("checked"));
    }

    [Fact]
    public void Read_only_keeps_the_state_and_disables_the_switch()
    {
        Box<bool> box = new() { Value = true };
        IRenderedComponent<UiToggleSwitch> cut = RenderSwitch(box, p => p.Add(c => c.ReadOnly, true));

        Assert.True(cut.Find("input").HasAttribute("disabled"));
        cut.Find("input").Change(false);

        Assert.True(box.Value);
    }

    private IRenderedComponent<UiToggleSwitch> RenderSwitch(Box<bool> box, Action<ComponentParameterCollectionBuilder<UiToggleSwitch>>? configure = null) =>
        Render<UiToggleSwitch>(p =>
        {
            p.Add(c => c.Label, "Notifiche");
            p.Bind(c => c.Value, box.Value, value => box.Value = value, () => box.Value);
            configure?.Invoke(p);
        });

    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
