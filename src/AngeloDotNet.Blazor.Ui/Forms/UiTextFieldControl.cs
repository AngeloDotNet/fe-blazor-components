using MudBlazor;

namespace AngeloDotNet.Blazor.Ui.Forms;

// Campo di testo sottostante senza la sua validazione: gli errori arrivano solo dal form.
// Altrimenti, per esempio, un campo indicato come obbligatorio segnerebbe un errore per conto proprio
internal sealed class UiTextFieldControl : MudTextField<string>
{
    protected override Task ValidateValue() => Task.CompletedTask;
}
