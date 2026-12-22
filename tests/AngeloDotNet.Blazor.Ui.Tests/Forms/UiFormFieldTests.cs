using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiFormField"/>: etichetta, gruppo dei controlli, aiuto ed errore.
/// </summary>
public sealed class UiFormFieldTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public void The_group_is_named_by_the_label_and_contains_the_controls()
    {
        IRenderedComponent<UiFormField> cut = RenderField();

        IElement group = cut.Find("[role='group']");
        Assert.Equal("Lingue", cut.Find($"#{group.GetAttribute("aria-labelledby")}").TextContent.Trim());
        Assert.NotNull(cut.Find("[role='group'] input"));
    }

    [Fact]
    public void Hint_is_shown_and_described_when_there_is_no_error()
    {
        IRenderedComponent<UiFormField> cut = RenderField(p => p.Add(c => c.Hint, "Scegli una lingua"));

        IElement group = cut.Find("[role='group']");
        Assert.Equal("Scegli una lingua", cut.Find(".ui-form-field__hint").TextContent.Trim());
        Assert.Empty(cut.FindAll(".ui-form-field__error"));
        Assert.Equal(cut.Find(".ui-form-field__hint").Id, group.GetAttribute("aria-describedby"));
    }

    [Fact]
    public void Error_replaces_the_hint_and_is_described_instead()
    {
        IRenderedComponent<UiFormField> cut = RenderField(p => p
            .Add(c => c.Hint, "Scegli una lingua")
            .Add(c => c.Error, "Seleziona almeno una lingua."));

        IElement group = cut.Find("[role='group']");
        Assert.Empty(cut.FindAll(".ui-form-field__hint"));
        Assert.Equal("Seleziona almeno una lingua.", cut.Find(".ui-form-field__error").TextContent.Trim());
        Assert.Equal(cut.Find(".ui-form-field__error").Id, group.GetAttribute("aria-describedby"));
    }

    [Fact]
    public void Without_hint_or_error_the_group_has_no_description()
    {
        IElement group = RenderField().Find("[role='group']");

        Assert.False(group.HasAttribute("aria-describedby"));
    }

    [Fact]
    public void Generated_ids_are_unique_and_an_explicit_id_wins()
    {
        string? first = RenderField(p => p.Add(c => c.Hint, "Aiuto")).Find("[role='group']").GetAttribute("aria-labelledby");
        string? second = RenderField(p => p.Add(c => c.Hint, "Aiuto")).Find("[role='group']").GetAttribute("aria-labelledby");
        IRenderedComponent<UiFormField> named = RenderField(p => p
            .Add(c => c.Id, "lingue")
            .Add(c => c.Hint, "Aiuto"));

        Assert.NotEqual(first, second);
        Assert.Equal("lingue-label", named.Find("[role='group']").GetAttribute("aria-labelledby"));
        Assert.Equal("lingue-hint", named.Find(".ui-form-field__hint").Id);
    }

    [Fact]
    public void Html_attributes_reach_the_container()
    {
        IRenderedComponent<UiFormField> cut = RenderField(p => p
            .AddUnmatched("data-test", "lingue")
            .AddUnmatched("class", "campo-lingue"));

        IElement root = cut.Find(".ui-form-field");
        Assert.Equal("lingue", root.GetAttribute("data-test"));
        Assert.Contains("campo-lingue", root.ClassList);
        Assert.Contains("ui-form-field", root.ClassList);
    }

    [Fact]
    public void Hostile_text_is_shown_as_text()
    {
        IRenderedComponent<UiFormField> cut = RenderField(p => p.Add(c => c.Error, Hostile), label: Hostile);

        Assert.Equal(Hostile, cut.Find(".ui-form-field__label").TextContent.Trim());
        Assert.Empty(cut.FindAll("img, script"));
        Assert.Contains(Hostile, cut.Find(".ui-form-field__error").TextContent, StringComparison.Ordinal);
    }

    private IRenderedComponent<UiFormField> RenderField(
        Action<ComponentParameterCollectionBuilder<UiFormField>>? configure = null, string label = "Lingue") =>
        Render<UiFormField>(p =>
        {
            p.Add(c => c.Label, label);
            p.AddChildContent("<input id=\"controllo\" />");
            configure?.Invoke(p);
        });
}
