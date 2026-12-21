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
    /// built-in default), most speakers first. Each is listed under its own
    /// name, so it can be found whatever language the interface is in now.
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
        new("id", "Bahasa Indonesia"),
        new("ur", "اردو"),
        new("de", "Deutsch"),
        new("ja", "日本語"),
        new("vi", "Tiếng Việt"),
        new("tr", "Türkçe"),
        new("fil", "Filipino"),
        new("ko", "한국어"),
        new("fa", "فارسی"),
        new("ms", "Bahasa Melayu"),
        new("it", "Italiano"),
        new("th", "ไทย"),
        new("pl", "Polski"),
        new("uk", "Українська"),
        new("zh-Hant", "繁體中文"),
        new("nl", "Nederlands"),
        new("ro", "Română"),
        new("el", "Ελληνικά"),
        new("hu", "Magyar"),
        new("sv", "Svenska"),
        new("cs", "Čeština"),
        new("he", "עברית"),
        new("ca", "Català"),
        // Written in Latin script; "sr" also covers sr-Cyrl, which falls back to it.
        new("sr", "Srpski"),
        new("bg", "Български"),
        new("sk", "Slovenčina"),
        new("da", "Dansk"),
        new("fi", "Suomi"),
        new("hr", "Hrvatski"),
        new("nb", "Norsk bokmål"),
        new("lt", "Lietuvių"),
    ];

    /// <summary>
    /// The user's languages from the system settings, most preferred first, as
    /// language tags ("uk-UA", "en-US"). Each platform fills it in at startup;
    /// the language picker lists these languages first.
    /// </summary>
    public static IReadOnlyList<string> SystemLanguages { get; set; } = [];

    // Older or broader tags whose parent chain does not reach a translation.
    private static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["zh"] = "zh-Hans",
        ["no"] = "nb",
        ["nn"] = "nb",
        ["tl"] = "fil",
        ["iw"] = "he",
        ["in"] = "id",
    };

    /// <summary>
    /// The translation a language tag such as "pt-BR", "zh-TW" or "nn-NO" reads
    /// best in, or null when there is none.
    /// </summary>
    public static LanguageOption? Match(string? tag)
    {
        if (string.IsNullOrWhiteSpace(tag)) return null;

        CultureInfo culture;
        try
        {
            culture = CultureInfo.GetCultureInfo(tag.Trim());
        }
        catch (CultureNotFoundException)
        {
            return null;
        }

        for (var c = culture; !string.IsNullOrEmpty(c.Name); c = c.Parent)
        {
            var name = Aliases.GetValueOrDefault(c.Name, c.Name);
            var match = Translations.FirstOrDefault(l => string.Equals(l.Code, name, StringComparison.OrdinalIgnoreCase));
            if (match is not null) return match;
        }
        return null;
    }

    /// <summary>
    /// The translations in the order the language picker shows them: the
    /// <paramref name="preferred"/> ones in that order, then the rest, most
    /// speakers first. Someone who reads one of the big languages, or set
    /// theirs in the system, finds it at the top.
    /// </summary>
    public static IReadOnlyList<LanguageOption> InPickerOrder(IEnumerable<string> preferred)
    {
        var (mine, others) = InPickerGroups(preferred);
        return [.. mine, .. others];
    }

    /// <summary>
    /// <see cref="InPickerOrder"/> as its two groups, which the picker
    /// separates with a line: the <paramref name="preferred"/> translations,
    /// and the others.
    /// </summary>
    public static (IReadOnlyList<LanguageOption> Mine, IReadOnlyList<LanguageOption> Others) InPickerGroups(IEnumerable<string> preferred)
    {
        var mine = new List<LanguageOption>();
        foreach (var tag in preferred)
        {
            if (Match(tag) is { } match && !mine.Contains(match))
                mine.Add(match);
        }
        return (mine, [.. Translations.Except(mine)]);
    }

    /// <summary>
    /// The languages of a POSIX locale environment (Linux): LANGUAGE, a list in
    /// order of preference, then LC_ALL, LC_MESSAGES and LANG. Turns
    /// "uk_UA.UTF-8" into "uk-UA" and "sr_RS@latin" into "sr-Latn-RS"; skips
    /// "C" and "POSIX".
    /// </summary>
    public static IReadOnlyList<string> FromPosixEnvironment(Func<string, string?> getVariable)
    {
        var tags = new List<string>();
        var values = (getVariable("LANGUAGE") ?? "").Split(':')
            .Concat([getVariable("LC_ALL"), getVariable("LC_MESSAGES"), getVariable("LANG")]);
        foreach (var value in values)
        {
            if (PosixToTag(value) is { } tag && !tags.Contains(tag, StringComparer.OrdinalIgnoreCase))
                tags.Add(tag);
        }
        return tags;
    }

    private static string? PosixToTag(string? locale)
    {
        if (string.IsNullOrWhiteSpace(locale)) return null;

        // language[_territory][.codeset][@modifier]
        var at = locale.IndexOf('@');
        var modifier = at >= 0 ? locale[(at + 1)..] : "";
        var rest = at >= 0 ? locale[..at] : locale;
        var dot = rest.IndexOf('.');
        if (dot >= 0) rest = rest[..dot];
        if (rest.Length == 0 || rest is "C" or "POSIX") return null;

        var parts = rest.Split('_', 2);
        var script = modifier.ToLowerInvariant() switch
        {
            "latin" => "Latn",
            "cyrillic" => "Cyrl",
            _ => null,
        };
        return string.Join('-', new[] { parts[0], script, parts.Length > 1 ? parts[1] : null }.Where(p => !string.IsNullOrEmpty(p)));
    }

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

    /// <summary>True when the interface language is written right to left (Arabic, Persian, Hebrew, Urdu).</summary>
    public static bool IsRightToLeft => CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;
}
