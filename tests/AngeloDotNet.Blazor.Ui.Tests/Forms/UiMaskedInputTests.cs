using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiMaskedInput"/>: il valore contiene solo i caratteri digitati, il testo mostra i caratteri fissi.
/// La digitazione tasto per tasto si verifica nel browser.
/// </summary>
public sealed class UiMaskedInputTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public void The_value_is_shown_with_the_fixed_characters()
    {
        Box<string?> box = new() { Value = "1234567" };

        IRenderedComponent<UiMaskedInput> cut = RenderMasked(box, "###-####");

        Assert.Equal("123-4567", cut.Find("input").GetAttribute("value"));
    }

    [Fact]
    public void Typed_characters_become_the_value_without_fixed_characters()
    {
        Box<string?> box = new();
        IRenderedComponent<UiMaskedInput> cut = RenderMasked(box, "###-####");

        cut.Find("input").TriggerEvent("onchange", new ChangeEventArgs { Value = "123" });
        cut.Find("input").TriggerEvent("onblur", new FocusEventArgs());

        Assert.Equal("123", box.Value);
    }

    [Fact]
    public void Letters_are_refused_by_a_digit_position()
    {
        Box<string?> box = new();
        IRenderedComponent<UiMaskedInput> cut = RenderMasked(box, "###-####");

        cut.Find("input").TriggerEvent("onchange", new ChangeEventArgs { Value = "1a2" });
        cut.Find("input").TriggerEvent("onblur", new FocusEventArgs());

        Assert.Equal("12", box.Value);
    }

    [Fact]
    public void The_input_is_labelled_by_its_label()
    {
        Box<string?> box = new();

        IRenderedComponent<UiMaskedInput> cut = RenderMasked(box, "AA-00", label: "Codice");

        Assert.Equal(cut.Find("input").Id, cut.Find("label").GetAttribute("for"));
    }

    [Fact]
    public void Hostile_label_is_shown_as_text()
    {
        Box<string?> box = new();

        IRenderedComponent<UiMaskedInput> cut = RenderMasked(box, "###", label: Hostile);

        Assert.DoesNotContain("<img src=x", cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("img, script"));
    }

    [Fact]
    public void A_value_changed_by_the_application_is_shown_formatted()
    {
        Box<string?> box = new() { Value = "1234" };
        IRenderedComponent<UiMaskedInput> cut = RenderMasked(box, "###-####");

        box.Value = "7654321";
        cut.Render(p => p.Bind(c => c.Value, box.Value, value => box.Value = value, () => box.Value));

        Assert.Equal("765-4321", cut.Find("input").GetAttribute("value"));
    }

    private IRenderedComponent<UiMaskedInput> RenderMasked(Box<string?> box, string mask, string label = "Codice") =>
        Render<UiMaskedInput>(p =>
        {
            p.Add(c => c.Label, label);
            p.Add(c => c.Mask, mask);
            p.Bind(c => c.Value, box.Value, value => box.Value = value, () => box.Value);
        });

    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
