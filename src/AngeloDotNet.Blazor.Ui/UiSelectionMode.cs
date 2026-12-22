namespace AngeloDotNet.Blazor.Ui;

/// <summary>
/// Modo di selezione delle righe di una tabella.
/// </summary>
public enum UiSelectionMode
{
    /// <summary>Nessuna selezione.</summary>
    None,

    /// <summary>Una riga alla volta, scelta con un clic.</summary>
    One,

    /// <summary>Più righe, con una casella per riga e una per la pagina.</summary>
    Multiple,
}
