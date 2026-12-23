using System.Runtime.Serialization;
using BeNGy.CommandLine;
using BeNGy.Models;
using BeNGy.Services;
using Microsoft.VisualStudio.Extensibility.UI;

namespace BeNGy.VisualStudio;

/// <summary>What the window (BranchControl.xaml) shows and what is typed into it.</summary>
[DataContract]
internal sealed class BranchForm(BranchSettings settings) : NotifyPropertyChangedObject
{
    private string _prefix = settings.Prefix;
    private string _ticket = string.Empty;
    private string _title = string.Empty;
    private string _name = string.Empty;
    private string _problem = string.Empty;

    [DataMember]
    public IReadOnlyList<string> Prefixes { get; } = PrefixCatalog.Parse(settings.Prefixes).Prepend(settings.Prefix).Distinct().ToList();

    [DataMember]
    public string Prefix
    {
        get => _prefix;
        set { if (SetProperty(ref _prefix, value)) Update(); }
    }

    [DataMember]
    public string Ticket
    {
        get => _ticket;
        set { if (SetProperty(ref _ticket, value)) Update(); }
    }

    [DataMember]
    public string Title
    {
        get => _title;
        set { if (SetProperty(ref _title, value)) Update(); }
    }

    /// <summary>Empty while there is neither a ticket nor a title.</summary>
    [DataMember]
    public string Name { get => _name; private set => SetProperty(ref _name, value); }

    /// <summary>Why git would refuse the name, or did.</summary>
    [DataMember]
    public string Problem { get => _problem; private set => SetProperty(ref _problem, value); }

    public bool CanCreate => Name.Length > 0 && Problem.Length == 0;

    public void Refused(string answer) => Problem = answer.Trim();

    /// <summary>
    /// The same form for the next window: Visual Studio stops listening to a form once
    /// its window has closed, so in a second one the name would no longer follow the typing.
    /// </summary>
    public BranchForm Again() => new(settings) { Prefix = Prefix, Ticket = Ticket, Title = Title, Problem = Problem };

    private void Update()
    {
        Name = new BranchNameGenerator().Generate(new BranchInput
        {
            Prefix = Prefix,
            TicketNumber = Ticket.Trim(),
            Title = Title,
            TitleFormat = settings.TitleFormat,
            PrefixTicketSeparator = settings.PrefixTicketSeparator,
            TicketTitleSeparator = settings.TicketTitleSeparator,
        });
        Problem = Name.Length == 0 ? string.Empty : new GitValidator().Validate(Name).ErrorMessage;
    }
}
