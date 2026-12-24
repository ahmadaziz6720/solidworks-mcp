using System.Globalization;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// The numbers of an appearance file (.p2m: a line per property, its name in quotes and its values, decimals with a point).
/// Interop-free.
/// </summary>
internal sealed class P2mFile
{
    private readonly Dictionary<string, double[]> _values = new(StringComparer.OrdinalIgnoreCase);

    public static P2mFile? Load(string path)
    {
        try { return Parse(File.ReadAllText(path)); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { return null; }
    }

    public static P2mFile Parse(string text)
    {
        var f = new P2mFile();
        foreach (var raw in text.Split('\n'))
        {
            string line = raw.Trim();
            int end = line.Length > 1 && line[0] == '"' ? line.IndexOf('"', 1) : -1;
            if (end < 0) continue;
            var values = new List<double>();
            foreach (var word in line[(end + 1)..].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            {
                if (!double.TryParse(word, NumberStyles.Float, CultureInfo.InvariantCulture, out double v)) { values.Clear(); break; }
                values.Add(v);
            }
            if (values.Count > 0) f._values[line[1..end]] = [.. values];
        }
        return f;
    }

    public double? this[string name] => _values.TryGetValue(name, out var v) ? v[0] : null;

    public int[]? Rgb(string name) =>
        _values.TryGetValue(name, out var v) && v.Length >= 3 ? [.. v.Take(3).Select(x => (int)Math.Round(Math.Clamp(x, 0, 1) * 255))] : null;

    /// <summary>The first colour, which SOLIDWORKS gives as the appearance's primary one.</summary>
    public int[]? Color1 => Rgb("col1");

    /// <summary>The colour the entity then reads as its own: the second one where the file uses two.</summary>
    public int[]? Shown => this["num_cols"] >= 2 ? Rgb("col2") ?? Color1 : Color1;

    /// <summary>An appearance has the file's own colours: not recoloured since it was applied.</summary>
    public bool HasColors(int[] primary, int[] secondary) =>
        Color1 is not { } c || (Same(primary, c) && (this["num_cols"] is not >= 2 || Same(secondary, Shown!)));

    /// <summary>An appearance has the file's first colour (a second material_set of the same material moves the second one to it).</summary>
    public bool HasFirstColor(int[] primary) => Color1 is not { } c || Same(primary, c);

    /// <summary>The colour is the file's with its decimals cut off, 0 for each part under 1, and so is the reflectivity: not a black set over it.</summary>
    public bool ReadCut(int[] primary, double reflectivity) =>
        _values.TryGetValue("col1", out var v) && v.Length >= 3 && !Same(primary, Color1!) &&
        Same(primary, [.. v.Take(3).Select(x => x >= 1 ? 255 : 0)]) &&
        (this["reflectivity"] is not (> 0 and < 1) || reflectivity < 1e-6);

    private static bool Same(int[] a, int[] b) => a.Zip(b).All(p => Math.Abs(p.First - p.Second) <= 2);
}
