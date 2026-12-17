using AppKit;
using BeNGy.Helpers;
using BeNGy.Mac;
using BeNGy.Models;
using BeNGy.Services;
using Foundation;

var preferences = new JsonPreferencesService(MacPaths.SettingsFile);

// Before any view reads its strings. AppKit takes the language from
// AppleLanguages: its own texts, and right to left for Arabic.
var language = preferences.Get(PreferenceKeys.Language, PreferenceKeys.LanguageDefault);
AppLanguages.Apply(language);

NSApplication.Init();
SetAppleLanguages(language);

var appDelegate = new AppDelegate(preferences);
NSApplication.SharedApplication.Delegate = appDelegate;
NSApplication.SharedApplication.Run();
GC.KeepAlive(appDelegate);

static void SetAppleLanguages(string code)
{
    var defaults = NSUserDefaults.StandardUserDefaults;
    if (AppLanguages.Translations.Any(l => l.Code == code))
        defaults.SetValueForKey(NSArray.FromStrings(code), new NSString("AppleLanguages"));
    else
        defaults.RemoveObject("AppleLanguages");
}
