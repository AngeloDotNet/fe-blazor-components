using AngeloDotNet.Blazor.Ui.Tests.Theming;
using AngeloDotNet.Blazor.Ui.Theming;
using AngleSharp.Dom;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests;

/// <summary>
/// Tema applicato prima dell'interattività: colori dei due temi e script, secondo lo store in uso.
/// </summary>
public sealed class UiStylesTests : ComponentTestContext
{
    [Fact]
    public void Default_store_gets_both_palettes_and_the_boot_script()
    {
        IRenderedComponent<UiStyles> styles = Render<UiStyles>();

        string[] css = [.. styles.FindAll("style").Select(s => s.TextContent)];
        Assert.StartsWith("html:root[data-ui-theme=\"light\"]{", css[0], StringComparison.Ordinal);
        Assert.StartsWith("html:root[data-ui-theme=\"dark\"]{", css[1], StringComparison.Ordinal);
        Assert.Contains("--mud-palette-primary: rgba(29,78,216,1)", css[0], StringComparison.Ordinal);
        Assert.DoesNotContain("--mud-palette-primary: rgba(29,78,216,1)", css[1], StringComparison.Ordinal);

        IElement script = styles.Find("script");
        Assert.Contains("ui-theme-boot.js", script.GetAttribute("src"), StringComparison.Ordinal);
        Assert.Equal("system", script.GetAttribute("data-default"));
        Assert.False(script.HasAttribute("data-mode"));
    }

    [Fact]
    public void Replaced_store_without_a_mode_changes_nothing()
    {
        Services.AddScoped<IUiThemeStore, FakeThemeStore>();

        IRenderedComponent<UiStyles> styles = Render<UiStyles>();

        Assert.Empty(styles.FindAll("style"));
        Assert.Empty(styles.FindAll("script"));
    }

    [Theory]
    [InlineData(UiThemeMode.Light, "light")]
    [InlineData(UiThemeMode.Dark, "dark")]
    [InlineData(UiThemeMode.System, "system")]
    public void Mode_known_to_the_application_is_passed_to_the_script(UiThemeMode mode, string expected)
    {
        Services.AddScoped<IUiThemeStore, FakeThemeStore>();

        IRenderedComponent<UiStyles> styles = Render<UiStyles>(p => p.Add(s => s.Mode, mode));

        Assert.Equal(expected, styles.Find("script").GetAttribute("data-mode"));
        Assert.Equal(2, styles.FindAll("style").Count);
    }

    [Fact]
    public void Providers_release_the_boot_theme_after_applying_the_saved_one()
    {
        BunitJSModuleInterop module = JSInterop.SetupModule("./_content/AngeloDotNet.Blazor.Ui/ui-theme.js");
        module.Mode = JSRuntimeMode.Loose;

        IRenderedComponent<UiProviders> providers = Render<UiProviders>();

        providers.WaitForAssertion(() => module.VerifyInvoke("releaseBoot"));
    }
}
