using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Xunit;

namespace Gallery.E2E;

/// <summary>
/// Pulsanti e campi della libreria in un browser reale: form, tastiera, caricamento e dimensioni.
/// </summary>
public sealed class ComponentsTests(GalleryServers servers) : GalleryPageTest(servers)
{
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Form_errors_are_linked_to_the_fields_and_cleared_when_fixed(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");
        ILocator name = Field(page, "Nome");
        ILocator email = Field(page, "Email");
        await Expect(name).ToHaveAccessibleDescriptionAsync("Come vuoi essere chiamato");

        await Button(page, "Invia").ClickAsync();

        await Expect(name).ToHaveAttributeAsync("aria-invalid", "true");
        await Expect(name).ToHaveAccessibleDescriptionAsync("Il nome è obbligatorio.");
        await Expect(email).ToHaveAccessibleDescriptionAsync("Scrivi un indirizzo email valido.");
        await Expect(page.GetByTestId("result")).ToBeEmptyAsync();

        await name.FillAsync("Ada");
        await email.FillAsync("ada@example.com");
        await email.PressAsync("Enter");

        await Expect(page.GetByTestId("result")).ToHaveTextAsync("Inviato: Ada");
        await Expect(name).ToHaveAttributeAsync("aria-invalid", "false");
        await Expect(name).ToHaveAccessibleDescriptionAsync("Come vuoi essere chiamato");
        Assert.Empty(Problems);
    }

    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Values_arrive_on_leaving_or_while_typing_as_requested(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");

        await Field(page, "Aggiorna mentre scrivi").PressSequentiallyAsync("ab");
        await Expect(page.GetByTestId("on-input")).ToHaveTextAsync("ab");

        ILocator onChange = Field(page, "Aggiorna all'uscita");
        await onChange.PressSequentiallyAsync("cd");
        await Expect(onChange).ToHaveValueAsync("cd");
        await Expect(page.GetByTestId("on-change")).ToBeEmptyAsync();

        await onChange.PressAsync("Tab");

        await Expect(page.GetByTestId("on-change")).ToHaveTextAsync("cd");
        Assert.Empty(Problems);
    }

    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task A_slow_action_disables_its_button_and_runs_once(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");
        ILocator button = Button(page, "Azione lenta");

        await button.PressAsync("Enter");

        await Expect(button).ToBeDisabledAsync();
        await Expect(button).ToHaveAttributeAsync("aria-busy", "true");
        // Un secondo clic forzato, come quello di chi clicca prima di vedere il pulsante disabilitato
        await button.DispatchEventAsync("click");

        await Expect(button).ToBeEnabledAsync();
        await Expect(page.GetByTestId("runs")).ToHaveTextAsync("1");
        Assert.Empty(Problems);
    }

    [Fact]
    public async Task Field_sizes_are_visibly_different_and_labels_are_centered()
    {
        IPage page = await OpenAsync("Server", "it-IT", ColorScheme.Light, "components");

        Metrics small = await MeasureAsync(Field(page, "Aggiorna all'uscita"));
        Metrics medium = await MeasureAsync(Field(page, "Nome"));
        Metrics large = await MeasureAsync(Field(page, "Aggiorna mentre scrivi"));
        string measures = string.Create(CultureInfo.InvariantCulture, $"S {small} | M {medium} | L {large}");

        Assert.True(small.Height <= medium.Height - 8 && large.Height >= medium.Height + 4, measures);
        Assert.True(small.FontSize <= medium.FontSize && large.FontSize >= medium.FontSize + 2, measures);
        Assert.All([small, medium, large], m => Assert.True(Math.Abs(m.LabelOffset) <= 2, measures));
        Assert.Empty(Problems);
    }

    [Fact]
    public async Task Field_labels_are_not_clipped()
    {
        IPage page = await OpenAsync("Server", "it-IT", ColorScheme.Light, "components");

        // L'etichetta nasconde ciò che esce dal suo riquadro: le lettere con la coda devono starci
        string[] clipped = await page.EvaluateAsync<string[]>("""
            () => [...document.querySelectorAll('label.mud-input-label')]
                .filter(label => label.scrollHeight > label.clientHeight)
                .map(label => `${label.textContent}: ${label.scrollHeight} > ${label.clientHeight}`)
            """);

        // Campi MudBlazor con etichetta: 9 prima dei campi di data e ora, più 4 (data, intervallo, date multiple, ora), più 1 (maschera),
        // più 2 (email e nome completo della validazione FluentValidation)
        Assert.Equal(16, await page.Locator("label.mud-input-label").CountAsync());
        Assert.Empty(clipped);
        Assert.Empty(Problems);
    }

    [Fact]
    public async Task Button_text_is_shown_as_written()
    {
        IPage page = await OpenAsync("Server", "it-IT", ColorScheme.Light, "components");

        await Expect(Button(page, "Invia")).ToHaveCSSAsync("text-transform", "none");
        Assert.Empty(Problems);
    }

    // Errori e avvisi si annunciano come alert; informazioni e successi come status; la gravità è detta a parole
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Messages_announce_their_severity_in_words(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");

        await Expect(page.GetByRole(AriaRole.Alert)).ToHaveCountAsync(2);
        await Expect(page.GetByRole(AriaRole.Alert).Filter(new() { HasText = "Errore:" })).ToHaveCountAsync(1);
        await Expect(page.GetByRole(AriaRole.Alert).Filter(new() { HasText = "Avviso:" })).ToHaveCountAsync(1);
        await Expect(page.GetByRole(AriaRole.Status).Filter(new() { HasText = "Successo:" })).ToHaveCountAsync(1);
        Assert.Empty(Problems);
    }

    // Testo su più righe, numeri e password: il numero e la password non hanno il ruolo di casella di testo
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Text_number_and_password_fields_keep_their_values_and_rules(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");

        ILocator note = page.GetByLabel("Note", new() { Exact = true });
        await note.FillAsync("Prima riga\nSeconda riga");
        await note.PressAsync("Tab");
        await Expect(page.GetByTestId("note")).ToContainTextAsync("Seconda riga");

        ILocator quantity = page.GetByLabel("Quantità", new() { Exact = true });
        await quantity.FillAsync("7");
        await quantity.PressAsync("Tab");
        await Expect(page.GetByTestId("quantity")).ToHaveTextAsync("7");

        ILocator price = page.GetByLabel("Prezzo", new() { Exact = true });
        await price.FillAsync("12.5");
        await price.PressAsync("Tab");
        await Expect(page.GetByTestId("price")).ToHaveTextAsync("12,5");

        ILocator password = page.GetByLabel("Password", new() { Exact = true });
        await password.FillAsync("Abc1!defghij");
        await Expect(password).ToHaveAttributeAsync("type", "password");
        await Expect(password).ToHaveAccessibleDescriptionAsync("Forza della password: Forte");

        await Button(page, "Mostra password").ClickAsync();
        await Expect(password).ToHaveAttributeAsync("type", "text");
        await Expect(Button(page, "Nascondi password")).ToBeVisibleAsync();
        Assert.Empty(Problems);
    }

    // Il segnaposto si annuncia come caricamento; con il movimento ridotto le forme restano ferme
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Skeletons_announce_loading_and_stop_moving_when_motion_is_reduced(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");
        ILocator shapes = page.Locator(".ui-skeleton__shape");

        await Expect(page.GetByRole(AriaRole.Status, new() { Name = "Caricamento in corso" })).ToHaveCountAsync(3);
        await Expect(shapes).ToHaveCountAsync(5);
        await Expect(shapes.First).Not.ToHaveCSSAsync("animation-name", "none");

        await page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });

        await Expect(shapes.First).ToHaveCSSAsync("animation-name", "none");
        Assert.Empty(Problems);
    }

    // La barra espone il valore e aggiorna il riempimento; l'indeterminato non espone valori e con movimento ridotto non scorre
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Progress_shows_its_value_and_stops_moving_when_motion_is_reduced(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");
        ILocator bar = page.GetByRole(AriaRole.Progressbar, new() { Name = "Caricamento del file", Exact = true });
        ILocator waiting = page.GetByRole(AriaRole.Progressbar, new() { Name = "Attesa del server", Exact = true });

        await Expect(bar).ToHaveAttributeAsync("aria-valuenow", "0");
        await Button(page, "Avanza").ClickAsync();
        await Expect(bar).ToHaveAttributeAsync("aria-valuenow", "25");
        await Expect(page.GetByTestId("progress")).ToHaveTextAsync("25");
        Assert.Null(await waiting.GetAttributeAsync("aria-valuenow"));
        await Expect(waiting.Locator(".ui-progress__fill")).Not.ToHaveCSSAsync("animation-name", "none");

        await page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });

        await Expect(waiting.Locator(".ui-progress__fill")).ToHaveCSSAsync("animation-name", "none");
        await Expect(page.GetByRole(AriaRole.Progressbar, new() { Name = "Attesa", Exact = true }).Locator(".ui-progress-circular__svg")).ToHaveCSSAsync("animation-name", "none");
        Assert.Empty(Problems);
    }

    // Le notifiche si annunciano secondo la gravità, si chiudono da tastiera e scadono da sole se hanno una durata
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Notifications_are_announced_closed_from_the_keyboard_and_expire(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");

        await Button(page, "Mostra errore").ClickAsync();
        ILocator error = page.GetByRole(AriaRole.Alert).Filter(new() { HasText = "Il salvataggio non è riuscito." });
        await Expect(error).ToHaveCountAsync(1);

        await Button(page, "Chiudi notifica").FocusAsync();
        await page.Keyboard.PressAsync("Enter");
        await Expect(error).ToHaveCountAsync(0);

        await Button(page, "Mostra per due secondi").ClickAsync();
        ILocator timed = page.GetByRole(AriaRole.Status).Filter(new() { HasText = "Messaggio temporaneo." });
        await Expect(timed).ToHaveCountAsync(1);
        await Expect(timed).ToHaveCountAsync(0);
        Assert.Empty(Problems);
    }

    // La conferma si mostra in una finestra: Esc annulla, il focus torna al pulsante che l'ha aperta, il pulsante di conferma risponde sì
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Confirm_dialog_answers_with_escape_and_restores_focus(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");
        ILocator open = Button(page, "Elimina elemento");

        // Da tastiera: WebKit non dà il focus ai pulsanti con il clic, e il ritorno del focus si verifica con il focus iniziale
        await open.FocusAsync();
        await page.Keyboard.PressAsync("Enter");
        ILocator dialog = page.GetByRole(AriaRole.Dialog);
        await Expect(dialog).ToContainTextAsync("Vuoi eliminare questo elemento?");
        // Il focus entra nella finestra prima di ogni tasto: Esc è gestito da lei
        await Expect(page.Locator("[role='dialog'] :focus")).ToHaveCountAsync(1);

        await page.Keyboard.PressAsync("Escape");
        await Expect(dialog).ToBeHiddenAsync();
        await Expect(page.GetByTestId("confirm-result")).ToHaveTextAsync("Annullato");
        await Expect(open).ToBeFocusedAsync();

        // Da tastiera: WebKit non dà il focus ai pulsanti con il clic, e il ritorno del focus si verifica con il focus iniziale
        await open.FocusAsync();
        await page.Keyboard.PressAsync("Enter");
        await Expect(dialog).ToContainTextAsync("Vuoi eliminare questo elemento?");
        await Button(page, "Conferma").ClickAsync();
        await Expect(page.GetByTestId("confirm-result")).ToHaveTextAsync("Eliminato");
        Assert.Empty(Problems);
    }

    // Tooltip con focus, mouse ed Esc; chip rimovibile da tastiera; avatar che non carica l'URL non ammesso
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Tooltip_chip_and_avatar_work_with_keyboard_and_mouse(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");
        ILocator target = Button(page, "Passa il mouse o usa il tab");
        ILocator tip = page.GetByRole(AriaRole.Tooltip);

        await target.FocusAsync();
        await Expect(tip).ToHaveTextAsync("Salva le modifiche sul server");
        await Expect(target).ToHaveAccessibleDescriptionAsync("Salva le modifiche sul server");
        await page.Keyboard.PressAsync("Escape");
        await Expect(tip).ToBeHiddenAsync();

        await target.HoverAsync();
        await Expect(tip).ToBeVisibleAsync();
        await page.Mouse.MoveAsync(0, 0);
        await Expect(tip).ToBeHiddenAsync();

        await Expect(page.Locator(".ui-badge")).ToHaveCountAsync(2);

        ILocator chip = page.Locator(".ui-chip").Filter(new() { Has = page.GetByText("Blazor", new() { Exact = true }) });
        await chip.GetByRole(AriaRole.Button, new() { Name = "Rimuovi", Exact = true }).FocusAsync();
        await page.Keyboard.PressAsync("Enter");
        await Expect(page.GetByTestId("tags")).ToHaveTextAsync("MudBlazor, Accessibilità");

        await Expect(page.GetByRole(AriaRole.Img, new() { Name = "Ada Lovelace" })).ToBeVisibleAsync();
        ILocator grace = page.GetByRole(AriaRole.Img, new() { Name = "Grace Hopper" });
        await Expect(grace).ToHaveTextAsync("GH");
        await Expect(grace.Locator("img")).ToHaveCountAsync(0);
        Assert.Empty(Problems);
    }

    // Scelte: il checkbox si attiva con lo spazio, l'interruttore ha ruolo switch, il gruppo si sposta con le frecce e le etichette uguali restano distinte
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Choices_work_with_keyboard_and_keep_repeated_labels_apart(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");

        ILocator terms = page.GetByRole(AriaRole.Checkbox, new() { Name = "Accetto i termini", Exact = true });
        await terms.FocusAsync();
        await Expect(terms).ToHaveAccessibleDescriptionAsync("Serve per inviare il modulo");
        await page.Keyboard.PressAsync("Space");
        await Expect(page.GetByTestId("terms")).ToHaveTextAsync("True");

        ILocator notify = page.GetByRole(AriaRole.Switch, new() { Name = "Ricevi notifiche", Exact = true });
        await notify.ClickAsync();
        await Expect(notify).ToBeCheckedAsync();
        await Expect(page.GetByTestId("notify")).ToHaveTextAsync("True");

        ILocator group = page.GetByRole(AriaRole.Group, new() { Name = "Risposta", Exact = true });
        await Expect(page.GetByTestId("choice")).ToHaveTextAsync("1");
        // WebKit non dà il focus alle radio con il clic: il focus si mette in modo esplicito, poi si usa la tastiera
        ILocator second = group.GetByRole(AriaRole.Radio, new() { Name = "Sì", Exact = true }).Nth(1);
        await second.ClickAsync();
        await second.FocusAsync();
        await Expect(page.GetByTestId("choice")).ToHaveTextAsync("3");
        await page.Keyboard.PressAsync("ArrowUp");
        await Expect(page.GetByTestId("choice")).ToHaveTextAsync("2");
        Assert.Empty(Problems);
    }

    // Selezioni: il menu nativo, la scelta multipla, l'autocompletamento con voci dalla lista e il file troppo grande rifiutato
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Selections_choose_from_lists_and_reject_large_files(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");

        await page.GetByLabel("Paese", new() { Exact = true }).SelectOptionAsync(new SelectOptionValue { Label = "Francia" });
        await Expect(page.GetByTestId("country")).ToHaveTextAsync("fr");

        await page.GetByLabel("Lingue", new() { Exact = true }).SelectOptionAsync(SelectedLanguages);
        await Expect(page.GetByTestId("languages")).ToHaveTextAsync("it, fr");

        ILocator city = page.GetByLabel("Città", new() { Exact = true });
        await city.FillAsync("mil");
        await page.GetByRole(AriaRole.Option, new() { Name = "Milano", Exact = true }).ClickAsync();
        await Expect(page.GetByTestId("city")).ToHaveTextAsync("Milano");

        ILocator files = page.GetByLabel("Allegati", new() { Exact = true });
        await files.SetInputFilesAsync(new FilePayload { Name = "grande.txt", MimeType = "text/plain", Buffer = new byte[2048] });
        await Expect(page.GetByRole(AriaRole.Alert).Filter(new() { HasText = "Alcuni file non sono stati accettati" })).ToHaveCountAsync(1);
        await Expect(page.GetByTestId("files")).ToHaveTextAsync("0");

        await files.SetInputFilesAsync(new FilePayload { Name = "piccolo.txt", MimeType = "text/plain", Buffer = new byte[100] });
        await Expect(page.GetByTestId("files")).ToHaveTextAsync("1");
        Assert.Empty(Problems);
    }

    // Validazione FluentValidation: i nomi dei campi vengono dall'attributo Display, l'invio mostra gli errori su tutti i campi
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Registration_names_fields_from_display_and_validates_on_submit(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");
        // La pagina ha anche il form di contatto con un campo «Nome»: i campi si cercano nella propria sezione
        ILocator section = page.Locator("section[aria-labelledby='validation-title']");

        await page.GetByRole(AriaRole.Button, new() { Name = "Registrati", Exact = true }).ClickAsync();

        ILocator errors = page.GetByTestId("registration-errors");
        await Expect(errors).ToContainTextAsync("Posta elettronica");
        await Expect(errors).ToContainTextAsync("Nominativo");

        await section.GetByLabel("Posta elettronica", new() { Exact = true }).FillAsync("non-un-indirizzo");
        await section.GetByLabel("Nominativo", new() { Exact = true }).FillAsync("Mario");
        await page.Keyboard.PressAsync("Tab");
        await page.GetByRole(AriaRole.Button, new() { Name = "Registrati", Exact = true }).ClickAsync();
        await Expect(errors).ToContainTextAsync("Posta elettronica");
        await Expect(page.GetByTestId("registration-result")).ToHaveTextAsync(string.Empty);

        await section.GetByLabel("Posta elettronica", new() { Exact = true }).FillAsync("mario@example.com");
        // Il valore si aggiorna all'uscita dal campo: Tab prima dell'invio
        await page.Keyboard.PressAsync("Tab");
        await page.GetByRole(AriaRole.Button, new() { Name = "Registrati", Exact = true }).ClickAsync();
        await Expect(page.GetByTestId("registration-result")).ToHaveTextAsync("Registrazione inviata per mario@example.com");
        Assert.Empty(Problems);
    }

    // I template Blazor colorano con un contorno i campi validi e non validi: i campi della libreria hanno già bordo e
    // messaggio propri, e il contorno non deve comparire
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Fields_ignore_the_validation_outline_of_the_app_stylesheet(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");
        ILocator section = page.Locator("section[aria-labelledby='validation-title']");
        await page.AddStyleTagAsync(new()
        {
            Content = ".valid.modified:not([type=checkbox]) { outline: 1px solid #26b050; } .invalid { outline: 1px solid #e50000; }"
        });

        await section.GetByLabel("Nominativo", new() { Exact = true }).FillAsync("Mario");
        await page.Keyboard.PressAsync("Tab");
        await page.GetByRole(AriaRole.Button, new() { Name = "Registrati", Exact = true }).ClickAsync();

        foreach (ILocator field in new[] { section.Locator(".ui-field.invalid"), section.Locator(".ui-field.valid.modified") })
        {
            await Expect(field).ToHaveCSSAsync("outline-style", "none");
        }

        Assert.Empty(Problems);
    }

    // Dati: la tabella locale filtra, ordina, pagina, seleziona ed esporta; le righe esportate sono tutte quelle filtrate
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Local_table_pages_filters_sorts_selects_and_exports(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");
        ILocator table = page.GetByTestId("local-table");
        ILocator rows = table.Locator("tbody tr");

        await Expect(rows).ToHaveCountAsync(5);
        await table.Locator("nav.ui-paginator button").Nth(2).ClickAsync();
        await Expect(table.Locator(".ui-paginator__info")).ToContainTextAsync("Pagina 2 di 3");
        await Expect(rows.First).ToContainTextAsync("Paolo Blu");

        await table.GetByRole(AriaRole.Searchbox).FillAsync("Anna");
        await Expect(rows).ToHaveCountAsync(1);
        await table.GetByRole(AriaRole.Searchbox).FillAsync(string.Empty);
        await Expect(rows).ToHaveCountAsync(5);

        await table.GetByRole(AriaRole.Button, new() { Name = "Ordina per Età", Exact = true }).ClickAsync();
        await Expect(rows.First).ToContainTextAsync("Davide Marrone");

        await table.Locator("tbody input[type=checkbox]").First.ClickAsync();
        await Expect(page.GetByTestId("selected-count")).ToHaveTextAsync("1");

        IDownload download = await page.RunAndWaitForDownloadAsync(async () =>
            await table.GetByRole(AriaRole.Button, new() { Name = "Esporta CSV", Exact = true }).ClickAsync());
        Assert.Equal("export.csv", download.SuggestedFilename);
        string path = await download.PathAsync();
        byte[] bytes = await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken);
        Assert.Equal([0xEF, 0xBB, 0xBF], bytes.Take(3));
        string csv = await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken);
        Assert.StartsWith("Persona;Città;Età\r\nDavide Marrone;Palermo;23\r\n", csv, StringComparison.Ordinal);
        Assert.Equal(16, csv.Split("\r\n", StringSplitOptions.RemoveEmptyEntries).Length);
        Assert.Empty(Problems);
    }

    // Dati dal server: filtro e ordinamento passano dalla richiesta, l'esportazione chiede le righe filtrate
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Server_table_filters_sorts_and_exports_the_filtered_rows(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");
        ILocator table = page.GetByTestId("server-table");
        ILocator rows = table.Locator("tbody tr");

        await Expect(rows).ToHaveCountAsync(5);
        await table.GetByRole(AriaRole.Button, new() { Name = "Ordina per Persona", Exact = true }).ClickAsync();
        await table.GetByRole(AriaRole.Button, new() { Name = "Ordina per Persona", Exact = true }).ClickAsync();
        await Expect(rows.First).ToContainTextAsync("Valentina Smeraldo");

        await table.GetByRole(AriaRole.Searchbox).FillAsync("Milano");
        await Expect(rows).ToHaveCountAsync(1);

        IDownload download = await page.RunAndWaitForDownloadAsync(async () =>
            await table.GetByRole(AriaRole.Button, new() { Name = "Esporta CSV", Exact = true }).ClickAsync());
        string csv = await File.ReadAllTextAsync(await download.PathAsync(), TestContext.Current.CancellationToken);
        Assert.Equal(2, csv.Split("\r\n", StringSplitOptions.RemoveEmptyEntries).Length);
        Assert.Contains("Anna Bianchi", csv, StringComparison.Ordinal);
        Assert.Empty(Problems);
    }

    // Elenco paginato e albero: la selezione dell'albero arriva all'applicazione
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Data_view_pages_and_tree_reports_the_selected_item(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");
        ILocator view = page.GetByTestId("data-view");

        await Expect(view.Locator("li")).ToHaveCountAsync(4);
        await view.Locator("nav.ui-paginator button").Nth(2).ClickAsync();
        await Expect(view.Locator("li").First).ToContainTextAsync("Sara Gialli");

        await page.GetByTestId("tree").GetByText("Vendite", new() { Exact = true }).ClickAsync();
        await Expect(page.GetByTestId("tree-selected")).ToHaveTextAsync("Vendite");
        Assert.Empty(Problems);
    }

    // Altri controlli: il campo con maschera tiene solo i caratteri digitati, il cursore si muove con le frecce, il colore si sceglie
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Masked_slider_and_color_take_typed_and_chosen_values(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");

        // Prima interazione che passa dal server: su Server i tasti digitati prima che la pagina sia interattiva possono
        // andare persi nel campo con maschera (limite documentato, issue #36). Il test aspetta il circuito prima di digitare
        ILocator volume = page.GetByLabel("Volume", new() { Exact = true });
        await volume.FocusAsync();
        await page.Keyboard.PressAsync("ArrowRight");
        await Expect(page.GetByTestId("volume")).ToHaveTextAsync("6");

        ILocator code = page.GetByLabel("Codice", new() { Exact = true });
        // Digitazione veloce, senza pause: su Server il modello si applica all'uscita dal campo (issue #33)
        await code.PressSequentiallyAsync("1234567");
        // Il valore si aggiorna all'uscita dal campo: Tab la esegue
        await page.Keyboard.PressAsync("Tab");
        await Expect(page.GetByTestId("code")).ToHaveTextAsync("1234567");
        await Expect(code).ToHaveValueAsync("123-4567");

        await page.GetByLabel("Colore", new() { Exact = true }).FillAsync("#ff0000");
        await Expect(page.GetByTestId("color")).ToHaveTextAsync("#ff0000");
        Assert.Empty(Problems);
    }

    // Date e ore: il calendario sceglie una data, la lista di date aggiunge e rimuove giorni
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Dates_are_chosen_from_calendars_and_listed_as_chips(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "components");

        await page.GetByLabel("Data", new() { Exact = true }).ClickAsync();
        await Day(page, "15").ClickAsync();
        await Expect(page.GetByTestId("date")).ToHaveTextAsync(new Regex(@"^\d{4}-\d{2}-15$"));

        ILocator days = page.GetByRole(AriaRole.Combobox, new() { Name = "Giorni", Exact = true });
        await days.ClickAsync();
        await Day(page, "20").ClickAsync();
        await Day(page, "3").ClickAsync();
        await Expect(page.Locator("section[aria-labelledby='dates-title']").GetByRole(AriaRole.Listitem)).ToHaveCountAsync(2);
        await Expect(page.GetByTestId("days")).ToHaveTextAsync(new Regex(@"^\d{4}-\d{2}-03, \d{4}-\d{2}-20$"));

        await page.GetByRole(AriaRole.Button, new() { Name = "Rimuovi", Exact = false }).First.ClickAsync();
        await Expect(page.Locator("section[aria-labelledby='dates-title']").GetByRole(AriaRole.Listitem)).ToHaveCountAsync(1);
        await Expect(page.GetByTestId("days")).ToHaveTextAsync(new Regex(@"^\d{4}-\d{2}-20$"));
        Assert.Empty(Problems);
    }

    // Riquadro, intestazione di pagina e sezioni richiudibili, anche con la tastiera
    [Theory]
    [InlineData("Server")]
    [InlineData("WebAssembly")]
    public async Task Cards_and_accordion_work_with_mouse_and_keyboard(string renderMode)
    {
        IPage page = await OpenAsync(renderMode, "it-IT", ColorScheme.Light, "layout");
        await Expect(page.GetByRole(AriaRole.Heading, new() { Level = 1 })).ToHaveTextAsync("Disposizione");

        await Button(page, "Conferma ordine").ClickAsync();
        await Expect(page.GetByTestId("card-result")).ToHaveTextAsync("Ordine confermato");

        ILocator shipping = Button(page, "Spedizione");
        ILocator payment = Button(page, "Pagamento");
        await Expect(page.GetByText("Consegna in tre giorni.")).ToBeHiddenAsync();

        await shipping.PressAsync("Enter");
        await Expect(shipping).ToHaveAttributeAsync("aria-expanded", "true");
        await Expect(page.GetByText("Consegna in tre giorni.")).ToBeVisibleAsync();

        await payment.PressAsync("Space");
        await Expect(payment).ToHaveAttributeAsync("aria-expanded", "true");
        await Expect(shipping).ToHaveAttributeAsync("aria-expanded", "false");
        await Expect(page.GetByText("Consegna in tre giorni.")).ToBeHiddenAsync();
        Assert.Empty(Problems);
    }

    // Giorno del calendario visibile: i giorni del mese precedente o successivo restano nel DOM, nascosti
    private static ILocator Day(IPage page, string day) =>
        page.Locator("button.mud-day:not(.mud-hidden)").GetByText(day, new() { Exact = true });

    private static readonly SelectOptionValue[] SelectedLanguages = [new() { Label = "Italiano" }, new() { Label = "Francese" }];

    private static ILocator Field(IPage page, string label) =>
        page.GetByRole(AriaRole.Textbox, new() { Name = label });

    // Altezza del riquadro, dimensione del testo digitato e distanza dell'etichetta a riposo dal centro del campo
    private static Task<Metrics> MeasureAsync(ILocator input) => input.EvaluateAsync<Metrics>("""
        input => {
            const box = input.closest('.mud-input').getBoundingClientRect();
            const label = document.querySelector(`label[for="${input.id}"]`).getBoundingClientRect();
            return {
                height: box.height,
                fontSize: parseFloat(getComputedStyle(input).fontSize),
                labelOffset: (label.top + label.height / 2) - (box.top + box.height / 2)
            };
        }
        """);

    private sealed record Metrics
    {
        public double Height { get; init; }

        public double FontSize { get; init; }

        public double LabelOffset { get; init; }

        public override string ToString() =>
            string.Create(CultureInfo.InvariantCulture, $"h={Height:0.#} font={FontSize:0.#} label={LabelOffset:0.#}");
    }
}
