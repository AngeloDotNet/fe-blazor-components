using System.Collections;
using System.Globalization;
using System.Resources;
using System.Text.RegularExpressions;
using AngeloDotNet.Blazor.Ui.Localization;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Localization;

/// <summary>
/// Test dei testi in italiano e inglese e della loro sostituzione da parte dell'applicazione.
/// </summary>
public sealed partial class UiTextTests : BunitContext, IAsyncLifetime
{
    public ValueTask InitializeAsync()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;

        return ValueTask.CompletedTask;
    }

    // MudBlazor registra servizi solo IAsyncDisposable: il contesto va eliminato in modo asincrono
    ValueTask IAsyncDisposable.DisposeAsync() => DisposeAsync();

    // Fallisce se un aggiornamento di MudBlazor introduce testi non ancora tradotti
    [Theory]
    [InlineData("it")]
    [InlineData("en")]
    public void Every_ui_library_text_is_translated_with_the_same_placeholders(string language)
    {
        ResourceManager source = new("MudBlazor.Resources.LanguageResource", typeof(MudTheme).Assembly);
        Dictionary<string, string> originals = Entries(source, CultureInfo.InvariantCulture);
        using CultureScope scope = new(language);
        ILocalizationInterceptor interceptor = CreateInterceptor();

        Assert.NotEmpty(originals);
        Assert.All(originals, original =>
        {
            Microsoft.Extensions.Localization.LocalizedString text = interceptor.Handle(original.Key);

            Assert.False(text.ResourceNotFound, $"Testo mancante: {original.Key}");
            Assert.Equal(Placeholders(original.Value), Placeholders(text.Value));
        });
    }

    [Theory]
    [InlineData("it-IT", "Chiudi")]
    [InlineData("en-US", "Close")]
    [InlineData("fr-FR", "Chiudi")]
    public void Texts_follow_ui_culture_with_italian_as_default(string culture, string expected)
    {
        using CultureScope scope = new(culture);

        Assert.Equal(expected, CreateInterceptor().Handle("MudDialog_Close").Value);
    }

    [Fact]
    public void Arguments_are_formatted()
    {
        using CultureScope scope = new("it-IT");

        Assert.Equal("Pagina 3", CreateInterceptor().Handle("MudPagination_PageIndex", 3).Value);
    }

    [Fact]
    public void Application_replaces_only_the_texts_it_returns()
    {
        using CultureScope scope = new("it-IT");
        ILocalizationInterceptor interceptor = CreateInterceptor(new FakeTextProvider("Dialog_Close", "Esci"));

        Assert.Equal("Esci", interceptor.Handle("MudDialog_Close").Value);
        Assert.Equal("Chiudi", interceptor.Handle("MudAlert_Close").Value);
    }

    [Theory]
    [InlineData("Pagina {1}")]
    [InlineData("Pagina {0")]
    public void Application_text_with_broken_placeholders_falls_back_to_default(string broken)
    {
        using CultureScope scope = new("it-IT");
        ILocalizationInterceptor interceptor = CreateInterceptor(new FakeTextProvider("Pagination_PageIndex", broken));

        Assert.Equal("Pagina 3", interceptor.Handle("MudPagination_PageIndex", 3).Value);
    }

    [Fact]
    public void Application_resources_path_does_not_hide_library_texts()
    {
        using CultureScope scope = new("en-US");
        Services.AddLocalization(o => o.ResourcesPath = "Resources");
        Services.AddAngeloUi();

        Assert.Equal("Close", Services.GetRequiredService<ILocalizationInterceptor>().Handle("MudAlert_Close").Value);
    }

    [Fact]
    public void Rendered_components_use_library_texts_as_text_not_markup()
    {
        using CultureScope scope = new("it-IT");
        const string hostile = "<img src=x onerror=alert(1)>";
        Services.AddSingleton<IUiTextProvider>(new FakeTextProvider("Alert_Close", hostile));
        Services.AddAngeloUi();

        IRenderedComponent<MudAlert> cut = Render<MudAlert>(p => p.Add(a => a.ShowCloseIcon, true));

        Assert.Equal(hostile, cut.Find("button").GetAttribute("aria-label"));
        Assert.Empty(cut.FindAll("img"));
    }

    private ILocalizationInterceptor CreateInterceptor(IUiTextProvider? provider = null)
    {
        if (provider is not null)
        {
            Services.AddSingleton(provider);
        }

        Services.AddAngeloUi();

        return Services.GetRequiredService<ILocalizationInterceptor>();
    }

    private static Dictionary<string, string> Entries(ResourceManager manager, CultureInfo culture) =>
        manager.GetResourceSet(culture, createIfNotExists: true, tryParents: false)!
            .Cast<DictionaryEntry>()
            .ToDictionary(e => (string)e.Key, e => (string)e.Value!);

    private static string[] Placeholders(string text) =>
        [.. PlaceholderPattern().Matches(text).Select(m => m.Value).Order(StringComparer.Ordinal)];

    [GeneratedRegex(@"\{\d+\}", RegexOptions.None, matchTimeoutMilliseconds: 100)]
    private static partial Regex PlaceholderPattern();

    private sealed class FakeTextProvider(string key, string text) : IUiTextProvider
    {
        public string? GetText(string requested, CultureInfo culture) => requested == key ? text : null;
    }

    // Ripristina la cultura al termine del test, per non influenzare gli altri
    private sealed class CultureScope : IDisposable
    {
        private readonly CultureInfo _culture = CultureInfo.CurrentCulture;
        private readonly CultureInfo _uiCulture = CultureInfo.CurrentUICulture;

        public CultureScope(string name)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(name);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(name);
        }

        public void Dispose()
        {
            CultureInfo.CurrentCulture = _culture;
            CultureInfo.CurrentUICulture = _uiCulture;
        }
    }
}
