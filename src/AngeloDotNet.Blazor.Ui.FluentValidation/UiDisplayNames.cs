using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Reflection;

namespace AngeloDotNet.Blazor.Ui.FluentValidation;

/// <summary>
/// Nomi visualizzati dei campi nei messaggi di FluentValidation, presi dall'attributo <see cref="DisplayAttribute"/>.
/// </summary>
internal static class UiDisplayNames
{
    /// <summary>
    /// Restituisce il nome dell'attributo <c>Display</c> della proprietà, nella cultura corrente quando l'attributo usa una risorsa.
    /// Senza attributo restituisce <see langword="null"/>, così FluentValidation usa il nome della proprietà.
    /// </summary>
    /// <param name="type">Tipo del modello.</param>
    /// <param name="member">Proprietà del campo.</param>
    /// <param name="expression">Espressione della regola.</param>
    /// <returns>Il nome visualizzato, oppure <see langword="null"/>.</returns>
    internal static string? Resolve(Type type, MemberInfo? member, LambdaExpression? expression) =>
        member?.GetCustomAttribute<DisplayAttribute>()?.GetName();
}
