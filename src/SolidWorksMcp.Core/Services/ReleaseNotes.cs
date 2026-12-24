using System.Text.RegularExpressions;
using SolidWorksMcp.Core.Documents;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// What a release package's exports said of their files, each line with its files named and said once for all it holds for
/// (S344). Interop-free.
/// </summary>
internal static partial class ReleaseNotes
{
    [GeneratedRegex(@"\d+(?:\.\d+)?")]
    private static partial Regex Number();

    /// <summary>
    /// One line per set of files with the same checks, the checks joined. Checks that differ in their numbers only are one, the
    /// numbers that differ as "…": 60 meshes are not 60 lines, and a file's size is in its own entry.
    /// </summary>
    public static List<string> Checks(IReadOnlyList<(string File, string Format)> written, IEnumerable<(string File, string Text)> said) =>
        said.GroupBy(x => Number().Replace(x.Text, "…"), StringComparer.Ordinal)
            .Select(g => (Who: Who(written, g.Select(x => x.File)), Text: Merged(g.Select(x => x.Text).ToList())))
            .GroupBy(x => x.Who, x => x.Text, StringComparer.Ordinal)
            .Select(g => $"{g.Key}: {string.Join("; ", g)}").ToList();

    /// <summary>One line per warning, word for word (a number in it may be the fault).</summary>
    public static List<string> Warnings(IReadOnlyList<(string File, string Format)> written, IEnumerable<(string File, string Text)> said) =>
        said.GroupBy(x => x.Text, StringComparer.Ordinal).Select(g => $"{Who(written, g.Select(x => x.File))}: {g.Key}").ToList();

    /// <summary>The files by name, those of a format as "each of 3 step" when it is every one of them.</summary>
    private static string Who(IReadOnlyList<(string File, string Format)> written, IEnumerable<string> files)
    {
        var left = files.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var all = new List<string>();
        foreach (var format in written.GroupBy(w => w.Format, w => w.File, StringComparer.Ordinal))
        {
            var names = format.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (names.Count < 2 || !names.All(n => left.Contains(n, StringComparer.OrdinalIgnoreCase))) continue;
            all.Add($"each of {names.Count} {format.Key}");
            left.RemoveAll(n => names.Contains(n, StringComparer.OrdinalIgnoreCase));
        }
        if (left.Count > 0) all.Add(SavePlan.Names(left));
        return string.Join(", ", all);
    }

    /// <summary>Texts that are the same but for their numbers, as one.</summary>
    private static string Merged(List<string> texts)
    {
        var numbers = texts.Select(t => Number().Matches(t).Select(m => m.Value).ToArray()).ToList();
        int i = -1;
        return Number().Replace(texts[0], m => { i++; return numbers.All(n => n[i] == m.Value) ? m.Value : "…"; });
    }
}
