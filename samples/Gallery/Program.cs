using AngeloDotNet.Blazor.Ui;
using AngeloDotNet.Blazor.Ui.FluentValidation;
using Gallery.Components;

namespace Gallery;

internal static class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents()
            .AddInteractiveWebAssemblyComponents();
        builder.Services.AddAngeloUi();
        builder.Services.AddAngeloUiFluentValidation();
        // Interpretata subito: un valore errato ferma l'avvio, non la prima richiesta
        builder.Services.AddSingleton(GalleryRenderMode.Parse(builder.Configuration["Gallery:RenderMode"]));

        WebApplication app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseWebAssemblyDebugging();
        }
        else
        {
            app.UseExceptionHandler("/error", createScopeForErrors: true);
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        // La lingua segue il browser; l'italiano vale anche per le lingue non disponibili
        app.UseRequestLocalization(o => o
            .SetDefaultCulture("it")
            .AddSupportedCultures("it", "en")
            .AddSupportedUICultures("it", "en"));
        app.UseAntiforgery();

        app.MapStaticAssets();
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode()
            .AddInteractiveWebAssemblyRenderMode()
            .AddAdditionalAssemblies(typeof(Client.Routes).Assembly);

        app.Run();
    }
}
