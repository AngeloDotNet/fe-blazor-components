using AngeloDotNet.Blazor.Ui.Theming;

namespace AngeloDotNet.Blazor.Ui;

/// <summary>
/// Opzioni della libreria, configurate con <c>AddAngeloUi</c>.
/// </summary>
public sealed class UiOptions
{
    /// <summary>Personalizzazioni del tema.</summary>
    public UiThemeOptions Theme { get; } = new();
}
