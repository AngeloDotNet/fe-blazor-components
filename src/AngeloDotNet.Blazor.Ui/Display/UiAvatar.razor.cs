using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Display;

/// <summary>
/// Avatar circolare: un'immagine, oppure le iniziali del nome se l'immagine manca o non è ammessa.
/// L'immagine è ammessa solo se http, https o percorso relativo alla radice dell'applicazione.
/// </summary>
public partial class UiAvatar
{
    /// <summary>Nome della persona: diventa l'etichetta accessibile e, senza immagine, le iniziali.</summary>
    [Parameter]
    [EditorRequired]
    public string Name { get; set; } = string.Empty;

    /// <summary>Immagine facoltativa. Gli indirizzi non ammessi (per esempio <c>javascript:</c>) si ignorano.</summary>
    [Parameter]
    public string? Src { get; set; }

    private string? ImageSource => UiImageSource.Accept(Src);

    private string Initials => InitialsOf(Name);

    // Prima e ultima parola, con la prima lettera maiuscola; un nome senza parole mostra «?»
    private static string InitialsOf(string name)
    {
        string[] words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (words.Length == 0)
        {
            return "?";
        }

        string first = words[0][..1];
        string last = words.Length > 1 ? words[^1][..1] : string.Empty;
        return $"{first}{last}".ToUpperInvariant();
    }
}
