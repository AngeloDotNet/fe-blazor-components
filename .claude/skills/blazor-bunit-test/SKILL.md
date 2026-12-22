---
name: blazor-bunit-test
description: Come scrivere ed eseguire test bUnit di componenti Blazor basati su MudBlazor con xUnit v3 e Microsoft Testing Platform. Da usare quando si aggiungono o modificano test unitari di componenti.
---

# Test bUnit

Cosa va testato lo dicono `.claude/rules/blazor.md` e le regole di qualità. Esempi verificati con bUnit 2.15.2, xunit.v3 4.0.3 e MudBlazor 9.15.0.

## Struttura
- Il progetto usa `Microsoft.NET.Sdk.Razor` con `OutputType` `Exe`; le versioni stanno in `Directory.Packages.props`.
- Le classi di test derivano da `ComponentTestContext`: registra la libreria, simula le chiamate JavaScript (`JSRuntimeMode.Loose`) ed elimina il contesto in modo asincrono. Senza l'eliminazione asincrona i servizi di MudBlazor, solo `IAsyncDisposable`, danno errore.
- Esempi: `Actions/UiButtonTests.cs` e `Forms/UiInputTextTests.cs`.

## Cosa interrogare
- **Comportamento e accessibilità sul DOM:** elemento nativo, `for` e `id`, `aria-invalid`, `aria-describedby`, `disabled`.
- **Traduzione dei parametri sul controllo:** `FindComponent<T>().Instance`, per ciò che nel DOM sarebbe solo una classe interna. Non dimostra l'effetto visivo: quello si misura nel browser.
- **Parametri cambiati dopo il primo rendering:** si ridisegna il componente e si controlla che i valori vecchi spariscano, in particolare gli attributi HTML.

## Form
- Si passa un `EditContext` con `AddCascadingValue`.
- Gli errori si simulano con `ValidationMessageStore` dentro `InvokeAsync`, seguiti da `NotifyValidationStateChanged`.
- La notifica di campo modificato si verifica con `OnFieldChanged`.
- Lo stesso componente si prova anche senza form.

## Azioni asincrone
Il metodo di `OnClick` resta in attesa su un `TaskCompletionSource` che il test completa: si controlla lo stato durante e dopo, anche quando il metodo fallisce. Gli stati si attendono con `WaitForAssertion`, senza ritardi fissi.

## Contenuti ostili
Si passa una stringa con markup in etichette, aiuti, valori ed errori e si verifica che resti testo: nessun elemento `script` o `img` nel DOM.

## Servizi interni
- Tema: `ThemeContrastTests` crea il tema e calcola i rapporti di contrasto, fondendo i colori trasparenti con lo sfondo.
- API pubbliche: `AbstractionGuardTests` fallisce se compare un tipo della libreria avvolta. Va eseguito a ogni nuovo componente.

## Comandi
```
dotnet test --project tests/AngeloDotNet.Blazor.Ui.Tests
```
Per filtrare si usano le opzioni di Microsoft Testing Platform, per esempio `--filter-class` e `--filter-method`. Negli script il codice di uscita si salva subito dopo il comando, prima di filtrare l'output.
