using System.Globalization;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Feedback;

/// <summary>
/// Barra di avanzamento lineare: con valore da 0 a 100, oppure indeterminata quando la durata non è nota.
/// Ha ruolo <c>progressbar</c>; con l'avanzamento indeterminato non espone i valori.
/// </summary>
public partial class UiProgressBar
{
    // Testo della libreria per il nome predefinito della barra, letto con la stessa risoluzione degli altri testi
    [Inject]
    private ILocalizationInterceptor Interceptor { get; set; } = null!;

    /// <summary>Avanzamento in percentuale, da 0 a 100. I valori fuori intervallo si portano al minimo o al massimo.</summary>
    [Parameter]
    public double Value { get; set; }

    /// <summary>Se <c>true</c>, la barra mostra che qualcosa è in corso senza indicare quanto manca.</summary>
    [Parameter]
    public bool Indeterminate { get; set; }

    /// <summary>Nome accessibile della barra. Se manca, si usa il testo predefinito della libreria.</summary>
    [Parameter]
    public string? Label { get; set; }

    // Un valore non numerico si tratta come 0, così la barra resta in un intervallo valido
    private double Percent => double.IsNaN(Value) ? 0 : Math.Clamp(Value, 0, 100);

    private string AriaLabel => Label ?? Interceptor.Handle("Progress_Label").Value;

    private string? ValueMin => Indeterminate ? null : "0";

    private string? ValueMax => Indeterminate ? null : "100";

    private string? ValueNow => Indeterminate ? null : Percent.ToString(CultureInfo.InvariantCulture);

    // La larghezza è calcolata a runtime: è l'unico stile inline ammesso
    private string FillStyle => Indeterminate ? string.Empty : $"width: {Percent.ToString("0.##", CultureInfo.InvariantCulture)}%;";

    private string RootClass => Indeterminate ? "ui-progress ui-progress--indeterminate" : "ui-progress";
}
