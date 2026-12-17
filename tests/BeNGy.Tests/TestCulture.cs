using System.Globalization;
using System.Runtime.CompilerServices;

namespace BeNGy.Tests;

/// <summary>
/// The tests check English texts: run them in English whatever the language of
/// the machine they run on.
/// </summary>
internal static class TestCulture
{
    [ModuleInitializer]
    internal static void UseEnglish()
    {
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("en");
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
    }
}

/// <summary>Tests that change the process-wide UI culture run one at a time.</summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class CultureCollection
{
    public const string Name = "UI culture";
}
