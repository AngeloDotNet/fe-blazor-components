using System.ComponentModel.DataAnnotations;
using AngeloDotNet.Blazor.Ui.Composite;
using AngeloDotNet.Blazor.Ui.Forms;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Composite;

public sealed class UiFormFieldsTests : ComponentTestContext
{
    private const string Hostile = "\"><img src=x onerror=alert(1)><script>alert(2)</script>";

    private static readonly UiOption<string>[] Cities = [new("to", "Torino"), new("mi", "Milano")];

    [Fact]
    public void Every_field_type_is_rendered_in_schema_order()
    {
        UiFormSchema<Order> schema = new UiFormSchema<Order>()
            .Text(m => m.Name, "Nome")
            .TextArea(m => m.Notes, "Note")
            .Password(m => m.Secret, "Password")
            .Number(m => m.Quantity, "Quantità")
            .Number(m => m.Discount, "Sconto")
            .Checkbox(m => m.Accepted, "Accetto")
            .Toggle(m => m.Urgent, "Urgente")
            .Select(m => m.City, "Città", Cities)
            .Radio(m => m.Shipping, "Spedizione", Cities)
            .MultiSelect(m => m.Tags, "Etichette", Cities)
            .Date(m => m.Day, "Giorno")
            .DateRange(m => m.Period, "Periodo")
            .MultiDate(m => m.Days, "Giorni")
            .Time(m => m.Hour, "Ora")
            .Masked(m => m.Code, "Codice", "000-000")
            .Slider(m => m.Level, "Livello")
            .Color(m => m.Color, "Colore")
            .Autocomplete(m => m.Customer, "Cliente", Search)
            .File(m => m.Files, "Allegati");

        IRenderedComponent<IComponent> cut = RenderFields(new Order(), schema);

        Assert.Equal(19, cut.FindAll(".ui-form-fields__item").Count);
        Type[] expected =
        [
            typeof(UiInputText), typeof(UiTextarea), typeof(UiPassword), typeof(UiInputNumber<int>),
            typeof(UiInputNumber<decimal?>), typeof(UiCheckbox), typeof(UiToggleSwitch), typeof(UiSelect<string>),
            typeof(UiRadioGroup<string>), typeof(UiMultiSelect<string>), typeof(UiDatePicker), typeof(UiDateRangePicker),
            typeof(UiMultiDatePicker), typeof(UiTimePicker), typeof(UiMaskedInput), typeof(UiSlider), typeof(UiColorPicker),
            typeof(UiAutocomplete<string>), typeof(UiFileUpload)
        ];
        foreach (Type type in expected)
        {
            Assert.Single(cut.FindComponents<IComponent>(), c => c.Instance.GetType() == type);
        }
    }

    [Fact]
    public void Values_are_read_from_and_written_to_the_model_also_on_nested_properties()
    {
        Order order = new() { Name = "Mela", Address = { Street = "Via Roma" } };
        IRenderedComponent<IComponent> cut = RenderFields(order, new UiFormSchema<Order>()
            .Text(m => m.Name, "Nome")
            .Text(m => m.Address.Street, "Via")
            .Checkbox(m => m.Accepted, "Accetto"));

        IReadOnlyList<AngleSharp.Dom.IElement> inputs = cut.FindAll("input");
        Assert.Equal("Mela", inputs[0].GetAttribute("value"));
        Assert.Equal("Via Roma", inputs[1].GetAttribute("value"));

        cut.FindAll("input")[1].Change("Via Po");
        cut.Find("input[type=checkbox]").Change(true);

        Assert.Equal("Via Po", order.Address.Street);
        Assert.True(order.Accepted);
    }

    [Fact]
    public void Validation_messages_appear_after_submit_also_for_files()
    {
        Order order = new();
        EditContext context = new(order);
        ValidationMessageStore messages = new(context);
        context.OnValidationRequested += (_, _) => messages.Add(context.Field(nameof(Order.Files)), "Allega un documento");

        IRenderedComponent<IComponent> cut = RenderFields(order, new UiFormSchema<Order>().File(m => m.Files, "Allegati"), context);
        Assert.Empty(cut.FindAll(".ui-choice__error"));

        cut.InvokeAsync(() => context.Validate());

        cut.WaitForAssertion(() => Assert.Equal("Allega un documento", cut.Find(".ui-choice__error").TextContent.Trim()));
        Assert.Equal("true", cut.Find("input[type=file]").GetAttribute("aria-invalid"));
    }

    [Fact]
    public void Chosen_files_reach_the_model_and_mark_the_field_as_modified()
    {
        Order order = new();
        EditContext context = new(order);
        IRenderedComponent<IComponent> cut = RenderFields(order, new UiFormSchema<Order>().File(m => m.Files, "Allegati"), context);

        cut.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText("x", "nota.txt"));

        cut.WaitForAssertion(() => Assert.Equal("nota.txt", Assert.Single(order.Files).Name));
        Assert.True(context.IsModified(context.Field(nameof(Order.Files))));
    }

    [Fact]
    public void Data_annotations_of_the_model_apply_inside_an_edit_form()
    {
        Order order = new();
        UiFormSchema<Order> schema = new UiFormSchema<Order>().Text(m => m.Title, "Titolo");
        IRenderedComponent<EditForm> cut = Render<EditForm>(p => p
            .Add(f => f.Model, order)
            .Add(f => f.ChildContent, _ => builder =>
            {
                builder.OpenComponent<DataAnnotationsValidator>(0);
                builder.CloseComponent();
                builder.OpenComponent<UiFormFields<Order>>(1);
                builder.AddComponentParameter(2, nameof(UiFormFields<Order>.Model), order);
                builder.AddComponentParameter(3, nameof(UiFormFields<Order>.Schema), schema);
                builder.CloseComponent();
            }));

        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.Contains("Serve un titolo", cut.Markup, StringComparison.Ordinal));
    }

    [Fact]
    public void A_new_model_rebuilds_the_fields()
    {
        UiFormSchema<Order> schema = new UiFormSchema<Order>().Text(m => m.Name, "Nome");
        IRenderedComponent<UiFormFields<Order>> cut = Render<UiFormFields<Order>>(p => p
            .Add(c => c.Model, new Order { Name = "primo" })
            .Add(c => c.Schema, schema));
        Order second = new() { Name = "secondo" };

        cut.Render(p => p.Add(c => c.Model, second));
        Assert.Equal("secondo", cut.Find("input").GetAttribute("value"));

        cut.Find("input").Change("terzo");
        Assert.Equal("terzo", second.Name);
    }

    [Fact]
    public void Expressions_that_cannot_be_written_are_rejected()
    {
        UiFormSchema<Order> schema = new();

        Assert.Throws<ArgumentException>(() => schema.Text(m => m.Name + "x", "Nome"));
        Assert.Throws<ArgumentException>(() => schema.Text(m => m.ReadOnlyName, "Nome"));
        Assert.Throws<ArgumentException>(() => schema.Text(m => "costante", "Nome"));
        // Il tipo non coincide con quello del campo: la proprietà non si potrebbe scrivere
        Assert.Throws<ArgumentException>(() => schema.Date(m => m.CreatedOn, "Creato"));
    }

    [Fact]
    public void Settings_and_hostile_labels_reach_the_field_as_text()
    {
        IRenderedComponent<IComponent> cut = RenderFields(new Order(), new UiFormSchema<Order>()
            .Checkbox(m => m.Accepted, Hostile, new UiFieldSettings { Required = true, Disabled = true, Class = "mio" }));

        Assert.True(cut.Find("input").HasAttribute("disabled"));
        Assert.True(cut.Find("input").HasAttribute("required"));
        Assert.Contains("mio", cut.Find(".ui-checkbox").ClassName, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("img, script"));
    }

    private static Task<IReadOnlyList<UiOption<string>>> Search(string text, CancellationToken token) =>
        Task.FromResult<IReadOnlyList<UiOption<string>>>(Cities);

    private IRenderedComponent<IComponent> RenderFields(Order order, UiFormSchema<Order> schema, EditContext? context = null) =>
        Render(builder =>
        {
            builder.OpenComponent<MudPopoverProvider>(0);
            builder.CloseComponent();
            builder.OpenComponent<CascadingValue<EditContext>>(1);
            builder.AddComponentParameter(2, nameof(CascadingValue<EditContext>.Value), context ?? new EditContext(order));
            builder.AddComponentParameter(3, nameof(CascadingValue<EditContext>.ChildContent), (RenderFragment)(child =>
            {
                child.OpenComponent<UiFormFields<Order>>(0);
                child.AddComponentParameter(1, nameof(UiFormFields<Order>.Model), order);
                child.AddComponentParameter(2, nameof(UiFormFields<Order>.Schema), schema);
                child.CloseComponent();
            }));
            builder.CloseComponent();
        });

    private sealed class Order
    {
        public string? Name { get; set; }

        [Required(ErrorMessage = "Serve un titolo")]
        public string? Title { get; set; }

        public Address Address { get; } = new();

        public string ReadOnlyName { get; } = string.Empty;

        public string? Notes { get; set; }

        public string? Secret { get; set; }

        public int Quantity { get; set; }

        public decimal? Discount { get; set; }

        public bool Accepted { get; set; }

        public bool Urgent { get; set; }

        public string City { get; set; } = "to";

        public string Shipping { get; set; } = "to";

        public IReadOnlyList<string> Tags { get; set; } = [];

        public DateOnly? Day { get; set; }

        public DateOnly CreatedOn { get; set; }

        public UiDateRange? Period { get; set; }

        public IReadOnlyList<DateOnly> Days { get; set; } = [];

        public TimeOnly? Hour { get; set; }

        public string? Code { get; set; }

        public double Level { get; set; }

        public string? Color { get; set; }

        public string Customer { get; set; } = "to";

        public IReadOnlyList<IBrowserFile> Files { get; set; } = [];
    }

    private sealed class Address
    {
        public string? Street { get; set; }
    }
}
