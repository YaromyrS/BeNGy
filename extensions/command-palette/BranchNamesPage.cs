using BeNGy.CommandLine;
using BeNGy.Resources;
using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace BeNGy.CommandPalette;

/// <summary>A ticket and a title in the search box; below it the name with every prefix.</summary>
internal sealed partial class BranchNamesPage : DynamicListPage
{
    public static readonly IconInfo AppIcon = IconHelpers.FromRelativePath("Assets\\Icon.png");

    public BranchNamesPage()
    {
        Id = "YaromyrS.BeNGy.names";
        Icon = AppIcon;
        Title = "BeNGy";
        Name = Strings.Launcher_Description;
        PlaceholderText = "PROJ-123 Add user login";
        EmptyContent = new CommandItem(new NoOpCommand()) { Icon = AppIcon, Title = Strings.Launcher_Description, Subtitle = "PROJ-123 Add user login" };
    }

    public override void UpdateSearchText(string oldSearch, string newSearch) => RaiseItemsChanged();

    // The settings anew each time: this process outlives a visit to the app's settings.
    public override IListItem[] GetItems() =>
        [.. QuickEntry.Names(SearchText, SettingsFile.Read(SettingsFile.DefaultPath)).Select(entry => entry.Problem.Length == 0
            ? new ListItem(CopyName(entry.Name)) { Title = entry.Name }
            : new ListItem(new NoOpCommand()) { Title = entry.Name, Subtitle = entry.Problem, Icon = new IconInfo("\uE783") })];

    public static CopyTextCommand CopyName(string name) =>
        new(name) { Name = Strings.Copy_Copy, Result = CommandResult.ShowToast(Strings.Copy_Copied) };
}
