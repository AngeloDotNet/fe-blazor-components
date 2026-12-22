using Microsoft.AspNetCore.Components.Forms;

namespace AngeloDotNet.Blazor.Ui.Composite;

// Ciò che serve a un campo dello schema per disegnarsi: modello, destinatario degli eventi e form che lo contiene
internal sealed record UiFormFieldsContext<TModel>(TModel Model, object Receiver, EditContext? EditContext, bool Submitted)
    where TModel : class
{
    // Stessa regola degli altri campi: errori dopo una modifica o un tentativo di invio
    internal string? Error(FieldIdentifier field)
    {
        if (EditContext is null || (!Submitted && !EditContext.IsModified(field)))
        {
            return null;
        }

        string message = string.Join(" ", EditContext.GetValidationMessages(field));

        return message.Length == 0 ? null : message;
    }

    internal void NotifyFieldChanged(FieldIdentifier field) => EditContext?.NotifyFieldChanged(field);
}
