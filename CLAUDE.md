# CLAUDE.md — fe-blazor-components

<!-- Questo file PREVALE sulle regole globali in caso di conflitto. Contiene solo ciò che è specifico del progetto. -->

## Regola inviolabile (prevale su tutto, sempre attiva)
Nel dubbio Claude **non decide in autonomia**: pone **una sola domanda alla volta** e **attende la risposta**. Il testo completo, con le eccezioni, è in `core.md` (sezione in testa e §6, punto 5), che prevale su questo riepilogo solo per i dettagli.

## Regole
I moduli sono in `.claude/rules/` e Claude Code li carica da solo. Sempre caricati: `core.md` (con le regole minime di Git, §5c), `lavoro.md`, `security.md`, `workflow.md`, `qualita.md`, `git-flusso.md`, `documentazione.md` e `security-strutturato.md`. Caricati solo sui file indicati nel loro `paths:`: `contratto.md`, `security-avanzata.md`, `operativita.md` (`.github/**`) e `blazor.md` (modulo del progetto). In `.claude/rules-optional/` (non caricati): `git-pr-rilascio.md` (pull request, rilascio e skill), da leggere con `Read` prima di una PR, un tag o un rilascio, e `docker.md`, da attivare solo su richiesta esplicita. Per verificare cosa è caricato: `/context`. Non aggiungere in `.claude/rules/` altri `.md` che non siano regole.

- **Versione delle regole copiate:** `core.md` v4.11, copiate il 2026-12-21
- **Moduli rimossi o non attivati (fuori ambito):** frontend, security-frontend, backend, backend-architecture, backend-app, osservabilita, security-backend, feature-workflow, backend-email, backend-infra, docker

## Progetto
- **Profilo:** strutturato
- **Scopo:** libreria di componenti frontend Blazor astratti, con MudBlazor come libreria UI di partenza, distribuita come pacchetto NuGet alle applicazioni consumatrici.
- **Tipo:** solo frontend
- **Stato:** esistente (all'avvio senza codice)
- **Piano:** issue #11 (padre), con una sub-issue per fase. Le conclusioni dell'analisi sono nella issue.

## Scelte architetturali (decise una volta per progetto)
- **Tecnologia frontend:** Blazor (regole in `.claude/rules/blazor.md`)
- **Sviluppo mobile:** no
- **Target framework:** solo `net10.0`
- **Hosting:** Interactive Server, WebAssembly e Auto
- **Pacchetti:** `AngeloDotNet.Blazor.Ui` (unico per tutti i modelli di hosting) e, facoltativo, `AngeloDotNet.Blazor.Ui.FluentValidation`
- **Astrazione:** wrapper in libreria unica; nessun tipo MudBlazor nelle API pubbliche. Unica eccezione (v1): le icone, parametro `string` con `Icons.Material.*`
- **Form:** `EditForm`/`EditContext` con `@bind-Value`; i campi funzionano anche fuori da un form
- **Form builder:** `TModel` tipizzato più schema con espressioni
- **Aspetto dei campi:** con bordo
- **Testo dei pulsanti:** come scritto dall'applicazione, senza maiuscole forzate
- **Contrasto del tema predefinito:** testo almeno 4,5:1 e bordo dei campi almeno 3:1 nei due temi, controllati da `ThemeContrastTests`
- **Aggiornamento del valore nei campi di testo:** di default all'uscita dal campo o con Invio; un parametro permette l'aggiornamento a ogni tasto
- **Caricamento dei pulsanti:** automatico finché il metodo di `OnClick` non termina, più il parametro `Loading` per i casi esterni
- **Validazione:** libreria principale neutra; FluentValidation nel pacchetto facoltativo
- **Dati dal server:** funzione asincrona `ServerData` con `CancellationToken`, con i nomi di paginazione di `contratto.md` §1
- **Export CSV:** separatore configurabile (default `;`), UTF-8 con BOM, protezione da CSV injection
- **Livello ASVS:** 1 (vedi `security-strutturato.md`)
- **Eccezioni a `npm ci --ignore-scripts`:** nessuna (il progetto non usa npm)
- **Logging:** [da chiedere quando diventa rilevante]
- **Lingue supportate:** it, en — lingua di default: it (testi in `.resx` con `IStringLocalizer`, sostituibili dall'app)
- **Temi disponibili:** chiaro, scuro, sistema; preferenza salvata tramite store sostituibile (default `localStorage`)
- **Browser supportati:** versioni correnti di Chrome, Edge, Firefox e Safari, desktop e mobile; test Playwright su Chromium, Firefox e WebKit (desktop)

## Nomi e struttura
- **Solution:** `AngeloDotNet.Blazor.Ui.slnx`
- **Namespace radice:** `AngeloDotNet.Blazor.Ui`; i namespace seguono le cartelle (`.Actions`, `.Forms`, `.Theming`, ...). Gli enum condivisi tra aree stanno nel namespace radice
- **Prefisso componenti:** `Ui`
- **Cartelle:** `src/` (librerie), `samples/` (app galleria), `tests/` (xUnit, bUnit, Playwright)
- **File di configurazione .NET:** `.editorconfig` e `NuGet.config` tenuti
- **Quando eseguire i test nel browser:** la suite completa di `tests/Gallery.E2E` si esegue a fine fase. `dotnet test` sull'intera soluzione la include; per i soli test unitari: `dotnet test --project tests/AngeloDotNet.Blazor.Ui.Tests`. In CI la suite nel browser si avvia solo a mano (`browser.yml`); `ci.yml` esegue i soli test unitari

## Comandi
<!-- Validi dalla creazione della soluzione (F1). -->
| Azione | Comando |
|---|---|
| Restore | `dotnet restore --locked-mode` |
| Build | `dotnet build` |
| Test | `dotnet test` |
| Formattazione | `dotnet format --verify-no-changes --no-restore` |
| Audit pacchetti NuGet | `dotnet list package --vulnerable --include-transitive` |

## Git
- **Modello branch (git flow):** git flow completo con `develop`
- **Branch principale:** main
- **Strategia di merge:** come da `git-pr-rilascio.md` (squash verso `develop`, merge commit per ogni PR che coinvolge `main`)
- **Ticket nei branch/commit:** no
- **Scope Conventional Commits ammessi:** liberi
- **File della versione e changelog:** `Directory.Build.props` + `CHANGELOG.md` (stessa versione per i due pacchetti)
- **Pubblicazione:** solo da CI su tag `X.Y.Z`, verso un feed NuGet self-hosted; URL e API key nei secret di GitHub
- **Lingua della documentazione (README.md, CHANGELOG.md):** italiano (per ora)
- **Struttura della documentazione (deroga a `documentazione.md` §5b):** `README.md` breve (banner, presentazione, stato, avvio rapido, indice, piano, licenza). I dettagli vivono solo nella wiki (sito di documentazione esterno, cartella `docs/blazor-ui/` del suo repository), pubblicata su `http://wiki.aepserver.it/blazor-ui/<pagina>`: pagine per argomento (`installazione.md`, `tema.md`, `localizzazione.md`, `sviluppo.md`), più `componenti/<area>.md`, creati insieme ai componenti. Ogni dettaglio sta in un solo file; le pagine della wiki si aggiornano a ogni passo come il `README.md`. Il sito è pubblico: niente host reali, indirizzi o credenziali. In `docs/` stanno le immagini del `README.md`, gli eventuali ADR, l'archivio del changelog (`docs/changelog/AAAA-MM.md`, `documentazione.md` §5b) e le date di verifica di versioni e licenze (`docs/fonti.md`, `core.md` §3)
- **Regole della wiki:** prima di modificare la wiki, leggere il `CLAUDE.md` nella radice della sua cartella e rispettarne le regole. Il percorso della cartella è nella voce `sito` di questo progetto in `~/.claude/kit-progetti.json` e non va scritto nei file del repository
- **Fine riga:** `.gitattributes` con `* text=auto` ed `eol` esplicito
- **Hook pre-commit:** nessuno
- **CodeQL:** rinviato finché il repository è privato (deroga temporanea a `operativita.md` §5); si aggiunge quando diventa pubblico, dopo aver verificato le condizioni d'uso
- **Push, PR, tag, release ed esecuzione delle pipeline:** come da `git-flusso.md` («Integrazione GitHub»)
- **Attribuzione Claude nei commit:** trailer Co-Authored-By

## Eccezioni alle regole globali
- **GitHub CLI (gh) installata:** sì (2026-11-26)
- **Stack frontend e test (`contratto.md` §2, `qualita.md`):** in questo progetto il frontend è Blazor con MudBlazor; i test sono xUnit v3 + bUnit + Playwright per .NET, con le asserzioni di xUnit. Motivo: la libreria è in Blazor (scelta dell'utente). Il resto di `contratto.md` e `qualita.md` resta valido per quanto applicabile.

## Dipendenze
- **`Microsoft.TestPlatform.ObjectModel`:** fissata alla 18.12.0 (MIT) con il vincolo sulle dipendenze transitive in `Directory.Packages.props`. La 17.3.0, richiesta da `Microsoft.Playwright.TestAdapter`, non ha una licenza permissiva. Da ricontrollare a ogni aggiornamento di Playwright.
- **Controllo delle licenze:** `nuget-license` 4.0.19 (Apache-2.0), strumento locale in `dotnet-tools.json`; licenze ammesse in `.github/allowed-licenses.json` (MIT, Apache-2.0, BSD-2-Clause, BSD-3-Clause).
- **Ricerca di segreti:** gitleaks 8.30.1 (MIT), scaricato in `ci.yml` dalla release ufficiale con verifica del checksum; versione e checksum si aggiornano a mano.

## Note per Claude
- In issue, documentazione, commit e codice non citare il progetto di origine né le fonti esterne usate come ispirazione (richiesta dell'utente). `claude-config` si può citare: è la destinazione prevista di `blazor.md` e delle skill.
- Skill dedicate in `.claude/skills` (`blazor-wrapper-component`, `blazor-bunit-test`, `blazor-playwright-test`): create alla chiusura di F1 su esempi verificati; si aggiornano insieme al codice che citano. Contengono il come, senza ripetere le regole.
- `.gitignore`: tenuto quello esistente, con in più `.claude/settings.local.json`, `CLAUDE.local.md` e `*.bak`.
