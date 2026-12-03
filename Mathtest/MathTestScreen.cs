using GoofyAhhTui.Common;
using GoofyAhhTui.Common.Ui;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace GoofyAhhTui.MathTest;

/// <summary>
///     Arithmetic drill. The question and running score stay on screen; answers go in a field.
/// </summary>
public sealed class MathTestScreen : Screen
{
    private readonly Random _random;

    private readonly Label _progress = new();
    private readonly Label _question = new();
    private readonly LogView _log = new();
    private readonly TextField _answer = new() { Width = 12 };
    private readonly Button _submit = new() { Text = "_Answer" };
    private readonly Button _again = new() { Text = "Play _again", Visible = false };

    private int _total;
    private int _asked;
    private int _correct;
    private int _expected;
    private bool _over;

    public MathTestScreen(Random random)
    {
        _random = random;

        Label heading = new() { X = Pos.Center(), Y = 0, Text = "Math Test" };

        _progress.X = Pos.Center();
        _progress.Y = 1;
        _progress.Width = Dim.Fill(2);
        _progress.TextAlignment = Alignment.Center;

        _question.X = Pos.Center();
        _question.Y = 3;
        _question.Width = Dim.Fill(2);
        _question.TextAlignment = Alignment.Center;

        _log.X = 0;
        _log.Y = 5;
        _log.Width = Dim.Fill();
        _log.Height = Dim.Fill(3);

        _answer.X = 0;
        _answer.Y = Pos.AnchorEnd(2);

        _submit.X = Pos.Right(_answer) + 2;
        _submit.Y = Pos.AnchorEnd(2);

        _again.X = Pos.Right(_submit) + 2;
        _again.Y = Pos.AnchorEnd(2);

        Button back = new() { X = Pos.AnchorEnd(), Y = Pos.AnchorEnd(2), Text = "_Back to menu" };

        _submit.Accepted += (_, _) => Submit();
        _answer.Accepted += (_, _) => Submit();
        _again.Accepted += (_, _) => NewRound();
        back.Accepted += (_, _) => Close();

        Add(heading, _progress, _question, _log, _answer, _submit, _again, back);
    }

    public override string StatusHint => "Enter  Answer    Esc  Back";

    // Deferred: a modal opened straight from OnShown runs its nested loop inside Push(), so
    // Push never returns and this screen never gets drawn behind the dialog.
    public override void OnShown() => Shell.After(0, NewRound);

    protected override bool OnKeyDown(Key key)
    {
        if (key == Key.Esc)
        {
            Close();

            return true;
        }

        return base.OnKeyDown(key);
    }

    private void NewRound()
    {
        int? count = Ask.Int(Shell.App, "How many questions? (1-100)", 1, 100);

        if (count is not { } questions)
        {
            Close();

            return;
        }

        _total = questions;
        _asked = 0;
        _correct = 0;
        _over = false;

        _log.Clear();
        _again.Visible = false;
        _submit.Visible = true;
        _answer.Visible = true;

        NextQuestion();
    }

    private void NextQuestion()
    {
        if (_asked >= _total)
        {
            Finish();

            return;
        }

        _asked++;
        _answer.Text = "";

        int a = _random.Next(1, 13);
        int b = _random.Next(1, 13);
        Operation operation = (Operation) _random.Next(0, 4);

        // Keep division exact by building the dividend from the divisor.
        if (operation == Operation.Division)
        {
            a *= b;
        }

        (_expected, string symbol) = operation switch
        {
            Operation.Addition => (a + b, "+"),
            Operation.Substraction => (a - b, "-"),
            Operation.Multiplication => (a * b, "*"),
            _ => (a / b, "/")
        };

        _question.Text = $"{a} {symbol} {b} = ?";
        _progress.Text = $"Question {_asked} of {_total} — {_correct} correct";

        SetNeedsDraw();
        _answer.SetFocus();
    }

    private void Submit()
    {
        if (_over)
        {
            return;
        }

        if (!int.TryParse(_answer.Text, out int given))
        {
            _log.Add("Type a whole number.");

            return;
        }

        if (given == _expected)
        {
            _correct++;
            _log.Add($"{_question.Text.Replace("?", given.ToString())}  correct");
        }
        else
        {
            _log.Add($"{_question.Text.Replace("?", given.ToString())}  wrong — it was {_expected}");
        }

        NextQuestion();
    }

    private void Finish()
    {
        _over = true;

        _question.Text = $"You got {_correct} out of {_total} right.";
        _progress.Text = "Finished";

        _submit.Visible = false;
        _answer.Visible = false;
        _again.Visible = true;
        _again.SetFocus();

        SetNeedsDraw();
    }
}
