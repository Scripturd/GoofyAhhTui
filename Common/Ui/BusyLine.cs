using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace GoofyAhhTui.Common.Ui;

/// <summary>
///     A single line of text with an optional animated ellipsis after it — "Dealer's turn…".
/// </summary>
/// <remarks>
///     <para>
///         The dots are Terminal.Gui's <see cref="SpinnerView"/> with
///         <see cref="SpinnerStyle.SimpleDots"/>, whose frames are ". ", ".. ", "...", "   ".
///         <see cref="SpinnerView.AutoSpin"/> drives them from the UI loop, so they keep moving
///         while the screen waits on a timer.
///     </para>
///     <para>A screen places this where it wants it; it does not position itself.</para>
/// </remarks>
public sealed class BusyLine : View
{
    /// <summary>Width of a <see cref="SpinnerStyle.SimpleDots"/> frame, in columns.</summary>
    private const int DotsWidth = 3;

    private readonly Label _label;
    private readonly SpinnerView _spinner;

    public BusyLine()
    {
        Width = Dim.Fill();
        Height = 1;

        _label = new Label { X = 0, Y = 0 };

        _spinner = new SpinnerView
        {
            X = Pos.Right(_label),
            Y = 0,
            Width = DotsWidth,
            Height = 1,
            Visible = false,
            Style = new SpinnerStyle.SimpleDots()
        };

        Add(_label, _spinner);
    }

    /// <summary>Shows <paramref name="text"/>, optionally with the ellipsis animating after it.</summary>
    public void Show(string text, bool busy = false)
    {
        _label.Text = text;

        _spinner.Visible = busy;
        _spinner.AutoSpin = busy;   // starts/stops the UI-loop timer

        SetNeedsDraw();
    }

    /// <summary>Blanks the line and stops the animation.</summary>
    public void Clear()
    {
        // Stop the timer first, or it keeps waking the loop for nothing.
        _spinner.AutoSpin = false;
        _spinner.Visible = false;

        _label.Text = string.Empty;

        SetNeedsDraw();
    }
}
