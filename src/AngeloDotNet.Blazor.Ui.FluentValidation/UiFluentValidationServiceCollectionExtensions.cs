using Microsoft.Extensions.DependencyInjection;

namespace AngeloDotNet.Blazor.Ui.FluentValidation;

/// <summary>
/// Registrazione della validazione FluentValidation per i form di AngeloDotNet.Blazor.Ui.
/// </summary>
public static class UiFluentValidationServiceCollectionExtensions
{
    /// <summary>
    /// Usa il nome dell'attributo <c>Display</c> delle proprietà nei messaggi di FluentValidation.
    /// L'impostazione è globale al processo (<c>ValidatorOptions.Global</c>) e vale per tutti i validatori dell'applicazione:
    /// l'applicazione può sostituirla dopo questa chiamata.
    /// </summary>
    /// <param name="services">Raccolta dei servizi dell'applicazione.</param>
    /// <returns>La stessa raccolta, per concatenare altre registrazioni.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="services"/> è <see langword="null"/>.</exception>
    public static IServiceCollection AddAngeloUiFluentValidation(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        global::FluentValidation.ValidatorOptions.Global.DisplayNameResolver = UiDisplayNames.Resolve;

        return services;
    }
}
