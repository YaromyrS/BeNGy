using AppKit;
using BeNGy.Helpers;
using BeNGy.Mac;
using BeNGy.Models;
using BeNGy.Services;
using Foundation;

var preferences = new JsonPreferencesService(MacPaths.SettingsFile);

// Before any view reads its strings. AppKit takes the language from
// AppleLanguages (its own texts, and right to left for Arabic) when it starts,
// so set it before NSApplication.Init: set later, it applies from the next
// launch only.
var language = preferences.Get(PreferenceKeys.Language, PreferenceKeys.LanguageDefault);
AppLanguages.SystemLanguages = SystemAppleLanguages();
AppLanguages.Apply(language);
SetAppleLanguages(language);

NSApplication.Init();

var appDelegate = new AppDelegate(preferences);
NSApplication.SharedApplication.Delegate = appDelegate;
NSApplication.SharedApplication.Run();
GC.KeepAlive(appDelegate);

// The languages from System Settings, for the language picker. Read from the
// global domain: the app's own AppleLanguages is the one SetAppleLanguages wrote.
static string[] SystemAppleLanguages()
{
    var global = NSUserDefaults.StandardUserDefaults.PersistentDomainForName(NSUserDefaults.GlobalDomain);
    return global?.ObjectForKey(new NSString("AppleLanguages")) is NSArray languages
        ? languages.ToArray<NSString>().OfType<NSString>().Select(l => l.ToString()).ToArray()
        : [];
}

static void SetAppleLanguages(string code)
{
    var defaults = NSUserDefaults.StandardUserDefaults;
    if (AppLanguages.Translations.Any(l => l.Code == code))
        defaults.SetValueForKey(NSArray.FromStrings(code), new NSString("AppleLanguages"));
    else
        defaults.RemoveObject("AppleLanguages");
}
