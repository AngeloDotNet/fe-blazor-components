using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Components.Forms;

namespace AngeloDotNet.Blazor.Ui.FluentValidation;

/// <summary>
/// Collegamento di un validatore FluentValidation a un <see cref="EditContext"/>, usato dai form di AngeloDotNet.Blazor.Ui.
/// </summary>
public static class UiFluentValidationEditContextExtensions
{
    /// <summary>
    /// Valida il modello del form: a ogni tentativo di invio su tutti i campi, e quando un campo cambia solo su quel campo.
    /// Gli errori finiscono nel <see cref="ValidationMessageStore"/> del form, letti dai campi della libreria.
    /// </summary>
    /// <typeparam name="TModel">Tipo del modello del form; deve essere il tipo di <see cref="EditContext.Model"/>.</typeparam>
    /// <param name="editContext">Contesto del form.</param>
    /// <param name="validator">Validatore del modello. Le regole asincrone non sono supportate: FluentValidation le segnala con un'eccezione.</param>
    /// <returns>Un oggetto da rilasciare per smettere di validare: rimuove i collegamenti e gli errori.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="editContext"/> o <paramref name="validator"/> è <see langword="null"/>.</exception>
    /// <exception cref="InvalidCastException">Il modello del form non è di tipo <typeparamref name="TModel"/>.</exception>
    public static IDisposable EnableUiFluentValidation<TModel>(this EditContext editContext, IValidator<TModel> validator)
        where TModel : class
    {
        ArgumentNullException.ThrowIfNull(editContext);
        ArgumentNullException.ThrowIfNull(validator);

        ValidationMessageStore store = new(editContext);

        void OnValidationRequested(object? sender, ValidationRequestedEventArgs args)
        {
            store.Clear();
            ValidationResult result = validator.Validate(Model<TModel>(editContext));
            AddErrors(editContext, store, result);
            editContext.NotifyValidationStateChanged();
        }

        void OnFieldChanged(object? sender, FieldChangedEventArgs args)
        {
            string path = args.FieldIdentifier.FieldName;

            // Si valida solo il campo cambiato: gli altri campi restano com'erano
            ValidationResult result = validator.Validate(
                ValidationContext<TModel>.CreateWithOptions(Model<TModel>(editContext), options => options.IncludeProperties(path)));
            store.Clear(args.FieldIdentifier);
            AddErrors(editContext, store, result);
            editContext.NotifyValidationStateChanged();
        }

        editContext.OnValidationRequested += OnValidationRequested;
        editContext.OnFieldChanged += OnFieldChanged;

        return new Subscription(editContext, store, OnValidationRequested, OnFieldChanged);
    }

    // Il modello del form è un object: si legge con il tipo atteso dal validatore
    private static TModel Model<TModel>(EditContext editContext) where TModel : class =>
        (TModel)editContext.Model;

    // Ogni errore va al campo che lo indica; se il percorso non è raggiungibile resta nel modello, senza perdere il messaggio
    private static void AddErrors(EditContext editContext, ValidationMessageStore store, ValidationResult result)
    {
        foreach (ValidationFailure failure in result.Errors)
        {
            store.Add(FieldFor(editContext.Model, failure.PropertyName), failure.ErrorMessage);
        }
    }

    // Percorso annidato (per esempio "Indirizzo.Via") tradotto nell'oggetto che possiede il campo
    private static FieldIdentifier FieldFor(object root, string propertyName)
    {
        string[] segments = propertyName.Split('.');
        object owner = root;

        for (int i = 0; i < segments.Length - 1; i++)
        {
            object? next = owner.GetType().GetProperty(segments[i])?.GetValue(owner);
            if (next is null)
            {
                return new FieldIdentifier(root, propertyName);
            }

            owner = next;
        }

        return new FieldIdentifier(owner, segments[^1]);
    }

    // Rilascio: rimuove i collegamenti e gli errori mostrati dal form
    private sealed class Subscription(
        EditContext editContext,
        ValidationMessageStore store,
        EventHandler<ValidationRequestedEventArgs> onValidationRequested,
        EventHandler<FieldChangedEventArgs> onFieldChanged) : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            editContext.OnValidationRequested -= onValidationRequested;
            editContext.OnFieldChanged -= onFieldChanged;
            store.Clear();
            editContext.NotifyValidationStateChanged();
        }
    }
}
