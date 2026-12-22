using AngeloDotNet.Blazor.Ui.Forms;
using Bunit;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiDatePicker"/>: conversione da e verso <see cref="DateOnly"/>, etichetta e testo ostile.
/// L'apertura del calendario e la scelta del giorno si verificano nel browser.
/// </summary>
public sealed class UiDatePickerTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public void The_bound_day_is_shown_in_the_picker()
    {
        Box<DateOnly?> box = new() { Value = new DateOnly(2026, 3, 15) };

        IRenderedComponent<UiDatePicker> cut = RenderPicker(box);

        Assert.Equal(new DateTime(2026, 3, 15), cut.FindComponent<MudDatePicker>().Instance.Date);
    }

    [Fact]
    public async Task Choosing_a_day_updates_the_value()
    {
        Box<DateOnly?> box = new();
        IRenderedComponent<UiDatePicker> cut = RenderPicker(box);

        await cut.InvokeAsync(() => cut.FindComponent<MudDatePicker>().Instance.DateChanged.InvokeAsync(new DateTime(2026, 4, 2)));

        Assert.Equal(new DateOnly(2026, 4, 2), box.Value);
    }

    [Fact]
    public async Task Clearing_the_picker_clears_the_value()
    {
        Box<DateOnly?> box = new() { Value = new DateOnly(2026, 4, 2) };
        IRenderedComponent<UiDatePicker> cut = RenderPicker(box);

        await cut.InvokeAsync(() => cut.FindComponent<MudDatePicker>().Instance.DateChanged.InvokeAsync(null));

        Assert.Null(box.Value);
    }

    [Fact]
    public void Label_hint_and_required_reach_the_control()
    {
        Box<DateOnly?> box = new();

        IRenderedComponent<UiDatePicker> cut = RenderPicker(box, label: "Nascita", hint: "Formato libero", required: true);

        IRenderedComponent<MudDatePicker> picker = cut.FindComponent<MudDatePicker>();
        Assert.Equal("Nascita", picker.Instance.Label);
        Assert.Equal("Formato libero", picker.Instance.HelperText);
        Assert.True(picker.Instance.Required);
    }

    [Fact]
    public void Hostile_label_is_shown_as_text()
    {
        Box<DateOnly?> box = new();

        IRenderedComponent<UiDatePicker> cut = RenderPicker(box, label: Hostile);

        Assert.DoesNotContain("<img src=x", cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("img, script"));
    }

    private IRenderedComponent<UiDatePicker> RenderPicker(Box<DateOnly?> box, string label = "Data", string? hint = null,
        bool required = false) =>
        Render<UiDatePicker>(p =>
        {
            p.Add(c => c.Label, label);
            p.Add(c => c.Hint, hint);
            p.Add(c => c.Required, required);
            p.Bind(c => c.Value, box.Value, value => box.Value = value, () => box.Value);
        });

    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
