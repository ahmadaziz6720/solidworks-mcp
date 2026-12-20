namespace SolidWorksMcp.Core.Services;

/// <summary>
/// S149 (b), (c): the rules that keep a long session's reads short (interop-free, unit-tested). With 36 to 190 documents
/// loaded, sw_status and doc_list gave every one in full (20 000 to 60 000 characters a call) to learn that none or three
/// were unsaved; asm_component_list gave 30 to 90 components in full to read one; doc_rebuild named about 100 of the
/// user's documents it left unsaved.
/// </summary>
public static class ListTrim
{
    /// <summary>How many names a list of the user's documents keeps (leftDirtyForeign); the rest are counted.</summary>
    public const int FirstNames = 5;

    /// <summary>
    /// doc_list's filter: null for none (every document). "owned" keeps the server's documents (owned, adopted, readOnly:
    /// any but the user's foreign ones), "dirty" those with unsaved changes; both ("owned,dirty") keep either.
    /// </summary>
    public static (bool Owned, bool Dirty)? DocFilter(string? filter)
    {
        if (string.IsNullOrWhiteSpace(filter)) return null;
        bool owned = false, dirty = false;
        foreach (string part in filter.Split([',', ' ', '|'], StringSplitOptions.RemoveEmptyEntries))
        {
            switch (part.Trim().ToLowerInvariant())
            {
                case "owned": owned = true; break;
                case "dirty": dirty = true; break;
                case "all": return null;
                default:
                    throw SwException.InvalidArgument($"Unknown filter '{part}'.", "Use owned, dirty, or owned,dirty (either).");
            }
        }
        return (owned, dirty);
    }

    /// <summary>Whether a document passes the filter: the server's (not foreign) for owned, unsaved for dirty.</summary>
    public static bool Keeps((bool Owned, bool Dirty)? filter, bool foreign, bool dirty) =>
        filter is not { } f || (f.Owned && !foreign) || (f.Dirty && dirty);

    /// <summary>
    /// sw_status's line for the documents it counts and does not list (null when it lists them all). <paramref name="loaded"/>
    /// of the <paramref name="more"/> were loaded by this server (the components of an assembly it opened, a drawing's model),
    /// the rest are the user's: S282, the note does not call the server's loads the user's.
    /// </summary>
    public static string? MoreOpenNote(int more, int loaded = 0)
    {
        if (more <= 0) return null;
        loaded = Math.Clamp(loaded, 0, more);
        string whose = loaded == 0 ? "the user's"
            : loaded == more ? "loaded by this server with the documents it opened"
            : $"{more - loaded} the user's, {loaded} loaded by this server with the documents it opened";
        return $"{more} more open ({whose}, saved): doc_list lists them.";
    }

    /// <summary>The first <see cref="FirstNames"/> of <paramref name="names"/>; null for none.</summary>
    public static IReadOnlyList<string>? First(IReadOnlyList<string> names) =>
        names.Count == 0 ? null : names.Count <= FirstNames ? names : names.Take(FirstNames).ToList();

    /// <summary>
    /// asm_component_list's filters: a name that starts with <paramref name="prefix"/> (case ignored; "sub-1/" for a
    /// subassembly's children), and with <paramref name="unconstrained"/> only a component not fully constrained (a fixed one
    /// is: SOLIDWORKS reads it "fully").
    /// </summary>
    public static bool KeepsComponent(string name, string? prefix, bool unconstrained, Func<(bool Fixed, string? Constrained)> state)
    {
        if (!string.IsNullOrEmpty(prefix) && !name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return false;
        if (!unconstrained) return true;
        var (isFixed, constrained) = state();
        return !isFixed && constrained != "fully";
    }

    /// <summary>
    /// sw_status's note when its read of the documents ran past its own limit. It answers all the same, so the note says
    /// what was skipped, not the TIMEOUT error text, which reads as a call that failed (S149 b).
    /// </summary>
    public static string StatusSkipped(SwException ex) => ex.Code == ErrorCodes.Timeout
        ? "Document details skipped: reading them ran past sw_status's limit, and this answer did not wait for them (recentOps shows when that read ends)."
        : ex.ToAgentText();
}
