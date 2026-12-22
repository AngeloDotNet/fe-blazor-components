using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Navigation;

/// <summary>
/// Procedura a passi (<see cref="UiStep"/>). Di norma si avanza un passo alla volta e si può sempre tornare indietro.
/// L'ordine dei passi è quello in cui compaiono la prima volta. Il contenuto dei passi non attivi resta nella pagina,
/// nascosto: ciò che l'utente ha scritto non si perde.
/// </summary>
public sealed partial class UiStepper
{
    private readonly List<UiStep> _steps = [];
    private readonly HashSet<UiStep> _done = [];
    private int _active;

    // Ultimo valore ricevuto dal genitore: un nuovo render con lo stesso valore non annulla la scelta dell'utente
    private int? _received;
    private bool _advancing;
    private bool _focusPanel;

    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    /// <summary>Posizione del passo attivo, da 0.</summary>
    [Parameter]
    public int ActiveStep { get; set; }

    /// <summary>Generato quando cambia il passo attivo.</summary>
    [Parameter]
    public EventCallback<int> ActiveStepChanged { get; set; }

    /// <summary>Se <c>true</c>, dalle intestazioni si può andare a qualsiasi passo, senza controlli.</summary>
    [Parameter]
    public bool AllowJump { get; set; }

    /// <summary>
    /// Chiamata prima di lasciare in avanti un passo, con la sua posizione: con <c>false</c> si resta sul passo.
    /// </summary>
    [Parameter]
    public Func<int, Task<bool>>? CanAdvance { get; set; }

    /// <summary>Generato alla conferma dell'ultimo passo.</summary>
    [Parameter]
    public EventCallback OnCompleted { get; set; }

    /// <summary>Nome accessibile dell'elenco dei passi; se manca si usa il testo della libreria.</summary>
    [Parameter]
    public string? AriaLabel { get; set; }

    /// <summary>I passi.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    private int Current => Math.Clamp(_active, 0, Math.Max(_steps.Count - 1, 0));

    internal bool IsCurrent(UiStep step) => _steps.IndexOf(step) == Current;

    internal void Add(UiStep step)
    {
        _steps.Add(step);
        StateHasChanged();
    }

    internal void Remove(UiStep step)
    {
        _steps.Remove(step);
        _done.Remove(step);
        StateHasChanged();
    }

    internal void Refresh() => StateHasChanged();

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (_received != ActiveStep)
        {
            _received = ActiveStep;
            _active = ActiveStep;
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // Il focus va sul passo appena aperto: il pulsante usato può essere sparito o disabilitato
        if (_focusPanel && _steps.Count > 0)
        {
            _focusPanel = false;
            await _steps[Current].FocusAsync();
        }
    }

    private string Text(string key, params object[] arguments) => Interceptor.Handle(key, arguments).Value;

    private async Task GoToAsync(int index)
    {
        // Durante il controllo di avanzamento non si cambia passo
        if (_advancing || index == Current || index < 0 || index >= _steps.Count)
        {
            return;
        }

        await ShowAsync(index);
    }

    private async Task AdvanceAsync()
    {
        if (_advancing || _steps.Count == 0)
        {
            return;
        }

        _advancing = true;

        try
        {
            int index = Current;

            // L'applicazione può cambiare passo mentre il controllo è in corso: in quel caso non si avanza
            if ((CanAdvance is not null && !await CanAdvance(index)) || index != Current)
            {
                return;
            }

            _done.Add(_steps[index]);

            if (index == _steps.Count - 1)
            {
                await OnCompleted.InvokeAsync();
            }
            else
            {
                await ShowAsync(index + 1);
            }
        }
        finally
        {
            _advancing = false;
        }
    }

    private async Task ShowAsync(int index)
    {
        _active = index;
        _focusPanel = true;
        StateHasChanged();
        await ActiveStepChanged.InvokeAsync(index);
    }
}
