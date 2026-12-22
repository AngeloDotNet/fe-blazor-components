using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiCheckbox"/>: etichetta collegata, valore, dimensione, sola lettura, aiuto, obbligo e testo ostile.
/// </summary>
public sealed class UiCheckboxTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public void The_label_is_linked_to_the_checkbox()
    {
        IRenderedComponent<UiCheckbox> cut = RenderCheckbox(new Box<bool>(), label: "Accetto i termini");

        IElement input = cut.Find("input[type='checkbox']");
        Assert.Equal(input.Id, cut.Find("label").GetAttribute("for"));
        Assert.Equal("Accetto i termini", cut.Find(".ui-choice__text").TextContent.Trim());
    }

    [Fact]
    public void The_value_is_shown_as_checked()
    {
        IRenderedComponent<UiCheckbox> cut = RenderCheckbox(new Box<bool> { Value = true });

        Assert.True(cut.Find("input").HasAttribute("checked"));
    }

    [Fact]
    public void A_change_updates_the_bound_value()
    {
        Box<bool> box = new();

        RenderCheckbox(box).Find("input").Change(true);

        Assert.True(box.Value);
    }

    [Theory]
    [InlineData(UiSize.Small, "ui-checkbox--small")]
    [InlineData(UiSize.Large, "ui-checkbox--large")]
    public void The_size_changes_the_class(UiSize size, string expected)
    {
        IRenderedComponent<UiCheckbox> cut = RenderCheckbox(new Box<bool>(), p => p.Add(c => c.Size, size));

        Assert.True(cut.Find(".ui-checkbox").ClassList.Contains(expected));
    }

    [Fact]
    public void Read_only_keeps_the_value_and_ignores_changes()
    {
        Box<bool> box = new() { Value = true };
        IRenderedComponent<UiCheckbox> cut = RenderCheckbox(box, p => p.Add(c => c.ReadOnly, true));

        Assert.True(cut.Find("input").HasAttribute("disabled"));
        cut.Find("input").Change(false);

        Assert.True(box.Value);
    }

    [Fact]
    public void The_hint_is_described_by_the_checkbox()
    {
        IRenderedComponent<UiCheckbox> cut = RenderCheckbox(new Box<bool>(), p => p.Add(c => c.Hint, "Serve per procedere"));

        IElement hint = cut.Find(".ui-choice__hint");
        Assert.Equal(hint.Id, cut.Find("input").GetAttribute("aria-describedby"));
        Assert.Equal("Serve per procedere", hint.TextContent.Trim());
    }

    [Fact]
    public void Required_marks_the_input_and_hides_the_asterisk_from_readers()
    {
        IRenderedComponent<UiCheckbox> cut = RenderCheckbox(new Box<bool>(), p => p.Add(c => c.Required, true));

        Assert.True(cut.Find("input").HasAttribute("required"));
        Assert.Equal("*", cut.Find("[aria-hidden='true']").TextContent.Trim());
    }

    [Fact]
    public void Hostile_label_is_shown_as_text()
    {
        IRenderedComponent<UiCheckbox> cut = RenderCheckbox(new Box<bool>(), label: Hostile);

        Assert.Equal(Hostile, cut.Find(".ui-choice__text").TextContent.Trim());
        Assert.Empty(cut.FindAll("img, script"));
    }

    private IRenderedComponent<UiCheckbox> RenderCheckbox(
        Box<bool> box,
        Action<ComponentParameterCollectionBuilder<UiCheckbox>>? configure = null,
        string label = "Accetto") =>
        Render<UiCheckbox>(p =>
        {
            p.Add(c => c.Label, label);
            p.Bind(c => c.Value, box.Value, value => box.Value = value, () => box.Value);
            configure?.Invoke(p);
        });

    // Contenitore del valore: il binding ha un oggetto con cui confrontarsi
    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
