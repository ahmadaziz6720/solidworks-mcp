namespace SolidWorksMcp.Core.Services;

// Interop-free half of the warning that sketch_delete took a segment that was not named (linked into the offline unit tests).

internal static class SketchRemoved
{
    private const int ListMax = 4; // dimensions and relations named in one warning

    /// <summary>
    /// S86 (a): the warning for a sketch_delete after which a segment that was not named is gone, or null. SOLIDWORKS removes
    /// a polygon's construction circle with its last line, and what was dimensioned or related to the circle goes with it
    /// (the other polygon was left with no size). <paramref name="unasked"/> are "Arc1 (construction circle, diameter 20 mm)";
    /// <paramref name="relations"/> are the relations that tied them ("equal: Arc1, Arc2"); <paramref name="dimensions"/>
    /// are the dimensions the sketch lost in the call ("D1@Sketch1 = 20 mm"), named or not: a dimension does not say what
    /// it measured.
    /// </summary>
    public static string? Warning(IReadOnlyList<string> unasked, IReadOnlyList<string> relations, IReadOnlyList<string> dimensions)
    {
        if (unasked.Count == 0) return null;
        string went = unasked.Count == 1 ? "a segment" : $"{unasked.Count} segments";
        string text = $"sketch_delete also removed {went} not named in the call: {string.Join(", ", unasked)}.";
        if (relations.Count > 0) text += $" Relations that tied {(unasked.Count == 1 ? "it" : "them")} went too: {List(relations)}.";
        if (dimensions.Count > 0) text += $" The sketch lost dimension(s) in the call: {List(dimensions)}.";
        return text + " What they sized or held may now be under-defined: sketch_info shows what is left.";
    }

    /// <summary>
    /// S184 (b): the warning for a sketch_delete of relations or dimensions after which something not named is gone
    /// ("relation R0a1b2c3d (equal: Arc1, Arc2)", "dimension D2@Sketch1 = 10 mm", "segment Line3"), or null.
    /// </summary>
    public static string? Others(IReadOnlyList<string> unasked) =>
        unasked.Count == 0 ? null
            : $"sketch_delete also removed what was not named in the call: {List(unasked)}. What it sized or held may now be under-defined: sketch_info shows what is left.";

    /// <summary>
    /// S226: the warning for a sketch_delete of segments that left points on no segment, such as the virtual sharp of a
    /// deleted line, or null. Each is its place and what holds it ("[40, 0]", ["D1@Sketch1"]).
    /// </summary>
    public static string? Left(IReadOnlyList<(string Place, IReadOnlyList<string> HeldBy)> points)
    {
        if (points.Count == 0) return null;
        bool one = points.Count == 1;
        return $"sketch_delete left {(one ? "a sketch point" : $"{points.Count} sketch points")} on no segment: {List(points.Select(Point).ToList())}. " +
               $"The sketch can read under-defined for {(one ? "it" : "them")}. If not wanted: sketch_delete {{at:{points[0].Place}, type:\"sketch_point\"}}" +
               (one ? "." : ", and so on (sketch_info lists them as freePoints).");
    }

    /// <summary>S226: the check line for a delete of relations or dimensions that left points free, or null.</summary>
    public static string? Loose(IReadOnlyList<(string Place, IReadOnlyList<string> HeldBy)> points) =>
        points.Count == 0 ? null : $"left on no segment: sketch point {List(points.Select(Point).ToList())}";

    /// <summary>S226: the check line naming the dimensions that went with the deleted segments or points, or null.</summary>
    public static string? Dimensions(IReadOnlyList<string> dimensions) =>
        dimensions.Count == 0 ? null : $"dimension(s) gone too: {List(dimensions, 20)}";

    private static string Point((string Place, IReadOnlyList<string> HeldBy) p) =>
        $"{p.Place} ({(p.HeldBy.Count == 0 ? "nothing holds it" : $"held by {List(p.HeldBy)}")})";

    private static string List(IReadOnlyList<string> items, int max = ListMax) =>
        string.Join("; ", items.Take(max)) + (items.Count > max ? $"; and {items.Count - max} more" : "");
}
