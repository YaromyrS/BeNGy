using BeNGy.CommandLine;
using BeNGy.CommandPalette;
using BeNGy.Helpers;
using Microsoft.CommandPalette.Extensions;
using Shmuelie.WinRTServer;
using Shmuelie.WinRTServer.CsWinRT;

// Command Palette starts this as a COM server (Package.appxmanifest) and ends it by
// disposing of the extension. Started in any other way it has nothing to show.
if (args is not ["-RegisterProcessAsComServer", ..]) return;

AppLanguages.Apply(SettingsFile.Read(SettingsFile.DefaultPath).Language);

using var disposed = new ManualResetEvent(false);
var extension = new BeNGyExtension(disposed);
var server = new ComServer();
server.RegisterClass<BeNGyExtension, IExtension>(() => extension);
server.Start();
disposed.WaitOne();
server.Stop();
server.UnsafeDispose();
