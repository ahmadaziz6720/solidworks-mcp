using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;

namespace SolidWorksMcp.Core.Services;

/// <summary>One body of a part (mm, model space).</summary>
public sealed class BodyRow
{
    /// <summary>Registry id ("B2"), usable as {id} wherever a body is referenced.</summary>
    public required string Id { get; init; }

    /// <summary>The body's name (the last feature that changed it; it changes as features are added).</summary>
    public required string Name { get; init; }

    /// <summary>solid | surface.</summary>
    public required string Type { get; init; }

    /// <summary>Solids only.</summary>
    public double? VolumeMm3 { get; init; }

    public double AreaMm2 { get; init; }
    public BoxMm? Box { get; init; }
    public int Faces { get; init; }
    public int Edges { get; init; }
    public bool? Hidden { get; init; }
}

public sealed class BodyListResult : ToolResult
{
    public required IReadOnlyList<BodyRow> Bodies { get; init; }
    public int Total { get; init; }
    public int Solids { get; init; }
    public int Surfaces { get; init; }
}

/// <summary>What SOLIDWORKS' Measure reports for one or two entities (mm, mm², degrees); values that don't apply are omitted.</summary>
public sealed class MeasureResult : ToolResult
{
    /// <summary>Two entities: their distance (arcs/circles per <see cref="ArcOption"/>).</summary>
    public double? DistanceMm { get; set; }

    /// <summary>Two parallel planes: the distance between them, whether or not the faces overlap (0 on one plane).</summary>
    public double? NormalDistanceMm { get; set; }
    public double? CenterDistanceMm { get; init; }

    /// <summary>Two cylinders, cones or circles: the shortest distance between their axes (0 when coaxial).</summary>
    public double? AxisDistanceMm { get; init; }

    public double? AngleDeg { get; init; }

    /// <summary>Two entities: [dx, dy, dz] between the measured points.</summary>
    public double[]? DeltaMm { get; set; }

    public double? LengthMm { get; init; }
    public double? AreaMm2 { get; init; }
    public double? PerimeterMm { get; init; }
    public double? RadiusMm { get; init; }
    public double? DiameterMm { get; init; }
    public double? ArcLengthMm { get; init; }

    /// <summary>A curve and a face Measure gives no distance for: the points where the curve crosses the face (distance 0).</summary>
    public IReadOnlyList<double[]>? CrossingsMm { get; set; }

    /// <summary>A body measured against an entity: the id of the body's face the distance is to (the minimum over its faces).</summary>
    public string? NearestFace { get; set; }

    /// <summary>Two components or bodies: the ids of the faces the closest points lie on, a's then b's.</summary>
    public IReadOnlyList<string>? NearestFaces { get; set; }

    /// <summary>With a subassembly: the components the distance is between (its nearest part), in the order asked.</summary>
    public IReadOnlyList<string>? NearestComponents { get; set; }

    /// <summary>One vertex or point: its coordinates.</summary>
    public double[]? PointMm { get; init; }

    /// <summary>In an assembly: the frame of pointMm, crossingsMm and deltaMm (S178).</summary>
    public string? Frame { get; set; }

    /// <summary>
    /// Two entities with an angle (planes, lines), as SOLIDWORKS reports it; two cylinders, cones or circles, from their
    /// axes; otherwise omitted (Measure reads false there whatever the geometry, S145).
    /// </summary>
    public bool? Parallel { get; set; }

    public bool? Perpendicular { get; init; }

    /// <summary>How arcs and circles are measured: center_to_center | minimum | maximum | custom (only when one is involved).</summary>
    public string? ArcOption { get; init; }

    public required IReadOnlyList<ResolvedInfo> Resolved { get; init; }
}

/// <summary>Mass properties with labelled units (kg, mm, mm², mm³, kg·mm²).</summary>
public sealed class MassResult : ToolResult
{
    /// <summary>"document", or the body's label.</summary>
    public required string Of { get; init; }

    public double MassKg { get; init; }
    public double VolumeMm3 { get; init; }
    public double AreaMm2 { get; init; }
    public double DensityKgM3 { get; init; }
    public required double[] CenterOfMassMm { get; init; }

    /// <summary>Principal moments of inertia at the center of mass, as SOLIDWORKS orders them (Px, Py, Pz).</summary>
    public double[]? PrincipalMomentsKgMm2 { get; init; }

    /// <summary>The principal axes (unit vectors), in the order of the moments.</summary>
    public double[][]? PrincipalAxes { get; init; }

    /// <summary>The inertia tensor at the center of mass along the model axes, rows [Lxx, Lxy, Lxz] … as SOLIDWORKS reports it.</summary>
    public double[][]? MomentsAtCenterKgMm2 { get; init; }

    public string? Material { get; init; }

    /// <summary>Parts: the number of solid bodies measured.</summary>
    public int? Bodies { get; init; }

    public IReadOnlyList<string>? Checks { get; init; }
    public IReadOnlyList<ResolvedInfo>? Resolved { get; init; }
}

/// <summary>One fault IBody2.Check3 found.</summary>
public sealed class BodyFault
{
    /// <summary>swFaultEntityErrorCode_e value.</summary>
    public int Code { get; init; }

    /// <summary>Its name, e.g. FaceSelfIntersecting.</summary>
    public required string Error { get; init; }

    /// <summary>face | edge | vertex | body | entity, when SOLIDWORKS names the faulty entity.</summary>
    public string? Entity { get; init; }

    public string? Id { get; init; }

    /// <summary>A point on the faulty entity (mm), when it can be computed.</summary>
    public double[]? AtMm { get; init; }
}

public sealed class BodyCheckRow
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Type { get; init; }
    public bool Valid { get; init; }

    /// <summary>Empty when the body is valid.</summary>
    public required IReadOnlyList<BodyFault> Faults { get; init; }
}

public sealed class ModelCheckResult : ToolResult
{
    public bool Valid { get; init; }
    public int FaultCount { get; init; }
    public required IReadOnlyList<BodyCheckRow> Bodies { get; init; }
    public IReadOnlyList<ResolvedInfo>? Resolved { get; init; }
}

/// <summary>
/// Read-only measurement (DESIGN §4.3): bodies, Measure, mass properties and body checks. Measure selects the entities
/// the verified way (select, then IMeasure.Calculate on the selection); in documents the server doesn't own, the user's
/// selection is suspended and restored around it.
/// </summary>
public sealed partial class MeasureService(SwSession session)
{
    private const double NotApplicable = -1; // what IMeasure reports for a value that doesn't apply

    private static readonly EntityKind[] MeasureKinds =
    [
        EntityKind.Face, EntityKind.Edge, EntityKind.Vertex, EntityKind.Plane, EntityKind.Axis, EntityKind.Point,
        EntityKind.SketchSegment, EntityKind.SketchPoint, EntityKind.Origin, EntityKind.CoordSys, EntityKind.Body,
        EntityKind.Component,
    ];

    // ------------------------------------------------------------------ body_list

    public Task<BodyListResult> BodyListAsync(string? doc, CancellationToken ct = default) =>
        session.RunAsync("body_list", ctx =>
        {
            var part = ctx.Part();
            var d = (IModelDoc2)part;
            var rows = new List<BodyRow>();
            foreach (var b in part.AllBodies(visibleOnly: false))
            {
                bool solid = b.GetType() == (int)swBodyType_e.swSolidBody;
                var mp = b.MassOfBody(); // [cx, cy, cz, volume, area, mass, ...]
                var tight = TightBox.Of([b]); // the extremes, as model.box, not GetBodyBox's loose bound (S52)
                rows.Add(new BodyRow
                {
                    Id = ctx.Entities.IdFor(d, b, 'B', "body"),
                    Name = b.Name,
                    Type = solid ? "solid" : "surface",
                    VolumeMm3 = solid && mp.Length >= 4 ? Units.Mm3(mp[3]) : null,
                    AreaMm2 = mp.Length >= 5 ? Units.Mm2(mp[4]) : 0,
                    Box = BoxMm.FromMeters(tight.Box, tight.Approximate),
                    Faces = b.GetFaceCount(),
                    Edges = b.GetEdgeCount(),
                    Hidden = b.Visible ? null : true,
                });
            }
            return new BodyListResult
            {
                Doc = ctx.Title(d),
                Bodies = rows,
                Total = rows.Count,
                Solids = rows.Count(r => r.Type == "solid"),
                Surfaces = rows.Count(r => r.Type == "surface"),
            };
        }, RunOptions.Read(doc), ct);

    // ------------------------------------------------------------------ model_measure

    public Task<MeasureResult> MeasureAsync(string? doc, EntityRef? a, EntityRef? b, CancellationToken ct = default) =>
        session.RunAsync("model_measure", ctx =>
        {
            if (a is null)
                throw SwException.InvalidArgument("'a' is required: the entity to measure (or the first of two).",
                    "E.g. a:{type:'face', at:[0,20,0]}, b:{type:'face', at:[0,0,0]}.");
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            var ra = ResolveEntity(ctx, d, a, "a");
            var rb = b is null ? null : ResolveEntity(ctx, d, b, "b");
            if (rb is not null && (ra.Id ?? ra.Label) == (rb.Id ?? rb.Label))
                throw SwException.InvalidArgument($"'a' and 'b' are the same entity ({ra.Label}).", "Omit 'b' to measure one entity.");
            var resolved = new List<ResolvedInfo> { ra.Info("a") };
            if (rb is not null) resolved.Add(rb.Info("b"));
            bool two = rb is not null;
            // S172: a body is the entity at the other end of a distance; its faces are measured one by one.
            bool part = d.GetType() == (int)swDocumentTypes_e.swDocPART;
            bool bodies = IsBodies(ra) || (rb is not null && IsBodies(rb));
            if (bodies)
            {
                if (!two)
                    throw SwException.InvalidArgument($"{ra.Label} alone has no Measure reading.", part
                        ? "model_mass gives a body's volume and mass, body_list its area and box; or give 'b' to measure the distance to it."
                        : "asm_component_list gives a component's box; or give 'b' to measure the distance to it.");
                if (part && ra.Kind == EntityKind.Body && rb!.Kind == EntityKind.Body)
                    throw SwException.InvalidArgument("'a' and 'b' are both bodies.", "Measure one body against a face, an edge or a point of the other.");
            }

            var result = WithSelection(ctx, d, sel =>
            {
                // S243: a face's axis is picked for each reading, and measured as a reference axis is; shown once for them all.
                using var shown = FaceAxis.Show(d, ra, rb);
                if (bodies && !part) return MeasureBodies(ctx, d, sel, ra, rb!, resolved); // S197 (b), S203
                if (ra.Kind == EntityKind.Body || rb?.Kind == EntityKind.Body)
                    return NearestFace(ctx, d, sel, ra.Kind == EntityKind.Body ? rb! : ra, ra.Kind == EntityKind.Body ? ra : rb!, ra.Kind == EntityKind.Body, resolved);
                return MeasurePair(ctx, d, sel, ra, rb, resolved);
            });
            if (result.PointMm is not null || result.CrossingsMm is not null || result.DeltaMm is not null) result.Frame = TopoQuery.Frame(d);
            return result;
        }, RunOptions.Read(doc), ct);

    private static Resolved ResolveEntity(SwContext ctx, IModelDoc2 d, EntityRef r, string arg) =>
        EntityResolver.ParseKind(r.Type) == EntityKind.Body && r.Where is null
            ? ResolveBody(ctx, d, r, arg)
            : EntityResolver.ResolveOrFaceAxis(ctx, d, r, arg, MeasureKinds);

    /// <summary>
    /// What IModelDoc2.ClosestDistance takes for an entity: a plane's or an axis' own geometry, not its feature. A face's axis
    /// is SOLIDWORKS' only while it is selected (cleared, the object is disconnected), so it is left selected; null if not got.
    /// </summary>
    private static object? ClosestOf(IModelDoc2 d, Resolved entity)
    {
        if (entity.Obj is FaceAxis) return entity.Select(d, false, 0) ? FaceAxis.Picked(d)?.Specific() : null;
        return entity.Obj is IFeature f && f.Specific() is { } geometry ? geometry : entity.Obj;
    }

    private static SwException NotSelected(Resolved r) =>
        new(ErrorCodes.FeatureFailed, $"Could not select {r.Label}.", r.Obj is FaceAxis ? AssemblyService.FaceAxisHint : null);

    /// <summary>
    /// S172: an entity and a body: the distance is the least over the body's faces, and the face is named, with Measure's
    /// reading of that pair. S265: the least is taken from IModelDoc2.ClosestDistance, not from Measure, which gives an angle
    /// and no distance for a face that crosses, touches or is not parallel to the entity (live: a plane through a block read
    /// the 50 to its ends). A face it can't read is measured as a pair, and one neither reads is named in a warning. S299: of
    /// faces equally near a plane, the one parallel to it is named.
    /// </summary>
    private static MeasureResult NearestFace(SwContext ctx, IModelDoc2 d, ISelectionMgr sel, Resolved entity, Resolved body, bool bodyFirst,
        List<ResolvedInfo> resolved)
    {
        MeasureResult? Pair(Resolved face)
        {
            try { return bodyFirst ? MeasurePair(ctx, d, sel, face, entity, resolved) : MeasurePair(ctx, d, sel, entity, face, resolved); }
            catch (SwException e) when (e.Code == ErrorCodes.NotSupported) { return null; }
        }
        (Resolved Face, double Mm, Vec3? Delta, MeasureResult? Pair)? best = null, level = null; // level: the nearest parallel one
        var normal = ReferenceService.PlaneNormal(ctx, entity);
        var unread = new List<string>();
        foreach (var f in ((IBody2)body.Obj).Faces())
        {
            var inner = Topology.InteriorPoint(f);
            string id = ctx.Entities.IdFor(d, f, 'F', "face", Topology.SurfaceKind(f.Surface()), inner);
            var face = new Resolved { Obj = f, Kind = EntityKind.Face, Id = id, Label = $"face {id}", Pick = inner };
            double mm;
            Vec3? delta = null;
            MeasureResult? pair = null;
            if (Closest(d, entity, face) is { } c)
            {
                mm = c.Distance <= MeetTol ? 0 : Mm(c.Distance);
                delta = mm == 0 ? Vec3.Zero : bodyFirst ? -c.Delta : c.Delta;
            }
            else if (id != entity.Id && (pair = Pair(face))?.DistanceMm is double m) mm = m;
            else
            {
                unread.Add(id);
                continue;
            }
            if (best is null || mm < best.Value.Mm) best = (face, mm, delta, pair);
            if (id != entity.Id && (level is null || mm < level.Value.Mm) && LevelWith(normal, face)) level = (face, mm, delta, pair);
        }
        if (best is not { } b)
            throw new SwException(ErrorCodes.NotSupported, $"SOLIDWORKS reported no distance from {entity.Label} to {body.Label}.",
                "Try a face of the body.");
        if (unread.Count > 0 && b.Mm > 0)
            ctx.Warn($"{unread.Count} face(s) of {body.Label} gave no distance ({string.Join(", ", unread.Take(5))}{(unread.Count > 5 ? ", …" : "")}): " +
                     "distanceMm is the least over the others, and the body may be nearer.");
        // S299: a plane off an end face is as near it as the faces meeting it at its edges; only such a tie moves the name.
        if (level is { } l && l.Mm - b.Mm <= SameMm) b = (l.Face, b.Mm, l.Delta, l.Pair);
        var r = b.Pair ?? (b.Face.Id == entity.Id ? null : Pair(b.Face)) ?? new MeasureResult { Doc = ctx.Title(d), Resolved = resolved };
        SetLeast(r, b.Mm, b.Delta);
        r.NearestFace = b.Face.Id;
        return r;
    }

    private const double SameMm = 1e-5; // two distances this close are one

    /// <summary>Whether a face is planar and parallel to a plane of that normal (document space).</summary>
    private static bool LevelWith(Vec3? normal, Resolved face) =>
        normal is Vec3 n && Topology.Describe((IFace2)face.Obj) is { Surface: "plane", Normal: Vec3 own } &&
        n.Cross(ReferenceService.ToDoc(face).ApplyVector(own).Normalized()).Length <= 1e-7;

    /// <summary>The least distance found, in place of a pair's reading that differs from it.</summary>
    private static void SetLeast(MeasureResult r, double mm, Vec3? delta)
    {
        if (r.DistanceMm is double read && Math.Abs(read - mm) <= SameMm) return;
        r.DistanceMm = mm;
        r.DeltaMm = delta is Vec3 v ? [Mm(v.X), Mm(v.Y), Mm(v.Z)] : null;
    }

    /// <summary>The distance (m) between the planes of two parallel planar faces, in document space; null for any other pair.</summary>
    private static double? PlaneGap(Resolved a, Resolved b)
    {
        if (a.Obj is not IFace2 fa || b.Obj is not IFace2 fb) return null;
        try
        {
            if (Topology.Describe(fa) is not { Surface: "plane", Normal: Vec3 na } ||
                Topology.Describe(fb) is not { Surface: "plane", Normal: Vec3 nb }) return null;
            var (xa, xb) = (ReferenceService.ToDoc(a), ReferenceService.ToDoc(b));
            var n = xa.ApplyVector(na).Normalized();
            if (n.Cross(xb.ApplyVector(nb).Normalized()).Length > 1e-7) return null;
            return Math.Abs((xb.ApplyPoint(Topology.InteriorPoint(fb)) - xa.ApplyPoint(Topology.InteriorPoint(fa))).Dot(n));
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return null; }
    }

    /// <summary>
    /// The least distance (m) from an entity to a face within its bounds, 0 where they meet, and the vector between the
    /// closest points; planes and axes are unbounded. Null when SOLIDWORKS doesn't read the pair (-1), or gives the distance
    /// between two axes or centers, its points on neither (S266: circles on one plane, parallel cylinders).
    /// </summary>
    private static (double Distance, Vec3 Delta)? Closest(IModelDoc2 d, Resolved entity, Resolved face)
    {
        // S197 (b), S243: a component's plane, or the axis of its round face, is read in its part's own coordinates here; Measure reads it where it stands.
        if (entity.Component is not null && (entity.Kind == EntityKind.Plane || entity.Obj is FaceAxis)) return null;
        try
        {
            if (ClosestOf(d, entity) is not { } from) return null;
            double dist = d.ClosestDistance(from, face.Obj, out object a, out object b);
            var (p, q) = (ComArgs.Doubles(a), ComArgs.Doubles(b));
            if (!double.IsFinite(dist) || dist < 0 || p.Length < 3 || q.Length < 3) return null;
            var delta = Vec3.From(q) - Vec3.From(p);
            // The points must bear the distance out, or it is not taken.
            return Math.Abs(delta.Length - dist) <= 1e-7 && LiesOn(entity, Vec3.From(p)) && LiesOn(face, Vec3.From(q)) ? (dist, delta) : null;
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return null; }
    }

    /// <summary>Whether a point (m, document space) is on the face or edge; true for any other entity, which is not checked.</summary>
    private static bool LiesOn(Resolved r, Vec3 p)
    {
        if (r.Obj is not (IFace2 or IEdge)) return true;
        var q = ReferenceService.ToDoc(r).Inverse().ApplyPoint(p);
        var c = r.Obj is IFace2 f ? f.ClosestPoint(q) : ((IEdge)r.Obj).ClosestPoint(q);
        return c.Length >= 3 && q.DistanceTo(Vec3.From(c)) <= 1e-6;
    }

    /// <summary>
    /// S266: the least distance (m) from a curve, over its own span, to a face within its bounds: SOLIDWORKS' closest
    /// distance, or, where that is not between points of the two, the curve sampled against the face. Null for any other pair.
    /// </summary>
    private static (double Distance, Vec3 Delta)? CurveToFace(IModelDoc2 d, Resolved a, Resolved b)
    {
        var (curve, face) = a.Obj is IFace2 ? (b, a) : (a, b);
        if (face.Obj is not IFace2 f || curve.Obj is not (IEdge or ISketchSegment)) return null;
        if (Closest(d, curve, face) is { } c) return c;
        if (CurveSampler(curve) is not var (at, t0, t1)) return null;
        try
        {
            var toDoc = ReferenceService.ToDoc(face);
            var toFace = toDoc.Inverse();
            (double Distance, Vec3 Delta) best = (double.PositiveInfinity, Vec3.Zero);
            double Dist(double t)
            {
                var p = at(t);
                var near = f.ClosestPoint(toFace.ApplyPoint(p));
                if (near.Length < 3) return double.PositiveInfinity;
                var delta = toDoc.ApplyPoint(Vec3.From(near)) - p;
                if (delta.Length < best.Distance) best = (delta.Length, delta);
                return delta.Length;
            }
            const int n = 256;
            var ds = new double[n + 1];
            for (int i = 0; i <= n; i++) ds[i] = Dist(t0 + (t1 - t0) * i / n);
            // The lowest of the local minima, refined (a curve concentric with the face has them everywhere, all alike).
            var minima = Enumerable.Range(0, n + 1).Where(i => (i == 0 || ds[i - 1] >= ds[i]) && (i == n || ds[i + 1] >= ds[i]));
            foreach (int i in minima.OrderBy(i => ds[i]).Take(4).ToList())
                GoldenMin(Dist, t0 + (t1 - t0) * Math.Max(0, i - 1) / n, t0 + (t1 - t0) * Math.Min(n, i + 1) / n, 45);
            return double.IsFinite(best.Distance) ? best : null;
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return null; }
    }

    /// <summary>The parameter of a function's minimum between two bounds, by golden section.</summary>
    private static double GoldenMin(Func<double, double> f, double lo, double hi, int steps)
    {
        const double g = 0.6180339887498949;
        double x1 = hi - g * (hi - lo), x2 = lo + g * (hi - lo), f1 = f(x1), f2 = f(x2);
        for (int k = 0; k < steps && hi - lo > 1e-15 * Math.Max(1, Math.Abs(hi)); k++)
        {
            if (f1 <= f2) { hi = x2; x2 = x1; f2 = f1; x1 = hi - g * (hi - lo); f1 = f(x1); }
            else { lo = x1; x1 = x2; f1 = f2; x2 = lo + g * (hi - lo); f2 = f(x2); }
        }
        return f1 <= f2 ? x1 : x2;
    }

    /// <summary>One Measure of the entity (or the two) selected as given, as the result of the tool.</summary>
    private static MeasureResult MeasurePair(SwContext ctx, IModelDoc2 d, ISelectionMgr sel, Resolved ra, Resolved? rb, List<ResolvedInfo> resolved)
    {
        bool two = rb is not null;
        if (!ra.Select(d, false, 0)) throw NotSelected(ra);
        if (rb is not null && !rb.Select(d, true, 0)) throw NotSelected(rb);
        int n = sel.GetSelectedObjectCount2(-1);
        if (n != (two ? 2 : 1))
            throw new SwException(ErrorCodes.Internal, $"Selecting the {(two ? "two entities" : "entity")} gave {n} selected objects.");
        var m = d.Extension.CreateMeasure()
                ?? throw new SwException(ErrorCodes.Internal, "SOLIDWORKS returned no Measure object.");
        // With an arc or circle, Distance follows ArcOption, whose default (center) measures from the arc's center
        // (live: a hole's top circle to the plane under it read 20.62 instead of 20). Distance is the minimum; the
        // center-based reading is reported as centerDistanceMm.
        bool arcs = two && (IsArcLike(ra) || IsArcLike(rb!));
        if (arcs) m.ArcOption = (int)swMeasureArcCircleOption_e.swMeasureArcCircle_MinimumDistance;
        // The verified recipe passes VBA's Nothing; C# examples pass null (VT_EMPTY). Both mean "the selection".
        if (!m.Calculate(ComArgs.Nothing) && !m.Calculate(ComArgs.Empty))
            throw new SwException(ErrorCodes.NotSupported, $"SOLIDWORKS could not measure {Describe(ra, rb)}.",
                "Measure faces, edges, vertices, planes, axes, points or sketch entities; for mass use model_mass.");

        bool pointLike = !two && ra.Kind is EntityKind.Vertex or EntityKind.Point or EntityKind.SketchPoint or EntityKind.Origin;
        double[]? point = null;
        if (pointLike)
        {
            // A coordinate of exactly -1 m would read as "not applicable", so the entity's own position is reported
            // and Measure's X/Y/Z only cross-check it.
            var own = OwnPoint(ra);
            Vec3? reported = Applies(m.X) && Applies(m.Y) && Applies(m.Z) ? new Vec3(m.X, m.Y, m.Z) : null;
            if (own is Vec3 o && reported is Vec3 rep && o.DistanceTo(rep) > 1e-7)
                ctx.Warn($"Measure reports [{TopoQuery.Fmt(Clean(Units.Mm(rep)))}] mm for {ra.Label}, its geometry [{TopoQuery.Fmt(Clean(Units.Mm(o)))}] mm (reported).");
            point = (own ?? reported) is Vec3 p ? Clean(Units.Mm(p)) : null;
        }
        double dx = m.DeltaX, dy = m.DeltaY, dz = m.DeltaZ;
        double? angle = two ? Ang(m.Angle) : null;
        // S145: Measure reads IsParallel and IsPerpendicular false for two cylinders (no angle), whatever their axes.
        // Two axes are compared here; a pair with neither an angle nor two axes gets neither field.
        (bool Parallel, bool Perpendicular, double Distance)? axes =
            two && AxisOf(ra) is { } la && AxisOf(rb!) is { } lb ? AsmMath.LineToLine(la.P, la.D, lb.P, lb.D) : null;
        var r = new MeasureResult
        {
            Doc = ctx.Title(d),
            DistanceMm = two ? Len(m.Distance) : null,
            NormalDistanceMm = two ? Len(m.NormalDistance) : null,
            CenterDistanceMm = two ? Len(m.CenterDistance) ?? (arcs ? CenterReading(d) : null) : null,
            AxisDistanceMm = axes is { } ax ? Mm(ax.Distance) : null,
            AngleDeg = angle,
            DeltaMm = two && Applies(dx) && Applies(dy) && Applies(dz) ? [Mm(dx), Mm(dy), Mm(dz)] : null,
            LengthMm = Len(m.Length),
            AreaMm2 = Area(m.Area),
            PerimeterMm = Len(m.Perimeter),
            RadiusMm = Len(m.Radius),
            DiameterMm = Len(m.Diameter),
            ArcLengthMm = Len(m.ArcLength),
            PointMm = point,
            Parallel = axes is { } ap ? ap.Parallel : angle is not null ? m.IsParallel : null,
            Perpendicular = axes is { } aq ? aq.Perpendicular : angle is not null ? m.IsPerpendicular : null,
            ArcOption = IsArcLike(ra) || (rb is not null && IsArcLike(rb)) ? ArcOptionName(m.ArcOption) : null,
            Resolved = resolved,
        };
        // S197: Measure gives two faces on one plane no normal distance, and two that touch no distance either.
        if (two && PlaneGap(ra, rb!) is double gap)
        {
            r.Parallel = true;
            r.NormalDistanceMm ??= gap <= MeetTol ? 0 : Mm(gap);
            if (r.DistanceMm is null && Closest(d, ra, rb!) is { } near)
            {
                bool meet = near.Distance <= MeetTol;
                r.DistanceMm = meet ? 0 : Mm(near.Distance);
                // Unsigned, as Measure gives them.
                r.DeltaMm ??= meet ? [0, 0, 0] : [Mm(Math.Abs(near.Delta.X)), Mm(Math.Abs(near.Delta.Y)), Mm(Math.Abs(near.Delta.Z))];
            }
        }
        if (r.DistanceMm is null && r.NormalDistanceMm is null && r.CenterDistanceMm is null && r.AngleDeg is null && r.DeltaMm is null &&
            r.LengthMm is null && r.AreaMm2 is null && r.PerimeterMm is null && r.RadiusMm is null && r.ArcLengthMm is null && r.PointMm is null)
        {
            // S153: Measure gives nothing for a curve that crosses a face (a sketch spline through a cylinder, live); where
            // the curve meets the face is read here, the curve sampled against the face's closest points.
            if (two && Crossings(ra, rb!) is { Count: > 0 } xs)
                return new MeasureResult { Doc = r.Doc, DistanceMm = 0, CrossingsMm = xs, Resolved = resolved };
            throw new SwException(ErrorCodes.NotSupported, $"SOLIDWORKS reported no applicable measurement for {Describe(ra, rb)}.",
                "Try other entities (e.g. faces or edges instead of features).");
        }
        // S266: beside a cylinder, Measure gives an arc on a plane square to the axis (a sketch arc, a partial circular edge)
        // its center-to-axis distance as the minimum, and a circle that crosses the wall no distance at all.
        if (arcs && CurveToFace(d, ra, rb!) is { } least)
        {
            double mm = least.Distance <= MeetTol ? 0 : Mm(least.Distance);
            if (r.DistanceMm is not double read || Math.Abs(read - mm) > 1e-5)
            {
                r.DistanceMm = mm;
                // Unsigned, as Measure gives them.
                r.DeltaMm = mm == 0 ? [0, 0, 0] : [Mm(Math.Abs(least.Delta.X)), Mm(Math.Abs(least.Delta.Y)), Mm(Math.Abs(least.Delta.Z))];
                if (mm == 0 && Crossings(ra, rb!) is { Count: > 0 } met) r.CrossingsMm = met;
            }
        }
        return r;
    }

    /// <summary>The distance of the current selection with ArcOption center-to-center, from a second Measure object.</summary>
    private static double? CenterReading(IModelDoc2 d)
    {
        try
        {
            var m = d.Extension.CreateMeasure();
            if (m is null) return null;
            m.ArcOption = (int)swMeasureArcCircleOption_e.swMeasureArcCircle_CenterToCenter;
            return m.Calculate(ComArgs.Nothing) || m.Calculate(ComArgs.Empty) ? Len(m.Distance) : null;
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return null; }
    }

    /// <summary>
    /// The axis of a cylindrical or conical face (or that axis itself) or a circular edge in the document's coordinates (a component's geometry
    /// reads in its part's space and is mapped through the component transform); null for anything else.
    /// </summary>
    private static (Vec3 P, Vec3 D)? AxisOf(Resolved r)
    {
        try
        {
            (Vec3 P, Vec3 D)? local = r.Obj switch
            {
                FaceAxis x => (x.Mid, x.Dir),
                IFace2 f when Topology.Describe(f) is { Surface: "cylinder" or "cone", AxisOrigin: Vec3 o, Axis: Vec3 a } => (o, a),
                IEdge e when Topology.CurveKind(e.Curve()) == "circle" && Topology.Describe(e) is { Center: Vec3 c, Axis: Vec3 a } => (c, a),
                _ => null,
            };
            if (local is not { } l) return null;
            var xf = ReferenceService.ToDoc(r);
            return (xf.ApplyPoint(l.P), xf.ApplyVector(l.D).Normalized());
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return null; }
    }

    private const double MeetTol = 1e-8; // m: SOLIDWORKS' modelling tolerance; a curve this close to a face meets it

    /// <summary>
    /// For an edge or sketch segment and a face: the points (mm, document space) where the curve meets the face, found by
    /// sampling the curve, each local minimum of its distance to the face (IFace2.GetClosestPointOn) refined by a golden
    /// section and kept when it reaches <see cref="MeetTol"/>. Null for any other pair, a curve whose range cannot be read,
    /// or one lying along the face.
    /// </summary>
    private static List<double[]>? Crossings(Resolved a, Resolved b)
    {
        var (curve, face) = a.Obj is IFace2 ? (b, a) : (a, b);
        if (face.Obj is not IFace2 f || CurveSampler(curve) is not var (at, t0, t1)) return null;
        try
        {
            var toFace = ReferenceService.ToDoc(face).Inverse();
            double Dist(double t, out Vec3 p)
            {
                p = at(t);
                var q = toFace.ApplyPoint(p);
                var c = f.ClosestPoint(q);
                return c.Length >= 3 ? q.DistanceTo(Vec3.From(c)) : double.PositiveInfinity;
            }
            const int n = 256;
            var d = new double[n + 1];
            for (int i = 0; i <= n; i++) d[i] = Dist(t0 + (t1 - t0) * i / n, out _);
            if (d.Count(x => x <= MeetTol) > n / 4) return null; // the curve lies along the face
            var hits = new List<Vec3>();
            for (int i = 0; i <= n; i++)
            {
                if ((i > 0 && d[i - 1] < d[i]) || (i < n && d[i + 1] < d[i])) continue;
                double lo = t0 + (t1 - t0) * Math.Max(0, i - 1) / n, hi = t0 + (t1 - t0) * Math.Min(n, i + 1) / n;
                double tm = GoldenMin(t => Dist(t, out _), lo, hi, 80);
                if (Dist(tm, out var pm) <= MeetTol && !hits.Any(h => h.DistanceTo(pm) <= 1e-6)) hits.Add(pm);
            }
            return hits.Select(h => Clean(Units.Mm(h))).ToList();
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return null; }
    }

    /// <summary>A point of an edge or a sketch segment (m, document space) by curve parameter, and its parameter range.</summary>
    private static (Func<double, Vec3> At, double T0, double T1)? CurveSampler(Resolved r)
    {
        try
        {
            var xf = ReferenceService.ToDoc(r);
            switch (r.Obj)
            {
                case IEdge e when e.CurveParams() is { Length: >= 8 } cp:
                    return (t => xf.ApplyPoint(Vec3.From(e.EvalAt(t))), cp[6], cp[7]);
                case ISketchSegment s when (object?)s.GetCurve() is ICurve c && c.GetEndParams(out double s0, out double s1, out _, out bool periodic) &&
                                           double.IsFinite(s0) && double.IsFinite(s1) && s1 > s0 && s1 - s0 < 1e6:
                    var s2m = s.GetSketch() is ISketch sk && !sk.Is3D() ? SketchService.SketchToModel(sk) : Xform.Identity;
                    double period = s1 - s0;
                    double Wrap(double t) => periodic && t > s1 ? t - period : t;
                    var (a0, a1) = SegmentSpan(s, c, s0, s1, periodic) ?? (s0, s1);
                    return (t => xf.ApplyPoint(s2m.ApplyPoint(Vec3.From(ComArgs.Doubles((object?)c.Evaluate2(Wrap(t), 0))))), a0, a1);
            }
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { /* not a curve that can be sampled */ }
        return null;
    }

    /// <summary>
    /// S173: the curve of a sketch line or arc is untrimmed (a line's runs ±10 km, an arc's is its whole circle), so a line
    /// or a partial arc or ellipse is sampled between the parameters of its own end points; on a closed curve the side
    /// whose length is the segment's (the span may run past <paramref name="s1"/>, wrapped by the caller). Null for a
    /// closed segment, a spline (its curve is its own) or ends that cannot be read.
    /// </summary>
    private static (double T0, double T1)? SegmentSpan(ISketchSegment s, ICurve c, double s0, double s1, bool periodic)
    {
        var (p, q) = s switch
        {
            ISketchLine l => (l.SkStart(), l.SkEnd()),
            ISketchArc a => (a.SkStart(), a.SkEnd()),
            ISketchEllipse el => (el.SkStart(), el.SkEnd()),
            _ => (null, null),
        };
        if (p is null || q is null || new Vec3(p.X, p.Y, p.Z).DistanceTo(new Vec3(q.X, q.Y, q.Z)) < 1e-9) return null;
        double ta = c.ReverseEvaluate(p.X, p.Y, p.Z), tb = c.ReverseEvaluate(q.X, q.Y, q.Z);
        if (!double.IsFinite(ta) || !double.IsFinite(tb)) return null;
        if (!periodic) return ta < tb ? (ta, tb) : (tb, ta);
        double period = s1 - s0;
        double Up(double from, double to) { while (to <= from) to += period; while (to - from > period) to -= period; return to; }
        double Len(double from, double to) => to <= s1 ? c.GetLength3(from, to) : c.GetLength3(from, s1) + c.GetLength3(s0, to - period);
        double ab = Up(ta, tb), ba = Up(tb, ta), len = s.GetLength();
        return Math.Abs(Len(ta, ab) - len) <= Math.Abs(Len(tb, ba) - len) ? (ta, ab) : (tb, ba);
    }

    private static string Describe(Resolved a, Resolved? b) => b is null ? a.Label : $"{a.Label} and {b.Label}";

    /// <summary>The model position (m) of a vertex, reference point, sketch point or the origin; null if unknown.</summary>
    private static Vec3? OwnPoint(Resolved r)
    {
        try
        {
            switch (r.Obj)
            {
                case IVertex v:
                    return Vec3.From(v.Point());
                case IFeature when r.Kind == EntityKind.Origin:
                    return Vec3.Zero;
                case IFeature f when f.Specific() is IRefPoint rp && rp.RefPointXyz() is { Length: >= 3 } xyz:
                    return Vec3.From(xyz);
                case ISketchPoint sp:
                    var local = new Vec3(sp.X, sp.Y, sp.Z);
                    return sp.GetSketch() is ISketch sk && !sk.Is3D() ? SketchService.SketchToModel(sk).ApplyPoint(local) : local;
            }
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { /* fall back to what Measure reports */ }
        return null;
    }

    /// <summary>
    /// Runs <paramref name="work"/> with a clean selection and clears it afterwards. In documents the server doesn't own,
    /// the user's selection is suspended first and resumed afterwards (DESIGN §3.8). Never while the user is in a command:
    /// the selections would land in that command's PropertyManager.
    /// </summary>
    private static T WithSelection<T>(SwContext ctx, IModelDoc2 d, Func<ISelectionMgr, T> work)
    {
        ctx.CheckUserCommand();
        var sel = d.Sel();
        bool suspend = ctx.DocEntry.Class != DocClass.Owned;
        if (suspend) suspend = sel.SuspendSelection();
        else d.ClearSelection2(true);
        try
        {
            return work(sel);
        }
        finally
        {
            try
            {
                d.ClearSelection2(true);
                if (suspend) sel.ResumeSelectionList();
            }
            catch (COMException e) when (!ComArgs.IsDisconnect(e))
            {
                ctx.Warn($"The selection could not be restored ({e.Message}).");
            }
        }
    }

    private static bool IsArcLike(Resolved r) => r.Obj switch
    {
        IEdge e => Topology.CurveKind(e.Curve()) == "circle",
        IFace2 f => Topology.SurfaceKind(f.Surface()) is "cylinder" or "cone" or "sphere" or "torus",
        ISketchSegment s => s.GetType() == (int)swSketchSegments_e.swSketchARC,
        _ => false,
    };

    private static string ArcOptionName(int option) => option switch
    {
        (int)swMeasureArcCircleOption_e.swMeasureArcCircle_CenterToCenter => "center_to_center",
        (int)swMeasureArcCircleOption_e.swMeasureArcCircle_MinimumDistance => "minimum",
        (int)swMeasureArcCircleOption_e.swMeasureArcCircle_MaximumDistance => "maximum",
        _ => "custom",
    };

    private static bool Applies(double v) => v != NotApplicable && double.IsFinite(v);

    private static double? Len(double v) => Applies(v) ? Mm(v) : null;

    private static double? Area(double v) => Applies(v) ? Clean(Units.Mm2(v)) : null;

    private static double? Ang(double v) => Applies(v) ? Clean(Units.Deg(v)) : null;

    // ------------------------------------------------------------------ model_mass

    /// <summary>One reading of a mass-property object (SI units: kg, m, m², m³, kg·m²).</summary>
    private sealed record MassData(double Mass, double Volume, double Area, double Density, double[] Center, double[] Moments,
        double[][] Axes, double[] Tensor);

    public Task<MassResult> MassAsync(string? doc, EntityRef? body, CancellationToken ct = default) =>
        session.RunAsync("model_mass", ctx =>
        {
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            bool isPart = d.GetType() == (int)swDocumentTypes_e.swDocPART;
            if (d.SketchManager.ActiveSketch is ISketch open)
                throw new SwException(ErrorCodes.SketchState,
                    $"Sketch '{((IFeature)open).Name}' is open, and SOLIDWORKS reports zero mass properties while a sketch is open.",
                    "Finish it with sketch_finish first (body_list gives per-body volumes even with a sketch open).");
            Resolved? rb = null;
            if (body is not null)
            {
                if (!isPart) throw SwException.InvalidArgument("'body' applies to parts; for an assembly omit it (the whole assembly is measured).");
                rb = ResolveBody(ctx, d, body, "body");
                if (((IBody2)rb.Obj).GetType() != (int)swBodyType_e.swSolidBody)
                    throw SwException.InvalidArgument($"{rb.Label} is a surface body; mass properties need a solid body.");
            }
            var part = isPart ? (IPartDoc)d : null;
            var solids = part?.Bodies(swBodyType_e.swSolidBody, visibleOnly: false) ?? [];
            if (isPart && solids.Count == 0)
                throw new SwException(ErrorCodes.EntityNotFound, $"'{ctx.Title(d)}' has no solid bodies, so it has no mass properties.",
                    "Create a solid first (sketch_start, sketch_add, feature_extrude); body_list shows the bodies.");

            var checks = new List<string>();
            MassData m;
            if (rb is not null)
            {
                // SelectedItems selects the body in the document and leaves it so: the next material_set went to it (S330).
                m = WithSelection(ctx, d, _ => BodyMass(d, (IBody2)rb.Obj, rb.Label, checks));
            }
            else
            {
                m = Read(d.MassProps() ?? throw NoMassObject());
                if (part is not null) CheckDocumentVolume(m, part, solids, checks);
                else if (!(m.Volume > 0))
                    throw new SwException(ErrorCodes.EntityNotFound, $"'{ctx.Title(d)}' has no solid geometry to measure.", "Insert components first.");
            }

            string? material = null, db = null;
            try
            {
                material = rb is not null
                    ? ((IBody2)rb.Obj).GetMaterialPropertyName("", out _)
                    : part?.GetMaterialPropertyName2("", out db);
            }
            catch (COMException e) when (!ComArgs.IsDisconnect(e)) { /* no material information */ }
            // A name SOLIDWORKS keeps and does not apply (S30) is none, and none set is said, as model_info says both (S328).
            // A body without its own material has the part's (S346).
            if (part is not null && m.Volume > 0)
            {
                if (rb is null)
                {
                    material = InspectService.CheckMaterial(ctx, part, string.IsNullOrWhiteSpace(material) ? null : material, m.Mass / m.Volume);
                    if (PropertiesService.BodiesOfTheirOwn(part) is { } own) checks.Add(own);
                }
                else if (string.IsNullOrEmpty(material))
                    material = InspectService.CheckMaterial(ctx, part,
                        part.GetMaterialPropertyName2("", out _) is { Length: > 0 } whole ? whole : null, m.Density, [(IBody2)rb.Obj]);
            }

            return new MassResult
            {
                Doc = ctx.Title(d),
                Of = rb?.Label ?? "document",
                MassKg = Units.R(m.Mass),
                VolumeMm3 = Units.Mm3(m.Volume),
                AreaMm2 = Units.Mm2(m.Area),
                DensityKgM3 = Math.Round(m.Density, 6),
                CenterOfMassMm = m.Center.Length >= 3 ? Clean(Units.Mm(m.Center[..3])) : [],
                PrincipalMomentsKgMm2 = m.Moments.Length >= 3 ? m.Moments[..3].Select(x => Clean(Units.KgMm2(x))).ToArray() : null,
                PrincipalAxes = m.Axes.Length == 3 && m.Axes.All(x => x.Length >= 3)
                    ? m.Axes.Select(x => Clean(Units.Unit(new Vec3(x[0], x[1], x[2]).Normalized()))).ToArray()
                    : null,
                MomentsAtCenterKgMm2 = m.Tensor.Length >= 9
                    ? [Row(m.Tensor, 0), Row(m.Tensor, 3), Row(m.Tensor, 6)]
                    : null,
                Material = string.IsNullOrWhiteSpace(material) ? null : material,
                Bodies = isPart ? (rb is null ? part!.Bodies(swBodyType_e.swSolidBody, visibleOnly: true).Count : 1) : null,
                Checks = checks.Count == 0 ? null : checks,
                Resolved = rb is null ? null : [rb.Info("body")],
            };
        }, RunOptions.Read(doc), ct);

    private static double[] Row(double[] t, int i) => [Clean(Units.KgMm2(t[i])), Clean(Units.KgMm2(t[i + 1])), Clean(Units.KgMm2(t[i + 2]))];

    private static SwException NoMassObject() => new(ErrorCodes.Internal, "SOLIDWORKS returned no mass-property object.");

    /// <summary>A mass object to restrict to one body (BodyMass, under <see cref="WithSelection"/>); the whole document's is <c>MassProps</c>.</summary>
    private static IMassProperty2 NewMass2(IModelDoc2 d) =>
        (object?)d.Extension.CreateMassProperty2() as IMassProperty2 ?? throw NoMassObject();

    private static MassData Read(IMassProperty2 mp)
    {
        double[][] axes = [];
        double[] tensor = [];
        try
        {
            axes = [mp.MassPrincipalAxis(0), mp.MassPrincipalAxis(1), mp.MassPrincipalAxis(2)];
            tensor = mp.MassTensor((int)swMassPropertyMoment_e.swMassPropertyMomentAboutCenterOfMass);
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { /* moments are optional extras */ }
        return new MassData(mp.Mass, mp.Volume, mp.SurfaceArea, mp.Density, mp.MassCenter(), mp.MassPrincipalMoments(), axes, tensor);
    }

    private static MassData Read(IMassProperty mp)
    {
        double[][] axes = [];
        double[] tensor = [];
        try
        {
            axes = [mp.MassPrincipalAxis(0), mp.MassPrincipalAxis(1), mp.MassPrincipalAxis(2)];
            tensor = mp.MassTensor((int)swMassPropertyMoment_e.swMassPropertyMomentAboutCenterOfMass);
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { /* moments are optional extras */ }
        return new MassData(mp.Mass, mp.Volume, mp.SurfaceArea, mp.Density, mp.MassCenter(), mp.MassPrincipalMoments(), axes, tensor);
    }

    /// <summary>
    /// The document's result must match the solid bodies' own volumes (IBody2.GetMassProperties, always SI): that proves
    /// the units and what was included.
    /// </summary>
    private static void CheckDocumentVolume(MassData m, IPartDoc part, List<IBody2> solids, List<string> checks)
    {
        double visible = part.Bodies(swBodyType_e.swSolidBody, visibleOnly: true).Sum(VolumeOf);
        double all = solids.Sum(VolumeOf);
        if (SameVolume(m.Volume, visible)) checks.Add("volume matches the visible solid bodies' own volumes");
        else if (SameVolume(m.Volume, all)) checks.Add("volume matches all solid bodies (hidden ones included)");
        else
            throw new SwException(ErrorCodes.VerifyFailed,
                $"The mass properties report {Units.Mm3(m.Volume)} mm³, but the solid bodies hold {Units.Mm3(visible)} mm³ (visible) / {Units.Mm3(all)} mm³ (all).",
                "Use body_list for per-body volumes; the document's mass-property options may differ from the defaults.");
    }

    /// <summary>
    /// Mass properties of one body. SelectedItems (IMassProperty2) and AddBodies (IMassProperty) are tried with both array
    /// flavours; a result counts only if its volume and center of mass match the body's own (IBody2.GetMassProperties).
    /// </summary>
    private static MassData BodyMass(IModelDoc2 d, IBody2 body, string label, List<string> checks)
    {
        var own = body.MassOfBody();
        if (own.Length < 4) throw new SwException(ErrorCodes.Internal, $"{label} reports no mass properties.");
        var center = Vec3.From(own, 0);
        double volume = own[3];
        var box = body.Box();
        double size = box.Length == 6 ? new Vec3(box[3] - box[0], box[4] - box[1], box[5] - box[2]).Length : 0;
        double comTol = Math.Max(1e-9, 1e-4 * size);

        var attempts = new (string How, Func<MassData?> Get)[]
        {
            ("SelectedItems", () =>
            {
                var mp = NewMass2(d);
                mp.SelectedItems = ComArgs.DispatchArray([body]);
                mp.Recalculate();
                return Read(mp);
            }),
            ("SelectedItems (variant array)", () =>
            {
                var mp = NewMass2(d);
                mp.SelectedItems = ComArgs.VariantArray(body);
                mp.Recalculate();
                return Read(mp);
            }),
            ("AddBodies", () =>
            {
                var mp = d.Extension.CreateMassProperty();
                return mp is not null && mp.AddBodies(ComArgs.VariantArray(body)) ? Read(mp) : null;
            }),
            ("AddBodies (dispatch array)", () =>
            {
                var mp = d.Extension.CreateMassProperty();
                return mp is not null && mp.AddBodies(ComArgs.DispatchArray([body])) ? Read(mp) : null;
            }),
        };
        var tried = new List<string>();
        foreach (var (how, get) in attempts)
        {
            MassData? m;
            try { m = get(); }
            catch (Exception e) when (!ComArgs.IsDisconnect(e) && e is COMException or InvalidCastException or ArgumentException)
            {
                tried.Add($"{how}: {e.GetType().Name}");
                continue;
            }
            if (m is null) { tried.Add($"{how}: refused"); continue; }
            if (SameVolume(m.Volume, volume) && m.Center.Length >= 3 && Vec3.From(m.Center).DistanceTo(center) <= comTol)
            {
                checks.Add($"restricted to {label} ({how}): volume and center of mass match the body's own");
                return m;
            }
            tried.Add($"{how}: {Units.Mm3(m.Volume)} mm³");
        }
        throw new SwException(ErrorCodes.VerifyFailed,
            $"Could not restrict the mass properties to {label} ({Units.Mm3(volume)} mm³); got {string.Join("; ", tried)}.",
            "Omit 'body' for the whole part; body_list gives each body's volume.");
    }

    /// <summary>Mass (kg) and density (kg/m³) of one body, for a caller that has set the selection aside (S330).</summary>
    internal static (double Mass, double Density) MassOfOne(IModelDoc2 d, IBody2 body)
    {
        var m = BodyMass(d, body, $"body '{body.Name}'", []);
        return (m.Mass, m.Density);
    }

    private static double VolumeOf(IBody2 b)
    {
        var mp = b.MassOfBody();
        return mp.Length >= 4 ? mp[3] : 0;
    }

    /// <summary>Equal within 0.01 % (mass-property accuracy settings differ slightly between the two routes on curved bodies).</summary>
    private static bool SameVolume(double a, double b) => Math.Abs(a - b) <= Math.Max(1e-12, 1e-4 * Math.Max(Math.Abs(a), Math.Abs(b)));

    // ------------------------------------------------------------------ model_check

    public Task<ModelCheckResult> CheckAsync(string? doc, EntityRef? body, CancellationToken ct = default) =>
        session.RunAsync("model_check", ctx =>
        {
            var part = ctx.Part();
            var d = (IModelDoc2)part;
            Resolved? rb = body is null ? null : ResolveBody(ctx, d, body, "body");
            var bodies = rb is null ? part.AllBodies(visibleOnly: false) : [(IBody2)rb.Obj];
            if (bodies.Count == 0)
                throw new SwException(ErrorCodes.EntityNotFound, $"'{ctx.Title(d)}' has no bodies to check.",
                    "Create geometry first; body_list shows the bodies.");
            var rows = new List<BodyCheckRow>();
            foreach (var b in bodies)
            {
                var faults = b.FaultList().Select(f => Fault(ctx, d, f.Code, f.Entity)).ToList();
                rows.Add(new BodyCheckRow
                {
                    Id = ctx.Entities.IdFor(d, b, 'B', "body"),
                    Name = b.Name,
                    Type = b.GetType() == (int)swBodyType_e.swSolidBody ? "solid" : "surface",
                    Valid = faults.Count == 0,
                    Faults = faults,
                });
            }
            int count = rows.Sum(r => r.Faults.Count);
            return new ModelCheckResult
            {
                Doc = ctx.Title(d),
                Valid = count == 0,
                FaultCount = count,
                Bodies = rows,
                Resolved = rb is null ? null : [rb.Info("body")],
            };
        }, RunOptions.Read(doc), ct);

    /// <summary>Describes one fault: its error name and, where possible, the entity with an id and a point on it.</summary>
    private static BodyFault Fault(SwContext ctx, IModelDoc2 d, int code, object? entity)
    {
        string error = Enum.IsDefined(typeof(swFaultEntityErrorCode_e), code) && ((swFaultEntityErrorCode_e)code).ToString() is var n
            ? (n.StartsWith("sw", StringComparison.Ordinal) ? n[2..] : n)
            : $"code {code}";
        string? kind = null, id = null;
        double[]? at = null;
        try
        {
            switch (entity)
            {
                case IFace2 f:
                    kind = "face";
                    var fp = Topology.InteriorPoint(f);
                    at = Clean(Units.Mm(fp));
                    id = ctx.Entities.IdFor(d, f, 'F', "face", Topology.SurfaceKind(f.Surface()), fp);
                    break;
                case IEdge e:
                    kind = "edge";
                    var mid = Topology.Describe(e).Mid;
                    at = Clean(Units.Mm(mid));
                    id = ctx.Entities.IdFor(d, e, 'E', "edge", Topology.CurveKind(e.Curve()), mid);
                    break;
                case IVertex v:
                    kind = "vertex";
                    var vp = Vec3.From(v.Point());
                    at = Clean(Units.Mm(vp));
                    id = ctx.Entities.IdFor(d, v, 'V', "vertex", null, vp);
                    break;
                case IBody2 b:
                    kind = "body";
                    id = ctx.Entities.IdFor(d, b, 'B', "body");
                    break;
                case not null:
                    kind = "entity";
                    break;
            }
        }
        catch (Exception e) when (!ComArgs.IsDisconnect(e) && e is COMException or SwException or InvalidCastException or ArgumentException)
        {
            /* a broken entity may have no persistent reference or geometry: report what is known */
        }
        return new BodyFault { Code = code, Error = error, Entity = kind, Id = id, AtMm = at };
    }

    // ------------------------------------------------------------------ shared helpers

    /// <summary>
    /// A body reference: {id:'B1'}, {name:'Boss-Extrude1'}, or {at:[x,y,z]} (the body of the face at that point).
    /// </summary>
    private static Resolved ResolveBody(SwContext ctx, IModelDoc2 d, EntityRef r, string arg)
    {
        bool byPoint = r.At is not null && string.IsNullOrWhiteSpace(r.Id) && r.Where is null &&
                       (r.Type is null || r.Type.Trim().Equals("body", StringComparison.OrdinalIgnoreCase) ||
                        r.Type.Trim().Equals("face", StringComparison.OrdinalIgnoreCase));
        if (!byPoint) return EntityResolver.Resolve(ctx, d, r, arg, EntityKind.Body);
        var face = EntityResolver.Resolve(ctx, d,
            new EntityRef { At = r.At, Type = "face", TolMm = r.TolMm, Strict = r.Strict, Component = r.Component }, arg, EntityKind.Face);
        var b = ((IFace2)face.Obj).Body() ?? throw new SwException(ErrorCodes.EntityNotFound, $"{face.Label} belongs to no body.");
        string id = ctx.Entities.IdFor(d, b, 'B', "body");
        return new Resolved { Obj = b, Kind = EntityKind.Body, Id = id, Label = $"body '{b.Name}' ({id})", Pick = face.Pick, Distance = face.Distance, Component = face.Component };
    }

    private static double Mm(double m) => Clean(Units.Mm(m));

    private static double Clean(double v) => v == 0 ? 0 : v; // no "-0" in results

    private static double[] Clean(double[] v) => v.Select(Clean).ToArray();
}
