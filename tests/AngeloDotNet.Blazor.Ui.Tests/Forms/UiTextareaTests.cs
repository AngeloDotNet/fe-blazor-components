using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components.Forms;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiTextarea"/>: valore, righe, limiti e collegamento dell'errore.
/// </summary>
public sealed class UiTextareaTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    private readonly Note _note = new();
    private readonly List<string?> _changes = [];

    [Fact]
    public void It_renders_a_textarea_linked_to_its_label()
    {
        IRenderedComponent<UiTextarea> cut = RenderField(p => p.Add(c => c.Hint, "Aiuto"));

        IElement textarea = cut.Find("textarea");
        Assert.Equal(textarea.Id, cut.Find("label").GetAttribute("for"));
        Assert.Equal("Note", cut.Find("label").TextContent.Trim());
        Assert.Equal("3", textarea.GetAttribute("rows"));
    }

    [Fact]
    public void Rows_set_the_visible_lines()
    {
        IElement textarea = RenderField(p => p.Add(c => c.Rows, 6)).Find("textarea");

        Assert.Equal("6", textarea.GetAttribute("rows"));
    }

    [Fact]
    public void Without_a_form_the_value_is_bound_on_change()
    {
        RenderField().Find("textarea").Change("Prima riga\nSeconda riga");

        Assert.Equal(["Prima riga\nSeconda riga"], _changes);
    }

    [Fact]
    public void Updating_on_input_sends_the_value_while_typing()
    {
        IRenderedComponent<UiTextarea> cut = RenderField(p => p.Add(c => c.UpdateOn, UiInputUpdate.Input));

        cut.Find("textarea").Input("A");

        Assert.Equal(["A"], _changes);
    }

    [Fact]
    public void Max_length_and_placeholder_reach_the_textarea()
    {
        IElement textarea = RenderField(p => p
            .Add(c => c.MaxLength, 200)
            .Add(c => c.Placeholder, "Scrivi qui")).Find("textarea");

        Assert.Equal("200", textarea.GetAttribute("maxlength"));
        Assert.Equal("Scrivi qui", textarea.GetAttribute("placeholder"));
    }

    [Fact]
    public async Task Inside_a_form_the_error_waits_for_blur_and_then_links_to_the_textarea()
    {
        EditContext context = new(_note);
        ValidationMessageStore messages = new(context);
        IRenderedComponent<UiTextarea> cut = RenderField(p => p.AddCascadingValue(context));

        cut.Find("textarea").Change("Testo");
        await cut.InvokeAsync(() =>
        {
            messages.Add(context.Field(nameof(Note.Text)), "Troppo breve.");
            context.NotifyValidationStateChanged();
        });

        Assert.Empty(cut.FindAll(".mud-input-error"));

        await cut.Find("textarea").BlurAsync(new());

        Assert.Contains("Troppo breve.", cut.Find(".mud-input-error").TextContent, StringComparison.Ordinal);
        Assert.Equal("true", cut.Find("textarea").GetAttribute("aria-invalid"));
    }

    [Fact]
    public void Hostile_text_is_shown_as_text()
    {
        _note.Text = Hostile;

        IRenderedComponent<UiTextarea> cut = RenderField(label: Hostile);

        Assert.Equal(Hostile, cut.Find("label").TextContent.Trim());
        Assert.Empty(cut.FindAll("img, script"));
        Assert.Equal(Hostile, cut.Find("textarea").TextContent);
    }

    private IRenderedComponent<UiTextarea> RenderField(
        Action<ComponentParameterCollectionBuilder<UiTextarea>>? configure = null, string label = "Note") =>
        Render<UiTextarea>(p =>
        {
            p.Add(c => c.Label, label);
            p.Bind(c => c.Value, _note.Text, value => _changes.Add(value), () => _note.Text);
            configure?.Invoke(p);
        });

    private sealed class Note
    {
        public string? Text { get; set; }
    }
}
