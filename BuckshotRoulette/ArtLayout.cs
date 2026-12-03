using System.Text;

namespace GoofyAhhTui.BuckshotRoulette;

public static class ArtLayout
{
    public const int TabWidth = 8;

    public static string[] Normalise(string art)
    {
        string[] lines = art.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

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

    public static string Repeat(string art, int times, int gutter = 1)
    {
        if (times <= 0)
        {
            return string.Empty;
        }

        return SideBySide(gutter, Enumerable.Repeat(art, times).ToArray());
    }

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

            do
            {
                sb.Append(' ');
            }
            while (sb.Length % TabWidth != 0);
        }

        return sb.ToString();
    }
}
