using System.Reflection;
using BeNGy.CommandLine;
using BeNGy.Helpers;
using BeNGy.Linux;
using BeNGy.Models;
using BeNGy.Services;

// Before anything touches GTK: the command also runs without a display.
if (LaunchMode.IsCommand(args))
{
    return BranchProgram.Run(args,
        Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion);
}

var preferences = new JsonPreferencesService(XdgPaths.SettingsFile);

// Before any widget reads its strings.
AppLanguages.SystemLanguages = AppLanguages.FromPosixEnvironment(Environment.GetEnvironmentVariable);
AppLanguages.Apply(preferences.Get(PreferenceKeys.Language, PreferenceKeys.LanguageDefault));

return new BeNGyApplication(preferences).Run(args);
