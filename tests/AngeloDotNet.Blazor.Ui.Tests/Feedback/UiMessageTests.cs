using AngeloDotNet.Blazor.Ui.Feedback;
using AngleSharp.Dom;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Feedback;

/// <summary>
/// Test di <see cref="UiMessage"/>: ruolo accessibile per gravità, gravità detta a parole, titolo e contenuto.
/// </summary>
public sealed class UiMessageTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Theory]
    [InlineData(UiSeverity.Error, "alert")]
    [InlineData(UiSeverity.Warning, "alert")]
    [InlineData(UiSeverity.Info, "status")]
    [InlineData(UiSeverity.Success, "status")]
    public void The_role_follows_the_severity(UiSeverity severity, string role)
    {
        IRenderedComponent<UiMessage> cut = Render<UiMessage>(p => p
            .Add(c => c.Severity, severity)
            .AddChildContent("Testo"));

        Assert.Equal(role, cut.Find("[role]").GetAttribute("role"));
    }

    [Theory]
    [InlineData(UiSeverity.Error)]
    [InlineData(UiSeverity.Warning)]
    [InlineData(UiSeverity.Info)]
    [InlineData(UiSeverity.Success)]
    public void The_severity_is_named_in_words(UiSeverity severity)
    {
        IRenderedComponent<UiMessage> cut = Render<UiMessage>(p => p
            .Add(c => c.Severity, severity)
            .AddChildContent("Testo"));

        string expected = Services.GetRequiredService<ILocalizationInterceptor>()
            .Handle($"Message_Severity_{severity}").Value;
        Assert.Equal($"{expected}:", cut.Find(".ui-message__severity").TextContent.Trim());
    }

    [Fact]
    public void Title_and_content_are_shown_and_the_icon_is_hidden_from_readers()
    {
        IRenderedComponent<UiMessage> cut = Render<UiMessage>(p => p
            .Add(c => c.Severity, UiSeverity.Warning)
            .Add(c => c.Title, "Connessione lenta")
            .AddChildContent("Il salvataggio può richiedere tempo."));

        Assert.Equal("Connessione lenta", cut.Find(".ui-message__title").TextContent.Trim());
        Assert.Equal("Il salvataggio può richiedere tempo.", cut.Find(".ui-message__content").TextContent.Trim());
        Assert.Equal("true", cut.Find(".mud-icon-root").GetAttribute("aria-hidden"));
    }

    [Fact]
    public void Hostile_text_is_shown_as_text()
    {
        IRenderedComponent<UiMessage> cut = Render<UiMessage>(p => p
            .Add(c => c.Severity, UiSeverity.Error)
            .Add(c => c.Title, Hostile)
            .AddChildContent(builder => builder.AddContent(0, Hostile)));

        Assert.Equal(Hostile, cut.Find(".ui-message__title").TextContent.Trim());
        Assert.Empty(cut.FindAll("img, script"));
    }
}
