# CLAUDE.md — fe-blazor-components

<!-- Questo file PREVALE sulle regole globali in caso di conflitto. Contiene solo ciò che è specifico del progetto. -->

## Regola inviolabile (prevale su tutto, sempre attiva)
Nel dubbio Claude **non decide in autonomia**: pone **una sola domanda alla volta** e **attende la risposta**. Il testo completo, con le eccezioni, è in `core.md` (sezione in testa e §6, punto 5), che prevale su questo riepilogo solo per i dettagli.

## Regole
I moduli sono in `.claude/rules/` e Claude Code li carica da solo. Sempre caricati: `core.md`, `lavoro.md`, `git.md`, `security.md`, `workflow.md`, `qualita.md`, `git-flusso.md`, `git-avanzato.md`, `documentazione.md`, `operativita.md`, `security-avanzata.md` e `security-strutturato.md`. `contratto.md` si carica solo sui file indicati nel suo `paths:`. In `.claude/rules-optional/` (non caricato): `docker.md`, da attivare solo su richiesta esplicita. Per verificare cosa è caricato: `/context`. Non aggiungere in `.claude/rules/` altri `.md` che non siano regole.

- **Versione delle regole copiate:** `core.md` v4.1, copiate il 2026-11-26
- **Moduli rimossi o non attivati (fuori ambito):** frontend, security-frontend, backend, backend-architecture, backend-app, osservabilita, security-backend, feature-workflow, backend-email, backend-infra, docker

## Progetto
- **Profilo:** strutturato
- **Scopo:** libreria di componenti frontend Blazor astratti, con MudBlazor come libreria UI di partenza, distribuita come pacchetto NuGet alle applicazioni consumatrici.
- **Tipo:** solo frontend
- **Stato:** esistente (all'avvio senza codice)
- **Piano:** issue #11 (padre), con una sub-issue per fase. Le conclusioni dell'analisi sono nella issue.

## Scelte architetturali (decise una volta per progetto)
- **Tecnologia frontend:** Blazor (modulo di regole da creare: `blazor.md`, in F0)
- **Sviluppo mobile:** no
- **Target framework:** solo `net10.0`
- **Hosting:** Interactive Server, WebAssembly e Auto
- **Pacchetti:** `AngeloDotNet.Blazor.Ui` (unico per tutti i modelli di hosting) e, facoltativo, `AngeloDotNet.Blazor.Ui.FluentValidation`
- **Astrazione:** wrapper in libreria unica; nessun tipo MudBlazor nelle API pubbliche. Unica eccezione (v1): le icone, parametro `string` con `Icons.Material.*`
- **Form:** `EditForm`/`EditContext` con `@bind-Value`; i campi funzionano anche fuori da un form
- **Form builder:** `TModel` tipizzato più schema con espressioni
- **Validazione:** libreria principale neutra; FluentValidation nel pacchetto facoltativo
- **Dati dal server:** funzione asincrona `ServerData` con `CancellationToken`, con i nomi di paginazione di `contratto.md` §1
- **Export CSV:** separatore configurabile (default `;`), UTF-8 con BOM, protezione da CSV injection
- **Livello ASVS:** [1 | 2 | 3] (chiesto, non presunto; vedi `security-strutturato.md`)
- **Eccezioni a `npm ci --ignore-scripts`:** [nessuna | pacchetto: motivo]
- **Logging:** [da chiedere quando diventa rilevante]
- **Lingue supportate:** it, en — lingua di default: it (testi in `.resx` con `IStringLocalizer`, sostituibili dall'app)
- **Temi disponibili:** chiaro, scuro, sistema; preferenza salvata tramite store sostituibile (default `localStorage`)
- **Browser supportati:** [default delle regole globali | diverso: ..]

## Nomi e struttura
- **Solution:** `AngeloDotNet.Blazor.Ui.slnx`
- **Namespace radice:** `AngeloDotNet.Blazor.Ui`
- **Prefisso componenti:** `Ui`
- **Cartelle:** `src/` (librerie), `samples/` (app galleria), `tests/` (xUnit, bUnit, Playwright)
- **File di configurazione .NET:** `.editorconfig` e `NuGet.config` tenuti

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
- **Strategia di merge:** come da `git-avanzato.md` (squash verso `develop`, merge commit per ogni PR che coinvolge `main`)
- **Ticket nei branch/commit:** [no | sì, formato `ABC-123`]
- **Scope Conventional Commits ammessi:** [liberi | elenco: ..]
- **File della versione e changelog:** `Directory.Build.props` + `CHANGELOG.md` (stessa versione per i due pacchetti)
- **Pubblicazione:** solo da CI su tag `X.Y.Z`, verso un feed NuGet self-hosted; URL e API key nei secret di GitHub
- **Lingua della documentazione (README.md, CHANGELOG.md):** [italiano | inglese | altro: ..]
- **Fine riga:** `.gitattributes` con `* text=auto` ed `eol` esplicito
- **Hook pre-commit:** [nessuno | `.githooks/`]
- **Push, PR, tag, release ed esecuzione delle pipeline:** come da `git-flusso.md` («Integrazione GitHub»)
- **Attribuzione Claude nei commit:** trailer Co-Authored-By

## Eccezioni alle regole globali
- **GitHub CLI (gh) installata:** sì (2026-11-26)
- **Stack frontend e test (`contratto.md` §2, `qualita.md`):** in questo progetto il frontend è Blazor con MudBlazor; i test sono xUnit v3 + bUnit + Playwright per .NET, con le asserzioni di xUnit. Motivo: la libreria è in Blazor (scelta dell'utente). Il resto di `contratto.md` e `qualita.md` resta valido per quanto applicabile.

## Note per Claude
- In issue, documentazione, commit e codice non citare il progetto di origine né le fonti esterne usate come ispirazione (richiesta dell'utente). `claude-config` si può citare: è la destinazione prevista di `blazor.md` e delle skill.
- Skill dedicate in `.claude/skills`: si creano alla chiusura di F1, su esempi verificati.
- `.gitignore`: tenuto quello esistente, con in più `.claude/settings.local.json`, `CLAUDE.local.md` e `*.bak`.
