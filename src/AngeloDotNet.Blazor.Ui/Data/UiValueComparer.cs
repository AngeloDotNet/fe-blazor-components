using System.Globalization;

namespace AngeloDotNet.Blazor.Ui.Data;

// Confronto dei valori di una colonna per l'ordinamento: null prima di tutto, testo con la cultura corrente
internal sealed class UiValueComparer : IComparer<object?>
{
    public static readonly UiValueComparer Instance = new();

    public int Compare(object? x, object? y)
    {
        if (x is null)
        {
            return y is null ? 0 : -1;
        }

        if (y is null)
        {
            return 1;
        }

        if (x is string textX && y is string textY)
        {
            return CultureInfo.CurrentCulture.CompareInfo.Compare(textX, textY, CompareOptions.None);
        }

        if (x is IComparable comparable && x.GetType() == y.GetType())
        {
            return comparable.CompareTo(y);
        }

        return CultureInfo.CurrentCulture.CompareInfo.Compare(x.ToString(), y.ToString(), CompareOptions.None);
    }
}
