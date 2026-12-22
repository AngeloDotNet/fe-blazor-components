using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiInputNumber{TValue}"/>: tipo, limiti, lettura in cultura invariante e messaggi.
/// </summary>
public sealed class UiInputNumberTests : ComponentTestContext
{
    [Fact]
    public void It_renders_a_number_field_that_accepts_any_step()
    {
        IElement input = RenderNumber(new Box<decimal?>(), p => p.Add(c => c.Placeholder, "0")).Find("input");

        Assert.Equal("number", input.GetAttribute("type"));
        Assert.Equal("any", input.GetAttribute("step"));
        Assert.Equal("0", input.GetAttribute("placeholder"));
    }

    [Fact]
    public void Min_and_max_reach_the_input_in_invariant_culture()
    {
        IElement input = RenderNumber(new Box<decimal?>(), p => p
            .Add(c => c.Min, 0.5m)
            .Add(c => c.Max, 10m)).Find("input");

        Assert.Equal("0.5", input.GetAttribute("min"));
        Assert.Equal("10", input.GetAttribute("max"));
    }

    [Fact]
    public void Integers_are_bound_on_change()
    {
        Box<int?> box = new();

        RenderNumber(box).Find("input").Change("42");

        Assert.Equal(42, box.Value);
    }

    [Fact]
    public void Decimals_are_read_with_a_dot_as_separator()
    {
        Box<decimal?> box = new();

        RenderNumber(box).Find("input").Change("12.5");

        Assert.Equal(12.5m, box.Value);
    }

    [Fact]
    public void An_empty_value_is_null_for_a_nullable_type()
    {
        Box<int?> box = new() { Value = 5 };

        RenderNumber(box).Find("input").Change(string.Empty);

        Assert.Null(box.Value);
    }

    [Fact]
    public async Task Text_that_is_not_a_number_shows_the_library_message_after_blur()
    {
        Box<decimal?> box = new();
        EditContext context = new(box);
        IRenderedComponent<UiInputNumber<decimal?>> cut = RenderNumber(box, p => p.AddCascadingValue(context));

        cut.Find("input").Change("abc");
        await cut.Find("input").BlurAsync(new());

        Assert.Contains(ExpectedMessage(), cut.Find(".mud-input-error").TextContent, StringComparison.Ordinal);
        Assert.Equal("true", cut.Find("input").GetAttribute("aria-invalid"));
    }

    [Fact]
    public async Task An_empty_value_is_an_error_for_a_non_nullable_type()
    {
        Box<int> box = new();
        EditContext context = new(box);
        IRenderedComponent<UiInputNumber<int>> cut = RenderNumber(box, p => p.AddCascadingValue(context));

        cut.Find("input").Change(string.Empty);
        await cut.Find("input").BlurAsync(new());

        Assert.Contains(ExpectedMessage(), cut.Find(".mud-input-error").TextContent, StringComparison.Ordinal);
    }

    // Stesso testo che il componente legge dalla libreria, nella cultura corrente
    private string ExpectedMessage() =>
        Services.GetRequiredService<ILocalizationInterceptor>().Handle("Converter_InvalidNumber").Value;

    // Con un tipo non annullabile il limite non indicato vale 0: non deve diventare un attributo
    [Fact]
    public void Unset_limits_are_not_applied_to_non_nullable_numbers()
    {
        IElement input = RenderNumber(new Box<int>()).Find("input");

        Assert.False(input.HasAttribute("min"));
        Assert.False(input.HasAttribute("max"));
    }

    [Fact]
    public void A_zero_limit_set_by_the_application_is_applied()
    {
        IElement input = RenderNumber(new Box<int>(), p => p.Add(c => c.Min, 0)).Find("input");

        Assert.Equal("0", input.GetAttribute("min"));
        Assert.False(input.HasAttribute("max"));
    }

    private IRenderedComponent<UiInputNumber<T>> RenderNumber<T>(
        Box<T> box, Action<ComponentParameterCollectionBuilder<UiInputNumber<T>>>? configure = null) =>
        Render<UiInputNumber<T>>(p =>
        {
            p.Add(c => c.Label, "Quantità");
            p.Bind(c => c.Value, box.Value, value => box.Value = value, () => box.Value);
            configure?.Invoke(p);
        });

    // Contenitore del valore: il binding ha un oggetto con cui confrontarsi
    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
