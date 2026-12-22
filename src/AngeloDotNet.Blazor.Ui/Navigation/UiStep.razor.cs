using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Navigation;

/// <summary>Passo di un <see cref="UiStepper"/>.</summary>
public sealed partial class UiStep : IDisposable
{
    private ElementReference _panel;
    private string? _title;

    [CascadingParameter]
    private UiStepper? Stepper { get; set; }

    /// <summary>Titolo del passo.</summary>
    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    /// <summary>Contenuto del passo.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        if (Stepper is null)
        {
            throw new InvalidOperationException("UiStep va usato dentro un UiStepper.");
        }

        _title = Title;
        Stepper.Add(this);
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        // Il titolo è mostrato dallo stepper: quando cambia va ridisegnato
        if (_title != Title)
        {
            _title = Title;
            Stepper!.Refresh();
        }
    }

    /// <inheritdoc />
    public void Dispose() => Stepper?.Remove(this);

    internal ValueTask FocusAsync() => _panel.FocusAsync();
}
