using AngeloDotNet.Blazor.Ui.Forms;
using Bunit;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiTimePicker"/>: conversione da e verso <see cref="TimeOnly"/>, reset e testo ostile.
/// La scelta dell'ora nel quadrante si verifica nel browser.
/// </summary>
public sealed class UiTimePickerTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public void The_bound_time_is_shown_in_the_picker()
    {
        Box<TimeOnly?> box = new() { Value = new TimeOnly(14, 30) };

        IRenderedComponent<UiTimePicker> cut = RenderPicker(box);

        Assert.Equal(new TimeSpan(14, 30, 0), cut.FindComponent<MudTimePicker>().Instance.Time);
    }

    [Fact]
    public async Task Choosing_a_time_updates_the_value()
    {
        Box<TimeOnly?> box = new();
        IRenderedComponent<UiTimePicker> cut = RenderPicker(box);

        await cut.InvokeAsync(() => cut.FindComponent<MudTimePicker>().Instance.TimeChanged.InvokeAsync(new TimeSpan(9, 15, 0)));

        Assert.Equal(new TimeOnly(9, 15), box.Value);
    }

    [Fact]
    public async Task Clearing_the_picker_clears_the_value()
    {
        Box<TimeOnly?> box = new() { Value = new TimeOnly(9, 15) };
        IRenderedComponent<UiTimePicker> cut = RenderPicker(box);

        await cut.InvokeAsync(() => cut.FindComponent<MudTimePicker>().Instance.TimeChanged.InvokeAsync(null));

        Assert.Null(box.Value);
    }

    [Fact]
    public void Hostile_label_is_shown_as_text()
    {
        Box<TimeOnly?> box = new();

        IRenderedComponent<UiTimePicker> cut = RenderPicker(box, label: Hostile);

        Assert.DoesNotContain("<img src=x", cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("img, script"));
    }

    private IRenderedComponent<UiTimePicker> RenderPicker(Box<TimeOnly?> box, string label = "Orario") =>
        Render<UiTimePicker>(p =>
        {
            p.Add(c => c.Label, label);
            p.Bind(c => c.Value, box.Value, value => box.Value = value, () => box.Value);
        });

    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
