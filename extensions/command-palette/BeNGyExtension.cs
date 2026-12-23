using System.Runtime.InteropServices;
using BeNGy.Resources;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace BeNGy.CommandPalette;

// The same class id is in Package.appxmanifest, twice.
[Guid("221C5214-3CC9-4B1F-8578-B8F3A8BDD0A5")]
public sealed partial class BeNGyExtension(ManualResetEvent disposed) : IExtension, IDisposable
{
    private readonly BeNGyCommands _commands = new();

    public object? GetProvider(ProviderType providerType) => providerType == ProviderType.Commands ? _commands : null;

    public void Dispose() => disposed.Set();
}

public sealed partial class BeNGyCommands : CommandProvider
{
    private readonly ICommandItem[] _commands = [new CommandItem(new BranchNamesPage()) { Title = "BeNGy", Subtitle = Strings.Launcher_Description }];
    private readonly IFallbackCommandItem[] _fallbacks = [new TypedTicketItem()];

    public BeNGyCommands()
    {
        Id = "YaromyrS.BeNGy";
        DisplayName = "BeNGy";
        Icon = BranchNamesPage.AppIcon;
    }

    public override ICommandItem[] TopLevelCommands() => _commands;

    public override IFallbackCommandItem[] FallbackCommands() => _fallbacks;
}
