using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Verify;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// What a linear pattern's instances left in the model, read from an existing pattern (S156): the grid, the instances
/// that left none of the seed's faces where the pattern puts them, and the directions none of whose instances did.
/// </summary>
/// <param name="Empty">Instances that formed nothing, 1-based (place along direction 1, place along direction 2).</param>
/// <param name="Lost1">Direction 1 has more than one place and no instance beyond the seed's row formed anything.</param>
/// <param name="FlipFits">S166: false when a lost direction's empty instances lie off every solid body's box in both
/// senses, so its flip would put them off the body too; true when they may lie on it, or it can't be told.</param>
public sealed record LinearInstances(string Pattern, int Count1, int Count2, int Checked, IReadOnlyList<(int I, int J)> Empty,
    bool Lost1, bool Lost2, bool FlipFits = true);

public sealed partial class PartFeatureService
{
    /// <summary>
    /// The instances (0-based grid places, the seed's (0, 0) left out) that formed nothing where hypothesis
    /// <paramref name="h"/> puts them, whether some could not be told, and the places looked at. Shared by
    /// feature_pattern_linear and dimension_set's check of an existing pattern (S156), which has no
    /// <paramref name="before"/> (an empty list). S331: every place is looked at, not the sample that tells the sense, up to
    /// the point limits: a place not looked at may have formed nothing.
    /// </summary>
    private static (List<(int I, int J)> Empty, bool Unknown, List<(int I, int J)> Looked) EmptyInstances(IModelDoc2 d, SeedFaces? own, List<IBody2>? before, List<FaceSig> seed,
        List<FaceSig> result, Hypothesis h, Vec3 u1, double s1, int n1, Vec3? u2, double s2, int n2)
    {
        var places = (long)n1 * n2 - 1 <= MaxLookedPlaces
            ? (from i in Enumerable.Range(0, n1) from j in Enumerable.Range(0, n2) where i != 0 || j != 0 select (I: i, J: j)).ToList()
            : GridSample(n1, n2).ToList();
        var copies = places.Select(ij => Rigid.Translate(u1 * (ij.I * s1 * h.S1) + (u2 ?? Vec3.Zero) * (ij.J * s2 * h.S2))).ToList();
        var (nothing, unknown, unlooked) = ChangedNothing(d, own, before, copies, MissingFaces(seed, result, copies));
        return (nothing.Select(k => places[k]).ToList(), unknown, places.Where((_, k) => !unlooked.Contains(k)).ToList());
    }

    /// <summary>
    /// The copies with a seed face missing from <paramref name="result"/>: clipped, off the body, on what is there already, or run
    /// into a copy or a wall (<see cref="ChangedNothing"/> tells them apart, S326). Hidden are those with none of the faces the
    /// copy's motion moves (S125: a plane parallel to a shift lies where the seed's own, or another instance's, face lies, so it is
    /// "found" for an instance off the body); a shift that moves none (a cut along its own axis) falls back to all the seed's faces.
    /// </summary>
    private static List<(int K, bool Hidden)> MissingFaces(List<FaceSig> seed, List<FaceSig> result, IReadOnlyList<Rigid> copies) =>
        Enumerable.Range(0, copies.Count)
            .Where(k => Score(seed, result, [copies[k]]).Matched < seed.Count)
            .Select(k =>
            {
                var moved = seed.Where(s => !Same(s, Apply(s, copies[k]))).ToList();
                return (k, Score(moved.Count > 0 ? moved : seed, result, [copies[k]]).Matched == 0);
            })
            .ToList();

    /// <summary>S125: instance places (1-based, the seed's (1, 1) left out) named for a message: "4" along one direction, "(2, 3)" in a grid; the first 8.</summary>
    private static string EmptyPlaces(IReadOnlyList<(int I, int J)> places, bool grid) =>
        string.Join(", ", places.Take(8).Select(p => grid ? FormattableString.Invariant($"({p.I}, {p.J})") : FormattableString.Invariant($"{p.I}"))) +
        (places.Count > 8 ? FormattableString.Invariant($" and {places.Count - 8} more") : "");

    /// <summary>
    /// S156: checks an existing linear pattern's instances as feature_pattern_linear checks a new one, both senses of each
    /// direction tried (the pattern's own sense is SOLIDWORKS'). Null when the pattern can't be read or checked (no
    /// definition, no direction, a seed without planar, cylindrical or spherical faces, too many faces): a check, not
    /// the caller's work. Reading the definition's seeds and directions may need AccessSelections, released at once.
    /// </summary>
    internal static LinearInstances? CheckLinearInstances(IModelDoc2 d, IFeature pattern)
    {
        try
        {
            if ((object?)pattern.GetDefinition() is not ILinearPatternFeatureData data) return null;
            int n1 = data.D1TotalInstances;
            bool two = data.IsDirection2Specified();
            int n2 = two ? data.D2TotalInstances : 1;
            double s1 = data.D1Spacing, s2 = two ? data.D2Spacing : 0;
            if (n1 < 1 || n2 < 1 || n1 * n2 < 2) return null;

            var (seeds, u1, u2) = ReadPattern(data, two);
            if ((seeds.Count == 0 || u1 is null || (two && u2 is null)) && data.AccessSelections((ModelDoc2)d, null))
            {
                try { (seeds, u1, u2) = ReadPattern(data, two); }
                finally { data.ReleaseSelectionAccess(); }
            }
            if (seeds.Count == 0 || u1 is not Vec3 dir1 || (two && u2 is null)) return null;

            var seedSigs = Signatures(seeds.SelectMany(FeatureFaces), out _);
            var faces = FeatureFaces(pattern);
            if (seedSigs.Count == 0 || faces.Count > MaxSignatureFaces) return null;
            var res = Signatures(faces, out _);
            var h = BestOf(LinearHypotheses(seedSigs, res, dir1, s1, n1, u2, s2, n2));
            // S326: copies that overlap leave no end faces either, and are not named for it; what was there before is not known here.
            var (empty, _, looked) = EmptyInstances(d, ReadSeedFaces(seeds), [], seedSigs, res, h, dir1, s1, n1, u2, s2, n2);
            // A direction is lost when every instance looked at off the seed's own row along it formed nothing.
            var none = empty.ToHashSet();
            bool Lost(bool first) => (first ? n1 : n2) > 1 && looked.Where(ij => first ? ij.I > 0 : ij.J > 0).All(none.Contains);
            bool lost1 = Lost(true), lost2 = Lost(false);
            bool fits = !(lost1 || lost2) || FlipFits(d, seeds, empty, h, dir1, s1, u2, s2, lost1, lost2);
            return new LinearInstances(pattern.Name, n1, n2, looked.Count, empty.Select(ij => (ij.I + 1, ij.J + 1)).ToList(), lost1, lost2, fits);
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    /// <summary>
    /// S166: whether a lost direction's flip could put its empty instances on the body: the seed's box, moved to each
    /// empty instance in both senses of each lost direction (SOLIDWORKS' own sense is not known when nothing formed),
    /// overlaps a solid body's box. Boxes are loose, so this errs toward true; true as well when a box can't be read.
    /// </summary>
    private static bool FlipFits(IModelDoc2 d, List<IFeature> seeds, List<(int I, int J)> empty, Hypothesis h, Vec3 u1, double s1,
        Vec3? u2, double s2, bool lost1, bool lost2)
    {
        try
        {
            var seedBoxes = seeds.SelectMany(FeatureFaces).Select(f => f.Box()).Where(b => b.Length >= 6).ToList();
            var bodies = d is IPartDoc p ? p.Bodies(swBodyType_e.swSolidBody).Select(b => b.Box()).Where(b => b.Length >= 6).ToList() : [];
            if (seedBoxes.Count == 0 || bodies.Count == 0) return true;
            double[] seed =
            [
                seedBoxes.Min(b => b[0]), seedBoxes.Min(b => b[1]), seedBoxes.Min(b => b[2]),
                seedBoxes.Max(b => b[3]), seedBoxes.Max(b => b[4]), seedBoxes.Max(b => b[5]),
            ];
            int[] both = [1, -1];
            var shifts = from ij in empty
                         from a in lost1 ? both : [h.S1]
                         from b in lost2 ? both : [h.S2]
                         select u1 * (ij.I * s1 * a) + (u2 ?? Vec3.Zero) * (ij.J * s2 * b);
            return BoxOnAnyBody(seed, bodies, shifts);
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return true; }
    }

    /// <summary>
    /// S166: a box (min xyz, max xyz) moved by any of <paramref name="shifts"/> overlaps one of <paramref name="bodies"/>'
    /// boxes by more than 1 µm on every axis (touching is off). Interop-free.
    /// </summary>
    internal static bool BoxOnAnyBody(double[] box, IReadOnlyList<double[]> bodies, IEnumerable<Vec3> shifts)
    {
        const double tol = 1e-6;
        foreach (var t in shifts)
        {
            double[] m = [box[0] + t.X, box[1] + t.Y, box[2] + t.Z, box[3] + t.X, box[4] + t.Y, box[5] + t.Z];
            if (bodies.Any(b => Enumerable.Range(0, 3).All(k => Math.Min(m[k + 3], b[k + 3]) - Math.Max(m[k], b[k]) > tol))) return true;
        }
        return false;
    }

    /// <summary>The pattern's seed features and its directions' unit vectors (unsigned), as far as the definition gives them.</summary>
    private static (List<IFeature> Seeds, Vec3? U1, Vec3? U2) ReadPattern(ILinearPatternFeatureData data, bool two)
    {
        var seeds = ComArgs.Objects<IFeature>(Read(() => (object?)data.PatternFeatureArray));
        return (seeds, DirectionOf(Read(() => (object?)data.D1Axis)), two ? DirectionOf(Read(() => (object?)data.D2Axis)) : null);
    }

    private static object? Read(Func<object?> read)
    {
        try { return read(); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    /// <summary>A pattern direction reference's unit vector: a plane's normal, a straight edge's or an axis's direction.</summary>
    private static Vec3? DirectionOf(object? reference)
    {
        object? o = reference is IFeature f ? f.Specific() ?? f : reference;
        switch (o)
        {
            case IRefPlane rp:
            {
                var t = rp.RefPlaneXform();
                if (t.Length < 12) return null;
                var n = new Vec3(t[6], t[7], t[8]);
                return n.Length < 1e-12 ? null : n.Normalized();
            }
            case IRefAxis ax:
            {
                var p = ax.RefAxisEnds();
                if (p.Length < 6) return null;
                var v = Vec3.From(p, 3) - Vec3.From(p, 0);
                return v.Length < 1e-12 ? null : v.Normalized();
            }
            case IEdge e when Topology.Describe(e) is { Curve: "line", Direction: Vec3 u }:
                return u.Normalized();
            case IFace2 face when Topology.Describe(face) is { Surface: "plane", Normal: Vec3 fn }:
                return fn.Normalized();
        }
        return null;
    }
}
