# Changelog

Registro delle modifiche del progetto: una voce per intervento, con cosa è cambiato, dove e perché. Le più recenti sono in alto. Le voci più vecchie di sette giorni o superate sono in [`docs/changelog/`](docs/changelog/).

## 2026-12-23

### Regole allineate al template

**Perché:** il template in `claude-config` aveva versioni più recenti di tre file di regole.

**Cosa:** `contratto.md` 1.5, `qualita.md` 1.8 e `security.md` 3.5 in `.claude/rules/`: rimandi a `blazor.md` e file `.razor` tra quelli che caricano `contratto.md`.

**Verifica:** `dotnet build` e test unitari.

## 2026-12-22

### README allineato a fine piano

**Perché:** il README diceva che il modello Auto non è coperto dalla suite nel browser e presentava come previste funzionalità già realizzate.

**Cosa:** copertura di Auto descritta com'è; titoli «Funzionalità» e «Stack».

**Verifica:** confronto con `tests/Gallery.E2E/ThemeTests.cs`; suite completa 555/555.

### Rilascio 0.1.2

**Aggiunto:**
- Un’icona per ciascuno dei due pacchetti NuGet.

### Icone dei pacchetti

**Perché:** i due pacchetti non avevano un'immagine e nell'elenco del feed non si distinguevano.

**Cosa:** un'icona per pacchetto (sigla `UI` e sigla `FV` con spunta di validazione) in `docs/images/`, PNG 128×128 con il sorgente SVG; `PackageIcon` in `src/Directory.Build.props`.

**Verifica:** `dotnet pack` dei due progetti, con l'icona giusta dentro ciascun pacchetto.

**Note:** si vede dalla prossima versione pubblicata; la 0.1.1 resta senza.

### Rilascio 0.1.1

È la prima versione pubblicata: la 0.1.0 non è arrivata sul feed e ne contiene le stesse funzioni.

**Corretto:**
- La pubblicazione accetta un feed in `http`.

### Pubblicazione verso un feed in HTTP

**Perché:** il feed è per ora in `http` e il job di pubblicazione accettava solo `https`: la prima esecuzione si è fermata prima di inviare qualcosa.

**Cosa:** `.github/workflows/publish.yml` accetta un indirizzo `http` o `https` e passa `--allow-insecure-connections` a `dotnet nuget push`; rischio annotato nell'ADR 0001.

**Verifica:** push di prova verso un feed locale in HTTP, rifiutato senza l'opzione e riuscito con l'opzione; controllo sull'indirizzo provato con valori validi e non.

**Note:** chiave e pacchetti viaggiano in chiaro finché il feed non passa a `https`.

### Rilascio 0.1.0

**Aggiunto:**
- Pacchetto `AngeloDotNet.Blazor.Ui` per `net10.0`: tema chiaro, scuro o di sistema; testi in italiano e inglese; pulsanti e campi con `EditForm`; feedback; dati con tabella, elenco, albero, paginatore ed esportazione CSV; layout, overlay e navigazione; componenti compositi e form generato da uno schema.
- Pacchetto facoltativo `AngeloDotNet.Blazor.Ui.FluentValidation`.

### Workflow di pubblicazione

**Perché:** passo della pubblicazione (#66): i pacchetti escono solo da CI, con un SBOM per ogni rilascio.

**Cosa:** `.github/workflows/publish.yml` (controlli e pacchetti, push sul feed, release di GitHub), controlli sul tag in `.github/scripts/check-release-tag.ps1` con i loro test, eseguiti anche in `ci.yml`; CycloneDX 6.3.2 in `dotnet-tools.json`; ADR 0001 e `docs/fonti.md`.

**Verifica:** 9 casi sui tag superati; in locale build senza avvisi, pack, SBOM, audit e licenze. Il workflow non è ancora stato eseguito.

### Documentazione di installazione

**Perché:** passo della pubblicazione (#67).

**Cosa:** sezione «Installazione» e stato aggiornato in `README.md`; nella wiki, feed privato e file statici della WebAssembly autonoma.

**Verifica:** `typecheck` e `build` della wiki.

### Contorno di validazione dei template

**Perché:** la prova dei pacchetti da applicazioni esterne (#65) ha mostrato che l'`app.css` dei template Blazor aggiunge un contorno verde o rosso ai campi, sopra il bordo che hanno già.

**Cosa:** `ui.css` toglie il contorno ai soli campi della libreria; test nel browser in `ComponentsTests`.

**Verifica:** test rosso prima della correzione e verde dopo; test dei componenti su Chromium, Firefox e WebKit.

### Metadati dei pacchetti

**Perché:** primo passo della pubblicazione (#64).

**Cosa:** `src/Directory.Build.props` con autore, licenza, repository, etichette e simboli incorporati per i due pacchetti; un `README.md` per ciascun pacchetto.

**Verifica:** `dotnet pack` e controllo del contenuto dei due pacchetti; build senza avvisi e test unitari.

### Form generato da uno schema

**Perché:** quarto passo dei componenti compositi (#61).

**Cosa:** `UiFormFields`, `UiFormSchema<TModel>` e `UiFieldSettings` in `src/AngeloDotNet.Blazor.Ui/Composite/`: 18 tipi di campo indicati con espressioni sul modello, dentro l’`EditForm` dell’applicazione. `UiFileUpload` ha il nuovo parametro `Error`. Sezione nella pagina `/composite`.

**Verifica:** build senza avvisi, test unitari e test nel browser su Chromium, Firefox e WebKit.

### Limiti dei campi numerici

**Perché:** con un tipo non annullabile, per esempio `int`, il campo riceveva `min=0` e `max=0` anche senza limiti indicati.

**Cosa:** `UiInputNumber` applica `Min` e `Max` solo se l’applicazione li passa.

**Verifica:** test unitario rosso prima della correzione e verde dopo.

### Conferma con motivo

**Perché:** terzo passo dei componenti compositi (#60).

**Cosa:** `IUiConfirmReasonService` in `src/AngeloDotNet.Blazor.Ui/Composite/`: motivo obbligatorio, soli spazi rifiutati, focus sul campo all'apertura; testi it/en; sezione nella pagina `/composite`.

**Verifica:** build senza avvisi, test unitari e test nel browser su Chromium, Firefox e WebKit.

**Note:** un `UiButton` che attende una finestra va usato con `AutoLoading="false"`, altrimenti il focus non torna al pulsante (#62).

### Barra di ricerca

**Perché:** secondo passo dei componenti compositi (#59).

**Cosa:** `UiSearchBar` e `UiSearchRequest` in `src/AngeloDotNet.Blazor.Ui/Composite/`, con ritardo di 300 ms, Invio, cancellazione e annullamento delle ricerche superate; testi it/en; sezione nella pagina `/composite`.

**Verifica:** build senza avvisi, test unitari e test nel browser su Chromium, Firefox e WebKit.

### Stato vuoto

**Perché:** primo passo dei componenti compositi (#58).

**Cosa:** `UiEmptyState` in `src/AngeloDotNet.Blazor.Ui/Composite/`; pagina `/composite` della galleria.

**Verifica:** build senza avvisi, test unitari e test nel browser su Chromium, Firefox e WebKit.

**Note:** l'aggiornamento di Playwright richiede di reinstallare i browser (`playwright.ps1 install`).

### MudBlazor 9.15.0

**Perché:** aggiornamento della libreria di base (#54).

**Cosa:** versione in `Directory.Packages.props` e lock file; testi it/en per le tre nuove chiavi di MudBlazor. I campi data e ora ora si presentano come `combobox`: aggiornato il test nel browser.

**Verifica:** build pulita senza avvisi; 515 test su Chromium, Firefox e WebKit; licenze ammesse.

**Note:** dopo un cambio di versione di un pacchetto, eseguire `dotnet clean` prima dei test nel browser: la build incrementale può lasciare la versione precedente nel client WebAssembly.

### Sidebar e struttura dell'applicazione

**Perché:** ultimo passo dei componenti di overlay, navigazione e layout (#41).

**Cosa:** `UiAppShell` e `UiSidebar` in `src/AngeloDotNet.Blazor.Ui/Layout/`: barra in alto, sidebar richiudibile su schermo largo e pannello sovrapposto su schermo stretto, voci con `Href` o `OnClick`, evidenziata la sola voce più specifica; modulo `ui-shell.js`, testi it/en, pagina `/shell` della galleria.

**Verifica:** build senza avvisi, 426 + 11 test unitari; suite completa nel browser su Chromium, Firefox e WebKit (515 su 515 con i test unitari).

### Percorso, schede e procedura a passi

**Perché:** quarto passo dei componenti di overlay, navigazione e layout (#40).

**Cosa:** `UiBreadcrumb`, `UiTabs`, `UiTab`, `UiStepper` e `UiStep` in `src/AngeloDotNet.Blazor.Ui/Navigation/`, con testi it/en; titoli delle schede senza maiuscole forzate; pagina `/navigation` della galleria.

**Verifica:** build senza avvisi, test unitari e suite nel browser su Chromium, Firefox e WebKit.

### Menu e menu contestuale

**Perché:** terzo passo dei componenti di overlay, navigazione e layout (#39).

**Cosa:** `UiMenu`, `UiContextMenu` e `UiMenuItem` in `src/AngeloDotNet.Blazor.Ui/Navigation/`, con sottomenu, apertura da tastiera e controllo degli indirizzi (solo `http`, `https` e percorsi dell'applicazione); pagina `/navigation` della galleria.

**Verifica:** build senza avvisi, test unitari e suite nel browser su Chromium, Firefox e WebKit.

### Verifica del test della finestra di dialogo su WebKit

**Perché:** un fallimento non spiegato teneva aperto il passo di dialog e pannello laterale.

**Cosa:** ripetuta la suite completa nel browser su WebKit; nessuna modifica al codice.

**Verifica:** 9 esecuzioni complete: il test della finestra di dialogo è sempre passato; alla nona è fallito il test dell'albero in Server (issue 42). Build senza avvisi, 387 test unitari più 11 del pacchetto FluentValidation superati, formattazione pulita, nessun pacchetto vulnerabile.

**Note:** il fallimento originale non si è ripetuto e la causa resta sconosciuta.

## 2026-12-21

### Dialog, servizio dialog e pannello laterale

**Perché:** secondo passo dei componenti di overlay, navigazione e layout.

**Cosa:** `IUiDialogService`, `UiDialogRef<TResult>`, `UiDialogContext<TResult>`, `UiDialogContent` e `UiDrawer` in `src/AngeloDotNet.Blazor.Ui/Overlay/`; pagina `/overlay` della galleria; i test nel browser attendono che il focus arrivi sul titolo prima di usare la tastiera.

**Verifica:** build senza avvisi, 387 test unitari più 11 del pacchetto FluentValidation superati, formattazione pulita. Suite nel browser: Chromium e Firefox senza errori in tre esecuzioni ciascuno; WebKit un fallimento in cinque esecuzioni (finestra di dialogo in Server), non ancora spiegato.

**Note:** il dialog sottostante sparisce prima di notificare la chiusura: un clic nei pochi millisecondi intermedi non riapre il pannello.

### Stili di tabella, paginatore ed elenco non applicati

**Perché:** in `ui.css` mancava una parentesi graffa, e tutte le regole successive non valevano.

**Cosa:** parentesi aggiunta; un test controlla che il foglio non abbia blocchi non chiusi.

**Verifica:** il test nuovo falliva prima della correzione e ora è superato. A vista, tabella ed elenco sono corretti nei due temi; resta vuoto il selettore delle righe per pagina.

### Tema giusto prima che la pagina diventi interattiva

**Perché:** durante il prerendering la pagina usava sempre il tema predefinito, con un lampo su dispositivi scuri o con una scelta salvata diversa.

**Cosa:** `UiStyles` scrive i colori dei due temi e carica `ui-theme-boot.js`; `UiProviders` toglie la scelta di avvio quando la pagina è interattiva; nuovo parametro `UiStyles.Mode` per le applicazioni che sostituiscono `IUiThemeStore`.

**Verifica:** build senza avvisi, 378 test unitari superati, formattazione pulita, suite nel browser 62 su 62 su Chromium, Firefox e WebKit.

**Note:** su WebKit due test diversi sono falliti una volta ciascuno e non si sono ripetuti (issue 42).

### Versione dell'SDK .NET fissata

**Perché:** due pacchetti del lock file della galleria dipendono dall'SDK; con un SDK più recente `dotnet restore --locked-mode` fallisce (`NU1004`).

**Cosa:** in `global.json` versione `10.0.405` con `rollForward: disable`. Per aggiornare l'SDK si cambia `global.json` e si rigenerano i lock file.

**Verifica:** restore con lock file, build senza avvisi né errori, test unitari superati, formattazione pulita. La prima esecuzione della CI resta da controllare.

### Riquadro, intestazione di pagina e sezioni richiudibili

**Perché:** primo passo dei componenti di layout.

**Cosa:** `UiCard`, `UiPageHeader`, `UiAccordion` e `UiAccordionItem` in `src/AngeloDotNet.Blazor.Ui/Layout/`; nuova pagina `/layout` della galleria con testi in italiano e inglese.

**Verifica:** build senza avvisi né errori, 372 test unitari superati, formattazione pulita, test nel browser della pagina superato su Chromium in Server e WebAssembly (Firefox e WebKit con la suite completa a fine fase).

### Pacchetti ASP.NET Core aggiornati alla 10.0.16

**Perché:** `Microsoft.Extensions.Validation` 10.0.15, dipendenza transitiva, ha una vulnerabilità di gravità alta (GHSA-rqwp-67g9-2w53) che faceva fallire la build.

**Cosa:** in `Directory.Packages.props` i pacchetti `Microsoft.AspNetCore.Components.*` e `Microsoft.Extensions.Localization` passano da 10.0.15 a 10.0.16; lock file rigenerati.

**Verifica:** restore con lock file, build senza avvisi né errori, 370 test unitari superati, formattazione pulita, nessun pacchetto vulnerabile, licenze ammesse. Test nel browser: 55 su 55 superati su Chromium, Firefox e WebKit.

### Test nel browser non più esclusi da git

**Perché:** la regola `*.e2e` di `.gitignore` escludeva tutta la cartella `tests/Gallery.E2E/`, perché su Windows git non distingue maiuscole e minuscole.

**Cosa:** aggiunta in `.gitignore` l'eccezione `!tests/Gallery.E2E/`.

**Verifica:** `git ls-files --others` elenca i file sorgente del progetto; `bin` e `obj` restano esclusi.

### Aggiornamento delle regole di lavoro

**Perché:** le regole copiate nel progetto erano più vecchie di quelle del template.

**Cosa:** aggiornati i moduli in `.claude/rules/` e `docker.md` (`core.md` 4.11); aggiunto `.claude/rules-optional/git-pr-rilascio.md`; rimossi `git.md` e `git-avanzato.md`, il cui contenuto è ora in `core.md`, `git-flusso.md` e `git-pr-rilascio.md`; allineato `CLAUDE.md`, che ora ammette in `docs/` anche `docs/changelog/` e `docs/fonti.md`.

**Verifica:** confronto con il template: regole identiche. Nessun codice modificato, build e test non eseguiti.
