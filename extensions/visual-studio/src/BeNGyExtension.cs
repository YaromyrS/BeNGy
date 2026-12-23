using System.Globalization;
using BeNGy.Resources;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.Extensibility;

namespace BeNGy.VisualStudio;

[VisualStudioContribution]
internal sealed class BeNGyExtension : Extension
{
    // The window is in English; without this BeNGy.Core would explain problems in the system's language.
    static BeNGyExtension() => Strings.Culture = CultureInfo.GetCultureInfo("en");

    public override ExtensionConfiguration ExtensionConfiguration => new()
    {
        Metadata = new(
            id: "YaromyrS.BeNGy.VisualStudio",
            version: ExtensionAssemblyVersion,
            publisherName: "YaromyrS",
            displayName: "BeNGy: Git Branch Names",
            description: "Turns a ticket and a title into a branch name in your team's format, checks it against Git's rules and creates the branch.")
        {
            MoreInfo = "https://getbengy.vercel.app",
            License = "LICENSE.txt",
            Icon = "icon.png",
            Tags = ["git", "branch", "ticket", "jira", "naming"],
        },
    };

    protected override void InitializeServices(IServiceCollection serviceCollection) => base.InitializeServices(serviceCollection);
}
