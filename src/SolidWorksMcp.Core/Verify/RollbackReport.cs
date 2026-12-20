namespace SolidWorksMcp.Core.Verify;

// Pure text for FeatureVerifier.Rollback (no SOLIDWORKS types; linked into the offline unit tests).

/// <summary>The one-line report of a rollback.</summary>
internal static class RollbackReport
{
    /// <summary>
    /// <paramref name="removed"/>: the features deleted; <paramref name="left"/>: those still there with an id the call's
    /// snapshot did not hold. A left one whose type is in <paramref name="systemTypes"/> (a folder or system node, e.g. a
    /// cut-list folder remade under a new id) is not counted: feature_list does not show it, and the call did not make it
    /// (S247). The rest are named, so the leftover can be found.
    /// </summary>
    public static string Line(IReadOnlyCollection<string> removed, IReadOnlyList<(string Name, string Type)> left, IReadOnlySet<string> systemTypes)
    {
        var real = left.Where(x => !systemTypes.Contains(x.Type)).ToList();
        if (real.Count == 0)
            return removed.Count == 0 ? "Nothing was left behind." : $"Rolled back: deleted {string.Join(", ", removed.Distinct())}.";
        string names = string.Join(", ", real.Take(6).Select(x => $"'{x.Name}' ({x.Type})")) + (real.Count > 6 ? $" and {real.Count - 6} more" : "");
        return $"Rollback incomplete: {names} remain{(real.Count == 1 ? "s" : "")} in the tree (feature_list shows {(real.Count == 1 ? "it" : "them")}).";
    }
}
