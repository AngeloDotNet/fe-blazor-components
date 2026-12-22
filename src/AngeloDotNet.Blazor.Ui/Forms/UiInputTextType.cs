namespace AngeloDotNet.Blazor.Ui.Forms;

/// <summary>Genere di testo del campo: determina la tastiera sui dispositivi mobili e i controlli del browser.</summary>
public enum UiInputTextType
{
    /// <summary>Testo generico.</summary>
    Text,

    /// <summary>Indirizzo email.</summary>
    Email,

    /// <summary>Numero di telefono.</summary>
    Telephone,

    /// <summary>Indirizzo web.</summary>
    Url
}
