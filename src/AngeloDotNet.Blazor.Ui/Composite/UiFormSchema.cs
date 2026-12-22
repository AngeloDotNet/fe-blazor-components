using System.Linq.Expressions;
using System.Reflection;
using AngeloDotNet.Blazor.Ui.Forms;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Rendering;

namespace AngeloDotNet.Blazor.Ui.Composite;

/// <summary>
/// Schema dei campi di un form su <typeparamref name="TModel"/>, nell'ordine in cui compaiono.
/// Ogni campo è indicato con un'espressione su una proprietà scrivibile, anche annidata (<c>m =&gt; m.Indirizzo.Via</c>),
/// il cui tipo coincide con quello del campo. Si costruisce una volta e si riusa.
/// </summary>
/// <typeparam name="TModel">Tipo del modello del form.</typeparam>
public sealed class UiFormSchema<TModel>
    where TModel : class
{
    private readonly List<Action<RenderTreeBuilder, UiFormFieldsContext<TModel>>> _fields = [];

    internal IReadOnlyList<Action<RenderTreeBuilder, UiFormFieldsContext<TModel>>> Fields => _fields;

    /// <summary>Campo di testo su una riga.</summary>
    public UiFormSchema<TModel> Text(Expression<Func<TModel, string?>> field, string label,
        UiInputTextType inputType = UiInputTextType.Text, string? placeholder = null, int? maxLength = null,
        UiInputUpdate updateOn = UiInputUpdate.Change, UiFieldSettings? settings = null) =>
        Input<UiInputText, string?>(field, label, settings, (builder, _) =>
        {
            builder.AddComponentParameter(20, nameof(UiInputText.InputType), inputType);
            builder.AddComponentParameter(21, nameof(UiInputText.Placeholder), placeholder);
            builder.AddComponentParameter(22, nameof(UiInputText.MaxLength), maxLength);
            builder.AddComponentParameter(23, nameof(UiInputText.UpdateOn), updateOn);
        });

    /// <summary>Campo di testo su più righe.</summary>
    public UiFormSchema<TModel> TextArea(Expression<Func<TModel, string?>> field, string label, int rows = 3,
        string? placeholder = null, int? maxLength = null, UiInputUpdate updateOn = UiInputUpdate.Change,
        UiFieldSettings? settings = null) =>
        Input<UiTextarea, string?>(field, label, settings, (builder, _) =>
        {
            builder.AddComponentParameter(20, nameof(UiTextarea.Rows), rows);
            builder.AddComponentParameter(21, nameof(UiTextarea.Placeholder), placeholder);
            builder.AddComponentParameter(22, nameof(UiTextarea.MaxLength), maxLength);
            builder.AddComponentParameter(23, nameof(UiTextarea.UpdateOn), updateOn);
        });

    /// <summary>Campo della password.</summary>
    public UiFormSchema<TModel> Password(Expression<Func<TModel, string?>> field, string label, bool showStrength = false,
        string? placeholder = null, UiInputUpdate updateOn = UiInputUpdate.Change, UiFieldSettings? settings = null) =>
        Input<UiPassword, string?>(field, label, settings, (builder, _) =>
        {
            builder.AddComponentParameter(20, nameof(UiPassword.ShowStrength), showStrength);
            builder.AddComponentParameter(21, nameof(UiPassword.Placeholder), placeholder);
            builder.AddComponentParameter(22, nameof(UiPassword.UpdateOn), updateOn);
        });

    /// <summary>Campo numerico non annullabile.</summary>
    public UiFormSchema<TModel> Number<TValue>(Expression<Func<TModel, TValue>> field, string label, TValue? min = null,
        TValue? max = null, string? placeholder = null, UiInputUpdate updateOn = UiInputUpdate.Change,
        UiFieldSettings? settings = null)
        where TValue : struct =>
        Input<UiInputNumber<TValue>, TValue>(field, label, settings, (builder, _) =>
        {
            builder.AddComponentParameter(20, nameof(UiInputNumber<TValue>.Placeholder), placeholder);
            builder.AddComponentParameter(21, nameof(UiInputNumber<TValue>.UpdateOn), updateOn);
            if (min is { } minimum)
            {
                builder.AddComponentParameter(22, nameof(UiInputNumber<TValue>.Min), minimum);
            }

            if (max is { } maximum)
            {
                builder.AddComponentParameter(23, nameof(UiInputNumber<TValue>.Max), maximum);
            }
        });

    /// <summary>Campo numerico annullabile.</summary>
    public UiFormSchema<TModel> Number<TValue>(Expression<Func<TModel, TValue?>> field, string label, TValue? min = null,
        TValue? max = null, string? placeholder = null, UiInputUpdate updateOn = UiInputUpdate.Change,
        UiFieldSettings? settings = null)
        where TValue : struct =>
        Input<UiInputNumber<TValue?>, TValue?>(field, label, settings, (builder, _) =>
        {
            builder.AddComponentParameter(20, nameof(UiInputNumber<TValue?>.Placeholder), placeholder);
            builder.AddComponentParameter(21, nameof(UiInputNumber<TValue?>.UpdateOn), updateOn);
            if (min is not null)
            {
                builder.AddComponentParameter(22, nameof(UiInputNumber<TValue?>.Min), min);
            }

            if (max is not null)
            {
                builder.AddComponentParameter(23, nameof(UiInputNumber<TValue?>.Max), max);
            }
        });

    /// <summary>Casella di spunta.</summary>
    public UiFormSchema<TModel> Checkbox(Expression<Func<TModel, bool>> field, string label, UiFieldSettings? settings = null) =>
        Input<UiCheckbox, bool>(field, label, settings);

    /// <summary>Interruttore.</summary>
    public UiFormSchema<TModel> Toggle(Expression<Func<TModel, bool>> field, string label, UiFieldSettings? settings = null) =>
        Input<UiToggleSwitch, bool>(field, label, settings);

    /// <summary>Menu a discesa.</summary>
    public UiFormSchema<TModel> Select<TValue>(Expression<Func<TModel, TValue>> field, string label,
        IReadOnlyList<UiOption<TValue>> choices, string? placeholder = null, UiFieldSettings? settings = null) =>
        Input<UiSelect<TValue>, TValue>(field, label, settings, (builder, _) =>
        {
            builder.AddComponentParameter(20, nameof(UiSelect<TValue>.Options), choices);
            builder.AddComponentParameter(21, nameof(UiSelect<TValue>.Placeholder), placeholder);
        });

    /// <summary>Gruppo di opzioni con una sola scelta.</summary>
    public UiFormSchema<TModel> Radio<TValue>(Expression<Func<TModel, TValue>> field, string label,
        IReadOnlyList<UiOption<TValue>> choices, UiFieldSettings? settings = null) =>
        Input<UiRadioGroup<TValue>, TValue>(field, label, settings, (builder, _) =>
            builder.AddComponentParameter(20, nameof(UiRadioGroup<TValue>.Options), choices));

    /// <summary>Selezione multipla.</summary>
    public UiFormSchema<TModel> MultiSelect<TValue>(Expression<Func<TModel, IReadOnlyList<TValue>>> field, string label,
        IReadOnlyList<UiOption<TValue>> choices, int visibleRows = 4, UiFieldSettings? settings = null) =>
        Input<UiMultiSelect<TValue>, IReadOnlyList<TValue>>(field, label, settings, (builder, _) =>
        {
            builder.AddComponentParameter(20, nameof(UiMultiSelect<TValue>.Options), choices);
            builder.AddComponentParameter(21, nameof(UiMultiSelect<TValue>.VisibleRows), visibleRows);
        });

    /// <summary>Data.</summary>
    public UiFormSchema<TModel> Date(Expression<Func<TModel, DateOnly?>> field, string label, string? placeholder = null,
        UiFieldSettings? settings = null) =>
        Input<UiDatePicker, DateOnly?>(field, label, settings, (builder, _) =>
            builder.AddComponentParameter(20, nameof(UiDatePicker.Placeholder), placeholder));

    /// <summary>Intervallo di date.</summary>
    public UiFormSchema<TModel> DateRange(Expression<Func<TModel, UiDateRange?>> field, string label,
        UiFieldSettings? settings = null) =>
        Input<UiDateRangePicker, UiDateRange?>(field, label, settings);

    /// <summary>Più date singole.</summary>
    public UiFormSchema<TModel> MultiDate(Expression<Func<TModel, IReadOnlyList<DateOnly>>> field, string label,
        string? placeholder = null, UiFieldSettings? settings = null) =>
        Input<UiMultiDatePicker, IReadOnlyList<DateOnly>>(field, label, settings, (builder, _) =>
            builder.AddComponentParameter(20, nameof(UiMultiDatePicker.Placeholder), placeholder));

    /// <summary>Ora.</summary>
    public UiFormSchema<TModel> Time(Expression<Func<TModel, TimeOnly?>> field, string label, UiFieldSettings? settings = null) =>
        Input<UiTimePicker, TimeOnly?>(field, label, settings);

    /// <summary>Testo con maschera.</summary>
    public UiFormSchema<TModel> Masked(Expression<Func<TModel, string?>> field, string label, string mask,
        UiFieldSettings? settings = null) =>
        Input<UiMaskedInput, string?>(field, label, settings, (builder, _) =>
            builder.AddComponentParameter(20, nameof(UiMaskedInput.Mask), mask));

    /// <summary>Cursore numerico.</summary>
    public UiFormSchema<TModel> Slider(Expression<Func<TModel, double>> field, string label, double min = 0, double max = 100,
        double step = 1, UiFieldSettings? settings = null) =>
        Input<UiSlider, double>(field, label, settings, (builder, _) =>
        {
            builder.AddComponentParameter(20, nameof(UiSlider.Min), min);
            builder.AddComponentParameter(21, nameof(UiSlider.Max), max);
            builder.AddComponentParameter(22, nameof(UiSlider.Step), step);
        });

    /// <summary>Selettore di colore, nel formato <c>#rrggbb</c>.</summary>
    public UiFormSchema<TModel> Color(Expression<Func<TModel, string?>> field, string label, UiFieldSettings? settings = null) =>
        Input<UiColorPicker, string?>(field, label, settings);

    /// <summary>
    /// Ricerca con elenco di voci. <paramref name="initialOption"/> dà il testo del valore già presente nel modello.
    /// </summary>
    public UiFormSchema<TModel> Autocomplete<TValue>(Expression<Func<TModel, TValue>> field, string label,
        Func<string, CancellationToken, Task<IReadOnlyList<UiOption<TValue>>>> search, string? placeholder = null,
        bool requireSelection = true, Func<TModel, UiOption<TValue>?>? initialOption = null, UiFieldSettings? settings = null) =>
        Input<UiAutocomplete<TValue>, TValue>(field, label, settings, (builder, model) =>
        {
            builder.AddComponentParameter(20, nameof(UiAutocomplete<TValue>.Search), search);
            builder.AddComponentParameter(21, nameof(UiAutocomplete<TValue>.Placeholder), placeholder);
            builder.AddComponentParameter(22, nameof(UiAutocomplete<TValue>.RequireSelection), requireSelection);
            builder.AddComponentParameter(23, nameof(UiAutocomplete<TValue>.InitialOption), initialOption?.Invoke(model));
        });

    /// <summary>
    /// Scelta di file. La proprietà riceve i file accettati dai limiti del campo; la libreria non li legge né li carica.
    /// I limiti sono un aiuto per l'utente: tipo, dimensione e contenuto vanno controllati di nuovo dove si ricevono i file.
    /// </summary>
    public UiFormSchema<TModel> File(Expression<Func<TModel, IReadOnlyList<IBrowserFile>>> field, string label,
        string? accept = null, int maxFiles = 1, long maxFileSize = 5 * 1024 * 1024, UiFieldSettings? settings = null)
    {
        Accessor<IReadOnlyList<IBrowserFile>> accessor = Accessor<IReadOnlyList<IBrowserFile>>.Create(field);
        UiFieldSettings common = settings ?? new UiFieldSettings();

        _fields.Add((builder, context) =>
        {
            TModel model = context.Model;

            builder.OpenComponent<UiFileUpload>(0);
            builder.AddComponentParameter(1, nameof(UiFileUpload.Label), label);
            builder.AddComponentParameter(2, nameof(UiFileUpload.Hint), common.Hint);
            builder.AddComponentParameter(3, nameof(UiFileUpload.Required), common.Required);
            builder.AddComponentParameter(4, nameof(UiFileUpload.Disabled), common.Disabled || common.ReadOnly);
            builder.AddComponentParameter(5, nameof(UiFileUpload.Class), common.Class);
            builder.AddComponentParameter(6, nameof(UiFileUpload.Accept), accept);
            builder.AddComponentParameter(7, nameof(UiFileUpload.MaxFiles), maxFiles);
            builder.AddComponentParameter(8, nameof(UiFileUpload.MaxFileSize), maxFileSize);
            builder.AddComponentParameter(9, nameof(UiFileUpload.Error), context.Error(accessor.Identifier(model)));
            builder.AddComponentParameter(10, nameof(UiFileUpload.FilesChanged),
                EventCallback.Factory.Create<IReadOnlyList<IBrowserFile>>(context.Receiver, files =>
                {
                    accessor.Set(model, files);
                    context.NotifyFieldChanged(accessor.Identifier(model));
                }));
            builder.CloseComponent();
        });

        return this;
    }

    // Parte comune dei campi basati su InputBase: etichetta, impostazioni e associazione a due vie
    private UiFormSchema<TModel> Input<TComponent, TValue>(Expression<Func<TModel, TValue>> field, string label,
        UiFieldSettings? settings, Action<RenderTreeBuilder, TModel>? configure = null)
        where TComponent : UiInputBase<TValue>
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        Accessor<TValue> accessor = Accessor<TValue>.Create(field);
        UiFieldSettings common = settings ?? new UiFieldSettings();

        _fields.Add((builder, context) =>
        {
            TModel model = context.Model;

            builder.OpenComponent<TComponent>(0);
            builder.AddComponentParameter(1, nameof(UiInputBase<TValue>.Label), label);
            builder.AddComponentParameter(2, nameof(UiInputBase<TValue>.Hint), common.Hint);
            builder.AddComponentParameter(3, nameof(UiInputBase<TValue>.Required), common.Required);
            builder.AddComponentParameter(4, nameof(UiInputBase<TValue>.Disabled), common.Disabled);
            builder.AddComponentParameter(5, nameof(UiInputBase<TValue>.ReadOnly), common.ReadOnly);
            builder.AddComponentParameter(6, nameof(UiInputBase<TValue>.Size), common.Size);
            if (common.Class is not null)
            {
                builder.AddAttribute(7, "class", common.Class);
            }

            builder.AddComponentParameter(8, nameof(UiInputBase<TValue>.Value), accessor.Get(model));
            builder.AddComponentParameter(9, nameof(UiInputBase<TValue>.ValueChanged),
                EventCallback.Factory.Create<TValue>(context.Receiver, value => accessor.Set(model, value)));
            builder.AddComponentParameter(10, nameof(UiInputBase<TValue>.ValueExpression), accessor.ValueExpression(model));
            configure?.Invoke(builder, model);
            builder.CloseComponent();
        });

        return this;
    }

    // Lettura, scrittura e identificazione della proprietà indicata dall'espressione
    private sealed class Accessor<TValue>
    {
        private readonly Func<TModel, TValue> _get;
        private readonly Action<TModel, TValue> _set;
        private readonly MemberExpression _member;
        private readonly ParameterExpression _model;

        private Accessor(Expression<Func<TModel, TValue>> field, MemberExpression member)
        {
            _member = member;
            _model = field.Parameters[0];
            _get = field.Compile();

            ParameterExpression value = Expression.Parameter(typeof(TValue), "value");
            _set = Expression.Lambda<Action<TModel, TValue>>(Expression.Assign(member, value), _model, value).Compile();
        }

        internal static Accessor<TValue> Create(Expression<Func<TModel, TValue>> field)
        {
            ArgumentNullException.ThrowIfNull(field);

            if (field.Body is not MemberExpression { Member: PropertyInfo { SetMethod.IsPublic: true } } member
                || !IsRootedIn(member, field.Parameters[0]))
            {
                throw new ArgumentException(
                    $"Il campo '{field}' deve indicare una proprietà scrivibile del modello, dello stesso tipo del campo.",
                    nameof(field));
            }

            return new Accessor<TValue>(field, member);
        }

        internal TValue Get(TModel model) => _get(model);

        internal void Set(TModel model, TValue value) => _set(model, value);

        // La stessa forma di () => modello.Proprietà, da cui InputBase ricava il campo dell'EditContext
        internal Expression<Func<TValue>> ValueExpression(TModel model) =>
            Expression.Lambda<Func<TValue>>(new Replace(_model, Expression.Constant(model, typeof(TModel))).Visit(_member));

        internal FieldIdentifier Identifier(TModel model) => FieldIdentifier.Create(ValueExpression(model));

        private static bool IsRootedIn(MemberExpression member, ParameterExpression root)
        {
            Expression? current = member;
            while (current is MemberExpression access)
            {
                current = access.Expression;
            }

            return current == root;
        }

        private sealed class Replace(ParameterExpression from, Expression to) : ExpressionVisitor
        {
            protected override Expression VisitParameter(ParameterExpression node) => node == from ? to : node;
        }
    }
}
