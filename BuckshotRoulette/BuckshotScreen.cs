using GoofyAhhTui.Common.Ui;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace GoofyAhhTui.BuckshotRoulette;

public sealed class BuckshotScreen : Screen
{
    private const int Beat = 1800;

    private readonly Random _random;

    private readonly LogView _log = new();
    private readonly BusyLine _busy = new();
    private readonly StatsPanel _stats = new("Buckshot Roulette");
    private readonly ArtPanel _art = new();
    private readonly View _actions = new() { CanFocus = true };

    private readonly string _shellBlankArt;
    private readonly string _shellLiveArt;
    private readonly string _shotgunArt;
    private readonly string _sawedOffArt;

    private Player _player = new(0);
    private Dealer _dealer = new(0);
    private Shotgun _shotgun;

    private object? _pending;
    private bool _finished;

    public BuckshotScreen(Random random)
    {
        _random = random;
        _shotgun = new Shotgun(random);

        _shellBlankArt = LoadArt("Shell-blank.txt", "blank");
        _shellLiveArt = LoadArt("Shell-live.txt", "live");
        _shotgunArt = LoadArt("Shotgun.txt", "[==)------->");
        _sawedOffArt = LoadArt("Shotgun-sawed-off.txt", "[==)--->");

        BuildLayout();
    }

    public override string StatusHint => "Esc  Back to menu";

    private void BuildLayout()
    {
        _stats.X = Pos.AnchorEnd();
        _stats.Y = 0;
        _stats.Width = StatsPanel.PanelWidth;
        _stats.Height = Dim.Fill(Dim.Height(_art));

        _art.X = 0;
        _art.Y = Pos.AnchorEnd(0);
        _art.Width = Dim.Fill();
        _art.Height = 0;

        _log.X = 0;
        _log.Y = 0;
        _log.Width = Dim.Fill(StatsPanel.PanelWidth);
        _log.Height = Dim.Fill(Dim.Height(_art) + Dim.Height(_busy) + Dim.Height(_actions));

        _busy.X = 0;
        _busy.Y = Pos.Bottom(_log);
        _busy.Width = Dim.Fill(StatsPanel.PanelWidth);

        _actions.X = 0;
        _actions.Y = Pos.Bottom(_busy);
        _actions.Width = Dim.Fill(StatsPanel.PanelWidth);
        _actions.Height = 1;

        Add(_log, _busy, _actions, _stats, _art);
    }

    private void FitArt()
    {
        _art.Height = _art.RequiredHeight;
        _art.Y = Pos.AnchorEnd(_art.RequiredHeight);

        SetNeedsLayout();
        SetNeedsDraw();
    }

    private static string LoadArt(string fileName, string fallback)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "BuckshotRoulette", fileName);

        return File.Exists(path) ? File.ReadAllText(path) : fallback;
    }

    public override void OnShown() =>
        Shell.After(0, AskForHealth);

    public override void OnHidden()
    {
        Shell.Cancel(_pending);
        _pending = null;

        Unsubscribe();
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

    private void AskForHealth()
    {
        int? health = Ask.Int(Shell.App, "Health for you and the dealer (1-5)", 1, 5);

        if (health is not { } hp)
        {
            Close();

            return;
        }

        _player = new Player(0);
        _dealer = new Dealer(0);
        _shotgun = new Shotgun(_random);

        _player.Heal(hp);
        _dealer.Heal(hp);

        Subscribe();
        Refresh();

        Say("Press the button when you are ready", () => { });
        ShowActions(("_Start", Reload));
    }

    private void Subscribe()
    {
        _player.HealthChanged += Refresh;
        _dealer.HealthChanged += Refresh;
        _shotgun.AmmoChanged += Refresh;
        _shotgun.SawedOffChanged += Refresh;
    }

    private void Unsubscribe()
    {
        _player.HealthChanged -= Refresh;
        _dealer.HealthChanged -= Refresh;
        _shotgun.AmmoChanged -= Refresh;
        _shotgun.SawedOffChanged -= Refresh;
    }

    private void Reload()
    {
        ClearActions();
        _shotgun.Reload();

        string live = _shotgun.LiveShellAmount == 1 ? "A single live" : $"{_shotgun.LiveShellAmount} lives";
        string blank = _shotgun.BlankShellAmount == 1 ? "a single blank" : $"{_shotgun.BlankShellAmount} blanks";

        Say("You reload the gun",
            () => Say($"{live} and {blank} enter in an unknown order", PlayerTurn));
    }

    private void PlayerTurn()
    {
        if (_shotgun.IsEmpty)
        {
            Say("The gun is empty", Reload);

            return;
        }

        _busy.Show("Your turn — pick a target");
        ShowActions(
            ("Shoot _yourself", () => PlayerShoots(_player, self: true)),
            ("Shoot the _dealer", () => PlayerShoots(_dealer, self: false)),
            ("Saw _off", SawOff));
    }

    private void SawOff()
    {
        ClearActions();
        _shotgun.SawOff();
        Say("You saw off the barrel", PlayerTurn);
    }

    private void PlayerShoots(IHealth target, bool self)
    {
        ClearActions();

        Say("You pull the trigger", () =>
        {
            ShellType fired = _shotgun.ShootAt(target);

            if (self)
            {
                if (fired == ShellType.Live)
                {
                    Say("It was live — you shot yourself",
                        () => { if (!_player.IsAlive) { Lose(); } else { DealerTurn(); } });
                }
                else
                {
                    Say("It was blank — your turn again", PlayerTurn);
                }

                return;
            }

            if (fired == ShellType.Live)
            {
                Say("It was live — you shot the dealer",
                    () => { if (!_dealer.IsAlive) { Win(); } else { DealerTurn(); } });
            }
            else
            {
                Say("It was blank — the dealer is unharmed", DealerTurn);
            }
        });
    }

    private void DealerTurn()
    {
        if (_shotgun.IsEmpty)
        {
            Say("The gun is empty", Reload);

            return;
        }

        Say("Dealer's turn", () =>
            Say("The dealer selects his target", () =>
            {
                bool atSelf = _random.Next(0, 2) == 0;

                Say(atSelf ? "He chooses himself" : "He chooses you", () =>
                    Say("He pulls the trigger", () => DealerShoots(atSelf)));
            }));
    }

    private void DealerShoots(bool atSelf)
    {
        ShellType fired = _shotgun.ShootAt(atSelf ? _dealer : (IHealth) _player);

        if (atSelf)
        {
            if (fired == ShellType.Live)
            {
                Say("It was live — he shot himself",
                    () => { if (!_dealer.IsAlive) { Win(); } else { PlayerTurn(); } });
            }
            else
            {
                Say("It was blank — dealer's turn again", DealerTurn);
            }

            return;
        }

        if (fired == ShellType.Live)
        {
            Say("It was live — he shot you",
                () => { if (!_player.IsAlive) { Lose(); } else { PlayerTurn(); } });
        }
        else
        {
            Say("It was blank — you are unharmed", PlayerTurn);
        }
    }

    private void Win() => Finish("The dealer is dead. You won, congratulations!");

    private void Lose() => Finish("You've been killed. You lose.");

    private void Finish(string message)
    {
        _finished = true;

        _busy.Show(message);
        _log.Add(message);

        ShowActions(("Play _again", AskForHealth), ("_Back to menu", Close));
    }

    private void Say(string message, Action next)
    {
        _busy.Show(message, busy: true);
        _log.Add(message);

        Shell.Cancel(_pending);

        _pending = Shell.After(Beat, () =>
        {
            _pending = null;

            if (!_finished || ReferenceEquals(next, (Action) (() => { })))
            {
                _busy.Show(message);
            }

            next();
        });
    }

    private void ShowActions(params (string Text, Action OnPress)[] buttons)
    {
        ClearActions();

        Pos x = 0;

        foreach ((string text, Action onPress) in buttons)
        {
            Button button = new() { X = x, Y = 0, Text = text };
            button.Accepted += (_, _) => onPress();

            _actions.Add(button);
            x = Pos.Right(button) + 2;
        }

        _actions.Height = 1;
        _actions.SetNeedsLayout();
        _actions.SetNeedsDraw();

        if (_actions.SubViews.Count > 0)
        {
            _actions.SubViews.First().SetFocus();
        }
    }

    private void ClearActions()
    {
        foreach (View child in _actions.SubViews.ToArray())
        {
            _actions.Remove(child);
        }

        _actions.SetNeedsDraw();
    }

    private void Refresh()
    {
        _stats.Set("Your health", _player.Health.ToString());
        _stats.Set("Dealer health", _dealer.Health.ToString());
        _stats.Set("Live shells", _shotgun.LiveShellAmount.ToString());
        _stats.Set("Blank shells", _shotgun.BlankShellAmount.ToString());

        bool sawedOff = _shotgun.IsSawedOff;

        string gun = sawedOff ? _sawedOffArt : _shotgunArt;
        string live = ArtLayout.Repeat(_shellLiveArt, _shotgun.LiveShellAmount);
        string blanks = ArtLayout.Repeat(_shellBlankArt, _shotgun.BlankShellAmount);

        _art.Show(
            $"{(sawedOff ? "Sawed-off shotgun" : "Shotgun")} — {_shotgun.LiveShellAmount} live, {_shotgun.BlankShellAmount} blank",
            ArtLayout.SideBySide(2, gun, live, blanks));

        FitArt();
    }
}
