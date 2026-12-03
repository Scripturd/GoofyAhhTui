using GoofyAhhTui.Common;
using GoofyAhhTui.Common.Ui;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace GoofyAhhTui.HigherOrLower;

/// <summary>
///     Guess the number. A log of past guesses on the left, the current range and remaining
///     guesses always on screen.
/// </summary>
public sealed class HigherOrLowerScreen : Screen
{
    private readonly Random _random;

    private readonly LogView _log = new();
    private readonly Label _range = new();
    private readonly TextField _guess = new() { Width = 12 };
    private readonly Button _submit = new() { Text = "_Guess" };
    private readonly Button _again = new() { Text = "Play _again", Visible = false };

    private int _min;
    private int _max;
    private int _answer;
    private int _remaining;
    private int _initial;
    private bool _over;

    public HigherOrLowerScreen(Random random)
    {
        _random = random;

        Label heading = new() { X = Pos.Center(), Y = 0, Text = "Higher or Lower" };

        _range.X = Pos.Center();
        _range.Y = 1;
        _range.Width = Dim.Fill(2);
        _range.TextAlignment = Alignment.Center;

        _log.X = 0;
        _log.Y = 3;
        _log.Width = Dim.Fill();
        _log.Height = Dim.Fill(3);

        _guess.X = 0;
        _guess.Y = Pos.AnchorEnd(2);

        _submit.X = Pos.Right(_guess) + 2;
        _submit.Y = Pos.AnchorEnd(2);

        _again.X = Pos.Right(_submit) + 2;
        _again.Y = Pos.AnchorEnd(2);

        Button back = new() { X = Pos.AnchorEnd(), Y = Pos.AnchorEnd(2), Text = "_Back to menu" };

        _submit.Accepted += (_, _) => Submit();
        _guess.Accepted += (_, _) => Submit();
        _again.Accepted += (_, _) => NewRound();
        back.Accepted += (_, _) => Close();

        Add(heading, _range, _log, _guess, _submit, _again, back);
    }

    public override string StatusHint => "Enter  Guess    Esc  Back";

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
        int? guesses = Ask.Int(Shell.App, "How many guesses do you want? (1-100)", 1, 100);

        if (guesses is not { } count)
        {
            Close();

            return;
        }

        int? top = Ask.Int(Shell.App, "Highest number in range (2 or more)", 2);

        if (top is not { } highest)
        {
            Close();

            return;
        }

        _min = 1;
        _max = highest;
        _answer = _random.Next(_min, _max + 1);
        _initial = count;
        _remaining = count;
        _over = false;

        _log.Clear();
        _log.Add($"I picked a number between {_min} and {_max}. You have {_remaining} guesses.");

        _again.Visible = false;
        _submit.Visible = true;
        _guess.Visible = true;
        _guess.Text = "";

        UpdateRange();
        _guess.SetFocus();
    }

    private void Submit()
    {
        if (_over)
        {
            return;
        }

        if (!int.TryParse(_guess.Text, out int value) || value < _min || value > _max)
        {
            _log.Add($"Enter a number between {_min} and {_max}.");

            return;
        }

        _guess.Text = "";
        _remaining--;

        if (value == _answer)
        {
            int used = _initial - _remaining;
            _log.Add($"{value} is correct! You got it on the {used.ToOrdinal()} guess.");
            Finish();

            return;
        }

        if (value < _answer)
        {
            _log.Add($"{value} — higher.");
            _min = value;
        }
        else
        {
            _log.Add($"{value} — lower.");
            _max = value;
        }

        if (_remaining <= 0)
        {
            _log.Add($"Out of guesses. The answer was {_answer}.");
            Finish();

            return;
        }

        UpdateRange();
    }

    private void Finish()
    {
        _over = true;

        _submit.Visible = false;
        _guess.Visible = false;
        _again.Visible = true;
        _again.SetFocus();

        _range.Text = "Round over";
        SetNeedsDraw();
    }

    private void UpdateRange()
    {
        string left = _remaining == 1 ? "last guess" : $"{_remaining} guesses left";
        _range.Text = $"Between {_min} and {_max} — {left}";
        _range.SetNeedsDraw();
    }
}
