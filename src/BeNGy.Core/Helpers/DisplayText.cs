using System.Globalization;
using System.Text;

namespace BeNGy.Helpers;

/// <summary>Text changes made for display only, never for branch names.</summary>
public static class DisplayText
{
    private const char CombiningAcute = '\u0301';

    /// <summary>
    /// Capitals by the rules of the given language. Invariant casing gets two
    /// of them wrong: Turkish and Azerbaijani i becomes I instead of İ, and
    /// Greek keeps its accents, which Greek capitals drop (Εμφάνιση → ΕΜΦΑΝΙΣΗ).
    /// </summary>
    public static string Uppercase(string text, CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(culture);

        if (culture.TwoLetterISOLanguageName != "el")
            return text.ToUpper(culture);

        // The accent goes before casing: ΐ has no single capital, ϊ does (Ϊ).
        // The diaeresis stays (πρωτεΐνη → ΠΡΩΤΕΪΝΗ), and so do accents on
        // Latin letters in a Greek sentence.
        var decomposed = text.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        var letter = '\0';
        foreach (var c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                letter = c;
            else if (c == CombiningAcute && IsGreek(letter))
                continue;
            builder.Append(c);
        }
        return builder.ToString().Normalize(NormalizationForm.FormC).ToUpper(culture);
    }

    private static bool IsGreek(char c) => c is >= '\u0370' and <= '\u03FF' or >= '\u1F00' and <= '\u1FFF';
}
