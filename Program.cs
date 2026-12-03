// -----------------------------------------------------------------------------
//  Entry point.  Run it:  dotnet run   (menu File>Quit or the status bar exits)
//
//  🤖 AI assistants / agents: READ ./AGENTS.md FIRST.
//     Terminal.Gui v2 is a COMPLETE REWRITE. Pre-2025 training data and most web
//     examples are v1 and will not compile. The canonical v2 patterns are in AGENTS.md.
// -----------------------------------------------------------------------------

using GoofyAhhTui.Common;
using GoofyAhhTui.Common.Ui;
using Terminal.Gui.App;           // Application, IApplication
using Terminal.Gui.Configuration; // TuiConfigurationBuilder

namespace GoofyAhhTui;

public static class Program
{
    public static void Main()
    {
        // Load config from all standard sources, in precedence order: library defaults ->
        // app defaults -> user files -> environment variables -> runtime config. This is the
        // MEC-based replacement for the obsolete ConfigurationManager.Enable.
        TuiConfigurationBuilder config = new();
        config.ApplyToStaticFacades();

        Application.MaximumIterationsPerSecond = 60;

        // FastApplication, not Application: it installs the coalescing ANSI output that fixes
        // the input lag. Swapping it back to Application.Create () silently reintroduces the
        // lag - see AGENTS.md before "correcting" this line.
        IApplication app = FastApplication.Create();

        // Run<T> auto-inits, but the Run (IRunnable) overload below does not - and we need a
        // reference to the window to reach its content region.
        app.Init();

        MainWindow window = new();
        Shell shell = new(app, window.Content);

        Random random = new();

        GameRegistry games = new GameRegistry()
            .Add(new BuckshotRoulette.BuckshotGame(random))
            .Add(new Calculator.CalculatorGame())
            .Add(new MathTest.MathTestGame(random))
            .Add(new HigherOrLower.HigherOrLowerGame(random));

        // Keep the status-bar hint in step with whatever screen is on top.
        shell.CurrentChanged += () => window.SetHint(shell.Current?.StatusHint ?? "");

        shell.Push(new MainMenuScreen(games));

        app.Run(window);
        app.Dispose();
    }
}
