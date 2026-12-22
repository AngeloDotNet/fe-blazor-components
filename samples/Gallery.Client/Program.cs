using AngeloDotNet.Blazor.Ui;
using AngeloDotNet.Blazor.Ui.FluentValidation;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace Gallery.Client;

internal static class Program
{
    public static async Task Main(string[] args)
    {
        WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);

        builder.Services.AddAngeloUi();
        builder.Services.AddAngeloUiFluentValidation();

        await builder.Build().RunAsync();
    }
}
