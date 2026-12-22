using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Feedback;

/// <summary>
/// Mostra in una finestra di dialogo le richieste di <see cref="IUiConfirmService"/>, una alla volta, e ne invia la risposta.
/// Va messo nel layout o nella pagina; richiede <c>UiProviders</c> nel layout dell'applicazione.
/// </summary>
public partial class UiConfirmHost : IDisposable
{
    [Inject]
    private UiConfirmService ConfirmService { get; set; } = null!;

    private MudMessageBox? _box;
    private UiConfirmRequest? _request;

    // Richiesta la cui finestra è aperta adesso: serve a chiuderla se viene annullata e a non riaprirla
    private Guid? _openedId;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        _request = ConfirmService.Current;
        ConfirmService.Changed += OnChanged;
    }

    // Le richieste possono arrivare da qualsiasi punto dell'applicazione: il rendering passa da InvokeAsync
    private void OnChanged() => _ = InvokeAsync(Refresh);

    private void Refresh()
    {
        UiConfirmRequest? current = ConfirmService.Current;

        // Se la richiesta aperta è stata annullata dal chiamante, la finestra si chiude
        if (_openedId is { } opened && opened != current?.Id)
        {
            _box?.Close();
            _openedId = null;
        }

        _request = current;
        StateHasChanged();
    }

    /// <inheritdoc />
    protected override void OnAfterRender(bool firstRender)
    {
        // Solo dopo il rendering i parametri della finestra sono quelli della richiesta
        if (_request is { } request && _openedId is null && _box is not null)
        {
            _openedId = request.Id;
            _ = AskAsync(request);
        }
    }

    private async Task AskAsync(UiConfirmRequest request)
    {
        bool? answer = await _box!.ShowAsync(new DialogOptions { CloseOnEscapeKey = true, DefaultFocus = DefaultFocus.FirstChild });

        // Prima di rispondere si libera lo stato: il rendering successivo mostra la richiesta seguente, non questa
        _openedId = null;
        _request = null;
        ConfirmService.Answer(request.Id, answer);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        ConfirmService.Changed -= OnChanged;
        GC.SuppressFinalize(this);
    }
}
