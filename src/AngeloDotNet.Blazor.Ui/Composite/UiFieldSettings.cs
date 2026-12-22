using AngeloDotNet.Blazor.Ui.Forms;

namespace AngeloDotNet.Blazor.Ui.Composite;

/// <summary>
/// Impostazioni comuni di un campo dello schema. Non aggiungono controlli: la validazione resta quella del form.
/// </summary>
public sealed record UiFieldSettings
{
    /// <summary>Testo di aiuto sotto il campo.</summary>
    public string? Hint { get; init; }

    /// <summary>Indica il campo come obbligatorio, a video e ai lettori di schermo.</summary>
    public bool Required { get; init; }

    /// <summary>Disabilita il campo.</summary>
    public bool Disabled { get; init; }

    /// <summary>Il valore si può leggere ma non modificare. Non si applica al caricamento di file.</summary>
    public bool ReadOnly { get; init; }

    /// <summary>Dimensione. Non si applica al caricamento di file.</summary>
    public UiSize Size { get; init; } = UiSize.Medium;

    /// <summary>Classe CSS aggiunta al contenitore del campo.</summary>
    public string? Class { get; init; }
}
