using System.Threading;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Feedback;

/// <summary>
/// Implementazione di <see cref="IUiConfirmService"/>: una coda di richieste, mostrate una alla volta da <see cref="UiConfirmHost"/>.
/// Le modifiche alla coda avvengono sotto lock; le risposte completano l'attesa in modo asincrono.
/// </summary>
internal sealed class UiConfirmService(ILocalizationInterceptor interceptor) : IUiConfirmService, IDisposable
{
    private readonly object _sync = new();
    private readonly Queue<UiConfirmRequest> _queue = new();

    /// <summary>Generato quando la coda cambia.</summary>
    internal event Action? Changed;

    /// <summary>Richiesta da mostrare adesso, cioè la prima della coda; <c>null</c> se non ce ne sono.</summary>
    internal UiConfirmRequest? Current
    {
        get
        {
            lock (_sync)
            {
                return _queue.Count > 0 ? _queue.Peek() : null;
            }
        }
    }

    /// <inheritdoc />
    public async Task<bool> ConfirmAsync(
        string message,
        string? title = null,
        string? confirmText = null,
        string? cancelText = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        cancellationToken.ThrowIfCancellationRequested();

        UiConfirmRequest request = new(
            Guid.NewGuid(),
            message,
            title,
            confirmText ?? interceptor.Handle("Confirm_Confirm").Value,
            cancelText ?? interceptor.Handle("Confirm_Cancel").Value,
            new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously));

        lock (_sync)
        {
            _queue.Enqueue(request);
        }

        Changed?.Invoke();

        // Se la richiesta viene annullata prima della risposta, esce dalla coda e l'attesa termina con l'annullamento
        using CancellationTokenRegistration registration = cancellationToken.Register(() => Withdraw(request, cancellationToken));
        return await request.Completion.Task;
    }

    /// <summary>
    /// Risponde alla richiesta mostrata. Una risposta per una richiesta non più in testa alla coda viene ignorata.
    /// </summary>
    /// <param name="id">Identificativo della richiesta a cui si risponde.</param>
    /// <param name="result">Risposta: <c>true</c> conferma, altro valore annulla.</param>
    internal void Answer(Guid id, bool? result)
    {
        UiConfirmRequest? answered = null;
        lock (_sync)
        {
            if (_queue.Count > 0 && _queue.Peek().Id == id)
            {
                answered = _queue.Dequeue();
            }
        }

        if (answered is null)
        {
            return;
        }

        answered.Completion.TrySetResult(result == true);
        Changed?.Invoke();
    }

    // Toglie dalla coda una richiesta annullata dal chiamante
    private void Withdraw(UiConfirmRequest request, CancellationToken cancellationToken)
    {
        bool removed;
        lock (_sync)
        {
            int before = _queue.Count;
            List<UiConfirmRequest> kept = _queue.Where(item => item.Id != request.Id).ToList();
            _queue.Clear();
            foreach (UiConfirmRequest item in kept)
            {
                _queue.Enqueue(item);
            }

            removed = _queue.Count != before;
        }

        request.Completion.TrySetCanceled(cancellationToken);
        if (removed)
        {
            Changed?.Invoke();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        List<UiConfirmRequest> pending;
        lock (_sync)
        {
            pending = [.. _queue];
            _queue.Clear();
        }

        // Chi aspetta una risposta non la riceverà più: l'attesa termina con annullamento
        foreach (UiConfirmRequest request in pending)
        {
            request.Completion.TrySetCanceled();
        }

        GC.SuppressFinalize(this);
    }
}
