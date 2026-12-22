# 0001 - Pubblicazione dei pacchetti NuGet

**Stato:** accettata (2026-12-22).
**Data:** 2026-12-22.

## Contesto

I due pacchetti si pubblicano solo da CI, su tag `X.Y.Z`, verso un feed NuGet privato. Il workflow usa una chiave con diritto di scrittura sul feed: chi la ottiene, o riesce a far pubblicare codice non revisionato, raggiunge tutte le applicazioni che installano la libreria.

## Asset

- La chiave del feed (`NUGET_API_KEY`) e il suo indirizzo (`NUGET_SOURCE_URL`).
- L'integrità dei pacchetti pubblicati.
- Il token del workflow, quando può scrivere nel repository.

## Attori

- Chi ha accesso in scrittura al repository (può creare tag).
- L'autore di una pull request.
- Terze parti eseguite in CI: action, pacchetti NuGet, strumenti .NET.
- Il server del feed.

## Decisione

Un workflow `publish.yml`, avviato solo dal push di un tag, con tre job:

| Job | Cosa fa | Secret del feed | Permessi |
|---|---|---|---|
| `build` | controlli sul tag, restore bloccato, build, test unitari, audit delle vulnerabilità e delle licenze, pack, SBOM | no | `contents: read` |
| `publish` | scarica i pacchetti di `build` ed esegue solo `dotnet nuget push --skip-duplicate` | sì | nessuno |
| `release` | crea la release di GitHub del tag e vi allega SBOM e pacchetti | no | `contents: write` |

- **SBOM:** CycloneDX (strumento locale in `dotnet-tools.json`, versione fissata), uno per pacchetto.
- **Conservazione dell'SBOM:** allegato alla release di GitHub. Gli artefatti di un workflow scadono e non bastano.

## Rischi e mitigazioni

| Come un attore ostile (o un errore) agisce | Mitigazione | Verifica |
|---|---|---|
| Tag su un commit non revisionato | il commit del tag deve appartenere a `main` | script dei controlli, provato con un commit fuori da `main` |
| Tag diverso dalla versione dichiarata | confronto con `<Version>` di `Directory.Build.props` | script, provato con versione diversa |
| Nome di tag costruito per iniettare comandi | formato esatto `X.Y.Z`; il nome passa come variabile d'ambiente, mai interpolato negli script | script, provato con nomi ostili |
| Dipendenza o strumento compromesso che legge la chiave | la chiave esiste solo nel job `publish`, che non fa restore né build | revisione del workflow |
| Action compromessa | action fissate allo SHA completo | revisione del workflow |
| Pull request che ottiene i secret | nessun trigger da pull request | revisione del workflow |
| Chiave o indirizzo nei log | solo secret di GitHub (mascherati), nessuna stampa | controllo dei log al primo rilascio |
| Chiave inviata in chiaro | nessuna: il feed è per ora in `http` (vedi «Rischi che restano») | — |
| Sovrascrittura di una versione pubblicata | `--skip-duplicate`; il feed deve rifiutare la sovrascrittura | impostazione del server, a cura di chi lo gestisce |

I controlli sul tag stanno in uno script in `.github/scripts/`, eseguibile anche in locale.

## Rischi che restano

- Chi ha accesso in scrittura può pubblicare creando un tag su un commit di `main`: la protezione dei tag è un'impostazione del repository, a cura del proprietario.
- I pacchetti non sono firmati.
- Il feed è per ora in `http`, per scelta del proprietario (2026-12-22): chiave e pacchetti viaggiano in chiaro e chi intercetta il traffico può pubblicare sul feed. Quando il feed passa a `https`: cambiare la chiave, togliere `--allow-insecure-connections` e accettare di nuovo solo indirizzi `https`.
- La suite nel browser non gira durante la pubblicazione: si esegue a fine fase, come per la CI.

## Conseguenze

- Un rilascio richiede i due secret impostati nel repository.
- Se il job `release` fallisce, i pacchetti sono già pubblicati: si rilancia il solo job, senza nuova versione.
