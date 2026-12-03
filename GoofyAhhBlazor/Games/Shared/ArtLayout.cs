using System.Text;

namespace GoofyAhhBlazor.Games.Shared;

/// <summary>
///     Helpers for arranging blocks of ASCII art: normalising files as authored, repeating a
///     block, and placing blocks side by side.
/// </summary>
public static class ArtLayout
{
    /// <summary>Columns per tab stop. 8 is what the Buckshot Roulette art is aligned to.</summary>
    public const int TabWidth = 8;

    /// <summary>
    ///     Splits art into lines, normalising line endings and expanding tabs.
    /// </summary>
    /// <remarks>
    ///     A raw tab renders at whatever width the terminal feels like, which would shear the
    ///     drawing, so they are expanded here rather than left to the renderer.
    /// </remarks>
    public static string[] Normalise(string art)
    {
        string[] lines = art.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

        // Drop a single trailing blank line from a file that ends with a newline.
        if (lines.Length > 1 && lines[^1].Length == 0)
        {
            lines = lines[..^1];
        }

        for (int i = 0; i < lines.Length; i++)
        {
            lines[i] = ExpandTabs(lines[i]);
        }

        return lines;
    }

    /// <summary>
    ///     Repeats <paramref name="art"/> horizontally <paramref name="times"/> times, separated by
    ///     <paramref name="gutter"/> spaces. Returns empty for a count of zero or less.
    /// </summary>
    public static string Repeat(string art, int times, int gutter = 1)
    {
        if (times <= 0)
        {
            return string.Empty;
        }

        return SideBySide(gutter, Enumerable.Repeat(art, times).ToArray());
    }

    /// <summary>
    ///     Places <paramref name="blocks"/> next to each other, separated by
    ///     <paramref name="gutter"/> spaces. Blocks of differing height are aligned along their
    ///     bottom edge, so a short block (the gun) sits on the same baseline as a tall one (a
    ///     shell). Empty blocks are skipped, gutter and all.
    /// </summary>
    public static string SideBySide(int gutter, params string[] blocks)
    {
        List<string[]> parts = [];

        foreach (string block in blocks)
        {
            if (string.IsNullOrEmpty(block))
            {
                continue;
            }

            parts.Add(Normalise(block));
        }

        if (parts.Count == 0)
        {
            return string.Empty;
        }

        int height = parts.Max(p => p.Length);
        string separator = new(' ', Math.Max(0, gutter));

        StringBuilder result = new();

        for (int row = 0; row < height; row++)
        {
            StringBuilder line = new();

            for (int i = 0; i < parts.Count; i++)
            {
                string[] part = parts[i];
                int width = part.Max(l => l.Length);

                // Bottom-align: a block shorter than the tallest starts further down.
                int index = row - (height - part.Length);
                string text = index >= 0 && index < part.Length ? part[index] : string.Empty;

                if (i > 0)
                {
                    line.Append(separator);
                }

                line.Append(text.PadRight(width));
            }

            result.AppendLine(line.ToString().TrimEnd());
        }

        return result.ToString().TrimEnd('\r', '\n');
    }

    private static string ExpandTabs(string line)
    {
        if (!line.Contains('\t'))
        {
            return line;
        }

        StringBuilder sb = new();

        foreach (char c in line)
        {
            if (c != '\t')
            {
                sb.Append(c);

                continue;
            }

            // Advance to the next tab stop.
            do
            {
                sb.Append(' ');
            }
            while (sb.Length % TabWidth != 0);
        }

        return sb.ToString();
    }
}
