using SolidWorksMcp.Core.Services;

namespace SolidWorksMcp.Core.Documents;

/// <summary>Documents doc_save {all} or {references} left unsaved for one reason: how many, and the first names.</summary>
public sealed record SkippedDocs(string Why, int Count, IReadOnlyList<string> Documents);

/// <summary>
/// S187: the rules of a save of several documents and of what doc_close says of those it took with it (interop-free, unit-tested).
/// A forced rebuild leaves every document of an assembly unsaved, the user's and the read-only ones too: what may be written is
/// decided here, a document at a time, and every other one is named with its reason.
/// </summary>
public static class SavePlan
{
    /// <summary>Whether doc_save's arguments ask for several documents; refuses the ones that do not go together.</summary>
    public static bool Many(string mode, string? path, bool overwrite, string? doc, bool all, bool references)
    {
        if (!all && !references) return false;
        if (all && references) throw SwException.InvalidArgument("Pass all or references, not both.", "all saves what references would, and the rest.");
        if (mode.Trim().ToLowerInvariant() is not ("inplace" or "in_place" or "") || !string.IsNullOrWhiteSpace(path) || overwrite)
            throw SwException.InvalidArgument($"{(all ? "all" : "references")} saves each document to its own file: it takes no mode 'as' or 'copy', path or overwrite.",
                "Save one document elsewhere with a call of its own.");
        if (all && !string.IsNullOrWhiteSpace(doc))
            throw SwException.InvalidArgument("all takes no doc.", "references:true saves one document and what it references.");
        return true;
    }

    /// <summary>
    /// Why an unsaved document is not saved, null when it is. <paramref name="access"/> is owned, adopted, readOnly or foreign;
    /// <paramref name="named"/>: the caller named it (references' own target), which an adopted one needs.
    /// <paramref name="onlyOpened"/>: the server's by S62 (d) alone, loaded from a file it once opened and never wrote.
    /// </summary>
    public static string? Skip(string access, bool readOnly, bool hasFile, bool onlyOpened, bool named) =>
        access == "foreign" ? "foreign: not made or opened by this server"
        : readOnly || access == "readOnly" ? "opened read-only"
        : !hasFile ? "never saved, so it has no file: doc_save mode 'as' with a path"
        : named ? null
        : access != "owned" ? "adopted, the user's: doc_save with its doc saves it"
        : onlyOpened ? "loaded with an assembly or drawing, from a file this server never wrote: doc_save with its doc saves it"
        : null;

    /// <summary>
    /// The order to save in, as indices: by <paramref name="rank"/> (0 part, 1 assembly, 2 drawing), and within one rank what a
    /// document references (<paramref name="refs"/>) before it. References that go round in a ring keep the order given.
    /// </summary>
    public static List<int> Order(IReadOnlyList<int> rank, IReadOnlyList<IReadOnlyCollection<int>> refs)
    {
        var order = new List<int>();
        var seen = new HashSet<int>();
        void Visit(int i)
        {
            if (!seen.Add(i)) return;
            foreach (int r in refs[i])
                if (rank[r] == rank[i]) Visit(r);
            order.Add(i);
        }
        foreach (int i in Enumerable.Range(0, rank.Count).OrderBy(i => rank[i])) Visit(i);
        return order;
    }

    /// <summary>The documents by reason, in the order met; null for none.</summary>
    public static List<SkippedDocs>? Group(IEnumerable<(string Name, string Why)> skipped)
    {
        var groups = skipped.GroupBy(s => s.Why)
            .Select(g => new SkippedDocs(g.Key, g.Count(), ListTrim.First(g.Select(s => s.Name).ToList()) ?? [])).ToList();
        return groups.Count > 0 ? groups : null;
    }

    /// <summary>"a, b, c, d, e and 7 more".</summary>
    public static string Names(IReadOnlyList<string> names) =>
        string.Join(", ", names.Take(ListTrim.FirstNames)) + (names.Count > ListTrim.FirstNames ? $" and {names.Count - ListTrim.FirstNames} more" : "");

    /// <summary>
    /// A virtual part's document: SOLIDWORKS keeps it in a folder "VC~~" of its temp folder (S186 b) and writes it with the
    /// assembly that holds it, so it is neither saved nor listed for itself.
    /// </summary>
    public static bool IsVirtual(string path) => path.Contains(@"\VC~~\", StringComparison.OrdinalIgnoreCase) && Path.GetFileName(path).Contains('^');

    /// <summary>What became of a document that closed.</summary>
    public enum Fate { Unchanged, Saved, NotSaved }

    /// <summary>
    /// Read before the close and after its save: unsaved changes still there are lost with it, as are those whose flag went
    /// with no file written.
    /// </summary>
    public static Fate FateOf(bool dirtyAtStart, bool dirtyAtClose, bool written) =>
        dirtyAtClose ? Fate.NotSaved : written ? Fate.Saved : dirtyAtStart ? Fate.NotSaved : Fate.Unchanged;

    /// <summary>doc_close's line on the documents SOLIDWORKS closed along with the one asked for; null for none.</summary>
    public static string? AlsoClosed(IReadOnlyList<(string Title, Fate Fate)> closed)
    {
        if (closed.Count == 0) return null;
        var parts = new List<string>();
        foreach (var (fate, word) in new[] { (Fate.Saved, "saved"), (Fate.Unchanged, "unchanged"), (Fate.NotSaved, "with changes NOT saved") })
        {
            var names = closed.Where(c => c.Fate == fate).Select(c => c.Title).ToList();
            if (names.Count > 0) parts.Add($"{names.Count} {word} ({Names(names)})");
        }
        return $"SOLIDWORKS also closed: {string.Join("; ", parts)}.";
    }
}
