using System.Globalization;

namespace BeNGy.Helpers;

/// <summary>A language BeNGy's interface is translated into.</summary>
/// <param name="Code">Culture name, or empty for "follow the system".</param>
/// <param name="Label">What the language picker shows.</param>
public sealed record LanguageOption(string Code, string Label)
{
    // The settings picker compares and displays items through these.
    public override string ToString() => Label;
}

/// <summary>
/// The interface languages and switching between them. A language applies from
/// the next start: the views read their strings once, when they are built.
/// </summary>
public static class AppLanguages
{
    /// <summary>
    /// Culture names with Resources\Strings.&lt;name&gt;.resx (English is the
    /// built-in default). Each is listed under its own name, so it can be found
    /// whatever language the interface is in now.
    /// </summary>
    public static IReadOnlyList<LanguageOption> Translations { get; } =
    [
        new("en", "English"),
        new("zh-Hans", "简体中文"),
        new("hi", "हिन्दी"),
        new("es", "Español"),
        new("ar", "العربية"),
        new("fr", "Français"),
        new("bn", "বাংলা"),
        new("pt", "Português"),
        new("uk", "Українська"),
        new("id", "Bahasa Indonesia"),
    ];

    /// <summary>
    /// The language on screen: the code <see cref="Apply"/> put in place at
    /// startup, or "" while the system's language is in use.
    /// </summary>
    public static string Active { get; private set; } = string.Empty;

    /// <summary>
    /// Makes <paramref name="code"/> the interface language of this process.
    /// Call it once, before any view is built. Empty or unknown codes leave the
    /// system's language in place; a system language without a translation
    /// falls back to English.
    /// </summary>
    public static void Apply(string? code)
    {
        if (string.IsNullOrEmpty(code) || !Translations.Any(l => l.Code == code))
        {
            Active = string.Empty;
            return;
        }

        var culture = CultureInfo.GetCultureInfo(code);
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentUICulture = culture;
        Active = code;
    }

    /// <summary>True when the interface language is written right to left (Arabic).</summary>
    public static bool IsRightToLeft => CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;
}
