using System.Collections.ObjectModel;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace GoofyAhhTui.Common.Ui;

/// <summary>
///     A scrolling list of text lines. A screen places one if it wants a running log; nothing
///     requires it to.
/// </summary>
/// <remarks>UI-thread only, like every view.</remarks>
public sealed class LogView : View
{
    private readonly ObservableCollection<string> _lines = [];
    private readonly ListView _list;

    public LogView()
    {
        Width = Dim.Fill();
        Height = Dim.Fill();

        // Without this the ListView inside is unreachable and the log cannot be scrolled:
        // a container that cannot take focus blocks focus reaching its children.
        CanFocus = true;

        _list = new ListView { Width = Dim.Fill(), Height = Dim.Fill(), CanFocus = true };
        _list.SetSource(_lines);

        Add(_list);
    }

    public int LineCount => _lines.Count;

    /// <summary>Appends a line and scrolls to it.</summary>
    public void Add(string text)
    {
        _lines.Add(text);

        _list.SelectedItem = _lines.Count - 1;
        _list.EnsureSelectedItemVisible();

        SetNeedsDraw();
    }

    /// <summary>Appends a blank line.</summary>
    public void Blank() => Add(string.Empty);

    /// <summary>Overwrites the last line, or appends if empty. Lets a caller build a line in place.</summary>
    public void Replace(string text)
    {
        if (_lines.Count == 0)
        {
            Add(text);

            return;
        }

        _lines[^1] = text;
        SetNeedsDraw();
    }

    public void Clear()
    {
        _lines.Clear();
        SetNeedsDraw();
    }
}
