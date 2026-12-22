---
name: blazor-wrapper-component
description: Come creare o modificare in una libreria Blazor un componente che avvolge un controllo di terze parti (per esempio MudBlazor) senza esporne i tipi. Da usare prima di scrivere un nuovo componente wrapper, pulsante o campo di form.
---

# Componente wrapper

Le regole stanno in `.claude/rules/blazor.md`; le scelte del progetto in `CLAUDE.md`. Gli esempi sono stati verificati con .NET 10 e MudBlazor 9.15.0: con altre versioni i comportamenti del controllo si ricontrollano.

## Esempi nel progetto
- Pulsante, in Razor con code-behind: `Actions/UiButton.razor(.cs)`.
- Campo, base comune: `Forms/UiInputBase.cs`; campo concreto: `Forms/UiInputText.cs` con `Forms/UiTextFieldControl.cs`.

## Ordine di lavoro
1. **Leggere il controllo avvolto** nella versione installata: quali attributi HTML riscrive, quale validazione esegue da sé, dove mette `class` e `style`.
2. **API pubblica:** parametri semantici ed enum propri, tradotti in privato nei tipi del controllo. Un enum usato da più aree sta nel namespace radice.
3. **Test bUnit** (skill `blazor-bunit-test`), poi il componente.
4. Pagina nella galleria, con i testi in tutte le lingue.
5. **Test nel browser** (skill `blazor-playwright-test`) e controllo a vista nei temi chiaro e scuro.
6. Documentazione del componente e changelog.

## Attributi HTML aggiuntivi
- Con MudBlazor si passano da `UserAttributes`. Con lo splat `@attributes`, un attributo dal nome uguale a un parametro del controllo diventa quel parametro: `maxlength` ha dato un'eccezione di conversione, `href` trasformerebbe il pulsante in un link.
- Il dizionario si assegna sempre, anche vuoto: se si omette, il controllo conserva i valori precedenti.
- `class` e `style` si tolgono dal dizionario e vanno nei parametri `Class` e `Style`. In `MudTextField` il primo arriva sul contenitore, il secondo sul riquadro: si documenta.
- `placeholder`, `required`, `readonly`, `maxlength` e `type` sono riscritti dal campo: servono parametri tipizzati.

## Campi di form
- La base deriva da `InputBase<T>`: etichetta, aiuto, id, errori e inoltro degli attributi stanno lì.
- `InputBase` aggiunge `aria-invalid` agli attributi: si toglie, perché il controllo lo imposta da `Error`.
- Fuori da un form `EditContext` è nullo, anche se non è dichiarato annullabile.
- `Required` attiva una validazione propria del controllo MudBlazor: una sottoclasse interna ridefinisce `ValidateValue()` senza fare nulla.
- Il markup Razor non riconosce un componente `internal` (avviso RZ10012): il campo si scrive in un solo file `.cs` con `BuildRenderTree`, parametri indicati con `nameof` e numeri di sequenza costanti.
- Il valore passa da `CurrentValueAsString`, così l'`EditContext` riceve la notifica.

## Caricamento delle azioni
Il clic si ignora se il pulsante è disabilitato o già in caricamento, perché può arrivare prima che il browser riceva il nuovo stato. Lo stato si ripristina in `finally`. L'indicatore è dentro un elemento `aria-hidden` e il pulsante ha `aria-busy`.

## Aspetto
- Prima il tema (`MudThemeFactory`), poi i parametri del controllo, per ultimo il foglio di stile della libreria.
- I fogli della libreria si caricano dopo quelli del controllo. A parità di effetto serve un selettore di peso almeno uguale: quelli di MudBlazor sono lunghi e alcune spaziature delle etichette hanno `!important`. Si individua il componente con una classe propria (per esempio `ui-field`).
- Dimensioni, etichette tagliate e maiuscole si vedono solo nel browser: si misurano lì. Per un campo piccolo si riducono gli spazi; con un testo più piccolo l'etichetta a riposo risultava decentrata.

## Errori di compilazione incontrati
- Un parametro `Size` copre il tipo `MudBlazor.Size`: si scrive il nome completo.
- `Typo.input` non esiste in questa versione.
