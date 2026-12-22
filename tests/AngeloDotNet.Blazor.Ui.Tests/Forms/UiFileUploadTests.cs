using AngeloDotNet.Blazor.Ui.Forms;
using AngleSharp.Dom;
using Bunit;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Forms;

/// <summary>
/// Test di <see cref="UiFileUpload"/>: campo collegato all'etichetta, tipi ammessi, selezione multipla e testo ostile.
/// I limiti di dimensione e di numero si verificano nel browser, con file veri.
/// </summary>
public sealed class UiFileUploadTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public void The_input_is_labelled_and_accepts_the_declared_types()
    {
        IRenderedComponent<UiFileUpload> cut = Render<UiFileUpload>(p => p
            .Add(c => c.Label, "Allegato")
            .Add(c => c.Accept, ".pdf,image/*"));

        IElement input = cut.Find("input[type='file']");
        Assert.Equal(input.Id, cut.Find("label").GetAttribute("for"));
        Assert.Equal(".pdf,image/*", input.GetAttribute("accept"));
        Assert.False(input.HasAttribute("multiple"));
    }

    [Fact]
    public void More_than_one_file_allows_a_multiple_selection()
    {
        IRenderedComponent<UiFileUpload> cut = Render<UiFileUpload>(p => p
            .Add(c => c.Label, "Allegati")
            .Add(c => c.MaxFiles, 3));

        Assert.True(cut.Find("input[type='file']").HasAttribute("multiple"));
    }

    [Fact]
    public void The_hint_is_described_by_the_input()
    {
        IRenderedComponent<UiFileUpload> cut = Render<UiFileUpload>(p => p
            .Add(c => c.Label, "Allegato")
            .Add(c => c.Hint, "Massimo 5 MB"));

        IElement hint = cut.Find(".ui-choice__hint");
        Assert.Equal(hint.Id, cut.Find("input[type='file']").GetAttribute("aria-describedby"));
        Assert.Equal("Massimo 5 MB", hint.TextContent.Trim());
    }

    [Fact]
    public void Hostile_label_is_shown_as_text()
    {
        IRenderedComponent<UiFileUpload> cut = Render<UiFileUpload>(p => p.Add(c => c.Label, Hostile));

        Assert.Equal(Hostile, cut.Find(".ui-choice__text").TextContent.Trim());
        Assert.Empty(cut.FindAll("img, script"));
    }
}
