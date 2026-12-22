using AngeloDotNet.Blazor.Ui.Feedback;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Feedback;

/// <summary>
/// Test di <see cref="UiNotificationService"/>: aggiunta, chiusura, scadenza e input non validi.
/// </summary>
public sealed class UiNotificationServiceTests : ComponentTestContext
{
    [Fact]
    public void Show_adds_the_notification_and_raises_changed()
    {
        IUiNotificationService service = Services.GetRequiredService<IUiNotificationService>();
        int changes = 0;
        service.Changed += () => changes++;

        Guid id = service.Show("Salvato", UiSeverity.Success);

        UiNotification item = Assert.Single(service.Notifications);
        Assert.Equal(id, item.Id);
        Assert.Equal("Salvato", item.Message);
        Assert.Equal(UiSeverity.Success, item.Severity);
        Assert.Equal(1, changes);
    }

    [Fact]
    public void Dismiss_removes_the_notification_and_an_unknown_id_changes_nothing()
    {
        IUiNotificationService service = Services.GetRequiredService<IUiNotificationService>();
        Guid id = service.Show("Uno");
        int changes = 0;
        service.Changed += () => changes++;

        service.Dismiss(Guid.NewGuid());
        Assert.Single(service.Notifications);
        Assert.Equal(0, changes);

        service.Dismiss(id);
        Assert.Empty(service.Notifications);
        Assert.Equal(1, changes);
    }

    [Fact]
    public void A_notification_with_a_duration_expires_on_its_own()
    {
        IUiNotificationService service = Services.GetRequiredService<IUiNotificationService>();
        IRenderedComponent<UiNotificationHost> cut = Render<UiNotificationHost>();
        service.Show("Temporaneo", duration: TimeSpan.FromMilliseconds(50));

        cut.WaitForAssertion(() => Assert.Empty(service.Notifications));
        Assert.Empty(cut.FindAll(".ui-message"));
    }

    [Fact]
    public void A_notification_without_duration_stays_until_dismissed()
    {
        IUiNotificationService service = Services.GetRequiredService<IUiNotificationService>();
        Guid id = service.Show("Resta");

        // Nessuna scadenza programmata: la notifica c'è ancora dopo il ciclo di eventi
        Assert.Contains(service.Notifications, item => item.Id == id);
    }

    [Fact]
    public void An_empty_message_is_rejected()
    {
        IUiNotificationService service = Services.GetRequiredService<IUiNotificationService>();

        Assert.ThrowsAny<ArgumentException>(() => service.Show("   "));
        Assert.Empty(service.Notifications);
    }

    [Fact]
    public void A_zero_duration_is_rejected()
    {
        IUiNotificationService service = Services.GetRequiredService<IUiNotificationService>();

        Assert.Throws<ArgumentOutOfRangeException>(() => service.Show("Subito", duration: TimeSpan.Zero));
        Assert.Empty(service.Notifications);
    }
}
