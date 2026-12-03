namespace GoofyAhhBlazor.Games.Shared;

/// <summary>
///     Loads the ASCII art files once and hands them out as normalised text.
/// </summary>
/// <remarks>
///     The TUI version read these next to the binary; here they live under <c>wwwroot/art</c> and
///     are read server-side, so a component can drop them straight into a <c>&lt;pre&gt;</c>.
/// </remarks>
public sealed class ArtLibrary
{
    private readonly Dictionary<string, string> _cache = [];
    private readonly string _root;

    public ArtLibrary(IWebHostEnvironment environment) =>
        _root = Path.Combine(environment.WebRootPath, "art");

    /// <summary>Reads <paramref name="fileName"/> from the art folder, or returns the fallback.</summary>
    public string Get(string fileName, string fallback = "")
    {
        if (_cache.TryGetValue(fileName, out string? cached))
        {
            return cached;
        }

        string path = Path.Combine(_root, fileName);
        string art = File.Exists(path) ? File.ReadAllText(path) : fallback;

        // Same normalisation as the TUI: fix line endings and expand tabs, or the drawing shears.
        art = string.Join(Environment.NewLine, ArtLayout.Normalise(art));

        _cache[fileName] = art;

        return art;
    }
}
