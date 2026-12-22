using System.Diagnostics;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// model_measure of a component, or a component's body, in an assembly (S197 b, S203): the least distance over its bodies,
/// read by IModelDoc2.ClosestDistance between whole bodies (VERIFIED: exact, 1 to 15 ms for two bodies of 150 faces), not
/// face by face. Bodies that interfere are told from bodies that touch by a boolean of moved copies.
/// </summary>
public sealed partial class MeasureService
{
    /// <summary>What the body pairs of one call may take, well inside its limit; pairs left over are said in a warning.</summary>
    private static readonly TimeSpan PairBudget = TimeSpan.FromSeconds(20);

    /// <summary>A body where it stands: its component, its transform to the document and its box there (null: unknown).</summary>
    private sealed record PlacedBody(IBody2 Body, IComponent2? Component, Xform ToDoc, double[]? Box)
    {
        public string Owner => Component?.Name2 ?? "";
        public string Label => $"body '{Body.Name}' of {Owner}";
        public bool Solid => Body.GetType() == (int)swBodyType_e.swSolidBody;
    }

    /// <summary>Two closest points (m, document space).</summary>
    private readonly record struct Near(double Distance, Vec3 P, Vec3 Q);

    private static bool IsBodies(Resolved r) => r.Kind is EntityKind.Body or EntityKind.Component;

    private static MeasureResult MeasureBodies(SwContext ctx, IModelDoc2 d, ISelectionMgr sel, Resolved ra, Resolved rb, List<ResolvedInfo> resolved)
    {
        RefuseItsOwn(ra, rb);
        if (IsBodies(ra) && IsBodies(rb))
            return BodiesToBodies(ctx, d, ra, rb, BodiesOf(ctx, d, ra), BodiesOf(ctx, d, rb), resolved);
        bool bodiesFirst = IsBodies(ra);
        var (entity, set) = bodiesFirst ? (rb, ra) : (ra, rb);
        return EntityToBodies(ctx, d, sel, entity, set, BodiesOf(ctx, d, set), bodiesFirst, resolved);
    }

    /// <summary>A component against itself, a part of it or one of its own bodies, faces, edges or vertices is 0 whatever the geometry.</summary>
    private static void RefuseItsOwn(Resolved a, Resolved b)
    {
        if (a.Kind != EntityKind.Component && b.Kind != EntityKind.Component) return;
        static string? Owner(Resolved r) => r.Obj switch
        {
            IComponent2 c => c.Name2,
            IBody2 body => OwnerOf(body, r)?.Name2,
            IFace2 or IEdge or IVertex => ReferenceService.OwnerOf(r)?.Name2,
            _ => null, // a plane or an axis of a component is no part of its bodies
        };
        static bool Holds(string outer, string inner) =>
            inner.Equals(outer, StringComparison.OrdinalIgnoreCase) || inner.StartsWith(outer + "/", StringComparison.OrdinalIgnoreCase);
        if (Owner(a) is not { } na || Owner(b) is not { } nb) return;
        if ((a.Kind == EntityKind.Component && Holds(na, nb)) || (b.Kind == EntityKind.Component && Holds(nb, na)))
            throw SwException.InvalidArgument($"{a.Label} and {b.Label} are the same component or one holds the other: there is no distance between them.",
                "Measure against another component, or two bodies or faces of this one.");
    }

    private static IComponent2? OwnerOf(IBody2 body, Resolved r) =>
        r.Component ?? (body.Faces().FirstOrDefault() is IFace2 f ? ((IEntity)f).AsmComponentOf() : null);

    private static PlacedBody Place(IBody2 body, IComponent2? c)
    {
        var xf = c?.AsmXformData() is { Length: >= 13 } t ? new Xform(t) : Xform.Identity;
        return new PlacedBody(body, c, xf, TightBox.Of([body], xf).Box);
    }

    /// <summary>
    /// The bodies a body or component reference stands for. A subassembly's are its parts' (it has none of its own). A body
    /// hidden in its part is left out, as in a part (S172), and said; what is suppressed or lightweight is not there to measure.
    /// </summary>
    private static List<PlacedBody> BodiesOf(SwContext ctx, IModelDoc2 d, Resolved r)
    {
        if (r.Obj is IBody2 one) return [Place(one, OwnerOf(one, r))];
        var comp = (IComponent2)r.Obj;
        string name = comp.Name2;
        if (comp.GetSuppression2() == (int)swComponentSuppressionState_e.swComponentSuppressed)
            throw new SwException(ErrorCodes.NotSupported, $"Component '{name}' is suppressed: it has no geometry to measure.",
                "Unsuppress it first (asm_component_set suppressed=false).");
        var list = new List<PlacedBody>();
        var light = new List<string>();
        int hidden = 0;
        foreach (var c in ((IAssemblyDoc)d).Components(false))
        {
            string n = c.Name2;
            if (!n.Equals(name, StringComparison.OrdinalIgnoreCase) && !n.StartsWith(name + "/", StringComparison.OrdinalIgnoreCase)) continue;
            int state = c.GetSuppression2();
            if (state == (int)swComponentSuppressionState_e.swComponentSuppressed) continue;
            if (state is (int)swComponentSuppressionState_e.swComponentLightweight or (int)swComponentSuppressionState_e.swComponentFullyLightweight)
            {
                light.Add(n);
                continue;
            }
            foreach (var b in c.Bodies(swBodyType_e.swSolidBody).Concat(c.Bodies(swBodyType_e.swSheetBody)))
            {
                if (b.Visible) list.Add(Place(b, c));
                else hidden++;
            }
        }
        const string resolve = "Resolve it first (asm_component_set resolved=true).";
        if (list.Count == 0)
            throw light.Count > 0
                ? new SwException(ErrorCodes.NotSupported, $"Component '{light[0]}' is lightweight (no geometry loaded).", resolve)
                : new SwException(ErrorCodes.EntityNotFound, $"Component '{name}' has no {(hidden > 0 ? "visible " : "")}bodies to measure.");
        if (light.Count > 0)
            ctx.Warn($"{light.Count} lightweight component(s) of {name} ({string.Join(", ", light.Take(5))}{(light.Count > 5 ? ", …" : "")}) were not " +
                     $"measured and may be nearer. {resolve}");
        if (hidden > 0) ctx.Warn($"{hidden} body(ies) of {name} hidden in the part were left out.");
        return list;
    }

    // ------------------------------------------------------------------ readings

    /// <summary>ClosestDistance and its two points; null when SOLIDWORKS doesn't read the pair or the points don't bear the distance out.</summary>
    private static Near? ReadClosest(IModelDoc2 d, object a, object b)
    {
        try
        {
            double dist = d.ClosestDistance(a, b, out object pa, out object pb);
            var (p, q) = (ComArgs.Doubles(pa), ComArgs.Doubles(pb));
            if (!double.IsFinite(dist) || dist < 0 || p.Length < 3 || q.Length < 3) return null;
            var near = new Near(dist, Vec3.From(p), Vec3.From(q));
            return Math.Abs(near.P.DistanceTo(near.Q) - dist) <= 1e-7 ? near : null;
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return null; }
    }

    /// <summary>
    /// From an entity to a body. A component's plane reads in its part's own coordinates there (VERIFIED: 0 for a plane 55
    /// away; its axes, points and coordinate systems read right), and so does the axis of its round face (S243), so the body is copied into that part's space for it.
    /// </summary>
    private static Near? ReadEntity(SwContext ctx, IModelDoc2 d, Resolved entity, PlacedBody b)
    {
        if (ClosestOf(d, entity) is not { } from) return null;
        if (entity is not { Component: IComponent2 owner } || !(entity.Kind == EntityKind.Plane || entity.Obj is FaceAxis))
            return ReadClosest(d, from, b.Body) is { } n && LiesOn(entity, n.P) ? n : null;
        var toDoc = new Xform(owner.AsmXformData());
        return Moved(ctx, b.Body, b.ToDoc, toDoc.Inverse()) is { } copy && ReadClosest(d, from, copy) is { } m
            ? new Near(m.Distance, toDoc.ApplyPoint(m.P), toDoc.ApplyPoint(m.Q))
            : null;
    }

    /// <summary>A temporary copy of a body, moved by the transforms in turn; null if SOLIDWORKS refuses one.</summary>
    private static IBody2? Moved(SwContext ctx, IBody2 body, params Xform[] by)
    {
        var copy = (IBody2)(object)body.Copy();
        foreach (var x in by)
            if (ctx.App.MathUtil().AsmTransform(x.ToArrayData()) is not { } t || !copy.ApplyTransform(t)) return null;
        return copy;
    }

    /// <summary>The volume (m³) two solid bodies share where they stand; null when the boolean fails.</summary>
    private static double? SharedVolume(SwContext ctx, PlacedBody a, PlacedBody b)
    {
        try
        {
            if (Moved(ctx, a.Body, a.ToDoc) is not { } x || Moved(ctx, b.Body, b.ToDoc) is not { } y) return null;
            var common = ComArgs.Objects<IBody2>((object?)x.Operations2((int)swBodyOperationType_e.SWBODYINTERSECT, y, out int err));
            return err == 0 ? common.Sum(VolumeOf) : null;
        }
        catch (Exception e) when (!ComArgs.IsDisconnect(e) && e is COMException or InvalidCastException) { return null; }
    }

    private static bool Overlaps(double? volume) => volume is double v && Units.Mm3(v) > 0; // as asm_interference counts one

    /// <summary>The faces of a body a point (m, document space) lies on.</summary>
    private static List<Resolved> FacesAt(PlacedBody b, Vec3 p)
    {
        var q = b.ToDoc.Inverse().ApplyPoint(p);
        return b.Body.Faces().Where(f => f.ClosestPoint(q) is { Length: >= 3 } c && q.DistanceTo(Vec3.From(c)) <= 1e-6)
            .Select(f => new Resolved { Obj = f, Kind = EntityKind.Face, Label = "face", Component = b.Component }).ToList();
    }

    private static Resolved WithId(SwContext ctx, IModelDoc2 d, Resolved face)
    {
        var f = (IFace2)face.Obj;
        var inner = Topology.InteriorPoint(f);
        string id = ctx.Entities.IdFor(d, f, 'F', "face", Topology.SurfaceKind(f.Surface()), inner);
        return new Resolved { Obj = f, Kind = EntityKind.Face, Id = id, Label = $"face {id}", Pick = inner, Component = face.Component };
    }

    /// <summary>Two planar faces that look at each other across <paramref name="distance"/> (m), whose planes are the clearance.</summary>
    private static bool Facing(Resolved a, Resolved b, double distance)
    {
        if (PlaneGap(a, b) is not double gap || Math.Abs(gap - distance) > 1e-7) return false;
        static Vec3? Normal(Resolved r) => Topology.Describe((IFace2)r.Obj).Normal is Vec3 n ? ReferenceService.ToDoc(r).ApplyVector(n) : null;
        return Normal(a) is Vec3 na && Normal(b) is Vec3 nb && na.Dot(nb) < 0;
    }

    // ------------------------------------------------------------------ boxes

    /// <summary>The distance between two boxes, a lower bound of their bodies' (0 when one is unknown).</summary>
    private static double BoxGap(double[]? a, double[]? b)
    {
        if (a is null || b is null) return 0;
        double Along(int i) => Math.Max(0, Math.Max(b[i] - a[i + 3], a[i] - b[i + 3]));
        return new Vec3(Along(0), Along(1), Along(2)).Length;
    }

    /// <summary>Whether two boxes share a volume, so that their bodies may interfere.</summary>
    private static bool BoxesOverlap(double[]? a, double[]? b) =>
        a is null || b is null || Enumerable.Range(0, 3).All(i => Math.Min(a[i + 3], b[i + 3]) - Math.Max(a[i], b[i]) > 1e-7);

    /// <summary>Whether one box lies in the other: a body wholly inside another has a distance between the skins, and interferes.</summary>
    private static bool BoxInside(double[]? a, double[]? b)
    {
        if (a is null || b is null) return true;
        static bool In(double[] x, double[] y) => Enumerable.Range(0, 3).All(i => x[i] >= y[i] - 1e-7 && x[i + 3] <= y[i + 3] + 1e-7);
        return In(a, b) || In(b, a);
    }

    // ------------------------------------------------------------------ results

    private static MeasureResult BodiesToBodies(SwContext ctx, IModelDoc2 d, Resolved ra, Resolved rb, List<PlacedBody> a, List<PlacedBody> b,
        List<ResolvedInfo> resolved)
    {
        var clock = Stopwatch.StartNew();
        // Nearest boxes first: a pair whose boxes are farther apart than the least found needs no reading.
        var pairs = a.SelectMany(x => b.Select(y => (X: x, Y: y, Gap: BoxGap(x.Box, y.Box)))).OrderBy(p => p.Gap).ToList();
        var read = new List<(PlacedBody X, PlacedBody Y, Near Near)>();
        double least = double.PositiveInfinity;
        int unread = 0, untold = 0, left = 0;
        for (int i = 0; i < pairs.Count; i++)
        {
            var (x, y, gap) = pairs[i];
            bool mayOverlap = x.Solid && y.Solid && BoxesOverlap(x.Box, y.Box);
            if (gap >= least && !mayOverlap)
            {
                if (gap > 0) break;
                continue;
            }
            if (clock.Elapsed > PairBudget)
            {
                left = pairs.Count - i;
                break;
            }
            var near = ReadClosest(d, x.Body, y.Body);
            if (mayOverlap && (near is not { } n || n.Distance <= MeetTol || BoxInside(x.Box, y.Box)))
            {
                var shared = SharedVolume(ctx, x, y);
                if (Overlaps(shared))
                {
                    ctx.Warn($"{x.Label} and {y.Label} overlap by {Units.Mm3(shared!.Value)} mm³: they interfere, and distanceMm 0 is no clearance " +
                             "(asm_interference lists the overlaps).");
                    return new MeasureResult
                    {
                        Doc = ctx.Title(d), DistanceMm = 0, NearestComponents = Inside(ra, rb, x, y), Resolved = resolved,
                    };
                }
                if (shared is null) untold++;
            }
            if (near is not { } r)
            {
                unread++;
                continue;
            }
            if (r.Distance >= least) continue;
            least = r.Distance;
            read.Add((x, y, r));
        }
        // The faces are looked up for the least only (0.6 s for the first look at 150 faces).
        (PlacedBody X, PlacedBody Y, Near Near, List<Resolved> FacesX, List<Resolved> FacesY)? best = null;
        foreach (var (x, y, near) in Enumerable.Reverse(read))
        {
            var (fx, fy) = (FacesAt(x, near.P), FacesAt(y, near.Q));
            if (fx.Count > 0 && fy.Count > 0)
            {
                best = (x, y, near, fx, fy);
                break;
            }
            unread++; // points on neither body: not the distance between them (S266)
        }
        if (best is not { } m)
            throw new SwException(ErrorCodes.NotSupported, $"SOLIDWORKS reported no distance between {ra.Label} and {rb.Label}.",
                "Try faces of the two (face_list with 'component').");
        double mm = m.Near.Distance <= MeetTol ? 0 : Mm(m.Near.Distance);
        if (unread + left > 0 && mm > 0)
            ctx.Warn($"{unread + left} of {pairs.Count} pairs of bodies were not read{(left > 0 ? $" ({left} for time)" : "")}: distanceMm is the least over the " +
                     "others, and the two may be nearer.");
        if (untold > 0 || (left > 0 && mm == 0))
            ctx.Warn("Whether every pair of bodies only touches, or some overlap, could not be told; asm_interference checks it.");
        WarnHidden(ctx, m.X, m.Y);
        var facing = m.FacesX.SelectMany(f => m.FacesY.Select(g => (F: f, G: g))).FirstOrDefault(p => Facing(p.F, p.G, m.Near.Distance));
        var (faceX, faceY) = facing.F is null ? (m.FacesX[0], m.FacesY[0]) : facing;
        var delta = m.Near.Q - m.Near.P;
        return new MeasureResult
        {
            Doc = ctx.Title(d),
            DistanceMm = mm,
            NormalDistanceMm = facing.F is null ? null : mm,
            Parallel = facing.F is null ? null : true,
            DeltaMm = mm == 0 ? [0, 0, 0] : [Mm(delta.X), Mm(delta.Y), Mm(delta.Z)],
            NearestFaces = [WithId(ctx, d, faceX).Id!, WithId(ctx, d, faceY).Id!],
            NearestComponents = Inside(ra, rb, m.X, m.Y),
            Resolved = resolved,
        };
    }

    private static MeasureResult EntityToBodies(SwContext ctx, IModelDoc2 d, ISelectionMgr sel, Resolved entity, Resolved set, List<PlacedBody> bodies,
        bool bodiesFirst, List<ResolvedInfo> resolved)
    {
        var clock = Stopwatch.StartNew();
        var read = new List<(PlacedBody Body, Near Near)>();
        int unread = 0;
        foreach (var b in bodies)
        {
            if (clock.Elapsed > PairBudget || ReadEntity(ctx, d, entity, b) is not { } n) unread++;
            else read.Add((b, n));
        }
        (PlacedBody Body, Near Near, List<Resolved> Faces)? best = null;
        foreach (var (b, near) in read.OrderBy(x => x.Near.Distance))
        {
            if (FacesAt(b, near.Q) is { Count: > 0 } faces)
            {
                best = (b, near, faces);
                break;
            }
            unread++;
        }
        MeasureResult r;
        if (best is not { } m)
        {
            if (bodies.Count > 1)
                throw new SwException(ErrorCodes.NotSupported, $"SOLIDWORKS reported no distance from {entity.Label} to {set.Label}.", "Try a face of it.");
            var only = new Resolved { Obj = bodies[0].Body, Kind = EntityKind.Body, Label = set.Label, Component = bodies[0].Component };
            r = NearestFace(ctx, d, sel, entity, only, bodiesFirst, resolved); // face by face, as in a part
        }
        else
        {
            double mm = m.Near.Distance <= MeetTol ? 0 : Mm(m.Near.Distance);
            if (unread > 0 && mm > 0)
                ctx.Warn($"{unread} of {bodies.Count} bodies of {set.Label} were not read: distanceMm is the least over the others, and one may be nearer.");
            WarnHidden(ctx, m.Body);
            var normal = ReferenceService.PlaneNormal(ctx, entity);
            var face = WithId(ctx, d, m.Faces.FirstOrDefault(f => Facing(entity, f, m.Near.Distance)) ??
                                      m.Faces.FirstOrDefault(f => LevelWith(normal, f)) ?? m.Faces[0]); // S299
            MeasureResult? pair = null;
            if (face.Id != entity.Id)
            {
                try { pair = bodiesFirst ? MeasurePair(ctx, d, sel, face, entity, resolved) : MeasurePair(ctx, d, sel, entity, face, resolved); }
                catch (SwException e) when (e.Code == ErrorCodes.NotSupported) { /* touching: the distance is known */ }
            }
            r = pair ?? new MeasureResult { Doc = ctx.Title(d), Resolved = resolved };
            var delta = bodiesFirst ? m.Near.P - m.Near.Q : m.Near.Q - m.Near.P;
            SetLeast(r, mm, mm == 0 ? Vec3.Zero : delta);
            r.NearestFace = face.Id;
            r.NearestComponents = bodiesFirst ? Inside(set, null, m.Body, null) : Inside(null, set, null, m.Body);
        }
        // A face, edge or vertex inside another component is some way from its skin; that is no clearance either.
        if (OwnBody(entity) is { } own)
            foreach (var b in bodies)
            {
                if (clock.Elapsed > PairBudget) break;
                if (own.Owner.Equals(b.Owner, StringComparison.OrdinalIgnoreCase) || !own.Solid || !b.Solid || !BoxesOverlap(own.Box, b.Box)) continue;
                var shared = SharedVolume(ctx, own, b);
                if (!Overlaps(shared)) continue;
                ctx.Warn($"{own.Label}, which {entity.Label} is on, and {b.Label} overlap by {Units.Mm3(shared!.Value)} mm³: they interfere, and distanceMm " +
                         "is no clearance between them.");
                break;
            }
        return r;
    }

    /// <summary>The body a face, edge or vertex of a component is on; null for any other entity.</summary>
    private static PlacedBody? OwnBody(Resolved r)
    {
        var face = r.Obj switch
        {
            IFace2 f => f,
            IEdge e => e.AdjacentFaces().FirstOrDefault(),
            IVertex v => ComArgs.Objects<IEdge>((object?)v.GetEdges()).FirstOrDefault()?.AdjacentFaces().FirstOrDefault(),
            _ => null,
        };
        return face?.Body() is IBody2 b && ReferenceService.OwnerOf(r) is { } c ? Place(b, c) : null;
    }

    /// <summary>The components inside a subassembly the distance is between, in the order asked; null when neither is a subassembly.</summary>
    private static List<string>? Inside(Resolved? a, Resolved? b, PlacedBody? x, PlacedBody? y)
    {
        static bool Within(Resolved? r, PlacedBody? p) =>
            r?.Obj is IComponent2 c && p is not null && !p.Owner.Equals(c.Name2, StringComparison.OrdinalIgnoreCase);
        return Within(a, x) || Within(b, y) ? new[] { x, y }.OfType<PlacedBody>().Select(p => p.Owner).ToList() : null;
    }

    private static void WarnHidden(SwContext ctx, params PlacedBody[] at)
    {
        foreach (var name in at.Where(p => p.Component is { } c && c.IsHidden(false)).Select(p => p.Owner).Distinct())
            ctx.Warn($"The distance is to {name}, which is hidden in the assembly.");
    }
}
