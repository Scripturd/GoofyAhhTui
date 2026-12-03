using GoofyAhhTui.Common.Ui;

namespace GoofyAhhTui.Common;

/// <summary>
///     Something the main menu can launch. A game supplies its own screen and therefore its own
///     entire layout — the shell imposes nothing.
/// </summary>
public interface IGame
{
    string Name { get; }

    /// <summary>One-line description shown beside the name in the menu.</summary>
    string Description { get; }

    /// <summary>Creates a fresh screen for a new play session.</summary>
    Screen CreateScreen();
}
