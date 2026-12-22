using System.ComponentModel.DataAnnotations;
using AngeloDotNet.Blazor.Ui.Forms;
using FluentValidation;
using Gallery.Client.Localization;
using Microsoft.AspNetCore.Components.Forms;

namespace Gallery.Client.Models;

/// <summary>
/// Modello del form generato dallo schema, con un campo per ogni tipo.
/// </summary>
public sealed class FormSample
{
    /// <summary>Testo.</summary>
    [Display(ResourceType = typeof(FieldNames), Name = nameof(FieldNames.Name))]
    public string? Name { get; set; }

    /// <summary>Testo su più righe.</summary>
    public string? Notes { get; set; }

    /// <summary>Password.</summary>
    public string? Password { get; set; }

    /// <summary>Numero intero.</summary>
    public int Quantity { get; set; } = 1;

    /// <summary>Numero decimale facoltativo.</summary>
    public decimal? Discount { get; set; }

    /// <summary>Casella di spunta.</summary>
    public bool Accepted { get; set; }

    /// <summary>Interruttore.</summary>
    public bool Urgent { get; set; }

    /// <summary>Menu a discesa.</summary>
    public string City { get; set; } = "to";

    /// <summary>Scelta singola.</summary>
    public string Shipping { get; set; } = "std";

    /// <summary>Scelta multipla.</summary>
    public IReadOnlyList<string> Tags { get; set; } = [];

    /// <summary>Data.</summary>
    public DateOnly? Day { get; set; }

    /// <summary>Intervallo di date.</summary>
    public UiDateRange? Period { get; set; }

    /// <summary>Più date.</summary>
    public IReadOnlyList<DateOnly> Days { get; set; } = [];

    /// <summary>Ora.</summary>
    public TimeOnly? Hour { get; set; }

    /// <summary>Testo con maschera.</summary>
    public string? Code { get; set; }

    /// <summary>Cursore.</summary>
    public double Level { get; set; } = 30;

    /// <summary>Colore.</summary>
    public string? Color { get; set; } = "#336699";

    /// <summary>Voce cercata.</summary>
    public string? Customer { get; set; }

    /// <summary>File scelti.</summary>
    public IReadOnlyList<IBrowserFile> Files { get; set; } = [];
}

/// <summary>
/// Regole del form generato.
/// </summary>
public sealed class FormSampleValidator : AbstractValidator<FormSample>
{
    /// <summary>
    /// Il nome è obbligatorio.
    /// </summary>
    public FormSampleValidator() => RuleFor(sample => sample.Name).NotEmpty();
}
