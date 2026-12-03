using GoofyAhhTui.Common;
using GoofyAhhTui.Common.Ui;

namespace GoofyAhhTui.MathTest;

public sealed class MathTestGame : IGame
{
    private readonly Random _random;

    public MathTestGame(Random random) => _random = random;

    public string Name => "Math Test";

    public string Description => "Answer arithmetic questions against the clock of your patience.";

    public Screen CreateScreen() => new MathTestScreen(_random);
}
