using AngeloDotNet.Blazor.Ui.Data;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.JSInterop;
using Xunit;

namespace AngeloDotNet.Blazor.Ui.Tests.Data;

/// <summary>
/// Test di <see cref="UiTable{TItem}"/>: righe, filtro, ordinamento, paginazione, selezione, dati dal server e annullamento.
/// </summary>
public sealed class UiTableTests : ComponentTestContext
{
    private const string Hostile = "<img src=x onerror=alert(1)>";

    [Fact]
    public void Rows_are_shown_under_their_headers()
    {
        IRenderedComponent<UiTable<Person>> cut = RenderTable(People(("Anna", 30), ("Luca", 25)));

        Assert.Equal(["Nome", "Età"], cut.FindAll("thead th").Select(header => header.TextContent.Trim()));
        Assert.Equal(2, cut.FindAll("tbody tr").Count);
    }

    [Fact]
    public void The_filter_keeps_the_matching_rows_after_the_delay()
    {
        IRenderedComponent<UiTable<Person>> cut = RenderTable(People(("Anna", 30), ("Luca", 25)));

        cut.Find("input[type=search]").TriggerEvent("oninput", new ChangeEventArgs { Value = "ann" });

        cut.WaitForAssertion(() => Assert.Single(cut.FindAll("tbody tr")));
        Assert.Contains("Anna", cut.Find("tbody tr").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void Sorting_orders_the_rows_and_leaves_the_source_unchanged()
    {
        List<Person> source = [.. People(("Bruno", 40), ("Anna", 30), ("Carla", 25))];
        IRenderedComponent<UiTable<Person>> cut = RenderTable(source);

        SortButton(cut, "Nome").Click();
        Assert.Equal("Anna", FirstCell(cut));

        SortButton(cut, "Nome").Click();
        Assert.Equal("Carla", FirstCell(cut));

        Assert.Equal(["Bruno", "Anna", "Carla"], source.Select(person => person.Name));
    }

    [Fact]
    public void Paging_shows_ten_rows_and_the_next_page_the_rest()
    {
        IRenderedComponent<UiTable<Person>> cut = RenderTable(People(Enumerable.Range(1, 12).Select(i => ($"Persona {i:00}", i)).ToArray()));

        Assert.Equal(10, cut.FindAll("tbody tr").Count);

        NextButton(cut).Click();

        Assert.Equal(2, cut.FindAll("tbody tr").Count);
    }

    [Fact]
    public void Single_selection_reports_the_clicked_row()
    {
        IReadOnlyList<Person>? selected = null;
        IRenderedComponent<UiTable<Person>> cut = RenderTable(
            People(("Anna", 30), ("Luca", 25)),
            mode: UiSelectionMode.One,
            onSelection: items => selected = items);

        cut.FindAll("tbody tr")[1].Click();

        Assert.NotNull(selected);
        Assert.Equal(["Luca"], selected.Select(person => person.Name));
    }

    [Fact]
    public void Multiple_selection_checks_the_rows_and_the_whole_page()
    {
        IReadOnlyList<Person>? selected = null;
        IRenderedComponent<UiTable<Person>> cut = RenderTable(
            People(("Anna", 30), ("Luca", 25)),
            mode: UiSelectionMode.Multiple,
            onSelection: items => selected = items);

        // La prima casella è quella della pagina
        cut.FindAll("input[type=checkbox]")[0].TriggerEvent("onchange", new ChangeEventArgs { Value = true });

        Assert.NotNull(selected);
        Assert.Equal(2, selected.Count);
    }

    [Fact]
    public void Without_rows_the_empty_message_is_shown()
    {
        IRenderedComponent<UiTable<Person>> cut = RenderTable([]);

        Assert.Contains("Nessuna riga", cut.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void A_sortable_column_without_a_value_is_rejected_for_local_rows()
    {
        RenderFragment columns = builder => AddColumn(builder, 0, "Nome", value: null, sortable: true);

        Assert.Throws<InvalidOperationException>(() => RenderTable(People(("Anna", 30)), columns: columns));
    }

    [Fact]
    public void A_column_outside_a_table_is_rejected() => Assert.Throws<InvalidOperationException>(() => Render<UiTableColumn<Person>>(parameters =>
                                                               {
                                                                   parameters.Add(column => column.Header, "Nome");
                                                               }));

    [Fact]
    public void Server_data_receives_the_page_sort_and_filter()
    {
        List<UiTableRequest> requests = [];
        IRenderedComponent<UiTable<Person>> cut = RenderTable(
            serverData: (request, _) =>
            {
                requests.Add(request);
                return Task.FromResult(new UiPage<Person>(People(("Anna", 30)), 1, request.PageNumber, request.PageSize));
            });

        Assert.Equal(new UiTableRequest(1, 10, null, UiSortDirection.None, null), requests[0]);

        SortButton(cut, "Nome").Click();

        Assert.Equal("Nome", requests[^1].SortBy);
        Assert.Equal(UiSortDirection.Ascending, requests[^1].SortDirection);
    }

    [Fact]
    public void The_total_from_the_server_drives_the_paginator()
    {
        IRenderedComponent<UiTable<Person>> cut = RenderTable(
            serverData: (request, _) => Task.FromResult(new UiPage<Person>(People(("Anna", 30)), 25, request.PageNumber, request.PageSize)));

        Assert.Contains("Pagina 1 di 3", cut.Find(".ui-paginator__info").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void A_superseded_server_request_is_cancelled()
    {
        CancellationToken firstToken = default;
        int calls = 0;
        IRenderedComponent<UiTable<Person>> cut = RenderTable(
            serverData: async (request, token) =>
            {
                calls++;
                if (calls == 2)
                {
                    // La seconda richiesta resta in attesa finché non viene annullata dalla terza
                    firstToken = token;
                    TaskCompletionSource cancelled = new();
                    using CancellationTokenRegistration registration = token.Register(() => cancelled.TrySetCanceled(token));
                    await cancelled.Task;
                }

                return new UiPage<Person>(People(("Anna", 30)), 25, request.PageNumber, request.PageSize);
            });

        // Il paginatore è disabilitato durante il caricamento: la terza richiesta parte dall'ordinamento, che resta attivo
        cut.InvokeAsync(() => SortButton(cut, "Nome").Click());
        cut.InvokeAsync(() => SortButton(cut, "Nome").Click());

        cut.WaitForAssertion(() => Assert.True(firstToken.IsCancellationRequested));
    }

    [Fact]
    public void Cell_template_renders_the_cell()
    {
        RenderFragment columns = builder =>
        {
            builder.OpenComponent<UiTableColumn<Person>>(0);
            builder.AddComponentParameter(1, nameof(UiTableColumn<Person>.Header), "Nome");
            builder.AddComponentParameter(2, nameof(UiTableColumn<Person>.Template), (RenderFragment<Person>)(person => cellBuilder =>
            {
                cellBuilder.OpenElement(0, "strong");
                cellBuilder.AddContent(1, person.Name);
                cellBuilder.CloseElement();
            }));
            builder.CloseComponent();
        };

        IRenderedComponent<UiTable<Person>> cut = RenderTable(People(("Anna", 30)), columns: columns);

        Assert.Single(cut.FindAll("tbody strong"));
    }

    [Fact]
    public void Hostile_cell_text_is_shown_as_text()
    {
        IRenderedComponent<UiTable<Person>> cut = RenderTable(People((Hostile, 30)));

        Assert.Contains(Hostile, cut.Find("tbody td").TextContent, StringComparison.Ordinal);
        Assert.Empty(cut.FindAll("tbody img"));
    }

    [Fact]
    public void Export_downloads_the_rows_as_csv_with_the_file_name_and_type()
    {
        BunitJSModuleInterop module = JSInterop.SetupModule(UiDownloader.ModulePath);
        module.SetupVoid("save", _ => true);
        IRenderedComponent<UiTable<Person>> cut = RenderExportable(People(("Anna", 30), ("Luca", 25)));

        ExportButton(cut).Click();

        cut.WaitForAssertion(() => Assert.Contains(JSInterop.Invocations, invocation => invocation.Identifier == "save"));
        JSRuntimeInvocation save = JSInterop.Invocations.Single(invocation => invocation.Identifier == "save");
        Assert.Equal("export.csv", save.Arguments[0]);
        Assert.Equal("text/csv;charset=utf-8", save.Arguments[2]);
    }

    [Fact]
    public void Without_exportable_there_is_no_export_button()
    {
        IRenderedComponent<UiTable<Person>> cut = RenderExportable(People(("Anna", 30)), exportable: false);

        Assert.DoesNotContain("Esporta CSV", cut.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void Server_data_without_server_export_has_no_export_button()
    {
        IRenderedComponent<UiTable<Person>> cut = RenderExportable(
            serverData: (request, _) => Task.FromResult(new UiPage<Person>(People(("Anna", 30)), 1, request.PageNumber, request.PageSize)));

        Assert.DoesNotContain("Esporta CSV", cut.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void Server_export_asks_for_every_row_and_downloads_them()
    {
        BunitJSModuleInterop module = JSInterop.SetupModule(UiDownloader.ModulePath);
        module.SetupVoid("save", _ => true);
        UiTableRequest? exportRequest = null;
        IRenderedComponent<UiTable<Person>> cut = RenderExportable(
            serverData: (request, _) => Task.FromResult(new UiPage<Person>(People(("Anna", 30)), 1, request.PageNumber, request.PageSize)),
            serverExport: (request, _) =>
            {
                exportRequest = request;
                return Task.FromResult<IReadOnlyList<Person>>(People(("Anna", 30), ("Luca", 25)));
            });

        ExportButton(cut).Click();

        cut.WaitForAssertion(() => Assert.Contains(JSInterop.Invocations, invocation => invocation.Identifier == "save"));
        Assert.NotNull(exportRequest);
        Assert.Equal(1, exportRequest.PageNumber);
        Assert.Equal(int.MaxValue, exportRequest.PageSize);
    }

    private static IElement ExportButton(IRenderedComponent<UiTable<Person>> cut) =>
        cut.FindAll("button").Single(button => button.TextContent.Trim() == "Esporta CSV");

    private IRenderedComponent<UiTable<Person>> RenderExportable(
        IEnumerable<Person>? items = null,
        Func<UiTableRequest, CancellationToken, Task<UiPage<Person>>>? serverData = null,
        Func<UiTableRequest, CancellationToken, Task<IReadOnlyList<Person>>>? serverExport = null,
        bool exportable = true) =>
        Render<UiTable<Person>>(parameters =>
        {
            parameters.Add(table => table.Items, items);
            parameters.Add(table => table.ServerData, serverData);
            parameters.Add(table => table.ServerExport, serverExport);
            parameters.Add(table => table.Exportable, exportable);
            parameters.Add(table => table.ChildContent, DefaultColumns());
        });

    private static Person[] People(params (string Name, int Age)[] people) =>
        people.Select(person => new Person(person.Name, person.Age)).ToArray();

    private static IElement SortButton(IRenderedComponent<UiTable<Person>> cut, string header) =>
        cut.FindAll("button.ui-table__sort").Single(button => button.TextContent.Trim() == header);

    private static IElement NextButton(IRenderedComponent<UiTable<Person>> cut) =>
        cut.FindAll("nav.ui-paginator button")[2];

    private static string FirstCell(IRenderedComponent<UiTable<Person>> cut) =>
        cut.FindAll("tbody tr")[0].QuerySelectorAll("td")[0].TextContent.Trim();

    private IRenderedComponent<UiTable<Person>> RenderTable(
        IEnumerable<Person>? items = null,
        RenderFragment? columns = null,
        UiSelectionMode mode = UiSelectionMode.None,
        Action<IReadOnlyList<Person>>? onSelection = null,
        Func<UiTableRequest, CancellationToken, Task<UiPage<Person>>>? serverData = null) =>
        Render<UiTable<Person>>(parameters =>
        {
            parameters.Add(table => table.Items, items);
            parameters.Add(table => table.SelectionMode, mode);
            parameters.Add(table => table.ServerData, serverData);
            parameters.Add(table => table.ChildContent, columns ?? DefaultColumns());
            if (onSelection is not null)
            {
                parameters.Add(table => table.SelectedItemsChanged, EventCallback.Factory.Create<IReadOnlyList<Person>>(this, onSelection));
            }
        });

    private static RenderFragment DefaultColumns() => builder =>
    {
        AddColumn(builder, 0, "Nome", person => person.Name, sortable: true);
        AddColumn(builder, 5, "Età", person => person.Age, sortable: true);
    };

    private static void AddColumn(RenderTreeBuilder builder, int sequence, string header, Func<Person, object?>? value, bool sortable = false)
    {
        builder.OpenComponent<UiTableColumn<Person>>(sequence);
        builder.AddComponentParameter(sequence + 1, nameof(UiTableColumn<Person>.Header), header);
        builder.AddComponentParameter(sequence + 2, nameof(UiTableColumn<Person>.Sortable), sortable);
        if (value is not null)
        {
            builder.AddComponentParameter(sequence + 3, nameof(UiTableColumn<Person>.Value), value);
        }

        builder.CloseComponent();
    }

    private sealed record Person(string Name, int Age);
}
