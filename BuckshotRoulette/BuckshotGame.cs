using GoofyAhhTui.Common;
using GoofyAhhTui.Common.Ui;

namespace GoofyAhhTui.BuckshotRoulette;

public sealed class BuckshotGame : IGame
{
    private readonly Random _random;

    public BuckshotGame(Random random) => _random = random;

    public string Name => "Buckshot Roulette";

    public string Description => "Trade shots with the dealer. Live or blank?";

    public Screen CreateScreen() => new BuckshotScreen(_random);
}
