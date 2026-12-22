using System.Threading;

namespace AngeloDotNet.Blazor.Ui.Feedback;

/// <summary>
/// Implementazione di <see cref="IUiNotificationService"/>: elenco in memoria, chiusura e scadenza facoltativa.
/// Le scadenze girano su thread di sistema; l'elenco si modifica solo sotto lock.
/// </summary>
public sealed class UiNotificationService(TimeProvider timeProvider) : IUiNotificationService, IDisposable
{
    private readonly object _sync = new();
    private readonly List<UiNotification> _items = [];
    private readonly Dictionary<Guid, ITimer> _timers = [];

    /// <inheritdoc />
    public event Action? Changed;

    /// <inheritdoc />
    public IReadOnlyList<UiNotification> Notifications
    {
        get
        {
            lock (_sync)
            {
                return _items.ToArray();
            }
        }
    }

    /// <inheritdoc />
    public Guid Show(string message, UiSeverity severity = UiSeverity.Info, TimeSpan? duration = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        if (duration is { } span && span <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(duration), "The duration must be positive.");
        }

        UiNotification notification = new(Guid.NewGuid(), message, severity);
        lock (_sync)
        {
            _items.Add(notification);
            if (duration is { } expiry)
            {
                // Il timer parte sotto lock: una scadenza immediata aspetta che la notifica sia registrata
                _timers[notification.Id] = timeProvider.CreateTimer(_ => Dismiss(notification.Id), null, expiry, Timeout.InfiniteTimeSpan);
            }
        }

        Changed?.Invoke();
        return notification.Id;
    }

    /// <inheritdoc />
    public void Dismiss(Guid id)
    {
        bool removed;
        lock (_sync)
        {
            removed = _items.RemoveAll(item => item.Id == id) > 0;
            if (_timers.Remove(id, out ITimer? timer))
            {
                timer.Dispose();
            }
        }

        if (removed)
        {
            Changed?.Invoke();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        lock (_sync)
        {
            foreach (ITimer timer in _timers.Values)
            {
                timer.Dispose();
            }

            _timers.Clear();
        }

        GC.SuppressFinalize(this);
    }
}
