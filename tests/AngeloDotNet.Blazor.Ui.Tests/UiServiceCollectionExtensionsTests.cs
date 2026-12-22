using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests;

/// <summary>
/// Test della registrazione dei servizi della libreria.
/// </summary>
public sealed class UiServiceCollectionExtensionsTests
{
    [Fact]
    public void AddAngeloUi_registers_ui_and_localization_services()
    {
        var services = new ServiceCollection();

        IServiceCollection result = services.AddAngeloUi();

        Assert.Same(services, result);
        Assert.Contains(services, d => d.ServiceType == typeof(IDialogService));
        Assert.Contains(services, d => d.ServiceType == typeof(ISnackbar));
        Assert.Contains(services, d => d.ServiceType == typeof(IStringLocalizerFactory));
    }

    [Fact]
    public void AddAngeloUi_rejects_null_services()
    {
        IServiceCollection services = null!;

        Assert.Throws<ArgumentNullException>(() => services.AddAngeloUi());
    }
}
