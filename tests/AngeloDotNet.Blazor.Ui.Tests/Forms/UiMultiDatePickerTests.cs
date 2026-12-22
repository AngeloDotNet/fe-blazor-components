using System.Globalization;
using AngeloDotNet.Blazor.Ui.Forms;
using Bunit;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiMultiDatePicker"/>: aggiunta ordinata senza duplicati, rimozione dalla lista e testo ostile.
/// Il nome del pulsante di rimozione include la data, così ogni chip si distingue.
/// </summary>
public sealed class UiMultiDatePickerTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public void Without_dates_no_chip_is_shown()
    {
        Box<IReadOnlyList<DateOnly>?> box = new();

        IRenderedComponent<UiMultiDatePicker> cut = RenderPicker(box);

        Assert.Empty(cut.FindAll(".ui-chip"));
    }

    [Fact]
    public async Task Added_dates_are_sorted_and_not_repeated()
    {
        Box<IReadOnlyList<DateOnly>?> box = new();
        IRenderedComponent<UiMultiDatePicker> cut = RenderPicker(box);

        await PickAsync(cut, new DateTime(2026, 5, 10));
        await PickAsync(cut, new DateTime(2026, 5, 2));
        await PickAsync(cut, new DateTime(2026, 5, 10));

        Assert.Equal([new DateOnly(2026, 5, 2), new DateOnly(2026, 5, 10)], box.Value);
        Assert.Equal(2, cut.FindAll(".ui-chip").Count);
    }

    [Fact]
    public async Task Removing_a_chip_removes_its_date()
    {
        Box<IReadOnlyList<DateOnly>?> box = new() { Value = [new DateOnly(2026, 5, 2), new DateOnly(2026, 5, 10)] };
        IRenderedComponent<UiMultiDatePicker> cut = RenderPicker(box);

        cut.FindAll(".ui-chip__close")[0].Click();

        Assert.Equal([new DateOnly(2026, 5, 10)], box.Value);
    }

    [Fact]
    public void The_remove_button_names_its_date()
    {
        Box<IReadOnlyList<DateOnly>?> box = new() { Value = [new DateOnly(2026, 5, 2)] };

        IRenderedComponent<UiMultiDatePicker> cut = RenderPicker(box);

        string day = new DateOnly(2026, 5, 2).ToString("d", CultureInfo.CurrentCulture);
        string name = cut.Find(".ui-chip__close").GetAttribute("aria-label") ?? string.Empty;
        Assert.Contains(day, name, StringComparison.Ordinal);
    }

    [Fact]
    public void Hostile_label_is_shown_as_text()
    {
        Box<IReadOnlyList<DateOnly>?> box = new();

        IRenderedComponent<UiMultiDatePicker> cut = RenderPicker(box, label: Hostile);

        Assert.DoesNotContain("<img src=x", cut.Markup, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("img, script"));
    }

    // Simula la scelta di una data nel selettore
    private static async Task PickAsync(IRenderedComponent<UiMultiDatePicker> cut, DateTime day) =>
        await cut.InvokeAsync(() => cut.FindComponent<MudDatePicker>().Instance.DateChanged.InvokeAsync(day));

    private IRenderedComponent<UiMultiDatePicker> RenderPicker(Box<IReadOnlyList<DateOnly>?> box, string label = "Giorni") =>
        Render<UiMultiDatePicker>(p =>
        {
            p.Add(c => c.Label, label);
            p.Bind(c => c.Value, box.Value, value => box.Value = value, () => box.Value);
        });

    private sealed class Box<T>
    {
        public T? Value { get; set; }
    }
}
