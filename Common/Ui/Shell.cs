using Terminal.Gui.App;
using Terminal.Gui.ViewBase;

namespace GoofyAhhTui.Common.Ui;

/// <summary>
///     Hosts screens in a region of the window and gives them the two things they cannot get for
///     themselves: a place to live, and a way to schedule work on the UI loop.
/// </summary>
/// <remarks>
///     Deliberately has no opinion about layout. It swaps one <see cref="Screen"/> for another and
///     nothing more — what a screen looks like is entirely the screen's business.
/// </remarks>
public sealed class Shell
{
    private readonly IApplication _app;
    private readonly View _host;
    private readonly Stack<Screen> _stack = new();

    public Shell(IApplication app, View host)
    {
        _app = app;
        _host = host;
    }

    /// <summary>The running application, for screens that need it (modal dialogs, for instance).</summary>
    public IApplication App => _app;

    /// <summary>The screen currently on top, or <c>null</c> if none.</summary>
    public Screen? Current => _stack.Count > 0 ? _stack.Peek() : null;

    /// <summary>Raised whenever the top screen changes, so the window can refresh its chrome.</summary>
    public event Action? CurrentChanged;

    /// <summary>Shows <paramref name="screen"/> on top of the current one.</summary>
    public void Push(Screen screen)
    {
        if (_stack.Count > 0)
        {
            Screen below = _stack.Peek();
            below.OnHidden();
            _host.Remove(below);
        }

        screen.Shell = this;
        screen.Closed += () => Pop(screen);

        _stack.Push(screen);
        _host.Add(screen);

        screen.OnShown();
        screen.SetFocus();

        Refresh();
    }

    /// <summary>Removes the top screen and reveals the one beneath.</summary>
    public void Pop()
    {
        if (_stack.Count == 0)
        {
            return;
        }

        Screen top = _stack.Pop();
        top.OnHidden();
        _host.Remove(top);

        if (_stack.Count > 0)
        {
            Screen below = _stack.Peek();
            _host.Add(below);
            below.OnShown();
            below.SetFocus();
        }

        Refresh();
    }

    /// <summary>
    ///     Runs <paramref name="action"/> on the UI loop after <paramref name="milliseconds"/>.
    ///     This is how an event-driven screen does "wait, then continue" without blocking.
    /// </summary>
    /// <returns>A token that can be passed to <see cref="Cancel"/>.</returns>
    public object? After(int milliseconds, Action action) =>
        _app.AddTimeout(
            TimeSpan.FromMilliseconds(Math.Max(0, milliseconds)),
            () =>
            {
                action();

                return false;   // one shot
            });

    /// <summary>Cancels a pending <see cref="After"/>. Safe with a stale or null token.</summary>
    public void Cancel(object? token)
    {
        if (token is not null)
        {
            _app.RemoveTimeout(token);
        }
    }

    /// <summary>Ends the application.</summary>
    public void Quit() => _app.RequestStop();

    private void Pop(Screen screen)
    {
        // Ignore a Closed raised by a screen that is no longer on top.
        if (_stack.Count > 0 && ReferenceEquals(_stack.Peek(), screen))
        {
            Pop();
        }
    }

    private void Refresh()
    {
        _host.SetNeedsLayout();
        _host.SetNeedsDraw();
        CurrentChanged?.Invoke();
    }
}
