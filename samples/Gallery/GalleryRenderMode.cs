using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Gallery;

/// <summary>
/// Modalità di rendering della galleria, scelta all'avvio con <c>Gallery:RenderMode</c>.
/// </summary>
/// <param name="Value">Modalità applicata a tutta l'applicazione.</param>
public sealed record GalleryRenderMode(IComponentRenderMode Value)
{
    /// <summary>Interpreta il valore di configurazione.</summary>
    /// <param name="name"><c>Server</c>, <c>WebAssembly</c> o <c>Auto</c>; assente equivale a <c>Server</c>.</param>
    /// <returns>La modalità corrispondente.</returns>
    /// <exception cref="InvalidOperationException">Il valore non è tra quelli ammessi.</exception>
    public static GalleryRenderMode Parse(string? name) => name switch
    {
        null or "Server" => new GalleryRenderMode(RenderMode.InteractiveServer),
        "WebAssembly" => new GalleryRenderMode(RenderMode.InteractiveWebAssembly),
        "Auto" => new GalleryRenderMode(RenderMode.InteractiveAuto),
        _ => throw new InvalidOperationException("Gallery:RenderMode ammette solo Server, WebAssembly o Auto.")
    };
}
