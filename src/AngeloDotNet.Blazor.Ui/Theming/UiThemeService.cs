namespace AngeloDotNet.Blazor.Ui.Theming;

internal sealed class UiThemeService(IUiThemeStore store, UiThemeOptions options) : IUiThemeService
{
    // Una scelta fatta mentre il caricamento è in corso non deve essere sovrascritta dal valore salvato
    private bool _chosen;
    private bool _loaded;

    public UiThemeMode Mode { get; private set; } = options.DefaultMode;

    public event Action? ModeChanged;

    public async ValueTask InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (_loaded || _chosen)
        {
            return;
        }

        UiThemeMode? saved = await store.GetAsync(cancellationToken);
        _loaded = true;

        if (!_chosen && saved is UiThemeMode mode && Enum.IsDefined(mode))
        {
            Apply(mode);
        }
    }

    public async ValueTask SetModeAsync(UiThemeMode mode, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(mode))
        {
            throw new ArgumentOutOfRangeException(nameof(mode), mode, "Preferenza di tema non valida.");
        }

        _chosen = true;
        Apply(mode);
        await store.SetAsync(mode, cancellationToken);
    }

    private void Apply(UiThemeMode mode)
    {
        if (Mode == mode)
        {
            return;
        }

        Mode = mode;
        ModeChanged?.Invoke();
    }
}
