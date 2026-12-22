using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Overlay;

// Traduce le richieste nel servizio di dialogo sottostante; il risultato non resta mai in sospeso
internal sealed class UiDialogService(IDialogService dialogs) : IUiDialogService, IDisposable
{
    // Completata quando il servizio è eliminato: chi aspetta una finestra riceve un annullamento
    private readonly TaskCompletionSource<DialogResult?> _disposed = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public async Task<UiDialogRef<TResult>> ShowAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TDialog, TResult>(
        string title,
        IReadOnlyDictionary<string, object?>? parameters = null,
        UiDialogOptions? options = null)
        where TDialog : IComponent
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        options ??= new UiDialogOptions();

        DialogParameters<UiDialogShell<TResult>> shell = new()
        {
            { x => x.ContentType, typeof(TDialog) },
            { x => x.ContentParameters, parameters?.ToDictionary(p => p.Key, p => p.Value!) }
        };

        IDialogReference reference = await dialogs.ShowAsync<UiDialogShell<TResult>>(title, shell, ToMud(options));

        return new UiDialogRef<TResult>(CompleteAsync<TResult>(reference), () => reference.Close(DialogResult.Cancel()));
    }

    public void Dispose() => _disposed.TrySetResult(null);

    private async Task<UiDialogResult<TResult>> CompleteAsync<TResult>(IDialogReference reference)
    {
        DialogResult? result = await await Task.WhenAny(reference.Result, _disposed.Task);

        return result is null || result.Canceled
            ? new UiDialogResult<TResult>(true, default)
            : new UiDialogResult<TResult>(false, (TResult?)result.Data);
    }

    private static DialogOptions ToMud(UiDialogOptions options) => new()
    {
        MaxWidth = options.Size switch
        {
            UiSize.Small => MaxWidth.ExtraSmall,
            UiSize.Large => MaxWidth.Medium,
            _ => MaxWidth.Small
        },
        FullWidth = true,
        CloseOnEscapeKey = options.CloseOnEscape,
        BackdropClick = options.CloseOnBackdrop,
        CloseButton = options.ShowCloseButton,
        DefaultFocus = options.FocusFirstControl ? DefaultFocus.FirstChild : null
    };
}
