---
name: blazor-playwright-test
description: Come scrivere ed eseguire test Playwright per .NET sulla galleria di una libreria Blazor, in Interactive Server e WebAssembly, su Chromium, Firefox e WebKit. Da usare per test di tastiera, focus, tema, aspetto dei componenti o errori in console.
---

# Test nel browser

Quando eseguire la suite lo dice `CLAUDE.md`. Esempi verificati con Playwright 1.65.1 e xunit.v3 4.0.3.

## Struttura
- `GalleryServers` avvia la galleria una volta per modalità di rendering, su una porta libera, e la chiude alla fine. Usa la build già fatta (`--no-build`). Dopo un cambio di versione di un pacchetto si esegue prima `dotnet clean`: la build incrementale può lasciare la versione precedente nel client WebAssembly.
- Le classi di test derivano da `GalleryPageTest`:
  - `OpenAsync(renderMode, locale, scheme, path)` apre una pagina in un contesto nuovo;
  - `Problems` raccoglie errori e avvisi di console, errori di pagina e risposte HTTP fallite: ogni test finisce con `Assert.Empty(Problems)`.
- Esempi: `ComponentsTests.cs` e `ThemeTests.cs`.

## Attendere l'interattività
Durante il prerendering la pagina è visibile ma non risponde. La galleria tiene i controlli disabilitati finché `RendererInfo.IsInteractive` è falso, e `GoToAsync` attende che il primo pulsante di `main` sia abilitato. Una pagina nuova deve seguire lo stesso schema. Al primo avvio in WebAssembly serve un'attesa più lunga.

## Selettori e attese
- Si cercano gli elementi per ruolo e nome accessibile; `data-testid` per i valori mostrati dalla pagina di prova.
- Si usano le asserzioni `Expect`, che ritentano. Nessun ritardo fisso.
- Prima di ricaricare o di aprire un'altra pagina si attende l'effetto che deve restare, per esempio la scrittura in `localStorage`.
- Per un'altra preferenza del dispositivo dopo un salvataggio: pagina nuova nello stesso contesto, con `EmulateMediaAsync` prima della navigazione.

## Aspetto
- Si misura nella pagina con `EvaluateAsync`: altezze, dimensione del testo, posizione delle etichette. Le soglie lasciano margine alle differenze tra motori, e il messaggio di errore riporta le misure.
- Testo tagliato: `scrollHeight` maggiore di `clientHeight`. Si controlla anche quanti elementi sono stati trovati, o il test passa a vuoto.
- Stile calcolato: `ToHaveCSSAsync`.
- Un test su un difetto visivo si vede fallire prima della correzione.

## Azioni ripetute
Il secondo clic su un pulsante disabilitato si simula con `DispatchEventAsync("click")`; poi si conta quante volte è partita l'azione.

## Comandi
```
dotnet build
pwsh tests/Gallery.E2E/bin/Debug/net10.0/playwright.ps1 install chromium firefox webkit
dotnet test --project tests/Gallery.E2E --filter-class "Gallery.E2E.ComponentsTests"
```
Il motore si sceglie con la variabile d'ambiente `BROWSER` (`chromium`, `firefox`, `webkit`). Se un test fallisce solo in un motore, si raccoglie la causa (traccia, log del server) prima di toccare il test.
