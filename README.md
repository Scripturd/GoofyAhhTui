# My Terminal.Gui App

A complete Terminal User Interface (TUI) app built with [Terminal.Gui](https://github.com/tui-cs/Terminal.Gui) **v2** — a menu bar, a status bar, and interactive content.

```bash
dotnet run        # launch (menu File>Quit or the status bar exits)
dotnet build      # compile only
```

Terminal.Gui views can be built and exercised **headlessly**, so logic tests need no terminal —
add a test project alongside this one for a fast red-green loop.

## Project layout
| File | Purpose |
|---|---|
| `Program.cs` | Entry point — `Program.Main`. Startup only. |
| `MainWindow.cs` | The root view (menu, status bar, content). **Add your views to `content`.** |
| `FastApplication.cs` | Creates the app with the input-lag fix installed. Reflects into Terminal.Gui internals; see `AGENTS.md` before upgrading the package. |
| `CoalescingAnsiOutput.cs` | The fix itself — collapses redundant cursor-move escapes to one per frame. |
| `AGENTS.md` | **Canonical Terminal.Gui v2 patterns + gotchas for AI agents and humans.** Start here. |
| `CLAUDE.md` | Thin pointer to `AGENTS.md` for Claude / Claude Code. |
| `*.csproj` | Targets `net10.0`, pins `Terminal.Gui` 2.4.17. |

## Building with an AI agent?
Terminal.Gui v2 is a complete rewrite — most examples online (and in model training data)
are **v1 and won't compile**. **Read [`AGENTS.md`](./AGENTS.md) first** for the canonical
patterns, the v1→v2 corrections table, `Pos`/`Dim` layout, and common pitfalls.

## Learn more
- Getting started: https://tui-cs.github.io/Terminal.Gui/
- Repository & samples: https://github.com/tui-cs/Terminal.Gui
