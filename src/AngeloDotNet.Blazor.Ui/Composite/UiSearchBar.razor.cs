using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Composite;

/// <summary>
/// Barra di ricerca: la ricerca parte 300 ms dopo l'ultimo tasto, subito con Invio o quando il testo viene cancellato.
/// La ricerca la esegue l'applicazione.
/// </summary>
public sealed partial class UiSearchBar : IDisposable
{
    private const int DelayMilliseconds = 300;

    private MudTextField<string>? _field;
    private CancellationTokenSource? _pending;
    private string _text = string.Empty;
    private string? _valueParameter;

    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    /// <summary>Testo cercato.</summary>
    [Parameter]
    public string? Value { get; set; }

    /// <summary>Notifica il testo quando parte una ricerca.</summary>
    [Parameter]
    public EventCallback<string> ValueChanged { get; set; }

    /// <summary>Esegue la ricerca.</summary>
    [Parameter]
    public EventCallback<UiSearchRequest> OnSearch { get; set; }

    /// <summary>Etichetta del campo; se manca, quella predefinita della libreria.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Testo di esempio mostrato nel campo vuoto.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>Disabilita il campo.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        // Solo un valore cambiato dall'applicazione sostituisce ciò che l'utente sta scrivendo
        if (Value == _valueParameter)
        {
            return;
        }

        _valueParameter = Value;

        if ((Value ?? string.Empty) != _text)
        {
            _pending?.Cancel();
            _text = Value ?? string.Empty;
        }
    }

    /// <inheritdoc />
    public void Dispose() => _pending?.Cancel();

    private Task OnTextChangedAsync(string? text)
    {
        _text = text ?? string.Empty;

        return SearchAsync(DelayMilliseconds);
    }

    private Task OnKeyDownAsync(KeyboardEventArgs args) => args.Key == "Enter" ? SearchAsync(0) : Task.CompletedTask;

    private async Task ClearAsync()
    {
        _text = string.Empty;
        await SearchAsync(0);
        await _field!.FocusAsync();
    }

    // Ogni ricerca annulla la precedente. La sorgente non viene eliminata: l'applicazione può usare ancora il segnale
    private async Task SearchAsync(int delay)
    {
        _pending?.Cancel();
        CancellationToken token = (_pending = new CancellationTokenSource()).Token;
        string text = _text;

        try
        {
            await Task.Delay(delay, token);
            await ValueChanged.InvokeAsync(text);
            await OnSearch.InvokeAsync(new UiSearchRequest(text, token));
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // Superata da una ricerca più recente: non c'è nulla da segnalare
        }
    }
}
