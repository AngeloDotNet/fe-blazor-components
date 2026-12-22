namespace AngeloDotNet.Blazor.Ui.Theming;

/// <summary>
/// Lettura e modifica della preferenza di tema.
/// </summary>
public interface IUiThemeService
{
    /// <summary>Preferenza corrente.</summary>
    UiThemeMode Mode { get; }

    /// <summary>Segnala che la preferenza è cambiata.</summary>
    event Action? ModeChanged;

    /// <summary>
    /// Carica la preferenza salvata. Va chiamato solo quando JavaScript è disponibile;
    /// <c>UiProviders</c> lo fa dopo il primo rendering.
    /// </summary>
    /// <param name="cancellationToken">Token di annullamento.</param>
    /// <returns>L'operazione di caricamento.</returns>
    ValueTask InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>Imposta e salva la preferenza.</summary>
    /// <param name="mode">Nuova preferenza.</param>
    /// <param name="cancellationToken">Token di annullamento.</param>
    /// <returns>L'operazione di salvataggio.</returns>
    ValueTask SetModeAsync(UiThemeMode mode, CancellationToken cancellationToken = default);
}
