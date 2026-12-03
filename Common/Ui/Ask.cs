using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace GoofyAhhTui.Common.Ui;

/// <summary>
///     Modal questions. These run a nested UI loop and return the answer — normal for a TUI, and
///     unrelated to the old worker-thread blocking: they are called from an event handler already
///     on the UI thread.
/// </summary>
public static class Ask
{
    /// <summary>Yes/no. Escape or Cancel counts as no.</summary>
    public static bool Confirm(IApplication app, string title, string question, bool defaultYes = true)
    {
        // The LAST button added is the default (Enter-activated), so order the array to put the
        // intended default last rather than hand-setting IsDefault. Query returns int?, and null
        // (Esc / dismissed) correctly compares as "not yes".
        string[] buttons = defaultYes ? ["_No", "_Yes"] : ["_Yes", "_No"];
        int yesIndex = defaultYes ? 1 : 0;

        return MessageBox.Query(app, title, question, buttons) == yesIndex;
    }

    /// <summary>A line of text, or <c>null</c> if cancelled.</summary>
    public static string? Text(IApplication app, string title, string initial = "")
    {
        TextField field = new() { Text = initial, Width = Dim.Fill() };

        return Show<TextField, string>(app, title, field, f => f.Text);
    }

    /// <summary>
    ///     A whole number within <paramref name="min"/>..<paramref name="max"/>, re-asking on bad
    ///     input. <c>null</c> if the user cancels out.
    /// </summary>
    public static int? Int(IApplication app, string title, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            string? answer = Text(app, title);

            if (answer is null)
            {
                return null;   // cancelled
            }

            if (!int.TryParse(answer, out int parsed))
            {
                MessageBox.ErrorQuery(app, "Invalid input", "Type a whole number.", "_OK");

                continue;
            }

            if (parsed < min || parsed > max)
            {
                MessageBox.ErrorQuery(app, "Out of range", $"Enter a number between {min} and {max}.", "_OK");

                continue;
            }

            return parsed;
        }
    }

    /// <summary>Index of the chosen option, or <c>null</c> if cancelled.</summary>
    public static int? Choice(IApplication app, string title, params string[] choices)
    {
        ArgumentOutOfRangeException.ThrowIfZero(choices.Length);

        OptionSelector selector = new() { Labels = choices };

        // OptionSelector implements IValue<int?>: .Value is the selected index.
        int? index = Show<OptionSelector, int?>(app, title, selector, s => s.Value);

        return index is { } picked && picked >= 0 && picked < choices.Length ? picked : null;
    }

    /// <summary>The chosen enum member, or <c>null</c> if cancelled.</summary>
    public static T? Enum<T>(IApplication app, string title)
        where T : struct, System.Enum
    {
        string[] names = System.Enum.GetNames<T>();
        int? index = Choice(app, title, names);

        return index is { } i ? System.Enum.GetValues<T>()[i] : null;
    }

    /// <summary>
    ///     Wraps <paramref name="view"/> in a modal Ok/Cancel dialog. The result type is kept
    ///     nullable so cancelling is distinguishable from a legitimately empty answer.
    /// </summary>
    private static TResult? Show<TView, TResult>(IApplication app, string title, TView view, Func<TView, TResult?> extract)
        where TView : View, new()
    {
        Prompt<TView, TResult?> prompt = new(view)
        {
            Title = title,
            ResultExtractor = extract
        };

        app.Run(prompt);

        return prompt.Result;
    }
}
