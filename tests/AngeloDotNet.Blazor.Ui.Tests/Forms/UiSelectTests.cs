using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiSelect{TValue}"/>: etichetta collegata, opzioni, segnaposto, scelta e testo ostile.
/// </summary>
public sealed class UiSelectTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    private static readonly IReadOnlyList<UiOption<string>> Countries =
    [
        new UiOption<string>("it", "Italia"),
        new UiOption<string>("fr", "Francia"),
        new UiOption<string>("de", "Germania")
    ];

    [Fact]
    public void The_label_is_linked_to_the_select_and_the_options_are_listed()
    {
        IRenderedComponent<UiSelect<string>> cut = RenderSelect(new Box<string>());

        IElement select = cut.Find("select");
        Assert.Equal(select.Id, cut.Find("label").GetAttribute("for"));
        Assert.Equal(["Italia", "Francia", "Germania"], cut.FindAll("option").Select(option => option.TextContent.Trim()));
    }

    [Fact]
    public void The_placeholder_is_selected_when_no_option_matches()
    {
        IRenderedComponent<UiSelect<string>> cut = RenderSelect(new Box<string> { Value = "xx" }, p => p.Add(c => c.Placeholder, "Scegli un paese"));

        IElement first = cut.FindAll("option")[0];
        Assert.Equal("Scegli un paese", first.TextContent.Trim());
        Assert.True(first.HasAttribute("selected"));
    }

    [Fact]
    public void The_matching_option_is_selected()
    {
        IRenderedComponent<UiSelect<string>> cut = RenderSelect(new Box<string> { Value = "fr" });

        Assert.True(cut.FindAll("option")[1].HasAttribute("selected"));
    }

    [Fact]
    public void Choosing_an_option_updates_the_bound_value()
    {
        Box<string> box = new();
        IRenderedComponent<UiSelect<string>> cut = RenderSelect(box);

        cut.Find("select").Change("2");

        Assert.Equal("de", box.Value);
    }

    [Fact]
    public void Choosing_the_placeholder_clears_the_value()
    {
        Box<string> box = new() { Value = "it" };
        IRenderedComponent<UiSelect<string>> cut = RenderSelect(box, p => p.Add(c => c.Placeholder, "Scegli"));

        cut.Find("select").Change(string.Empty);

        Assert.Null(box.Value);
    }

    [Fact]
    public void Hostile_option_label_is_shown_as_text()
    {
        IRenderedComponent<UiSelect<string>> cut = RenderSelect(new Box<string>(),
            options: [new UiOption<string>("x", Hostile)]);

        Assert.Equal(Hostile, cut.Find("option").TextContent.Trim());
        Assert.Empty(cut.FindAll("img, script"));
    }

    private IRenderedComponent<UiSelect<string>> RenderSelect(
        Box<string> box,
        Action<Bunit.ComponentParameterCollectionBuilder<UiSelect<string>>>? configure = null,
        IReadOnlyList<UiOption<string>>? options = null) =>
        Render<UiSelect<string>>(p =>
        {
            p.Add(c => c.Label, "Paese");
            p.Add(c => c.Options, options ?? Countries);
            p.Bind(c => c.Value, box.Value, value => box.Value = value, () => box.Value);
            configure?.Invoke(p);
        });

    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
