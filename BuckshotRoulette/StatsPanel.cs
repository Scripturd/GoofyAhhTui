using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace GoofyAhhTui.BuckshotRoulette;

public sealed class StatsPanel : FrameView
{
    public const int PanelWidth = 30;

    private const int NameWidth = 16;

    private readonly List<string> _order = [];
    private readonly Dictionary<string, string> _values = [];
    private readonly Label _label;

    public StatsPanel(string title)
    {
        Title = title;
        Width = Dim.Fill();
        Height = Dim.Fill();

        _label = new Label { X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Fill() };

        Add(_label);
    }

    public void Set(string name, string value)
    {
        if (!_values.ContainsKey(name))
        {
            _order.Add(name);
        }

        _values[name] = value;

        Render();
    }

    public void Clear()
    {
        _order.Clear();
        _values.Clear();

        Render();
    }

    private void Render()
    {
        _label.Text = string.Join(
            Environment.NewLine,
            _order.Select(name => name.PadRight(NameWidth) + _values[name]));

        SetNeedsDraw();
    }
}
