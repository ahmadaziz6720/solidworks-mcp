namespace SolidWorksMcp.Core.Services;

/// <summary>
/// The library appearances installed with SOLIDWORKS (.p2m files below data\graphics\materials), found by name (S340).
/// Interop-free.
/// </summary>
internal static class AppearanceLibrary
{
    /// <summary>The folder of the library, below SOLIDWORKS' own.</summary>
    public static string Root(string installFolder) => Path.Combine(installFolder, "data", "graphics", "materials");

    /// <summary>Every appearance of the library as its path below <paramref name="root"/>, without the extension, with forward slashes.</summary>
    public static List<string> All(string root) => !Directory.Exists(root) ? [] :
        [.. Directory.EnumerateFiles(root, "*.p2m", SearchOption.AllDirectories)
            .Select(f => Path.ChangeExtension(Path.GetRelativePath(root, f), null).Replace('\\', '/'))
            .Order(StringComparer.OrdinalIgnoreCase)];

    /// <summary>The appearance's name: its file's, without folder and extension.</summary>
    public static string NameOf(string entry) => entry[(entry.LastIndexOf('/') + 1)..];

    /// <summary>
    /// The entries a name means: the file name, or as much of the path before it as is given ("steel/polished steel"), with or
    /// without the extension, case ignored.
    /// </summary>
    public static List<string> Match(IEnumerable<string> all, string name)
    {
        string want = name.Trim().Replace('\\', '/').Trim('/');
        if (want.EndsWith(".p2m", StringComparison.OrdinalIgnoreCase)) want = want[..^4];
        return want.Length == 0 ? [] : [.. all.Where(e => e.Equals(want, StringComparison.OrdinalIgnoreCase) ||
                                                          e.EndsWith("/" + want, StringComparison.OrdinalIgnoreCase))];
    }

    /// <summary>
    /// Names in one line, at most <paramref name="max"/>: "'A', 'B' and 3 more". What a list of appearances says they are on.
    /// </summary>
    public static (List<string> Shown, int More) Cap(IReadOnlyList<string> names, int max) =>
        names.Count <= max ? ([.. names], 0) : ([.. names.Take(max)], names.Count - max);
}
