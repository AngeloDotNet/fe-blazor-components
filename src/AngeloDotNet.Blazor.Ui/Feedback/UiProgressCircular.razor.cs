using System.Globalization;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Feedback;

/// <summary>
/// Indicatore di avanzamento circolare: con valore da 0 a 100, oppure indeterminato quando la durata non è nota.
/// Ha ruolo <c>progressbar</c>; con l'avanzamento indeterminato non espone i valori.
/// </summary>
public partial class UiProgressCircular
{
    // Testo della libreria per il nome predefinito dell'indicatore, letto con la stessa risoluzione degli altri testi
    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    /// <summary>Avanzamento in percentuale, da 0 a 100. I valori fuori intervallo si portano al minimo o al massimo.</summary>
    [Parameter]
    public double Value { get; set; }

    /// <summary>Se <c>true</c>, l'indicatore gira senza indicare quanto manca.</summary>
    [Parameter]
    public bool Indeterminate { get; set; }

    /// <summary>Nome accessibile dell'indicatore. Se manca, si usa il testo predefinito della libreria.</summary>
    [Parameter]
    public string? Label { get; set; }

    // Un valore non numerico si tratta come 0, così l'arco resta in un intervallo valido
    private double Percent => double.IsNaN(Value) ? 0 : Math.Clamp(Value, 0, 100);

    private string AriaLabel => Label ?? Interceptor.Handle("Progress_Label").Value;

    private string? ValueMin => Indeterminate ? null : "0";

    private string? ValueMax => Indeterminate ? null : "100";

    private string? ValueNow => Indeterminate ? null : Percent.ToString(CultureInfo.InvariantCulture);

    // Arco di 25 su 100 quando è indeterminato: con movimento ridotto resta come segno di attesa
    private string DashArray => Indeterminate
        ? "25 100"
        : $"{Percent.ToString("0.##", CultureInfo.InvariantCulture)} 100";

    private string RootClass => Indeterminate ? "ui-progress-circular ui-progress-circular--indeterminate" : "ui-progress-circular";
}
