using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiSlider"/>: limiti, passo, valore mostrato, aggiornamento durante lo spostamento e testo ostile.
/// Il trascinamento con il mouse e le frecce si verificano nel browser.
/// </summary>
public sealed class UiSliderTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public void Limits_and_step_reach_the_range_input()
    {
        Box<double> box = new() { Value = 3 };

        IRenderedComponent<UiSlider> cut = RenderSlider(box, min: 1, max: 9, step: 2);

        IElement input = cut.Find("input[type='range']");
        Assert.Equal("1", input.GetAttribute("min"));
        Assert.Equal("9", input.GetAttribute("max"));
        Assert.Equal("2", input.GetAttribute("step"));
        Assert.Equal("3", input.GetAttribute("value"));
    }

    [Fact]
    public void The_input_is_labelled_by_its_label()
    {
        Box<double> box = new();

        IRenderedComponent<UiSlider> cut = RenderSlider(box, label: "Volume");

        Assert.Equal(cut.Find("input").Id, cut.Find("label").GetAttribute("for"));
        Assert.Contains("Volume", cut.Find("label").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void Moving_the_slider_updates_the_value()
    {
        Box<double> box = new();
        IRenderedComponent<UiSlider> cut = RenderSlider(box);

        cut.Find("input").TriggerEvent("oninput", new ChangeEventArgs { Value = "7" });

        Assert.Equal(7, box.Value);
    }

    [Fact]
    public void Read_only_slider_is_disabled()
    {
        Box<double> box = new() { Value = 4 };

        IRenderedComponent<UiSlider> cut = RenderSlider(box, readOnly: true);

        Assert.True(cut.Find("input").HasAttribute("disabled"));
    }

    [Fact]
    public void Hostile_label_is_shown_as_text()
    {
        Box<double> box = new();

        IRenderedComponent<UiSlider> cut = RenderSlider(box, label: Hostile);

        Assert.DoesNotContain("<img src=x", cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("img, script"));
    }

    private IRenderedComponent<UiSlider> RenderSlider(Box<double> box, string label = "Volume", double min = 0,
        double max = 10, double step = 1, bool readOnly = false) =>
        Render<UiSlider>(p =>
        {
            p.Add(c => c.Label, label);
            p.Add(c => c.Min, min);
            p.Add(c => c.Max, max);
            p.Add(c => c.Step, step);
            p.Add(c => c.ReadOnly, readOnly);
            p.Bind(c => c.Value, box.Value, value => box.Value = value, () => box.Value);
        });

    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
