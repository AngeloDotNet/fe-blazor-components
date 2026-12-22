using System.ComponentModel.DataAnnotations;
using FluentValidation;
using Gallery.Client.Localization;

namespace Gallery.Client.Models;

/// <summary>
/// Dati del form di registrazione della galleria. I nomi dei campi nei messaggi vengono dalle risorse per lingua.
/// </summary>
public sealed class Registration
{
    /// <summary>Indirizzo email.</summary>
    [Display(ResourceType = typeof(FieldNames), Name = nameof(FieldNames.Email))]
    public string? Email { get; set; }

    /// <summary>Nome della persona.</summary>
    [Display(ResourceType = typeof(FieldNames), Name = nameof(FieldNames.Name))]
    public string? Name { get; set; }
}

/// <summary>
/// Regole del form di registrazione.
/// </summary>
public sealed class RegistrationValidator : AbstractValidator<Registration>
{
    /// <summary>
    /// Imposta le regole di email e nome.
    /// </summary>
    public RegistrationValidator()
    {
        RuleFor(registration => registration.Email).NotEmpty().EmailAddress();
        RuleFor(registration => registration.Name).NotEmpty().MaximumLength(40);
    }
}
