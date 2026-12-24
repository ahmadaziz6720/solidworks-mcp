using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// S217: whether every copy of a pattern or mirror is there whole. A pattern's faces are not only its copies' own: a copy
/// flush with the body lists the body's whole face, and one on geometry already there lists none, so their area says
/// nothing on a copy being clipped. Each of the seeds' own faces is looked for on the body at each copy's place instead.
/// </summary>
public sealed partial class PartFeatureService
{
    private const int MaxSeedFaces = 200;       // seeds with more own faces are not compared
    private const int MaxCopyPoints = 6000;     // points looked up over all the copies (a COM call or two each)
    private const int MaxHiddenFaces = 2000;    // bodies with more faces are not read for what a copy with a face missing changed (S326)
    private const int MaxSensePoints = 10000;   // points looked up over all the copies in each sense a pattern may have run (S329)
    private const int MaxHiddenPoints = 30000;  // points looked up over all the copies with a face missing
    private const int MaxLookedPlaces = MaxHiddenPoints / 12; // a pattern of more places is looked at by sample (S331)
    private const int MinLookedCopies = 64;     // copies with a face missing looked at whatever their seed's faces

    /// <summary>One of the seeds' own faces as it was before the pattern: its signature (null: a cone, a spline …), area and points on it.</summary>
    private sealed record OwnFace(FaceSig? Sig, double Area, List<Vec3> Points);

    /// <summary>The seeds' faces: their own, and the signatures of those they share with a feature that is not copied.</summary>
    private sealed record SeedFaces(List<OwnFace> Own, List<FaceSig> Shared, int SharedCount);

    /// <summary>
    /// Reads the seeds' faces, each once (two seeds that meet in a face both list it). Before the pattern: a copy that runs into
    /// the seed changes them. Null when they can't be compared (none of their own, too many, one unread).
    /// </summary>
    private static SeedFaces? ReadSeedFaces(List<IFeature> seeds)
    {
        try
        {
            var ids = seeds.Select(f => f.GetID()).ToHashSet();
            var seen = new List<IFace2>();
            var own = new List<OwnFace>();
            var shared = new List<FaceSig>();
            int sharedCount = 0;
            foreach (var f in seeds.SelectMany(FeatureFaces))
            {
                if (seen.Any(s => s.IsSame((Face2)f))) continue;
                if (seen.Count >= MaxSeedFaces) return null;
                seen.Add(f);
                var sigs = Signatures([f], out double area);
                FaceSig? sig = sigs.Count > 0 ? sigs[0] : null;
                if (f.Feature() is not { } owner || !ids.Contains(owner.GetID()))
                {
                    // The body's own face, grown by the seed's: how far the seed's part of it goes is not known.
                    sharedCount++;
                    if (sig is { } s) shared.Add(s);
                    continue;
                }
                var points = FacePoints(f, sig is { Kind: 'p' });
                if (points.Count == 0) return null;
                own.Add(new OwnFace(sig, area, points));
            }
            return own.Count == 0 ? null : new SeedFaces(own, shared, sharedCount);
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    /// <summary>Points spread over a face, its corners among them: a lattice on its tessellation, put on the surface when it is curved.</summary>
    private static List<Vec3> FacePoints(IFace2 f, bool plane)
    {
        var tess = ComArgs.Doubles((object?)f.GetTessTriangles(true));
        int n = tess.Length / 9 <= 8 ? 5 : tess.Length / 9 <= 40 ? 2 : 1; // lattice steps along a triangle's side
        var points = new List<Vec3>();
        var seen = new HashSet<(long, long, long)>();
        for (int i = 0; i + 8 < tess.Length; i += 9)
        {
            Vec3 a = Vec3.From(tess, i), b = Vec3.From(tess, i + 3), c = Vec3.From(tess, i + 6);
            for (int u = 0; u <= n; u++)
                for (int v = 0; u + v <= n; v++)
                {
                    var p = a + (b - a) * ((double)u / n) + (c - a) * ((double)v / n);
                    if (seen.Add(((long)Math.Round(p.X * 1e7), (long)Math.Round(p.Y * 1e7), (long)Math.Round(p.Z * 1e7)))) points.Add(p);
                }
        }
        points = Thin(points, 150);
        if (plane) return points;
        return points.Select(p => f.ClosestPoint(p)).Where(p => p.Length >= 3).Select(p => Vec3.From(p)).ToList();
    }

    private static List<Vec3> Thin(List<Vec3> points, int max)
    {
        if (points.Count <= max) return points;
        double step = (double)points.Count / max;
        return Enumerable.Range(0, max).Select(i => points[(int)(i * step)]).ToList();
    }

    /// <summary>
    /// True when each of the seeds' own faces lies whole on the solid bodies at every copy's place: every point of it on a face
    /// of the same plane, cylinder or sphere (a plane's outward side too), and those faces together no smaller than it (a hole
    /// in one between the points). A shared face's plane or cylinder must be there as well. False when it can't be told.
    /// </summary>
    private static bool CopiesWhole(IModelDoc2 d, SeedFaces? seed, IReadOnlyList<Rigid> copies)
    {
        if (seed is null || copies.Count == 0 || d is not IPartDoc part) return false;
        try
        {
            if (ReadBodyFaces(part.Bodies(swBodyType_e.swSolidBody, visibleOnly: false), MaxSignatureFaces) is not { } body) return false;
            int perFace = Math.Max(1, MaxCopyPoints / (copies.Count * seed.Own.Count));
            if (perFace < 12) return false; // too few points to tell a clipped face
            foreach (var x in copies)
            {
                if (seed.Shared.Any(s => { var t = Apply(s, x); return !body.Any(b => b.Sig is { } bs && Same(t, bs)); })) return false;
                foreach (var own in seed.Own)
                {
                    FaceSig? at = own.Sig is { } os ? Apply(os, x) : null;
                    var near = Near(body, at);
                    var hit = new HashSet<int>();
                    int last = 0;
                    foreach (var p in Thin(own.Points, perFace))
                    {
                        var q = x.Pt(p);
                        int i = last < near.Count && Topology.DistanceToFace(near[last].Face, q) < PosTol ? last
                            : near.FindIndex(b => Topology.DistanceToFace(b.Face, q) < PosTol);
                        if (i < 0) return false;
                        hit.Add(last = i);
                    }
                    if (hit.Sum(i => near[i].Area) < own.Area * (1 - 1e-4)) return false;
                }
            }
            return true;
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return false; }
    }

    /// <summary>A body's face with its signature (null: a cone, a spline …) and area.</summary>
    private readonly record struct BodyFace(IFace2 Face, FaceSig? Sig, double Area);

    /// <summary>The bodies' faces, null when there are more than <paramref name="max"/>.</summary>
    private static List<BodyFace>? ReadBodyFaces(IEnumerable<IBody2> bodies, int max)
    {
        var faces = bodies.SelectMany(b => b.Faces()).ToList();
        if (faces.Count > max) return null;
        return faces.Select(f => new BodyFace(f, Signatures([f], out double area) is [var s, ..] ? s : null, area)).ToList();
    }

    /// <summary>The faces a face of signature <paramref name="at"/> can lie on.</summary>
    private static List<BodyFace> Near(List<BodyFace> body, FaceSig? at) =>
        body.Where(b => at is { } t ? b.Sig is { } bs && Same(t, bs) : b.Sig is null).ToList();

    private static bool On(List<BodyFace> faces, Vec3 p) => faces.Any(b => Topology.DistanceToFace(b.Face, p) < PosTol);

    /// <summary>Copies of the solid bodies, to read after the pattern what was there before it (S326). Null when they can't be copied or have too many faces.</summary>
    private static List<IBody2>? CopySolidBodies(IModelDoc2 d)
    {
        try
        {
            var bodies = ((IPartDoc)d).Bodies(swBodyType_e.swSolidBody, visibleOnly: false);
            return bodies.Sum(b => b.GetFaceCount()) > MaxHiddenFaces ? null : bodies.Select(b => (IBody2)(object)b.Copy()).ToList();
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    /// <summary>The solid bodies now, their faces, those there before the pattern, and the seeds' own among these.</summary>
    private sealed record BodyStates(List<IBody2> Bodies, List<BodyFace> Now, List<BodyFace> Was, List<BodyFace> SeedWas);

    private static BodyStates? ReadStates(IPartDoc part, SeedFaces seed, List<IBody2> before)
    {
        var bodies = part.Bodies(swBodyType_e.swSolidBody, visibleOnly: false).ToList();
        if (ReadBodyFaces(bodies, MaxHiddenFaces) is not { } now || ReadBodyFaces(before, MaxHiddenFaces) is not { } was) return null;
        var seedWas = was.Where(b => seed.Own.Any(o => Math.Abs(o.Area - b.Area) <= 1e-6 * o.Area &&
            (o.Sig is { } os ? b.Sig is { } bs && Same(os, bs) : b.Sig is null) && o.Points.Take(8).All(p => Topology.DistanceToFace(b.Face, p) < PosTol))).ToList();
        return new BodyStates(bodies, now, was, seedWas);
    }

    /// <summary>
    /// The points of the seed's own faces, at the place of copy <paramref name="k"/>, where that copy changed material: on the
    /// body now, on no face before the pattern, and on no earlier copy (S326).
    /// </summary>
    private static IEnumerable<Vec3> ChangedPoints(BodyStates states, SeedFaces seed, IReadOnlyList<Rigid> copies, int k, int perFace)
    {
        var x = copies[k];
        var earlier = copies.Take(k).Select(c => c.Inverse()).ToList();
        // Only a point within the seed's own box, brought back by an earlier copy, can lie on its faces (the margin is for a
        // curved face's points, which may fall short of its extent): no COM call for the others (S331: every place is looked at).
        var all = seed.Own.SelectMany(o => o.Points).ToList();
        Vec3 lo = new(all.Min(p => p.X), all.Min(p => p.Y), all.Min(p => p.Z)), hi = new(all.Max(p => p.X), all.Max(p => p.Y), all.Max(p => p.Z));
        double margin = 0.1 * (hi - lo).Length + 1e-4;
        bool InBox(Vec3 q) => q.X >= lo.X - margin && q.Y >= lo.Y - margin && q.Z >= lo.Z - margin &&
                              q.X <= hi.X + margin && q.Y <= hi.Y + margin && q.Z <= hi.Z + margin;
        foreach (var own in seed.Own)
        {
            FaceSig? at = own.Sig is { } os ? Apply(os, x) : null;
            if (Near(states.Now, at) is not { Count: > 0 } nearNow) continue;
            var nearWas = Near(states.Was, at);
            foreach (var p in Thin(own.Points, perFace).Select(x.Pt))
                if (On(nearNow, p) && !On(nearWas, p) && !earlier.Any(e => e.Pt(p) is var back && InBox(back) && On(states.SeedWas, back))) yield return p;
        }
    }

    /// <summary>One sense a pattern may have run in: how many points of its copies lie where material changed, and whether a copy
    /// beyond the seed's row along direction 1, and along direction 2, has one (S329).</summary>
    internal readonly record struct SenseTrace(int Points, bool Along1, bool Along2);

    /// <summary>
    /// S329: for each hypothesis of a linear pattern's senses, how many points of its copies lie where material changed
    /// (<see cref="ChangedPoints"/>), and whether a copy beyond the seed's row along direction 1 and along direction 2 has one.
    /// Null when it can't be read.
    /// </summary>
    /// <param name="places">The grid places of the copies, in the order of each list of <paramref name="copies"/>.</param>
    private static List<SenseTrace>? MaterialTraces(IModelDoc2 d, SeedFaces? seed, List<IBody2>? before,
        IReadOnlyList<(int I, int J)> places, IReadOnlyList<List<Rigid>> copies)
    {
        if (seed is null || before is null || d is not IPartDoc part) return null;
        int faces = Math.Max(1, copies.Count * places.Count * seed.Own.Count);
        if (faces * 12 > MaxHiddenPoints) return null; // too few points a face to compare
        int perFace = Math.Max(12, MaxSensePoints / faces);
        try
        {
            if (ReadStates(part, seed, before) is not { } states) return null;
            return copies.Select(c =>
            {
                var points = Enumerable.Range(0, c.Count).Select(k => ChangedPoints(states, seed, c, k, perFace).Count()).ToList();
                return new SenseTrace(points.Sum(), points.Where((n, k) => n > 0 && places[k].I > 0).Any(), points.Where((n, k) => n > 0 && places[k].J > 0).Any());
            }).ToList();
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    /// <summary>
    /// S329: which of the senses the faces leave open ran. The one that ran covers all that changed, so it is among those that
    /// cover the most (within a tenth: their points fall a little differently), and of these the one with copies along most
    /// directions, then the earlier (the one asked for). Two seeds a multiple of the spacing apart can cover the same material
    /// both ways, though the pattern asked for would change more: such a direction is ambiguous. Interop-free.
    /// </summary>
    internal static (int Index, bool Ambiguous1, bool Ambiguous2) SenseByMaterial(IReadOnlyList<(int S1, int S2)> senses, IReadOnlyList<SenseTrace> traces)
    {
        int most = traces.Max(t => t.Points);
        if (most == 0) return (0, false, false);
        var near = Enumerable.Range(0, traces.Count).Where(i => traces[i].Points >= 0.9 * most)
            .OrderByDescending(i => (traces[i].Along1 ? 1 : 0) + (traces[i].Along2 ? 1 : 0)).ToList();
        int told = near[0];
        return (told, near.Any(i => senses[i].S1 != senses[told].S1 && traces[i].Along1 && traces[told].Along1),
            near.Any(i => senses[i].S2 != senses[told].S2 && traces[i].Along2 && traces[told].Along2));
    }

    /// <summary>
    /// S326: which of the copies with a face missing changed nothing. Copies that overlap hide each other's end faces, so a missing
    /// face alone says nothing. A copy changed material where a point of the seed's own faces, at the copy's place, lies on the
    /// body now, lay on no face before the pattern, and lies on no earlier copy.
    /// </summary>
    /// <param name="before">The bodies before the pattern (<see cref="CopySolidBodies"/>); empty when there is no such state (an
    /// existing pattern): then any copy with a point on the body counts as formed. Null: they could not be read.</param>
    /// <param name="copies">Every copy looked at, in the pattern's order.</param>
    /// <param name="missing">The copies with a face missing; Hidden: every face that tells the copy from its neighbours.</param>
    /// <returns>The copies that changed nothing, whether a hidden one could not be told (it is not in the list), and the
    /// copies with a face missing that the point limits left unlooked at (S331; the hidden ones are looked at first).</returns>
    private static (List<int> Nothing, bool Unknown, HashSet<int> Unlooked) ChangedNothing(IModelDoc2 d, SeedFaces? seed, List<IBody2>? before,
        IReadOnlyList<Rigid> copies, IReadOnlyList<(int K, bool Hidden)> missing)
    {
        if (missing.Count == 0) return ([], false, []);
        var unread = (new List<int>(), missing.Any(m => m.Hidden), new HashSet<int>());
        if (seed is null || before is null || d is not IPartDoc part) return unread;
        try
        {
            if (ReadStates(part, seed, before) is not { } states) return unread;
            var looked = missing.OrderByDescending(m => m.Hidden).Take(Math.Max(MinLookedCopies, MaxHiddenPoints / (12 * seed.Own.Count))).ToList();
            int perFace = Math.Max(12, MaxHiddenPoints / (looked.Count * seed.Own.Count));

            // The part of a face the seed shares with the body is not known, so a copy lying on the body may have changed
            // material there unseen; one clear of every body's box did not.
            bool MayHave(int k)
            {
                if (seed.SharedCount == 0) return false;
                var ps = seed.Own.SelectMany(o => o.Points).Select(copies[k].Pt).ToList();
                double[] box = [ps.Min(p => p.X), ps.Min(p => p.Y), ps.Min(p => p.Z), ps.Max(p => p.X), ps.Max(p => p.Y), ps.Max(p => p.Z)];
                return BoxOnAnyBody(box, states.Bodies.Select(b => b.Box()).Where(b => b.Length >= 6).ToList(), [Vec3.Zero]);
            }

            var still = looked.Where(m => !ChangedPoints(states, seed, copies, m.K, perFace).Any()).OrderBy(m => m.K).ToList();
            var mayHave = still.Where(m => MayHave(m.K)).ToList();
            return (still.Except(mayHave).Select(m => m.K).ToList(), mayHave.Any(m => m.Hidden),
                missing.Select(m => m.K).Except(looked.Select(m => m.K)).ToHashSet());
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return unread; }
    }

    /// <summary>S217: the area line of copies found whole (<see cref="CopiesWhole"/>), a check in place of <see cref="AreaWarning"/>.</summary>
    internal static string CoincideNote(double ratio, int instances, int shared, string? emptyNote = null) =>
        FormattableString.Invariant($"the new faces' area is {Math.Round(ratio, 3)} x {instances} seed copies") +
        (emptyNote is null ? "" : $" ({emptyNote} and is left out)") +
        ": faces of the copies coincide with geometry already there; each of the seed's faces is found whole at every copy" +
        (shared == 0 ? "" : FormattableString.Invariant($" ({shared} shared with the body compared by position only)"));
}
