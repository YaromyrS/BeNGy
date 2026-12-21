using BeNGy.Helpers;
using BeNGy.Linux;
using BeNGy.Models;
using BeNGy.Services;

var preferences = new JsonPreferencesService(XdgPaths.SettingsFile);

// Before any widget reads its strings.
AppLanguages.SystemLanguages = AppLanguages.FromPosixEnvironment(Environment.GetEnvironmentVariable);
AppLanguages.Apply(preferences.Get(PreferenceKeys.Language, PreferenceKeys.LanguageDefault));

return new BeNGyApplication(preferences).Run(args);
