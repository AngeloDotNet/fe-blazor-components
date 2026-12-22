using AngeloDotNet.Blazor.Ui.Overlay;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Composite;

// La finestra passa dal servizio dialog della libreria: cambio pagina ed eliminazione del servizio la annullano
internal sealed class UiConfirmReasonService(IUiDialogService dialogs, ILocalizationInterceptor interceptor) : IUiConfirmReasonService
{
    public async Task<string?> ConfirmAsync(string message, string? title = null, string? reasonLabel = null,
        string? confirmText = null, string? cancelText = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        cancellationToken.ThrowIfCancellationRequested();

        UiDialogRef<string> dialog = await dialogs.ShowAsync<UiConfirmReasonDialog, string>(
            title ?? Text("UiConfirmReason_Title"),
            new Dictionary<string, object?>
            {
                [nameof(UiConfirmReasonDialog.Message)] = message,
                [nameof(UiConfirmReasonDialog.ReasonLabel)] = reasonLabel ?? Text("UiConfirmReason_Label"),
                [nameof(UiConfirmReasonDialog.ConfirmText)] = confirmText ?? Text("Confirm_Confirm"),
                [nameof(UiConfirmReasonDialog.CancelText)] = cancelText ?? Text("Confirm_Cancel")
            },
            // Un clic fuori dalla finestra non deve far perdere il motivo già scritto
            new UiDialogOptions { CloseOnBackdrop = false, ShowCloseButton = false, FocusFirstControl = true });

        // La chiusura richiede il contesto di rendering della finestra, che qui è quello del chiamante
        SynchronizationContext? context = SynchronizationContext.Current;
        using CancellationTokenRegistration registration = cancellationToken.Register(() =>
        {
            if (context is null)
            {
                dialog.Cancel();
            }
            else
            {
                context.Post(_ => dialog.Cancel(), null);
            }
        });

        UiDialogResult<string> result = await dialog.Result;
        cancellationToken.ThrowIfCancellationRequested();

        return result.Canceled ? null : result.Value;
    }

    private string Text(string key) => interceptor.Handle(key).Value;
}
