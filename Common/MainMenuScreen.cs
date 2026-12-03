using System.Collections.ObjectModel;
using GoofyAhhTui.Common.Ui;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace GoofyAhhTui.Common;

/// <summary>
///     The top-level menu: pick a game, play it, come back here when it closes.
/// </summary>
/// <remarks>
///     Event-driven — no loop. Choosing an entry pushes that game's screen; when the screen closes
///     the shell pops back here on its own.
/// </remarks>
public sealed class MainMenuScreen : Screen
{
    private readonly GameRegistry _registry;
    private readonly ListView _list;
    private readonly Label _description;

    public MainMenuScreen(GameRegistry registry)
    {
        _registry = registry;

        Label heading = new()
        {
            X = Pos.Center(),
            Y = 1,
            Text = "GoofyAhhTui"
        };

        ObservableCollection<string> names = new(_registry.Games.Select(g => g.Name).ToList());

        _list = new ListView
        {
            X = Pos.Center(),
            Y = 3,
            Width = 40,
            Height = Dim.Fill(2),
            CanFocus = true
        };

        _list.SetSource(names);

        _description = new Label
        {
            X = Pos.Center(),
            Y = Pos.AnchorEnd(1),
            Width = Dim.Fill(4),
            TextAlignment = Alignment.Center
        };

        // Enter on the list starts the highlighted game; the mouse handler below starts it
        // on a single click.
        _list.Accepted += (_, _) => Launch();
        _list.ValueChanged += (_, _) => ShowDescription();   // IValue<int?>, not a guessed name

        // Make the highlight follow the pointer. ListView ships with
        // MouseHighlightStates = None and reports no motion, so both have to be asked for:
        // tracking to get move events at all, then map the row under the cursor to the
        // selection — which is what actually draws the highlight.
        _list.MousePositionTracking = true;
        _list.MouseEvent += (_, mouse) => OnListMouse(mouse);

        Add(heading, _list, _description);
    }

    public override string StatusHint => "Click or Enter  Play";

    public override void OnShown()
    {
        ShowDescription();
        _list.SetFocus();
    }

    private void ShowDescription()
    {
        IGame? game = Selected();
        _description.Text = game?.Description ?? string.Empty;
        _description.SetNeedsDraw();
    }

    /// <summary>
    ///     Moves the selection to the row under the pointer so the highlight tracks it, and starts
    ///     that game on a single click.
    /// </summary>
    private void OnListMouse(Mouse mouse)
    {
        if (mouse.Position is not { } position)
        {
            return;
        }

        // Position is relative to the view; Viewport.Y is how far the list has scrolled.
        int index = _list.Viewport.Y + position.Y;

        if (index < 0 || index >= _registry.Games.Count)
        {
            return;
        }

        if (_list.SelectedItem != index)
        {
            _list.SelectedItem = index;
            _list.SetNeedsDraw();
        }

        if (mouse.IsSingleClicked)
        {
            // Claim the click so the list does not also treat it as a plain selection.
            mouse.Handled = true;

            Launch();
        }
    }

    private IGame? Selected()
    {
        // SelectedItem is int? and starts null, so default to the first entry.
        int index = _list.SelectedItem ?? 0;

        return index >= 0 && index < _registry.Games.Count ? _registry.Games[index] : null;
    }

    private void Launch()
    {
        if (Selected() is { } game)
        {
            Shell.Push(game.CreateScreen());
        }
    }
}
