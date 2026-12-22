namespace AngeloDotNet.Blazor.Ui.Forms;

// Regola semplice e spiegabile, senza dipendenze: lunghezza e varietà di maiuscole, minuscole, cifre e simboli.
// Non riconosce parole comuni o sequenze prevedibili: per quello servirebbe una libreria dedicata
internal static class PasswordStrengthRule
{
    private const int MinLength = 8;
    private const int LongLength = 12;

    /// <summary>Livelli di forza, dal più debole al più forte.</summary>
    internal enum Level
    {
        /// <summary>Vuota: nessun indicatore.</summary>
        None,
        Weak,
        Fair,
        Good,
        Strong
    }

    /// <summary>Valuta la password; una stringa vuota non ha livello.</summary>
    internal static Level Evaluate(string? password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return Level.None;
        }

        int classes = CountCharacterClasses(password);

        // Sotto gli 8 caratteri, o con una sola classe, la password è debole qualunque sia la sua lunghezza
        if (password.Length < MinLength || classes < 2)
        {
            return Level.Weak;
        }

        if (password.Length >= LongLength && classes >= 3)
        {
            return Level.Strong;
        }

        return password.Length >= LongLength || classes >= 3 ? Level.Good : Level.Fair;
    }

    private static int CountCharacterClasses(string password) =>
        new[]
        {
            password.Any(char.IsLower),
            password.Any(char.IsUpper),
            password.Any(char.IsDigit),
            password.Any(c => !char.IsLetterOrDigit(c))
        }.Count(present => present);
}
