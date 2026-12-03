namespace GoofyAhhTui.Common;

/// <summary>The games the main menu offers, in registration order.</summary>
public sealed class GameRegistry
{
    private readonly List<IGame> _games = [];

    public IReadOnlyList<IGame> Games => _games;

    public GameRegistry Add(IGame game)
    {
        _games.Add(game);

        return this;
    }
}
