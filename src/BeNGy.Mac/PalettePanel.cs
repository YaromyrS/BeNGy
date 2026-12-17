using System.ComponentModel;
using AppKit;
using BeNGy.Resources;
using BeNGy.ViewModels;
using CoreGraphics;
using Foundation;

namespace BeNGy.Mac;

/// <summary>
/// The palette: a floating panel with prefix, ticket and title in and the
/// branch name out. Mirrors <see cref="MainViewModel"/> both ways; the view
/// model does all the work. Return copies, Escape and the close button hide.
/// </summary>
internal sealed class PalettePanel : NSPanel
{
    private const float Width = 560;

    private readonly MainViewModel _vm;
    private readonly NSStackView _stack;
    private readonly NSPopUpButton _prefix;
    private readonly NSTextField _ticket;
    private readonly NSTextField _title;
    private readonly NSTextField _preview;
    private readonly NSButton _copy;
    private readonly NSTextField _warning;
    private string[] _prefixes = [];

    // Set while the view model's values are written into the controls.
    private bool _syncing;

    public PalettePanel(MainViewModel vm)
        : base(new CGRect(0, 0, Width, 200),
               NSWindowStyle.Titled | NSWindowStyle.Closable | NSWindowStyle.FullSizeContentView,
               NSBackingStore.Buffered, false)
    {
        _vm = vm;

        Title = "BeNGy";
        TitlebarAppearsTransparent = true;
        FloatingPanel = true;
        Level = NSWindowLevel.Floating;
        HidesOnDeactivate = false;
        CollectionBehavior = NSWindowCollectionBehavior.MoveToActiveSpace | NSWindowCollectionBehavior.FullScreenAuxiliary;
        ReleaseWhenClosed(false); // closing only hides it

        _prefix = new NSPopUpButton(CGRect.Empty, false) { ToolTip = Strings.Palette_PrefixPicker };

        _ticket = new NSTextField
        {
            PlaceholderString = "PROJ-123",
            ToolTip = Strings.Palette_TicketNumber,
            BaseWritingDirection = NSWritingDirection.LeftToRight, // ticket keys are Latin in every language
        };
        _ticket.SetContentHuggingPriorityForOrientation(1, NSLayoutConstraintOrientation.Horizontal);

        _title = new NSTextField
        {
            PlaceholderString = Strings.Palette_TitlePlaceholder,
            ToolTip = Strings.Palette_BranchTitle,
        };

        _preview = NSTextField.CreateLabel(string.Empty);
        _preview.Font = NSFont.MonospacedSystemFont(13, NSFontWeight.Regular)!;
        _preview.Selectable = true;
        _preview.LineBreakMode = NSLineBreakMode.TruncatingMiddle;
        _preview.BaseWritingDirection = NSWritingDirection.LeftToRight; // a branch name reads left to right
        _preview.SetContentHuggingPriorityForOrientation(1, NSLayoutConstraintOrientation.Horizontal);
        _preview.SetContentCompressionResistancePriority(1, NSLayoutConstraintOrientation.Horizontal);

        _copy = NSButton.CreateButton(vm.CopyButtonText, OnCopyClicked);
        _copy.KeyEquivalent = "\r"; // Return copies from any field
        _copy.ToolTip = Strings.Palette_CopyToClipboard;

        _warning = NSTextField.CreateWrappingLabel(string.Empty);
        _warning.TextColor = NSColor.SystemOrange;
        _warning.Hidden = true;

        var inputs = Row(_prefix, _ticket);
        var output = Row(_preview, _copy);
        _stack = NSStackView.FromViews([inputs, _title, output, _warning]);
        _stack.Orientation = NSUserInterfaceLayoutOrientation.Vertical;
        _stack.Alignment = NSLayoutAttribute.Leading;
        _stack.Spacing = 12;
        _stack.EdgeInsets = new NSEdgeInsets(36, 20, 20, 20); // the top clears the title bar
        _stack.TranslatesAutoresizingMaskIntoConstraints = false;
        LayoutDirection.Apply(_stack, inputs, output, _prefix, _title, _copy, _warning);

        var content = ContentView!;
        content.AddSubview(_stack);
        NSLayoutConstraint.ActivateConstraints([
            _stack.LeadingAnchor.ConstraintEqualTo(content.LeadingAnchor),
            _stack.TrailingAnchor.ConstraintEqualTo(content.TrailingAnchor),
            _stack.TopAnchor.ConstraintEqualTo(content.TopAnchor),
            _stack.WidthAnchor.ConstraintEqualTo(Width),
        ]);
        foreach (var view in new NSView[] { inputs, _title, output, _warning })
        {
            NSLayoutConstraint.ActivateConstraints([
                view.LeadingAnchor.ConstraintEqualTo(_stack.LeadingAnchor, 20),
                view.TrailingAnchor.ConstraintEqualTo(_stack.TrailingAnchor, -20),
            ]);
        }

        Wire();
        SyncPrefixes();
        SyncAll();
    }

    /// <summary>Shows the palette, focus in the ticket field.</summary>
    public void Present()
    {
        if (!IsVisible)
            Center();
        MakeKeyAndOrderFront(this);
        MakeFirstResponder(_ticket);
    }

    // Escape. NSResponder's cancelOperation: has no binding, so export it.
    [Export("cancelOperation:")]
    private void CancelOperation(NSObject? sender) => _vm.DismissCommand.Execute(null);

    private static NSStackView Row(NSView first, NSView second)
    {
        var row = NSStackView.FromViews([first, second]);
        row.Orientation = NSUserInterfaceLayoutOrientation.Horizontal;
        row.Spacing = 8;
        return row;
    }

    private void Wire()
    {
        _ticket.Changed += (_, _) => { if (!_syncing) _vm.TicketNumber = _ticket.StringValue; };
        _title.Changed += (_, _) => { if (!_syncing) _vm.Title = _title.StringValue; };
        _prefix.Activated += (_, _) =>
        {
            var index = (int)_prefix.IndexOfSelectedItem;
            if (!_syncing && index >= 0 && index < _prefixes.Length)
                _vm.Prefix = _prefixes[index];
        };

        // The close button hides like Escape: BeNGy keeps running in the menu bar.
        WillClose += (_, _) =>
        {
            if (!_syncing) _vm.DismissCommand.Execute(null);
        };

        _vm.PropertyChanged += OnViewModelChanged;
        _vm.PrefixOptions.CollectionChanged += (_, _) => SyncPrefixes();
        _vm.CopyCommand.CanExecuteChanged += (_, _) => _copy.Enabled = _vm.CopyCommand.CanExecute(null);
    }

    private void OnCopyClicked()
    {
        if (_vm.CopyCommand.CanExecute(null))
            _vm.CopyCommand.Execute(null);
    }

    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(MainViewModel.Prefix):
                SyncPrefixSelection();
                break;
            case nameof(MainViewModel.TicketNumber):
                SyncText(_ticket, _vm.TicketNumber);
                break;
            case nameof(MainViewModel.Title):
                SyncText(_title, _vm.Title);
                break;
            case nameof(MainViewModel.GeneratedBranchName):
                _preview.StringValue = _vm.GeneratedBranchName;
                break;
            case nameof(MainViewModel.ValidationMessage):
                SyncWarning();
                break;
            case nameof(MainViewModel.CopyButtonText):
                _copy.Title = _vm.CopyButtonText;
                break;
        }
    }

    private void SyncAll()
    {
        SyncPrefixSelection();
        SyncText(_ticket, _vm.TicketNumber);
        SyncText(_title, _vm.Title);
        _preview.StringValue = _vm.GeneratedBranchName;
        _copy.Title = _vm.CopyButtonText;
        _copy.Enabled = _vm.CopyCommand.CanExecute(null);
        SyncWarning();
    }

    private void SyncWarning()
    {
        _warning.StringValue = _vm.ValidationMessage;
        _warning.Hidden = _vm.IsValid;
        FitToContent();
    }

    /// <summary>Grows or shrinks the panel with the warning, keeping its top edge.</summary>
    private void FitToContent()
    {
        _stack.LayoutSubtreeIfNeeded();
        var height = _stack.FittingSize.Height;
        var frame = Frame;
        var content = ContentRectFor(frame);
        var delta = height - content.Height;
        if (Math.Abs(delta) < 0.5) return;
        SetFrame(new CGRect(frame.X, frame.Y - delta, frame.Width, frame.Height + delta), display: true);
    }

    private void SyncPrefixes()
    {
        _prefixes = [.. _vm.PrefixOptions];
        _syncing = true;
        try
        {
            _prefix.RemoveAllItems();
            _prefix.AddItems(_prefixes);
        }
        finally { _syncing = false; }
        SyncPrefixSelection();
    }

    private void SyncPrefixSelection()
    {
        var index = Array.IndexOf(_prefixes, _vm.Prefix);
        if (index >= 0)
            _prefix.SelectItem(index);
    }

    private static void SyncText(NSTextField field, string text)
    {
        if (field.StringValue != text)
            field.StringValue = text;
    }
}
