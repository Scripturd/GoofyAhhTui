using GoofyAhhTui.Common;
using GoofyAhhTui.Common.Ui;

namespace GoofyAhhTui.HigherOrLower;

public sealed class HigherOrLowerGame : IGame
{
    private readonly Random _random;

    public HigherOrLowerGame(Random random) => _random = random;

    public string Name => "Higher or Lower";

    public string Description => "Guess the number in as few tries as you can.";

    public Screen CreateScreen() => new HigherOrLowerScreen(_random);
}
