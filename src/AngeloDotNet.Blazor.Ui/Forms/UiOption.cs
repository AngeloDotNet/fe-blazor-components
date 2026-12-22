namespace AngeloDotNet.Blazor.Ui.Forms;

/// <summary>
/// Opzione di un gruppo di scelta: valore ed etichetta mostrata. Le etichette possono ripetersi: ogni opzione ha il suo id.
/// </summary>
/// <param name="Value">Valore scritto nel modello quando l'opzione è scelta.</param>
/// <param name="Label">Testo mostrato accanto all'opzione.</param>
public sealed record UiOption<TValue>(TValue Value, string Label);
