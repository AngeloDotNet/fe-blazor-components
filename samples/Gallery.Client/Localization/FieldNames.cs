using System.Globalization;
using System.Resources;

namespace Gallery.Client.Localization;

/// <summary>
/// Nomi dei campi del form di registrazione per l'attributo <c>Display</c>: letti dal file di risorse della galleria
/// nella cultura corrente, come i testi della pagina.
/// </summary>
public static class FieldNames
{
    private static readonly ResourceManager Resources =
        new(typeof(GalleryTexts).FullName!, typeof(GalleryTexts).Assembly);

    /// <summary>Nome del campo email.</summary>
    public static string Email => Text("FieldEmail");

    /// <summary>Nome del campo nome.</summary>
    public static string Name => Text("FieldName");

    private static string Text(string key) => Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
}
