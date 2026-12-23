using BeNGy.CommandLine;
using Microsoft.CommandPalette.Extensions.Toolkit;

namespace BeNGy.CommandPalette;

/// <summary>
/// On Command Palette's first page: when what was typed there is a ticket and a
/// title, the name with the default prefix. An item without a title isn't shown.
/// </summary>
internal sealed partial class TypedTicketItem : FallbackCommandItem
{
    public TypedTicketItem() : base(new NoOpCommand(), "BeNGy", "YaromyrS.BeNGy.typed") => Hide();

    public override void UpdateQuery(string query)
    {
        var (ticket, title) = QuickEntry.Split(query);
        if (ticket.Length > 0 && title.Length > 0
            && QuickEntry.Names(query, SettingsFile.Read(SettingsFile.DefaultPath))[0] is { Problem: "" } entry)
        {
            Command = BranchNamesPage.CopyName(entry.Name);
            Title = entry.Name;
            Subtitle = "BeNGy";
            Icon = BranchNamesPage.AppIcon;
        }
        else
        {
            Hide();
        }
    }

    private void Hide()
    {
        Command = new NoOpCommand();
        Title = string.Empty;
        Subtitle = string.Empty;
    }
}
