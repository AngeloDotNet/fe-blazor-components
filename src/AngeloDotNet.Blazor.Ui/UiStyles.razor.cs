using AngeloDotNet.Blazor.Ui.Theming;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui;

/// <summary>
/// Fogli di stile della libreria, da inserire nell'intestazione della pagina ospite. Applicano anche il tema giusto
/// (preferenza salvata o tema del dispositivo) prima che la pagina diventi interattiva.
/// </summary>
public partial class UiStyles
{
    private MudTheme? _theme;
    private UiThemeOptions? _options;
    private IUiThemeStore? _store;

    // I servizi si chiedono uno a uno: una pagina ospite senza AddAngeloUi ha solo i fogli di stile
    [Inject]
    private IServiceProvider Services { get; set; } = default!;

    /// <summary>
    /// Preferenza dell'utente già nota sul server. Serve alle applicazioni che sostituiscono
    /// <see cref="IUiThemeStore"/>: la loro preferenza non è leggibile nel browser. Senza, con uno store
    /// sostituito la pagina usa il tema predefinito fino a quando diventa interattiva.
    /// </summary>
    [Parameter]
    public UiThemeMode? Mode { get; set; }

    // Con uno store sostituito e senza preferenza non si sa che cosa applicare: la pagina resta com'è
    private bool BootEnabled => _options is not null && (Mode is not null || _store is LocalStorageUiThemeStore);

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        _options = (UiThemeOptions?)Services.GetService(typeof(UiThemeOptions));

        if (_options is not null)
        {
            _store = (IUiThemeStore?)Services.GetService(typeof(IUiThemeStore));
            _theme = MudThemeFactory.Create(_options);
        }
    }

    private static string? Name(UiThemeMode? mode) => mode switch
    {
        UiThemeMode.Light => "light",
        UiThemeMode.Dark => "dark",
        UiThemeMode.System => "system",
        _ => null
    };

    private RenderFragment BootStyles(bool dark) => builder =>
    {
        builder.OpenComponent<UiThemeBootStyles>(0);
        builder.AddComponentParameter(1, nameof(UiThemeBootStyles.Theme), _theme);
        builder.AddComponentParameter(2, nameof(UiThemeBootStyles.IsDarkMode), dark);
        builder.AddComponentParameter(3, nameof(UiThemeBootStyles.ObserveSystemDarkModeChange), false);
        builder.AddComponentParameter(4, nameof(UiThemeBootStyles.Dark), dark);
        builder.CloseComponent();
    };
}
