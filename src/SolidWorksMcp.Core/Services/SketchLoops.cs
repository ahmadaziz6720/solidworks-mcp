namespace SolidWorksMcp.Core.Services;

// Interop-free half of what model_review and a failed rebuild say of a sketch's contour (linked into the offline unit tests).

/// <summary>
/// A segment tied to model edges by an offsetedge relation (a converted face loop, an offset of model edges): its number
/// (the second int of ISketchSegment.GetID, counted per <see cref="Kind"/>), and its ends in sketch meters.
/// </summary>
internal sealed record LoopSegment(string Name, int Kind, int Id, bool Construction, (double X, double Y) Start, (double X, double Y) End);

internal static class SketchLoops
{
    private const double Tol = 1e-7; // m

    /// <summary>
    /// S303: the segments a converted or offset loop gained when the model's outline changed under it. SOLIDWORKS adds them
    /// as regular lines whatever the rest of the loop is, so they show in a loop of construction lines only; a regular loop
    /// that gained some still closes and follows the model by design. Told from sides the user set back to regular by their
    /// numbers (VERIFIED on 2023): a converted loop's are consecutive, a gained segment's come later and two apart, a hidden
    /// reference curve between them. All regular segments of a loop must read so, at least two: when in doubt, none.
    /// </summary>
    public static List<string> Gained(IReadOnlyList<LoopSegment> segments)
    {
        var names = new List<string>();
        foreach (var loop in Chains(segments))
        {
            var added = loop.Where(s => !s.Construction).ToList();
            if (added.Count < 2 || added.Count == loop.Count) continue;
            if (added.All(a => loop.Where(o => o != a && o.Kind == a.Kind).All(o => Math.Abs(o.Id - a.Id) > 1 && (!o.Construction || o.Id < a.Id))))
                names.AddRange(added.OrderBy(a => a.Kind).ThenBy(a => a.Id).Select(a => a.Name));
        }
        return names;
    }

    /// <summary>The segments in groups that hang together by their ends.</summary>
    private static List<List<LoopSegment>> Chains(IReadOnlyList<LoopSegment> segments)
    {
        static bool Same((double X, double Y) a, (double X, double Y) b) => Math.Abs(a.X - b.X) < Tol && Math.Abs(a.Y - b.Y) < Tol;
        static bool Meet(LoopSegment a, LoopSegment b) => Same(a.Start, b.Start) || Same(a.Start, b.End) || Same(a.End, b.Start) || Same(a.End, b.End);
        var left = segments.ToList();
        var chains = new List<List<LoopSegment>>();
        while (left.Count > 0)
        {
            var chain = new List<LoopSegment> { left[0] };
            left.RemoveAt(0);
            for (int i = 0; i < chain.Count; i++)
            {
                var next = left.Where(s => Meet(s, chain[i])).ToList();
                chain.AddRange(next);
                left.RemoveAll(next.Contains);
            }
            chains.Add(chain);
        }
        return chains;
    }

    /// <summary>
    /// What a sketch's contour is, in words: "closes (3 loops)", "closes but crosses or touches itself (EntUnspecBad)",
    /// "does not close: 2 open contours beside 1 closed (ManyOpen)". <paramref name="problem"/>: the status of
    /// ISketch.CheckFeatureUse when it is not OK. Null for a sketch without contours.
    /// </summary>
    public static string? Describe(int closed, int open, string? problem)
    {
        if (closed + open == 0) return null;
        string code = problem is null ? "" : $" ({problem})";
        if (open > 0) return $"does not close: {open} open contour{(open == 1 ? "" : "s")}{(closed > 0 ? $" beside {closed} closed" : "")}{code}";
        if (problem is null) return closed == 1 ? "closes" : $"closes ({closed} loops)";
        return closed == 1 ? $"closes but crosses or touches itself{code}" : $"has {closed} closed loops, but one crosses or touches itself or another{code}";
    }

    /// <summary>
    /// S314: where a profile is open, the ends no other segment meets: "; loose ends: Line2 at [20, -15], Line4 at [-20, -15]"
    /// (sketch mm), six at most. Empty when every end meets one.
    /// </summary>
    public static string LooseEnds(IReadOnlyList<LoopSegment> segments)
    {
        const int max = 6;
        static string Mm(double m) => (Math.Round(m * 1000, 6) + 0.0).ToString(System.Globalization.CultureInfo.InvariantCulture);
        var ends = segments.SelectMany(s => new[] { (s.Name, P: s.Start), (s.Name, P: s.End) }).ToList();
        var loose = ends.Where((e, i) => !ends.Where((_, j) => j != i).Any(o => Math.Abs(o.P.X - e.P.X) < Tol && Math.Abs(o.P.Y - e.P.Y) < Tol)).ToList();
        return loose.Count == 0 ? ""
            : $"; loose ends: {string.Join(", ", loose.Take(max).Select(e => $"{e.Name} at [{Mm(e.P.X)}, {Mm(e.P.Y)}]"))}{(loose.Count > max ? ", …" : "")}";
    }

    /// <summary>"8 segments (Line34, Line36, Line38, …)".</summary>
    public static string Count(IReadOnlyList<string> gained) =>
        $"{gained.Count} segments ({string.Join(", ", gained.Take(8))}{(gained.Count > 8 ? ", …" : "")})";
}
