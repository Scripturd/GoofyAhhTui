using Terminal.Gui.ViewBase;

namespace GoofyAhhTui.Common.Ui;

/// <summary>
///     One full-screen page of the app. A screen owns its entire layout — it decides what views it
///     has and where they go. Nothing outside imposes a shape on it.
/// </summary>
/// <remarks>
///     <para>
///         Event-driven: a screen never blocks. It builds its views, wires handlers, and returns.
///         Anything that has to happen later is scheduled with <see cref="Shell.After"/>.
///     </para>
///     <para>Raise <see cref="Close"/> when finished; the shell then pops back to the previous screen.</para>
/// </remarks>
public abstract class Screen : View
{
    protected Screen()
    {
        Width = Dim.Fill();
        Height = Dim.Fill();
        CanFocus = true;
    }

    /// <summary>The shell this screen is running in. Set by <see cref="Shell.Push"/> before <see cref="OnShown"/>.</summary>
    public Shell Shell { get; internal set; } = null!;

    /// <summary>Text for the shell's status bar while this screen is on top.</summary>
    public virtual string StatusHint => "";

    /// <summary>Raised when the screen is done and wants to be dismissed.</summary>
    public event Action? Closed;

    /// <summary>Called once the screen has been added to the shell. Build and wire up here.</summary>
    public virtual void OnShown() { }

    /// <summary>Called just before the screen is removed. Unsubscribe here.</summary>
    public virtual void OnHidden() { }

    /// <summary>Dismisses this screen.</summary>
    protected void Close() => Closed?.Invoke();
}
