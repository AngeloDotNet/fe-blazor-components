using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiInputText"/> e della base dei campi, dentro e fuori da un form.
/// </summary>
public sealed class UiInputTextTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    private readonly Person _person = new();
    private readonly List<string?> _changes = [];

    [Fact]
    public void Label_and_hint_are_linked_to_the_input()
    {
        IRenderedComponent<UiInputText> cut = RenderField(p => p.Add(c => c.Hint, "Come sui documenti"));

        IElement input = cut.Find("input");
        Assert.Equal(input.Id, cut.Find("label").GetAttribute("for"));
        Assert.Equal("Nome", cut.Find("label").TextContent.Trim());
        Assert.Equal("Come sui documenti", cut.Find($"#{input.Id}-hint").TextContent.Trim());
        Assert.Contains($"{input.Id}-hint", input.GetAttribute("aria-describedby"), StringComparison.Ordinal);
        Assert.Equal("false", input.GetAttribute("aria-invalid"));
    }

    [Fact]
    public void Generated_ids_are_unique_and_an_explicit_id_wins()
    {
        string? first = RenderField().Find("input").Id;
        string? second = RenderField().Find("input").Id;
        IRenderedComponent<UiInputText> named = RenderField(p => p.AddUnmatched("id", "nome"));

        Assert.NotEqual(first, second);
        Assert.Equal("nome", named.Find("input").Id);
        Assert.Equal("nome", named.Find("label").GetAttribute("for"));
    }

    [Fact]
    public void Without_a_form_the_value_is_bound_on_change()
    {
        IRenderedComponent<UiInputText> cut = RenderField();

        cut.Find("input").Change("Ada");

        Assert.Equal(["Ada"], _changes);
        Assert.False(cut.FindComponent<MudTextField<string>>().Instance.Immediate);
    }

    [Fact]
    public void Updating_on_input_sends_the_value_while_typing()
    {
        IRenderedComponent<UiInputText> cut = RenderField(p => p.Add(c => c.UpdateOn, UiInputUpdate.Input));

        cut.Find("input").Input("A");

        Assert.Equal(["A"], _changes);
    }

    [Fact]
    public async Task Inside_a_form_changes_are_notified_and_errors_are_linked_to_the_input()
    {
        EditContext context = new(_person);
        ValidationMessageStore messages = new(context);
        List<string> changedFields = [];
        context.OnFieldChanged += (_, args) => changedFields.Add(args.FieldIdentifier.FieldName);
        IRenderedComponent<UiInputText> cut = RenderField(p => p
            .AddCascadingValue(context)
            .Add(c => c.Hint, "Aiuto")
            .AddUnmatched("id", "nome"));

        cut.Find("input").Change("Ada");
        await cut.InvokeAsync(() =>
        {
            messages.Add(context.Field(nameof(Person.Name)), "Primo errore.");
            messages.Add(context.Field(nameof(Person.Name)), "Secondo errore.");
            context.NotifyValidationStateChanged();
        });
        await cut.Find("input").BlurAsync(new());

        Assert.Equal([nameof(Person.Name)], changedFields);
        IElement input = cut.Find("input");
        Assert.Equal("true", input.GetAttribute("aria-invalid"));
        Assert.Contains("nome-error", input.GetAttribute("aria-describedby"), StringComparison.Ordinal);
        Assert.Equal("Primo errore. Secondo errore.", cut.Find("#nome-error").TextContent.Trim());
        Assert.Empty(cut.FindAll("#nome-hint"));
        Assert.Contains("invalid", cut.Find(".mud-input-control").ClassList);

        await cut.InvokeAsync(() =>
        {
            messages.Clear();
            context.NotifyValidationStateChanged();
        });

        Assert.Equal("false", cut.Find("input").GetAttribute("aria-invalid"));
        Assert.Equal("Aiuto", cut.Find("#nome-hint").TextContent.Trim());
    }

    [Fact]
    public async Task An_error_waits_for_blur_after_a_change()
    {
        EditContext context = new(_person);
        ValidationMessageStore messages = new(context);
        IRenderedComponent<UiInputText> cut = RenderField(p => p.AddCascadingValue(context));

        cut.Find("input").Change("Ada");
        await cut.InvokeAsync(() =>
        {
            messages.Add(context.Field(nameof(Person.Name)), "Errore.");
            context.NotifyValidationStateChanged();
        });

        Assert.Empty(cut.FindAll(".mud-input-error"));
        Assert.Equal("false", cut.Find("input").GetAttribute("aria-invalid"));

        await cut.Find("input").BlurAsync(new());

        Assert.Contains("Errore.", cut.Find(".mud-input-error").TextContent, StringComparison.Ordinal);
        Assert.Equal("true", cut.Find("input").GetAttribute("aria-invalid"));
    }

    [Fact]
    public async Task An_unchanged_field_shows_no_error_after_blur_but_does_after_submit()
    {
        EditContext context = new(_person);
        ValidationMessageStore messages = new(context);
        IRenderedComponent<UiInputText> cut = RenderField(p => p.AddCascadingValue(context));

        await cut.InvokeAsync(() =>
        {
            messages.Add(context.Field(nameof(Person.Name)), "Obbligatorio.");
            context.NotifyValidationStateChanged();
        });
        await cut.Find("input").BlurAsync(new());

        Assert.Empty(cut.FindAll(".mud-input-error"));

        await cut.InvokeAsync(() => context.Validate());

        cut.WaitForAssertion(() => Assert.Equal("true", cut.Find("input").GetAttribute("aria-invalid")));
        Assert.Contains("Obbligatorio.", cut.Find(".mud-input-error").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void Disabled_and_html_attributes_reach_the_input()
    {
        IRenderedComponent<UiInputText> cut = RenderField(p => p
            .Add(c => c.Disabled, true)
            .AddUnmatched("data-test", "nome")
            .AddUnmatched("autocomplete", "given-name")
            .AddUnmatched("class", "campo-nome")
            .AddUnmatched("style", "margin:1px"));

        IElement input = cut.Find("input");
        Assert.True(input.HasAttribute("disabled"));
        Assert.Equal("nome", input.GetAttribute("data-test"));
        Assert.Equal("given-name", input.GetAttribute("autocomplete"));
        IElement root = cut.Find(".mud-input-control");
        Assert.Contains("campo-nome", root.ClassList);
        Assert.Contains("margin:1px", cut.Find(".mud-input").GetAttribute("style"), StringComparison.Ordinal);
    }

    [Fact]
    public void Text_parameters_reach_the_input()
    {
        IElement input = RenderField(p => p
            .Add(c => c.Placeholder, "Mario")
            .Add(c => c.MaxLength, 20)
            .Add(c => c.ReadOnly, true)
            .Add(c => c.Required, true)).Find("input");

        Assert.Equal("Mario", input.GetAttribute("placeholder"));
        Assert.Equal("20", input.GetAttribute("maxlength"));
        Assert.True(input.HasAttribute("readonly"));
        Assert.True(input.HasAttribute("required"));
        Assert.Equal("true", input.GetAttribute("aria-required"));
    }

    [Theory]
    [InlineData(UiInputTextType.Text, "text")]
    [InlineData(UiInputTextType.Email, "email")]
    [InlineData(UiInputTextType.Telephone, "tel")]
    [InlineData(UiInputTextType.Url, "url")]
    public void Input_type_sets_the_html_type(UiInputTextType type, string expected) =>
        Assert.Equal(expected, RenderField(p => p.Add(c => c.InputType, type)).Find("input").GetAttribute("type"));

    [Fact]
    public async Task A_required_field_adds_no_validation_of_its_own()
    {
        IRenderedComponent<UiInputText> cut = RenderField(p => p.Add(c => c.Required, true));

        cut.Find("input").Change("Ada");
        cut.Find("input").Change(string.Empty);
        await cut.Find("input").BlurAsync(new());

        cut.WaitForAssertion(() => Assert.Equal("false", cut.Find("input").GetAttribute("aria-invalid")));
        Assert.Empty(cut.FindAll(".mud-input-error"));
        Assert.False(cut.FindComponent<MudTextField<string>>().Instance.HasErrors);
    }

    [Theory]
    [InlineData(UiSize.Small, Margin.Dense, Typo.body1)]
    [InlineData(UiSize.Medium, Margin.None, Typo.body1)]
    [InlineData(UiSize.Large, Margin.None, Typo.h6)]
    public void Size_changes_the_appearance(UiSize size, object margin, object typo)
    {
        MudTextField<string> inner = RenderField(p => p.Add(c => c.Size, size))
            .FindComponent<MudTextField<string>>().Instance;

        Assert.Equal(margin, inner.Margin);
        Assert.Equal(typo, inner.Typo);
        Assert.Equal(Variant.Outlined, inner.Variant);
    }

    [Fact]
    public async Task Hostile_text_is_shown_as_text()
    {
        _person.Name = Hostile;
        EditContext context = new(_person);
        ValidationMessageStore messages = new(context);
        IRenderedComponent<UiInputText> cut = RenderField(p => p
            .AddCascadingValue(context)
            .Add(c => c.Hint, Hostile), label: Hostile);

        Assert.Equal(Hostile, cut.Find("label").TextContent.Trim());
        Assert.Empty(cut.FindAll("img, script"));

        await cut.InvokeAsync(() =>
        {
            messages.Add(context.Field(nameof(Person.Name)), Hostile);
            context.Validate();
        });

        Assert.Contains(Hostile, cut.Markup.Replace("&lt;", "<", StringComparison.Ordinal)
            .Replace("&gt;", ">", StringComparison.Ordinal)
            .Replace("&quot;", "\"", StringComparison.Ordinal), StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("img, script"));
    }

    private IRenderedComponent<UiInputText> RenderField(
        Action<ComponentParameterCollectionBuilder<UiInputText>>? configure = null, string label = "Nome") =>
        Render<UiInputText>(p =>
        {
            p.Add(c => c.Label, label);
            p.Bind(c => c.Value, _person.Name, value => _changes.Add(value), () => _person.Name);
            configure?.Invoke(p);
        });

    private sealed class Person
    {
        public string? Name { get; set; }
    }
}
