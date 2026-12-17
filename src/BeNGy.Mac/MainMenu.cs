using AppKit;
using ObjCRuntime;

namespace BeNGy.Mac;

/// <summary>
/// A menu bar app shows no menus, but text fields only get Cmd+C, Cmd+V,
/// Cmd+A and undo through the main menu's key equivalents.
/// </summary>
internal static class MainMenu
{
    public static NSMenu Create(Action showSettings)
    {
        var appMenu = new NSMenu("BeNGy");
        appMenu.AddItem(new NSMenuItem("Settings…", ",", (_, _) => showSettings()));
        appMenu.AddItem(NSMenuItem.SeparatorItem);
        appMenu.AddItem(new NSMenuItem("Quit BeNGy", new Selector("terminate:"), "q"));

        var edit = new NSMenu("Edit");
        edit.AddItem(new NSMenuItem("Undo", new Selector("undo:"), "z"));
        edit.AddItem(new NSMenuItem("Redo", new Selector("redo:"), "Z"));
        edit.AddItem(NSMenuItem.SeparatorItem);
        edit.AddItem(new NSMenuItem("Cut", new Selector("cut:"), "x"));
        edit.AddItem(new NSMenuItem("Copy", new Selector("copy:"), "c"));
        edit.AddItem(new NSMenuItem("Paste", new Selector("paste:"), "v"));
        edit.AddItem(new NSMenuItem("Select All", new Selector("selectAll:"), "a"));

        var main = new NSMenu();
        main.AddItem(new NSMenuItem("BeNGy") { Submenu = appMenu });
        main.AddItem(new NSMenuItem("Edit") { Submenu = edit });
        return main;
    }
}
