<p align="center">
  <img src="docs/images/banner.svg" alt="AngeloDotNet.Blazor.Ui: componenti Blazor astratti per .NET 10, con Interactive Server, WebAssembly e Auto" width="100%">
</p>

# Frontend blazor components

Libreria Blazor di componenti astratti, con MudBlazor come libreria UI di partenza.

![Licenza MIT](https://img.shields.io/badge/licenza-MIT-green)
![.NET 10](https://img.shields.io/badge/.NET-10-blue)

> **Progetto in fase di sviluppo:** sono pronti il tema, i testi in italiano e inglese, i pulsanti e i campi (testo, area di testo, numeri, password, form con validazione) e i componenti di feedback (messaggi, segnaposto, barre di avanzamento, notifiche, conferma, tooltip, badge, chip, avatar), i componenti dati, di layout, overlay e navigazione e quelli compositi. I pacchetti si creano, ma nessuno è stato ancora pubblicato. I componenti sono provati nella galleria in Chromium, Firefox e WebKit, in Interactive Server e WebAssembly. Il modello Auto non è ancora coperto dalla suite nel browser.

## Obiettivo

Le applicazioni che usano la libreria lavorano solo con componenti `Ui*` e servizi propri, con API semantiche. Le API pubbliche non espongono tipi MudBlazor. Unica eccezione nella versione 1: le icone, passate come `string` con `Icons.Material.*`.

## Funzionalità previste

- **Azioni e form:** pulsanti, campi di input, scelte, date e ore, selezione di file, validazione tramite `EditForm`.
- **Feedback:** messaggi, skeleton, avanzamento, notifiche, richieste di conferma.
- **Dati:** tabella (dati locali o dal server, export CSV), vista lista o griglia, albero, paginatore.
- **Overlay, navigazione e layout:** dialog, drawer, menu, breadcrumb, tab, stepper, card, struttura dell'applicazione.
- **Componenti compositi:** form builder tipizzato, barra di ricerca, stato vuoto, conferma con motivo.
- **Trasversali:** tema chiaro, scuro o di sistema; testi in italiano (default) e inglese, sostituibili dall'applicazione.

## Stack previsto

| Elemento | Scelta |
|---|---|
| Framework | .NET 10, Blazor (Interactive Server, WebAssembly e Auto) |
| Libreria UI | MudBlazor |
| Browser | versioni correnti di Chrome, Edge, Firefox e Safari, desktop e mobile |
| Test | xUnit v3, bUnit, Playwright per .NET |
| Distribuzione | pacchetti NuGet su un feed self-hosted |

I pacchetti sono `AngeloDotNet.Blazor.Ui` e, facoltativo, `AngeloDotNet.Blazor.Ui.FluentValidation` (nomi dei campi dall'attributo `Display` e validazione dei form con FluentValidation). Nessuno dei due è ancora pubblicato.

## Avvio rapido

Per provare la libreria si avvia la galleria (serve l'SDK .NET 10.0.405, vedi `global.json`):

```
dotnet run --project samples/Gallery --launch-profile Server
```

Poi si apre `http://localhost:5080`.

<img src="docs/images/galleria.png" alt="La galleria avviata in modalità Server: titolo e pulsanti Sistema, Chiaro e Scuro per scegliere il tema" width="480">

*La galleria permette di provare il tema e, nella pagina «Componenti», quelli realizzati finora.*

## Installazione

Dopo la pubblicazione i pacchetti si installano dal feed privato in un'applicazione `net10.0`: configurazione del feed, servizi e file statici sono in [Installazione e configurazione](http://wiki.aepserver.it/blazor-ui/installazione).

La pubblicazione avviene solo da CI, al push di un tag `X.Y.Z` su un commit di `main`, con un SBOM per pacchetto allegato alla release: scelte e rischi sono nell'[ADR 0001](docs/adr/0001-pubblicazione-pacchetti.md).

## Documentazione

La documentazione è nella [wiki](http://wiki.aepserver.it/blazor-ui/intro).

| Argomento | Contenuto |
|---|---|
| [Installazione e configurazione](http://wiki.aepserver.it/blazor-ui/installazione) | servizi, file statici, `UiProviders` |
| [Tema](http://wiki.aepserver.it/blazor-ui/tema) | opzioni, colori, preferenza dell'utente |
| [Azioni](http://wiki.aepserver.it/blazor-ui/componenti/azioni) | `UiButton` |
| [Form](http://wiki.aepserver.it/blazor-ui/componenti/form) | `UiInputText`, `UiTextarea`, `UiInputNumber`, `UiPassword`, `UiFormField`, `UiCheckbox`, `UiToggleSwitch`, `UiRadioGroup`, `UiSelect`, `UiMultiSelect`, `UiAutocomplete`, `UiFileUpload`, `UiDatePicker`, `UiDateRangePicker`, `UiMultiDatePicker`, `UiTimePicker`, `UiMaskedInput`, `UiSlider`, `UiColorPicker` |
| [Feedback](http://wiki.aepserver.it/blazor-ui/componenti/feedback) | `UiMessage`, `UiSkeleton`, `UiProgressBar`, `UiProgressCircular`, notifiche, conferma, `UiTooltip`, `UiBadge` |
| [Visualizzazione](http://wiki.aepserver.it/blazor-ui/componenti/visualizzazione) | `UiChip`, `UiAvatar` |
| [Dati](http://wiki.aepserver.it/blazor-ui/componenti/dati) | `UiTable`, `UiTableColumn`, `UiPaginator`, `UiDataView`, `UiTree`, esportazione CSV |
| [Layout](http://wiki.aepserver.it/blazor-ui/componenti/layout) | `UiCard`, `UiPageHeader`, `UiAccordion`, `UiAccordionItem`, `UiAppShell`, `UiSidebar` |
| [Overlay](http://wiki.aepserver.it/blazor-ui/componenti/overlay) | `IUiDialogService`, `UiDialogContent`, `UiDrawer` |
| [Navigazione](http://wiki.aepserver.it/blazor-ui/componenti/navigazione) | `UiMenu`, `UiContextMenu`, `UiMenuItem`, `UiBreadcrumb`, `UiTabs`, `UiStepper` |
| [Compositi](http://wiki.aepserver.it/blazor-ui/componenti/compositi) | `UiEmptyState`, `UiSearchBar`, `IUiConfirmReasonService`, `UiFormFields` |
| [Lingue e testi](http://wiki.aepserver.it/blazor-ui/localizzazione) | italiano, inglese, sostituzione dei testi |
| [Sviluppo in locale](http://wiki.aepserver.it/blazor-ui/sviluppo) | comandi, struttura del progetto, galleria |
| [Changelog](CHANGELOG.md) | modifiche, giorno per giorno |

Ogni area dei componenti ha una pagina nella wiki, aggiornata insieme al codice.

## Piano di sviluppo

Il piano è nella [issue #11](https://github.com/AngeloDotNet/fe-blazor-components/issues/11), con una sub-issue per ogni fase, dalla preparazione alla pubblicazione dei pacchetti.

## Licenza

Distribuito con licenza [MIT](LICENSE).
