// -----------------------------------------------------------------------------
//  Creates the IApplication with CoalescingAnsiOutput installed (the input-lag fix).
//
//  ⚠️ There is no public Application.Create (IComponentFactory) overload — only
//  Create (ITimeProvider) — so this reflects into Terminal.Gui internals:
//  ApplicationImpl's IComponentFactory ctor, MarkInstanceBasedModelUsed, and
//  Application.RaiseInstanceCreated. Verified against Terminal.Gui 2.4.17, which
//  the .csproj pins exactly. On a package bump, check IsFastPathActive.
// -----------------------------------------------------------------------------

using System.Diagnostics;
using System.Reflection;
using Terminal.Gui.App;
using Terminal.Gui.Drivers;

namespace GoofyAhhTui;

public static class FastApplication
{
    /// <summary>
    ///     <c>true</c> once <see cref="Create"/> has installed the coalescing output; <c>false</c> if it fell
    ///     back to the stock one. Check this after <see cref="Create"/> — a silent fallback just means the
    ///     input lag is back, with no other symptom.
    /// </summary>
    public static bool IsFastPathActive { get; private set; }

    /// <summary>Why the fast path could not be installed. <c>null</c> while <see cref="IsFastPathActive"/> is <c>true</c>.</summary>
    public static Exception? FallbackReason { get; private set; }

    /// <summary>
    ///     When <c>true</c>, <see cref="Create"/> rethrows instead of falling back — turning a silent
    ///     performance regression into a startup failure. Set it before calling <see cref="Create"/>.
    /// </summary>
    public static bool ThrowOnFallback { get; set; }

    public static IApplication Create()
    {
        try
        {
            Type impl = typeof(Application).Assembly.GetType("Terminal.Gui.App.ApplicationImpl")
                        ?? throw new MissingMemberException("ApplicationImpl");

            impl.GetMethod("MarkInstanceBasedModelUsed", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
                ?.Invoke(null, null);

            ConstructorInfo ctor = impl.GetConstructor(
                                       BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                                       null,
                                       [typeof(IComponentFactory)],
                                       null)
                                   ?? throw new MissingMemberException("ApplicationImpl(IComponentFactory)");

            var app = (IApplication) ctor.Invoke([new AnsiComponentFactory(output: new CoalescingAnsiOutput())]);

            typeof(Application).GetMethod("RaiseInstanceCreated", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
                                ?.Invoke(null, [app]);

            IsFastPathActive = true;
            FallbackReason = null;

            return app;
        }
        catch (Exception ex)
        {
            IsFastPathActive = false;
            FallbackReason = ex;

            Debug.WriteLine(
                $"FastApplication: could not install CoalescingAnsiOutput — falling back to the stock output, "
                + $"so the input lag this works around is back. Terminal.Gui internals likely moved. {ex}");

            if (ThrowOnFallback)
            {
                throw;
            }

            return Application.Create();
        }
    }
}
