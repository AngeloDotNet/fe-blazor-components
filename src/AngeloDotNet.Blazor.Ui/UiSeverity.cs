namespace AngeloDotNet.Blazor.Ui;

/// <summary>Gravità di un messaggio o di una notifica.</summary>
public enum UiSeverity
{
    /// <summary>Informazione neutra.</summary>
    Info,

    /// <summary>Operazione riuscita.</summary>
    Success,

    /// <summary>Attenzione: l'operazione è riuscita ma richiede una verifica.</summary>
    Warning,

    /// <summary>Errore: l'operazione non è riuscita.</summary>
    Error
}
