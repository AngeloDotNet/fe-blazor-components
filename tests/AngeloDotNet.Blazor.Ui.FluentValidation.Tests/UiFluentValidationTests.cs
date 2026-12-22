using System.ComponentModel.DataAnnotations;
using System.Globalization;
using AngeloDotNet.Blazor.Ui.FluentValidation;
using FluentValidation;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.FluentValidation.Tests;

/// <summary>
/// Test del pacchetto FluentValidation: nomi visualizzati, messaggi per campo, validazione su invio e sul singolo campo.
/// </summary>
public sealed class UiFluentValidationTests
{
    public UiFluentValidationTests()
    {
        // Il resolver dei nomi è globale: ogni test lo imposta come lo imposterebbe l'applicazione
        new ServiceCollection().AddAngeloUiFluentValidation();
    }

    [Fact]
    public void Display_name_from_the_attribute_is_used_in_the_message()
    {
        Form form = new();
        EditContext context = new(form);
        using IDisposable subscription = context.EnableUiFluentValidation(new FormValidator());

        context.Validate();

        Assert.Contains("Indirizzo email", context.GetValidationMessages(new FieldIdentifier(form, nameof(Form.Email))).Single());
    }

    [Fact]
    public void Property_name_is_used_when_there_is_no_display_attribute()
    {
        Form form = new();
        EditContext context = new(form);
        using IDisposable subscription = context.EnableUiFluentValidation(new FormValidator());

        context.Validate();

        Assert.Contains("Nome", context.GetValidationMessages(new FieldIdentifier(form, nameof(Form.Nome))).Single());
    }

    [Fact]
    public void Display_name_from_a_resource_type_is_used()
    {
        Form form = new();
        EditContext context = new(form);
        using IDisposable subscription = context.EnableUiFluentValidation(new FormValidator());

        context.Validate();

        Assert.Contains("Cognome di prova", context.GetValidationMessages(new FieldIdentifier(form, nameof(Form.Cognome))).Single());
    }

    [Fact]
    public void Messages_follow_the_current_ui_culture()
    {
        CultureInfo previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = new CultureInfo("it-IT");
            string italian = ValidateEmailMessage();

            CultureInfo.CurrentUICulture = new CultureInfo("en-US");
            string english = ValidateEmailMessage();

            Assert.Contains("Indirizzo email", italian);
            Assert.Contains("Indirizzo email", english);
            Assert.NotEqual(italian, english);
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    [Fact]
    public void Nested_property_error_is_attached_to_the_owning_object()
    {
        Form form = new();
        EditContext context = new(form);
        using IDisposable subscription = context.EnableUiFluentValidation(new FormValidator());

        context.Validate();

        IEnumerable<string> messages = context.GetValidationMessages(new FieldIdentifier(form.Indirizzo, nameof(Address.Via)));
        Assert.Contains("Via", messages.Single());
    }

    [Fact]
    public void Changing_a_field_validates_only_that_field()
    {
        Form form = new();
        EditContext context = new(form);
        using IDisposable subscription = context.EnableUiFluentValidation(new FormValidator());

        context.NotifyFieldChanged(new FieldIdentifier(form, nameof(Form.Email)));

        Assert.Single(context.GetValidationMessages(new FieldIdentifier(form, nameof(Form.Email))));
        Assert.Empty(context.GetValidationMessages(new FieldIdentifier(form, nameof(Form.Nome))));
    }

    [Fact]
    public void Submitting_validates_every_field()
    {
        Form form = new();
        EditContext context = new(form);
        using IDisposable subscription = context.EnableUiFluentValidation(new FormValidator());

        bool valid = context.Validate();

        Assert.False(valid);
        Assert.Single(context.GetValidationMessages(new FieldIdentifier(form, nameof(Form.Email))));
        Assert.Single(context.GetValidationMessages(new FieldIdentifier(form, nameof(Form.Nome))));
    }

    [Fact]
    public void A_valid_model_produces_no_messages()
    {
        Form form = new() { Email = "a@example.com", Nome = "Mario", Cognome = "Rossi", Indirizzo = new Address { Via = "Via Roma" } };
        EditContext context = new(form);
        using IDisposable subscription = context.EnableUiFluentValidation(new FormValidator());

        bool valid = context.Validate();

        Assert.True(valid);
        Assert.Empty(context.GetValidationMessages());
    }

    [Fact]
    public void Disposing_removes_the_messages_and_the_subscriptions()
    {
        Form form = new();
        EditContext context = new(form);
        IDisposable subscription = context.EnableUiFluentValidation(new FormValidator());
        context.Validate();

        subscription.Dispose();
        context.Validate();

        Assert.Empty(context.GetValidationMessages());
    }

    [Fact]
    public void An_async_rule_is_rejected_instead_of_being_skipped()
    {
        Form form = new();
        EditContext context = new(form);
        using IDisposable subscription = context.EnableUiFluentValidation(new AsyncValidator());

        // FluentValidation non esegue le regole asincrone nella validazione sincrona: il form non si valida in silenzio
        Assert.Throws<AsyncValidatorInvokedSynchronouslyException>(() => context.Validate());
    }

    [Fact]
    public void Null_arguments_are_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => ((IServiceCollection)null!).AddAngeloUiFluentValidation());
        Assert.Throws<ArgumentNullException>(() => new EditContext(new Form()).EnableUiFluentValidation<Form>(null!));
        Assert.Throws<ArgumentNullException>(() => ((EditContext)null!).EnableUiFluentValidation(new FormValidator()));
    }

    private static string ValidateEmailMessage()
    {
        Form form = new();
        EditContext context = new(form);
        using IDisposable subscription = context.EnableUiFluentValidation(new FormValidator());

        context.NotifyFieldChanged(new FieldIdentifier(form, nameof(Form.Email)));

        return context.GetValidationMessages(new FieldIdentifier(form, nameof(Form.Email))).Single();
    }

    private sealed class Form
    {
        [Display(Name = "Indirizzo email")]
        public string? Email { get; set; }

        public string? Nome { get; set; }

        [Display(ResourceType = typeof(TestNames), Name = nameof(TestNames.CognomeNome))]
        public string? Cognome { get; set; }

        public Address Indirizzo { get; set; } = new();
    }

    private sealed class Address
    {
        [Display(Name = "Via")]
        public string? Via { get; set; }
    }

    private sealed class FormValidator : AbstractValidator<Form>
    {
        public FormValidator()
        {
            RuleFor(form => form.Email).NotEmpty();
            RuleFor(form => form.Nome).NotEmpty();
            RuleFor(form => form.Cognome).NotEmpty();
            RuleFor(form => form.Indirizzo.Via).NotEmpty();
        }
    }

    private sealed class AsyncValidator : AbstractValidator<Form>
    {
        public AsyncValidator()
        {
            RuleFor(form => form.Email).MustAsync(async (_, _) => true);
        }
    }

    // Il tipo di risorsa: DataAnnotations legge il nome da una proprietà statica con la chiave indicata
    private static class TestNames
    {
        public static string CognomeNome => "Cognome di prova";
    }
}
