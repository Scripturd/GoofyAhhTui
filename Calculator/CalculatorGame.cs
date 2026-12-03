using GoofyAhhTui.Common;
using GoofyAhhTui.Common.Ui;

namespace GoofyAhhTui.Calculator;

public sealed class CalculatorGame : IGame
{
    public string Name => "Calculator";

    public string Description => "Add, subtract, multiply and divide two numbers.";

    public Screen CreateScreen() => new CalculatorScreen();
}
