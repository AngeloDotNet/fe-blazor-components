# AngeloDotNet.Blazor.Ui

Componenti Blazor per .NET 10, con MudBlazor come libreria UI di partenza. Le applicazioni usano solo componenti `Ui*` e servizi propri. Funziona in Interactive Server, WebAssembly e Auto.

## Avvio

```csharp
builder.Services.AddAngeloUi();
```

Poi si aggiungono `<UiStyles />` e `<UiScripts />` alla pagina ospite e un solo `<UiProviders />` in un contesto interattivo.

La documentazione completa è nella [wiki](http://wiki.aepserver.it/blazor-ui/installazione).

Licenza MIT.
