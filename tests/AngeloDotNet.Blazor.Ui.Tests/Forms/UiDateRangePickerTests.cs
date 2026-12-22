using AngeloDotNet.Blazor.Ui.Forms;
using Bunit;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiDateRangePicker"/>: conversione dell'intervallo, inizio o fine mancanti e reset.
/// La scelta dei due giorni nel calendario si verifica nel browser.
/// </summary>
public sealed class UiDateRangePickerTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public void The_bound_range_is_shown_in_the_picker()
    {
        Box<UiDateRange?> box = new() { Value = new UiDateRange(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 5)) };

        IRenderedComponent<UiDateRangePicker> cut = RenderPicker(box);

        DateRange? range = cut.FindComponent<MudDateRangePicker>().Instance.DateRange;
        Assert.Equal(new DateTime(2026, 3, 1), range?.Start);
        Assert.Equal(new DateTime(2026, 3, 5), range?.End);
    }

    [Fact]
    public async Task Choosing_a_range_updates_the_value()
    {
        Box<UiDateRange?> box = new();
        IRenderedComponent<UiDateRangePicker> cut = RenderPicker(box);

        await cut.InvokeAsync(() => cut.FindComponent<MudDateRangePicker>().Instance.DateRangeChanged.InvokeAsync(
            new DateRange(new DateTime(2026, 4, 1), new DateTime(2026, 4, 3))));

        Assert.Equal(new UiDateRange(new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 3)), box.Value);
    }

    [Fact]
    public async Task A_range_without_end_keeps_the_end_empty()
    {
        Box<UiDateRange?> box = new();
        IRenderedComponent<UiDateRangePicker> cut = RenderPicker(box);

        await cut.InvokeAsync(() => cut.FindComponent<MudDateRangePicker>().Instance.DateRangeChanged.InvokeAsync(
            new DateRange(new DateTime(2026, 4, 1), null)));

        Assert.Equal(new UiDateRange(new DateOnly(2026, 4, 1), null), box.Value);
    }

    [Fact]
    public async Task Clearing_the_picker_clears_the_value()
    {
        Box<UiDateRange?> box = new() { Value = new UiDateRange(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 5)) };
        IRenderedComponent<UiDateRangePicker> cut = RenderPicker(box);

        await cut.InvokeAsync(() => cut.FindComponent<MudDateRangePicker>().Instance.DateRangeChanged.InvokeAsync(null));

        Assert.Null(box.Value);
    }

    [Fact]
    public void Hostile_label_is_shown_as_text()
    {
        Box<UiDateRange?> box = new();

        IRenderedComponent<UiDateRangePicker> cut = RenderPicker(box, label: Hostile);

        Assert.DoesNotContain("<img src=x", cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("img, script"));
    }

    private IRenderedComponent<UiDateRangePicker> RenderPicker(Box<UiDateRange?> box, string label = "Soggiorno") =>
        Render<UiDateRangePicker>(p =>
        {
            p.Add(c => c.Label, label);
            p.Bind(c => c.Value, box.Value, value => box.Value = value, () => box.Value);
        });

    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
