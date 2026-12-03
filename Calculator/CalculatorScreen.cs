using GoofyAhhTui.Common;
using GoofyAhhTui.Common.Ui;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace GoofyAhhTui.Calculator;

/// <summary>
///     A live calculator form: pick an operation, type two numbers, see the result. Owns its own
///     layout — a form, not a log.
/// </summary>
/// <remarks>
///     Event-driven: the result recomputes on every keystroke and every operation change, so there
///     is no "ask, wait, answer" sequence at all.
/// </remarks>
public sealed class CalculatorScreen : Screen
{
    private readonly OptionSelector _operation;
    private readonly TextField _left;
    private readonly TextField _right;
    private readonly Label _result;

    public CalculatorScreen()
    {
        Label heading = new() { X = Pos.Center(), Y = 1, Text = "Calculator" };

        _operation = new OptionSelector
        {
            X = Pos.Center(),
            Y = 3,
            Labels = System.Enum.GetNames<Operation>()
        };

        Label leftLabel = new() { X = Pos.Center() - 14, Y = Pos.Bottom(_operation) + 1, Text = "First  " };
        _left = new TextField { X = Pos.Right(leftLabel), Y = Pos.Top(leftLabel), Width = 14, Text = "0" };

        Label rightLabel = new() { X = Pos.Left(leftLabel), Y = Pos.Bottom(leftLabel) + 1, Text = "Second " };
        _right = new TextField { X = Pos.Right(rightLabel), Y = Pos.Top(rightLabel), Width = 14, Text = "0" };

        _result = new Label
        {
            X = Pos.Center(),
            Y = Pos.Bottom(_right) + 2,
            Width = Dim.Fill(4),
            TextAlignment = Alignment.Center
        };

        Button back = new() { X = Pos.Center(), Y = Pos.AnchorEnd(1), Text = "_Back to menu" };
        back.Accepted += (_, _) => Close();

        // Recompute on any change — no prompting, no waiting.
        _operation.ValueChanged += (_, _) => Recalculate();
        _left.TextChanged += (_, _) => Recalculate();
        _right.TextChanged += (_, _) => Recalculate();

        Add(heading, _operation, leftLabel, _left, rightLabel, _right, _result, back);
    }

    public override string StatusHint => "Esc  Back to menu";

    public override void OnShown()
    {
        Recalculate();
        _left.SetFocus();
    }

    protected override bool OnKeyDown(Key key)
    {
        if (key == Key.Esc)
        {
            Close();

            return true;
        }

        return base.OnKeyDown(key);
    }

    private void Recalculate()
    {
        if (!double.TryParse(_left.Text, out double a) || !double.TryParse(_right.Text, out double b))
        {
            Show("Enter two numbers.");

            return;
        }

        Operation operation = (Operation) (_operation.Value ?? 0);

        switch (operation)
        {
            case Operation.Addition:
                Show($"{a} + {b} = {a + b}");

                break;
            case Operation.Substraction:
                Show($"{a} - {b} = {a - b}");

                break;
            case Operation.Multiplication:
                Show($"{a} * {b} = {a * b}");

                break;
            case Operation.Division when b == 0:
                Show("Cannot divide by zero.");

                break;
            case Operation.Division:
                Show($"{a} / {b} = {a / b}");

                break;
            default:
                Show(string.Empty);

                break;
        }
    }

    private void Show(string text)
    {
        _result.Text = text;
        _result.SetNeedsDraw();
    }
}
