using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;

namespace AngeloDotNet.Blazor.Ui.Overlay;

/// <summary>
/// Apre componenti dell'applicazione in una finestra di dialogo e ne restituisce il risultato. Richiede <c>UiProviders</c>.
/// </summary>
public interface IUiDialogService
{
    /// <summary>
    /// Apre il componente in una finestra. Il componente la chiude con il parametro a cascata
    /// <see cref="UiDialogContext{TResult}"/>, dello stesso tipo di risultato.
    /// </summary>
    /// <typeparam name="TDialog">Componente mostrato nella finestra.</typeparam>
    /// <typeparam name="TResult">Tipo del risultato.</typeparam>
    /// <param name="title">Titolo della finestra, che ne è anche il nome accessibile.</param>
    /// <param name="parameters">Parametri del componente, per nome.</param>
    /// <param name="options">Aspetto e modi di chiusura.</param>
    /// <returns>Il riferimento alla finestra aperta.</returns>
    Task<UiDialogRef<TResult>> ShowAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TDialog, TResult>(
        string title,
        IReadOnlyDictionary<string, object?>? parameters = null,
        UiDialogOptions? options = null)
        where TDialog : IComponent;
}
