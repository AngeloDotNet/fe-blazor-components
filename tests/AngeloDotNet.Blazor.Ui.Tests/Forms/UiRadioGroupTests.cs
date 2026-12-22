using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiRadioGroup{TValue}"/>: gruppo con legend, opzioni con etichette ripetute, scelta e testo ostile.
/// </summary>
public sealed class UiRadioGroupTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    // Due opzioni con la stessa etichetta: devono restare due scelte distinte
    private static readonly IReadOnlyList<UiOption<int>> Options =
    [
        new UiOption<int>(1, "Sì"),
        new UiOption<int>(2, "No"),
        new UiOption<int>(3, "Sì")
    ];

    [Fact]
    public void Each_option_has_its_own_id_and_label_even_when_labels_repeat()
    {
        Box<int> box = new() { Value = 3 };
        IRenderedComponent<UiRadioGroup<int>> cut = RenderGroup(box, Options);

        IElement[] radios = cut.FindAll("input[type='radio']").ToArray();
        Assert.Equal(3, radios.Length);
        Assert.Equal(3, radios.Select(radio => radio.Id).Distinct().Count());
        Assert.Equal(["Sì", "No", "Sì"], cut.FindAll(".ui-choice__text").Select(text => text.TextContent.Trim()));
        for (int index = 0; index < radios.Length; index++)
        {
            Assert.Equal(radios[index].Id, cut.FindAll("label")[index].GetAttribute("for"));
        }

        Assert.False(radios[0].HasAttribute("checked"));
        Assert.True(radios[2].HasAttribute("checked"));
    }

    [Fact]
    public void The_group_is_a_fieldset_named_by_its_legend()
    {
        IRenderedComponent<UiRadioGroup<int>> cut = RenderGroup(new Box<int>(), Options);

        Assert.Equal("Risposta", cut.Find("fieldset > legend").TextContent.Trim());
    }

    [Fact]
    public void Choosing_an_option_updates_the_bound_value()
    {
        Box<int> box = new() { Value = 1 };

        RenderGroup(box, Options).FindAll("input[type='radio']")[1].Change("2");

        Assert.Equal(2, box.Value);
    }

    [Fact]
    public void A_disabled_group_disables_every_option()
    {
        IRenderedComponent<UiRadioGroup<int>> cut = RenderGroup(new Box<int>(), Options, p => p.Add(c => c.Disabled, true));

        Assert.All(cut.FindAll("input[type='radio']"), radio => Assert.True(radio.HasAttribute("disabled")));
    }

    [Fact]
    public void Hostile_option_label_is_shown_as_text()
    {
        IRenderedComponent<UiRadioGroup<int>> cut = RenderGroup(new Box<int>(), [new UiOption<int>(1, Hostile)]);

        Assert.Equal(Hostile, cut.Find(".ui-choice__text").TextContent.Trim());
        Assert.Empty(cut.FindAll("img, script"));
    }

    private IRenderedComponent<UiRadioGroup<int>> RenderGroup(
        Box<int> box,
        IReadOnlyList<UiOption<int>> options,
        Action<ComponentParameterCollectionBuilder<UiRadioGroup<int>>>? configure = null) =>
        Render<UiRadioGroup<int>>(p =>
        {
            p.Add(c => c.Label, "Risposta");
            p.Add(c => c.Options, options);
            p.Bind(c => c.Value, box.Value, value => box.Value = value, () => box.Value);
            configure?.Invoke(p);
        });

    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
