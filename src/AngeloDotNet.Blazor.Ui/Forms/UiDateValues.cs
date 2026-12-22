namespace AngeloDotNet.Blazor.Ui.Forms;

/// <summary>Conversioni tra i tipi di data e ora della libreria (<see cref="DateOnly"/>, <see cref="TimeOnly"/>) e quelli dei controlli sottostanti.</summary>
internal static class UiDateValues
{
    // Il controllo lavora con DateTime alle 00:00: conta solo il giorno
    internal static DateTime? ToDateTime(DateOnly? day) => day?.ToDateTime(TimeOnly.MinValue);

    internal static DateOnly? FromDateTime(DateTime? value) => value is null ? null : DateOnly.FromDateTime(value.Value);

    internal static TimeSpan? ToTimeSpan(TimeOnly? time) => time?.ToTimeSpan();

    internal static TimeOnly? FromTimeSpan(TimeSpan? value) => value is null ? null : TimeOnly.FromTimeSpan(value.Value);
}
