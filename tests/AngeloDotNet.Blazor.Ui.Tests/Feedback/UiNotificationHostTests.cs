using AngeloDotNet.Blazor.Ui.Feedback;
using AngleSharp.Dom;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Feedback;

/// <summary>
/// Test di <see cref="UiNotificationHost"/>: messaggi mostrati, chiusura da pulsante, aggiornamento e testo ostile.
/// </summary>
public sealed class UiNotificationHostTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    [Fact]
    public void Each_notification_is_a_message_with_a_named_close_button()
    {
        IUiNotificationService service = Services.GetRequiredService<IUiNotificationService>();
        service.Show("Errore di rete", UiSeverity.Error);
        service.Show("Fatto", UiSeverity.Info);

        IRenderedComponent<UiNotificationHost> cut = Render<UiNotificationHost>();

        Assert.Equal(2, cut.FindAll(".ui-message").Count);
        Assert.Contains("Errore di rete", cut.Find("[role='alert']").TextContent);
        string expected = Services.GetRequiredService<ILocalizationInterceptor>()
            .Handle("Notification_Close").Value;
        Assert.All(cut.FindAll("button.ui-notifications__close"), button =>
            Assert.Equal(expected, button.GetAttribute("aria-label")));
    }

    [Fact]
    public void The_close_button_dismisses_the_notification()
    {
        IUiNotificationService service = Services.GetRequiredService<IUiNotificationService>();
        service.Show("Chiudimi");
        IRenderedComponent<UiNotificationHost> cut = Render<UiNotificationHost>();

        cut.Find("button.ui-notifications__close").Click();

        cut.WaitForAssertion(() => Assert.Empty(cut.FindAll(".ui-message")));
        Assert.Empty(service.Notifications);
    }

    [Fact]
    public void The_host_shows_a_notification_shown_after_it_was_rendered()
    {
        IUiNotificationService service = Services.GetRequiredService<IUiNotificationService>();
        IRenderedComponent<UiNotificationHost> cut = Render<UiNotificationHost>();

        service.Show("Arrivo dopo");

        cut.WaitForAssertion(() => Assert.Single(cut.FindAll(".ui-message")));
    }

    [Fact]
    public void Hostile_text_is_shown_as_text()
    {
        IUiNotificationService service = Services.GetRequiredService<IUiNotificationService>();
        service.Show(Hostile, UiSeverity.Error);

        IRenderedComponent<UiNotificationHost> cut = Render<UiNotificationHost>();

        IElement content = cut.Find(".ui-message__content");
        Assert.Equal(Hostile, content.TextContent.Trim());
        Assert.Empty(cut.FindAll("img, script"));
    }
}
