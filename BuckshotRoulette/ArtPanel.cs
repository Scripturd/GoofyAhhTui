using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace GoofyAhhTui.BuckshotRoulette;

public sealed class ArtPanel : FrameView
{
    private readonly Label _label;

    public ArtPanel()
    {
        Width = Dim.Fill();
        Height = Dim.Fill();

        _label = new Label { X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Fill() };

        Add(_label);
    }

    public int RequiredHeight { get; private set; }

    public void Show(string title, string art)
    {
        string[] lines = ArtLayout.Normalise(art);

        Title = title;
        _label.Text = string.Join(Environment.NewLine, lines);
        RequiredHeight = lines.Length + 2;

        SetNeedsDraw();
    }
}
