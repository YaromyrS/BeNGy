using System.Reflection;
using BeNGy.CommandLine;

var version = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;
return BranchProgram.Run(args, version);
