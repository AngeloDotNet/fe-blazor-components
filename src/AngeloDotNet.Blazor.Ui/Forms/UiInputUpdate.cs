namespace AngeloDotNet.Blazor.Ui.Forms;

/// <summary>Momento in cui il testo digitato arriva al valore del campo.</summary>
public enum UiInputUpdate
{
    /// <summary>All'uscita dal campo o con Invio.</summary>
    Change,

    /// <summary>A ogni modifica del testo.</summary>
    Input
}
