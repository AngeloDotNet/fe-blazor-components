using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiColorPicker"/>: valore in formato #rrggbb, rifiuto dei valori non validi e testo ostile.
/// La scelta del colore nel selettore del browser si verifica nel browser.
/// </summary>
public sealed class UiColorPickerTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public void The_bound_color_is_shown()
    {
        Box<string?> box = new() { Value = "#336699" };

        IRenderedComponent<UiColorPicker> cut = RenderPicker(box);

        Assert.Equal("#336699", cut.Find("input[type='color']").GetAttribute("value"));
    }

    [Fact]
    public void Choosing_a_color_stores_it_in_lowercase_hex()
    {
        Box<string?> box = new() { Value = "#000000" };
        IRenderedComponent<UiColorPicker> cut = RenderPicker(box);

        cut.Find("input").TriggerEvent("oninput", new ChangeEventArgs { Value = "#FF8800" });

        Assert.Equal("#ff8800", box.Value);
    }

    [Theory]
    [InlineData("red")]
    [InlineData("#abc")]
    [InlineData("#gg0000")]
    public void Values_that_are_not_hex_colors_are_refused(string value)
    {
        Box<string?> box = new() { Value = "#000000" };
        IRenderedComponent<UiColorPicker> cut = RenderPicker(box);

        cut.Find("input").TriggerEvent("oninput", new ChangeEventArgs { Value = value });

        Assert.Equal("#000000", box.Value);
    }

    [Fact]
    public void The_input_is_labelled_by_its_label()
    {
        Box<string?> box = new();

        IRenderedComponent<UiColorPicker> cut = RenderPicker(box);

        IElement input = cut.Find("input[type='color']");
        Assert.Equal(input.Id, cut.Find("label").GetAttribute("for"));
    }

    [Fact]
    public void Hostile_label_is_shown_as_text()
    {
        Box<string?> box = new();

        IRenderedComponent<UiColorPicker> cut = RenderPicker(box, label: Hostile);

        Assert.DoesNotContain("<img src=x", cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("img, script"));
    }

    private IRenderedComponent<UiColorPicker> RenderPicker(Box<string?> box, string label = "Colore") =>
        Render<UiColorPicker>(p =>
        {
            p.Add(c => c.Label, label);
            p.Bind(c => c.Value, box.Value, value => box.Value = value, () => box.Value);
        });

    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
