using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Bunit.JSInterop;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiAutocomplete{TValue}"/>: etichetta, valore iniziale mostrato e testo ostile.
/// La ricerca e la scelta dalla lista si verificano nel browser, dove il controllo MudBlazor ha il suo comportamento.
/// </summary>
public sealed class UiAutocompleteTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public void The_label_is_shown_for_the_field()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        IRenderedComponent<UiAutocomplete<string>> cut = RenderAutocomplete(new Box<string>(), label: "Città");

        Assert.Contains("Città", cut.Markup);
    }

    [Fact]
    public void The_initial_option_text_is_shown_when_its_value_is_bound()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        IRenderedComponent<UiAutocomplete<string>> cut = RenderAutocomplete(
            new Box<string> { Value = "mi" },
            initial: new UiOption<string>("mi", "Milano"));

        Assert.Equal("Milano", cut.Find("input").GetAttribute("value"));
    }

    [Fact]
    public void Hostile_label_is_shown_as_text()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        IRenderedComponent<UiAutocomplete<string>> cut = RenderAutocomplete(new Box<string>(), label: Hostile);

        Assert.DoesNotContain("<img src=x", cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("img, script"));
    }

    private IRenderedComponent<UiAutocomplete<string>> RenderAutocomplete(
        Box<string> box,
        string label = "Città",
        UiOption<string>? initial = null) =>
        Render<UiAutocomplete<string>>(p =>
        {
            p.Add(c => c.Label, label);
            p.Add(c => c.Search, (text, _) => Task.FromResult<IReadOnlyList<UiOption<string>>>(
                [new UiOption<string>("mi", "Milano")]));
            p.Add(c => c.InitialOption, initial);
            p.Bind(c => c.Value, box.Value, value => box.Value = value, () => box.Value);
        });

    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
