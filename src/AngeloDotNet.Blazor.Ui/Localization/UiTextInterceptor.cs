using System.Globalization;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Localization;

// Instrada i testi di MudBlazor verso quelli della libreria, con la precedenza a quelli dell'applicazione
internal sealed class UiTextInterceptor : ILocalizationInterceptor
{
    private const string MudPrefix = "Mud";

    private readonly IStringLocalizer _defaults;
    private readonly IUiTextProvider? _overrides;

    public UiTextInterceptor(ILoggerFactory loggerFactory, IEnumerable<IUiTextProvider> providers)
    {
        // Factory propria: il ResourcesPath scelto dall'applicazione non deve nascondere le risorse della libreria
        ResourceManagerStringLocalizerFactory factory = new(Options.Create(new LocalizationOptions()), loggerFactory);

        _defaults = factory.Create(typeof(UiResources));
        _overrides = providers.LastOrDefault();
    }

    public LocalizedString Handle(string key, params object[] arguments)
    {
        string textKey = key.StartsWith(MudPrefix, StringComparison.Ordinal) ? key[MudPrefix.Length..] : key;
        string? replacement = _overrides?.GetText(textKey, CultureInfo.CurrentUICulture);

        if (replacement is not null && TryFormat(replacement, arguments, out string formatted))
        {
            return new LocalizedString(key, formatted);
        }

        // Senza argomenti il localizzatore non deve formattare: il testo può contenere segnaposto
        LocalizedString fallback = arguments is { Length: > 0 } ? _defaults[textKey, arguments] : _defaults[textKey];

        return new LocalizedString(key, fallback.Value, fallback.ResourceNotFound);
    }

    private static bool TryFormat(string template, object[] arguments, out string result)
    {
        result = template;

        if (arguments is not { Length: > 0 })
        {
            return true;
        }

        try
        {
            result = string.Format(CultureInfo.CurrentCulture, template, arguments);

            return true;
        }
        catch (FormatException)
        {
            // Segnaposto errati nel testo dell'applicazione: si usa il testo predefinito
            return false;
        }
    }
}
