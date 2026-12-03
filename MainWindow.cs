using GoofyAhhTui.Common.Ui;
using Terminal.Gui.App;      // Application, IApplication
using Terminal.Gui.Input;    // Key, Command
using Terminal.Gui.ViewBase; // View, Pos, Dim
using Terminal.Gui.Views;    // Runnable, MenuBar, StatusBar, Shortcut, MessageBox

namespace GoofyAhhTui;

/// <summary>
///     The application chrome: a menu bar, a status bar, and one content region that screens live
///     in. It has no opinion about what a screen looks like.
/// </summary>
public sealed class MainWindow : Runnable
{
    private readonly StatusBar _status;
    private readonly Shortcut _hint;

    /// <summary>The region screens are shown in.</summary>
    public View Content { get; }

    public MainWindow()
    {
        Title = "GoofyAhhTui";

        MenuBar menu = new()
        {
            Menus =
            [
                new MenuBarItem("_File", [new MenuItem("_Quit", "", () => App?.RequestStop())]),
                new MenuBarItem("_Help", [new MenuItem("_About", "", ShowAbout)])
            ]
        };

        _hint = new Shortcut(Key.Empty, "", null);

        _status = new StatusBar();
        _status.Add(new Shortcut(Key.F1, "About", ShowAbout));
        _status.Add(new Shortcut(Application.GetDefaultKey(Command.Quit), "Quit", () => App?.RequestStop()));
        _status.Add(_hint);

        // Everything between the bars belongs to whichever screen is showing.
        // CanFocus matters: a container that cannot take focus blocks focus reaching anything
        // inside it, which leaves text fields and buttons dead to keyboard and mouse.
        Content = new View
        {
            Y = Pos.Bottom(menu),
            Width = Dim.Fill(),
            Height = Dim.Fill(_status),
            CanFocus = true
        };

        Add(menu, Content, _status);
    }

    /// <summary>Puts a screen's hint on the status bar.</summary>
    public void SetHint(string hint)
    {
        _hint.Title = hint;
        _status.SetNeedsDraw();
    }

    private void ShowAbout() =>
        MessageBox.Query(App!, "About", "GoofyAhhTui — built with Terminal.Gui v2.", "_OK");
}
