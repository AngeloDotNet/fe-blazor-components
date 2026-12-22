using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiMultiSelect{TValue}"/>: opzioni selezionate, scelta multipla e testo ostile.
/// </summary>
public sealed class UiMultiSelectTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    private static readonly string[] ChosenIndexes = ["2", "0"];

    private static readonly IReadOnlyList<string> NoValues = [];

    private static readonly IReadOnlyList<UiOption<string>> Countries =
    [
        new UiOption<string>("it", "Italia"),
        new UiOption<string>("fr", "Francia"),
        new UiOption<string>("de", "Germania")
    ];

    [Fact]
    public void The_select_is_multiple_and_its_label_is_linked()
    {
        IRenderedComponent<UiMultiSelect<string>> cut = RenderMulti(new Box<IReadOnlyList<string>>());

        IElement select = cut.Find("select");
        Assert.True(select.HasAttribute("multiple"));
        Assert.Equal(select.Id, cut.Find("label").GetAttribute("for"));
    }

    [Fact]
    public void The_chosen_values_are_shown_as_selected()
    {
        IRenderedComponent<UiMultiSelect<string>> cut = RenderMulti(new Box<IReadOnlyList<string>> { Value = ["it", "de"] });

        IElement[] options = cut.FindAll("option").ToArray();
        Assert.True(options[0].HasAttribute("selected"));
        Assert.False(options[1].HasAttribute("selected"));
        Assert.True(options[2].HasAttribute("selected"));
    }

    [Fact]
    public void Choosing_several_options_updates_the_bound_values_in_option_order()
    {
        Box<IReadOnlyList<string>> box = new();

        RenderMulti(box).Find("select").TriggerEvent("onchange", new Microsoft.AspNetCore.Components.ChangeEventArgs { Value = ChosenIndexes });

        Assert.Equal(["de", "it"], box.Value);
    }

    [Fact]
    public void Hostile_option_label_is_shown_as_text()
    {
        IRenderedComponent<UiMultiSelect<string>> cut = RenderMulti(new Box<IReadOnlyList<string>>(),
            options: [new UiOption<string>("x", Hostile)]);

        Assert.Equal(Hostile, cut.Find("option").TextContent.Trim());
        Assert.Empty(cut.FindAll("img, script"));
    }

    private IRenderedComponent<UiMultiSelect<string>> RenderMulti(
        Box<IReadOnlyList<string>> box,
        IReadOnlyList<UiOption<string>>? options = null) =>
        Render<UiMultiSelect<string>>(p =>
        {
            p.Add(c => c.Label, "Paesi");
            p.Add(c => c.Options, options ?? Countries);
            p.Bind(c => c.Value, box.Value ?? NoValues, value => box.Value = value, () => box.Value);
        });

    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
