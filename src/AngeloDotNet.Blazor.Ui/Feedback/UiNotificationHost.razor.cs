using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Feedback;

/// <summary>
/// Mostra le notifiche di <see cref="IUiNotificationService"/>, ciascuna con il messaggio e un pulsante di chiusura.
/// Va messo nel layout dell'applicazione; la posizione sullo schermo la decide il CSS dell'applicazione.
/// </summary>
public partial class UiNotificationHost : IDisposable
{
    [Inject]
    private IUiNotificationService NotificationService { get; set; } = null!;

    // Testo della libreria per il nome del pulsante di chiusura, letto con la stessa risoluzione degli altri testi
    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    private IReadOnlyList<UiNotification> _notifications = [];

    private string CloseLabel => Interceptor.Handle("Notification_Close").Value;

    private static string CloseIcon => Icons.Material.Filled.Close;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        _notifications = NotificationService.Notifications;
        NotificationService.Changed += OnChanged;
    }

    // Le scadenze arrivano da timer di sistema: il rendering passa da InvokeAsync
    private void OnChanged() => _ = InvokeAsync(Refresh);

    private void Refresh()
    {
        _notifications = NotificationService.Notifications;
        StateHasChanged();
    }

    private void Close(Guid id) => NotificationService.Dismiss(id);

    /// <inheritdoc />
    public void Dispose()
    {
        NotificationService.Changed -= OnChanged;
        GC.SuppressFinalize(this);
    }
}
