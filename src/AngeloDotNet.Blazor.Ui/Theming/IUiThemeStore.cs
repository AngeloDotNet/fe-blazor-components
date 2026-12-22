namespace AngeloDotNet.Blazor.Ui.Theming;

/// <summary>
/// Salvataggio della preferenza di tema. L'applicazione può sostituirlo registrando la propria implementazione.
/// </summary>
public interface IUiThemeStore
{
    /// <summary>Legge la preferenza salvata.</summary>
    /// <param name="cancellationToken">Token di annullamento.</param>
    /// <returns>La preferenza, oppure <see langword="null"/> se non è presente o non è valida.</returns>
    ValueTask<UiThemeMode?> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>Salva la preferenza.</summary>
    /// <param name="mode">Preferenza da salvare.</param>
    /// <param name="cancellationToken">Token di annullamento.</param>
    /// <returns>L'operazione di salvataggio.</returns>
    ValueTask SetAsync(UiThemeMode mode, CancellationToken cancellationToken = default);
}
