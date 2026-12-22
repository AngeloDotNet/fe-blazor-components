using AngeloDotNet.Blazor.Ui.Composite;
using AngeloDotNet.Blazor.Ui.Feedback;
using AngeloDotNet.Blazor.Ui.Localization;
using AngeloDotNet.Blazor.Ui.Overlay;
using AngeloDotNet.Blazor.Ui.Theming;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MudBlazor.Services;

namespace AngeloDotNet.Blazor.Ui;

/// <summary>
/// Registrazione dei servizi della libreria.
/// </summary>
public static class UiServiceCollectionExtensions
{
    /// <summary>
    /// Registra i servizi necessari ai componenti <c>Ui*</c>.
    /// </summary>
    /// <param name="services">Raccolta dei servizi dell'applicazione.</param>
    /// <param name="configure">Configurazione facoltativa delle opzioni.</param>
    /// <returns>La stessa raccolta, per concatenare altre registrazioni.</returns>
    /// <exception cref="ArgumentException">Una delle opzioni non è valida.</exception>
    public static IServiceCollection AddAngeloUi(this IServiceCollection services, Action<UiOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        UiOptions options = new();
        configure?.Invoke(options);
        // La configurazione errata deve fermare l'avvio, non emergere al primo rendering
        options.Theme.Validate();

        services.AddLocalization();
        services.AddMudServices();
        services.AddLocalizationInterceptor<UiTextInterceptor>();

        services.AddSingleton(options.Theme);
        // TryAdd: un'implementazione registrata dall'applicazione ha la precedenza
        services.TryAddScoped<IUiThemeStore, LocalStorageUiThemeStore>();
        services.TryAddScoped<IUiThemeService, UiThemeService>();

        // Il tempo è iniettato per le scadenze delle notifiche: l'applicazione può sostituirlo nei test
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddScoped<IUiNotificationService, UiNotificationService>();
        services.TryAddScoped<UiConfirmService>();
        services.TryAddScoped<IUiConfirmService>(provider => provider.GetRequiredService<UiConfirmService>());
        services.TryAddScoped<IUiDialogService, UiDialogService>();
        services.TryAddScoped<IUiConfirmReasonService, UiConfirmReasonService>();

        return services;
    }
}
