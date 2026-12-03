// -----------------------------------------------------------------------------
//  Input-lag fix: Terminal.Gui emits a cursor-move escape before every run of
//  cells it writes.  CoalescingAnsiOutput buffers a frame and emits a move only
//  when the cursor actually needs to be somewhere new.
//
//  ⚠️ Reaches into Terminal.Gui internals by reflection. Verified against
//  Terminal.Gui 2.4.17, which the .csproj pins exactly. Installed by
//  FastApplication — see FastApplication.cs and AGENTS.md.
// -----------------------------------------------------------------------------

using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Text;
using Terminal.Gui.App;
using Terminal.Gui.Drivers;

namespace GoofyAhhTui;

public sealed class CoalescingAnsiOutput : AnsiOutput
{
    private static readonly PropertyInfo? ScreenGetter =
        typeof(AnsiOutput).GetProperty("AppScreenGetter", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

    private readonly StringBuilder _pending = new();
    private bool _batching;
    private Point? _want;
    private Point? _emitted;

    /// <summary>
    ///     The first exception thrown while resolving the screen offset, or <c>null</c> if it has never failed.
    ///     Recorded once rather than logged per-write, so a broken reflection path stays diagnosable without
    ///     spamming the trace on every frame.
    /// </summary>
    public static Exception? ScreenOffsetFailure { get; private set; }

    public override void Write(IOutputBuffer buffer)
    {
        _batching = true;
        _want = null;
        _emitted = null;
        _pending.Clear();

        try
        {
            base.Write(buffer);
        }
        finally
        {
            _batching = false;

            if (_pending.Length > 0)
            {
                Write(_pending);
                _pending.Clear();
            }
        }
    }

    protected override void Write(StringBuilder output)
    {
        if (!_batching)
        {
            base.Write(output);

            return;
        }

        if (_want is { } w && w != _emitted)
        {
            _pending.Append(EscSeqUtils.CSI_SetCursorPosition(w.Y + 1 + ScreenOffsetY(), w.X + 1));
            _emitted = w;
        }

        _pending.Append(output);
    }

    protected override bool SetCursorPositionImpl(int col, int row)
    {
        if (!_batching)
        {
            return base.SetCursorPositionImpl(col, row);
        }

        _want = new Point(col, row);

        return true;
    }

    private int ScreenOffsetY()
    {
        try
        {
            if (ScreenGetter?.GetValue(this) is Delegate d && d.DynamicInvoke() is { } screen)
            {
                return (int) (screen.GetType().GetProperty("Y")?.GetValue(screen) ?? 0);
            }
        }
        catch (Exception ex) when (ScreenOffsetFailure is null)
        {
            ScreenOffsetFailure = ex;
            Debug.WriteLine($"CoalescingAnsiOutput: screen offset lookup failed, assuming 0. {ex}");
        }
        catch
        {
            // Already recorded above; swallow the repeats.
        }

        return 0;
    }
}
