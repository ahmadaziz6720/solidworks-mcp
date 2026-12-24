using System.Globalization;
using System.Text.RegularExpressions;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Prefs;
using SolidWorksMcp.Core.Verify;

namespace SolidWorksMcp.Core.Services;

// ====================================================================== requests

/// <summary>feature_revolve options.</summary>
public sealed record RevolveRequest
{
    public string? Doc { get; init; }
    /// <summary>Profile sketch (default: the server's open sketch, else the last finished one).</summary>
    public string? Sketch { get; init; }
    /// <summary>Axis of revolution (default: the profile sketch's only centerline).</summary>
    public EntityRef? Axis { get; init; }
    public double AngleDeg { get; init; } = 360;
    /// <summary>Angle in the second (opposite) direction; null = one direction.</summary>
    public double? Angle2Deg { get; init; }
    public bool Cut { get; init; }
    public bool Merge { get; init; } = true;
    public string? Name { get; init; }
    public bool KeepOnFailure { get; init; }
}

/// <summary>feature_chamfer options.</summary>
public sealed record ChamferRequest
{
    public string? Doc { get; init; }
    public IReadOnlyList<EntityRef>? Edges { get; init; }
    /// <summary>equal | distance_distance | angle_distance.</summary>
    public string? Type { get; init; } = "equal";
    public double DistanceMm { get; init; }
    public double? Distance2Mm { get; init; }
    public double AngleDeg { get; init; } = 45;
    public bool Flip { get; init; }
    /// <summary>Indexes in <see cref="Edges"/> (0-based) whose distances go on the other faces; the others as SOLIDWORKS puts them.</summary>
    public IReadOnlyList<int>? FlipEdges { get; init; }
    public string? Name { get; init; }
    public bool KeepOnFailure { get; init; }
}

/// <summary>feature_chamfer with <c>edit</c>: what is left out stays as it is.</summary>
public sealed record ChamferEditRequest
{
    public string? Doc { get; init; }
    /// <summary>The chamfer's name.</summary>
    public string? Feature { get; init; }
    /// <summary>The new edge set, referenced as before the chamfer (ids or points of the original edges).</summary>
    public IReadOnlyList<EntityRef>? Edges { get; init; }
    public double? DistanceMm { get; init; }
    public double? Distance2Mm { get; init; }
    public double? AngleDeg { get; init; }
    /// <summary>Indexes in <see cref="Edges"/>: exactly these flipped, the others not (default: as they are).</summary>
    public IReadOnlyList<int>? FlipEdges { get; init; }
    /// <summary>Per edge of <see cref="Edges"/>, its first distance: one other than the chamfer's moves the edge to a new chamfer right after it.</summary>
    public IReadOnlyList<double>? DistancesMm { get; init; }
    /// <summary>Per edge of <see cref="Edges"/>, its second distance (distance_distance).</summary>
    public IReadOnlyList<double>? Distances2Mm { get; init; }
}

/// <summary>feature_shell options.</summary>
public sealed record ShellRequest
{
    public string? Doc { get; init; }
    /// <summary>Faces to remove (the open sides). Empty = a closed hollow body.</summary>
    public IReadOnlyList<EntityRef>? RemoveFaces { get; init; }
    public double ThicknessMm { get; init; }
    public bool Outward { get; init; }
    public string? Name { get; init; }
    public bool KeepOnFailure { get; init; }
}

/// <summary>feature_hole options.</summary>
public sealed record HoleRequest
{
    public string? Doc { get; init; }
    /// <summary>Hole centers, model mm [x, y, z], each on a planar face.</summary>
    public IReadOnlyList<double[]>? Points { get; init; }
    /// <summary>The planar face all points lie on (default: the face under each point).</summary>
    public EntityRef? Face { get; init; }
    /// <summary>drill | clearance | counterbore | countersink | tapped.</summary>
    public string? Type { get; init; } = "drill";
    /// <summary>ansi_metric | iso | ansi_inch.</summary>
    public string? Standard { get; init; } = "ansi_metric";
    /// <summary>"M5", "M6x0.75", "Ø6" (drill).</summary>
    public string? Size { get; init; }
    public double? DiameterMm { get; init; }
    /// <summary>close | normal | loose (clearance, counterbore, countersink).</summary>
    public string? Fit { get; init; } = "normal";
    /// <summary>blind | through_all.</summary>
    public string? End { get; init; } = "blind";
    public double? DepthMm { get; init; }
    public string? Name { get; init; }
    public bool KeepOnFailure { get; init; }
}

/// <summary>feature_pattern_linear options.</summary>
public sealed record LinearPatternRequest
{
    public string? Doc { get; init; }
    public IReadOnlyList<string>? Features { get; init; }
    /// <summary>Model axis "+x", "-y", … (or the sign for <see cref="DirectionRef"/>).</summary>
    public string? Direction { get; init; }
    /// <summary>Straight edge, axis, plane or planar face giving the direction.</summary>
    public EntityRef? DirectionRef { get; init; }
    /// <summary>Instances in direction 1, the seed included.</summary>
    public int Count { get; init; }
    public double SpacingMm { get; init; }
    public string? Direction2 { get; init; }
    public int? Count2 { get; init; }
    public double? Spacing2Mm { get; init; }
    public string? Name { get; init; }
    public bool KeepOnFailure { get; init; }
}

/// <summary>feature_pattern_circular options.</summary>
public sealed record CircularPatternRequest
{
    public string? Doc { get; init; }
    public IReadOnlyList<string>? Features { get; init; }
    /// <summary>Axis, cylindrical/conical face, circular edge or straight edge.</summary>
    public EntityRef? Axis { get; init; }
    /// <summary>Instances, the seed included.</summary>
    public int Count { get; init; }
    /// <summary>With equal spacing: the angle the instances span (360 = full circle); else the angle between instances.</summary>
    public double TotalAngleDeg { get; init; } = 360;
    public bool EqualSpacing { get; init; } = true;
    /// <summary>Turn the other way from SOLIDWORKS' own sense (its flip); the instances must then land, no retry.</summary>
    public bool Reverse { get; init; }
    public string? Name { get; init; }
    public bool KeepOnFailure { get; init; }
}

/// <summary>feature_mirror options.</summary>
public sealed record MirrorRequest
{
    public string? Doc { get; init; }
    public IReadOnlyList<string>? Features { get; init; }
    /// <summary>Solid bodies to mirror instead of features, by id ("B2") or name (body_list).</summary>
    public IReadOnlyList<string>? Bodies { get; init; }
    /// <summary>Bodies only: merge each copy with the bodies it touches.</summary>
    public bool Merge { get; init; }
    /// <summary>Reference plane or planar face.</summary>
    public EntityRef? Plane { get; init; }
    public string? Name { get; init; }
    public bool KeepOnFailure { get; init; }
}

// ====================================================================== service

/// <summary>
/// Part features beyond extrude and fillet: revolve, chamfer, shell, Hole Wizard holes, linear and circular patterns and
/// mirror. Every call is verified — Tier A by <see cref="FeatureVerifier"/> (new feature of the right type, no rebuild
/// error, faces, volume rule) and Tier B by the intent checks in this file (coaxial revolve faces, chamfer legs, shell
/// walls, hole cylinders, instance positions) — and rolled back on failure.
/// </summary>
public sealed partial class PartFeatureService(SwSession session)
{
    private const double PosTol = 2e-6;      // m: positions and plane offsets read back from SOLIDWORKS geometry
    private const double RadiusTol = 1e-6;   // m: radii and chamfer legs
    private const double HoleAxisTol = 1e-5; // m: a hole axis through the requested center
    private const int RevolveAxisMark = 16;  // best guess; the verified path (the sketch's only centerline) selects no axis
    private const int MaxSignatureFaces = 600;

    private static readonly FeatureSpec RevolveSpec = new("feature_revolve", ["Revolution", "RevolutionThin", "ICE"], VolumeRule.Increase);
    private static readonly FeatureSpec RevolveCutSpec = new("feature_revolve", ["RevCut", "RevCutThin", "ICE"], VolumeRule.Decrease);
    private static readonly FeatureSpec ChamferSpec = new("feature_chamfer", ["Chamfer"], VolumeRule.Change);
    private static readonly FeatureSpec ShellSpec = new("feature_shell", ["Shell"], VolumeRule.Change);
    private static readonly FeatureSpec HoleSpec = new("feature_hole", ["HoleWzd"], VolumeRule.Decrease);
    // S329: no faces of its own required: copies that join the seed's faces leave them all to it, and still change the volume.
    private static readonly FeatureSpec LinearSpec = new("feature_pattern_linear", ["LPattern"], VolumeRule.Change, RequireFaces: false);
    private static readonly FeatureSpec CircularSpec = new("feature_pattern_circular", ["CirPattern"], VolumeRule.Change);
    private static readonly FeatureSpec MirrorSpec = new("feature_mirror", ["MirrorPattern"], VolumeRule.Change);

    /// <summary>SWMCP_EXPERIMENTAL=1 enables API paths that are not verified yet (the Hole Wizard tapped hole).</summary>
    internal static bool Experimental =>
        Environment.GetEnvironmentVariable("SWMCP_EXPERIMENTAL") is { } v &&
        (v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase) || v.Equals("on", StringComparison.OrdinalIgnoreCase));

    // ================================================================== revolve

    public Task<FeatureResult> RevolveAsync(RevolveRequest q, CancellationToken ct = default) =>
        session.RunAsync("feature_revolve", ctx =>
        {
            var d = (IModelDoc2)ctx.Part();
            if (!double.IsFinite(q.AngleDeg) || q.AngleDeg <= 0 || q.AngleDeg > 360)
                throw SwException.InvalidArgument($"angleDeg must be greater than 0 and at most 360 (got {q.AngleDeg}).");
            if (q.Angle2Deg is double a2 && (!double.IsFinite(a2) || a2 <= 0 || q.AngleDeg + a2 > 360 + 1e-9))
                throw SwException.InvalidArgument($"angle2Deg must be greater than 0, and angleDeg + angle2Deg at most 360 (got {q.AngleDeg} + {a2}).",
                    "Leave angle2Deg out for one direction.");
            double rad1 = Units.Rad(q.AngleDeg), rad2 = q.Angle2Deg is double x ? Units.Rad(x) : 0;
            double total = rad1 + rad2;

            var (sketchFeat, sketch) = ProfileSketch(ctx, d, q.Sketch);
            var contours = SketchService.Contours(sketch);
            if (contours.ProfileContours == 0)
                throw SwException.InvalidArgument($"Sketch '{sketchFeat.Name}' has no closed contour ({contours.Status}{(contours.Problem is null ? "" : ", " + contours.Problem)}).",
                    "Close the profile (rectangle, circle, closed polyline) before revolving; the axis is a centerline.");

            var s2m = SketchService.SketchToModel(sketch);
            var centerlines = sketch.Segments().Where(IsCenterline).ToList();
            Vec3 ap, au;
            Resolved? axisRef = null;
            bool selectAxis = false;
            string axisLabel;
            if (q.Axis is null)
            {
                if (centerlines.Count != 1)
                    throw SwException.InvalidArgument(centerlines.Count == 0
                            ? $"Sketch '{sketchFeat.Name}' has no centerline to revolve around."
                            : $"Sketch '{sketchFeat.Name}' has {centerlines.Count} centerlines ({string.Join(", ", centerlines.Select(c => c.GetName()))}).",
                        "Pass axis: a centerline {name:'Line3'}, a reference axis {name:'Axis1'} or a straight edge {type:'edge', at:[x,y,z]}, " +
                        "or add one centerline to the sketch.");
                (ap, au) = SketchLine(centerlines[0], s2m);
                axisLabel = $"centerline {centerlines[0].GetName()} of {sketchFeat.Name}";
            }
            else
            {
                var aref = AxisRefFor(d, q.Axis, sketchFeat.Name);
                axisRef = EntityResolver.Resolve(ctx, d, aref, "axis", EntityKind.Axis, EntityKind.Edge, EntityKind.SketchSegment);
                (ap, au) = AxisLine(ctx, d, axisRef, aref.Sketch, "axis", allowCircle: false, allowFace: false);
                // The sketch's only centerline is picked automatically (the verified path); anything else is selected.
                bool onlyCenterline = axisRef.Obj is ISketchSegment seg && centerlines.Count == 1 &&
                                      string.Equals(aref.Sketch, sketchFeat.Name, StringComparison.OrdinalIgnoreCase) &&
                                      string.Equals(seg.GetName(), centerlines[0].GetName(), StringComparison.OrdinalIgnoreCase);
                selectAxis = !onlyCenterline;
                axisLabel = axisRef.Label;
            }
            var sn = s2m.ApplyVector(Vec3.UnitX).Cross(s2m.ApplyVector(Vec3.UnitY)).Normalized();
            if (Math.Abs(au.Dot(sn)) > 1e-6 || Math.Abs((ap - s2m.ApplyPoint(Vec3.Zero)).Dot(sn)) > PosTol)
                throw SwException.InvalidArgument($"The axis ({axisLabel}) does not lie in the plane of sketch '{sketchFeat.Name}'.",
                    "Use a centerline of the sketch, or an axis or edge in the sketch plane.");

            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            var before = Snapshot.Take(d);
            d.ClearSelection2(true);
            if (!sketchFeat.Select2(false, 0))
                throw new SwException(ErrorCodes.FeatureFailed, $"Could not select sketch '{sketchFeat.Name}'.");
            if (selectAxis && !axisRef!.Select(d, true, RevolveAxisMark))
                throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {axisRef.Label} as the axis.");
            int blind = (int)swEndConditions_e.swEndCondBlind;
            object? api = d.FeatureManager.FeatureRevolve2(q.Angle2Deg is null, true, false, q.Cut, false, false, blind, blind,
                rad1, rad2, false, false, 0, 0, 0, 0, 0, q.Merge, true, true);
            d.ClearSelection2(true);

            var o = Verify(ctx, d, before, q.Cut ? RevolveCutSpec : RevolveSpec,
                (main, _, checks) => RevolveIntent(main, ap, au, total, checks), q.KeepOnFailure, api,
                "The profile must be closed and lie on one side of the axis (touching it is fine, crossing it fails), with the axis in the sketch plane.");
            ctx.DocEntry.LastSketch = null; // consumed
            Rename(ctx, o.Main, q.Name);
            return FeatureVerifier.Result(ctx, d, o, sketchFeat.Name, null, axisRef is null ? null : [axisRef.Info("axis")]);
        }, RunOptions.Write(q.Doc), ct);

    /// <summary>
    /// Tier B: every new face is a surface of revolution about the axis (planes perpendicular to it, cylinders, cones,
    /// tori and spheres centered on it); a partial revolve has end caps through the axis, the requested angle apart.
    /// </summary>
    private static IEnumerable<string> RevolveIntent(IFeature main, Vec3 ap, Vec3 au, double totalRad, List<string> checks)
    {
        var caps = new List<Vec3>();
        var bad = new List<string>();
        int coaxial = 0, other = 0;
        foreach (var f in FeatureFaces(main))
        {
            var g = Topology.Describe(f);
            switch (g.Surface)
            {
                case "plane" when g.Normal is Vec3 n:
                {
                    double c = Math.Abs(n.Dot(au));
                    if (c > 1 - 1e-9) { coaxial++; break; }
                    var p = PointOn(f);
                    if (c < 1e-6 && p is Vec3 pp && Math.Abs(n.Dot(pp - ap)) < PosTol)
                    {
                        var v = Radial(Topology.InteriorPoint(f) - ap, au);
                        if (v.Length > PosTol) caps.Add(v.Normalized());
                        break;
                    }
                    bad.Add($"plane with normal [{Dir(n)}]");
                    break;
                }
                case "cylinder" or "cone" or "torus" when g.Axis is Vec3 a && g.AxisOrigin is Vec3 o:
                    if (a.IsParallelTo(au, 1e-6) && Radial(o - ap, au).Length < PosTol) coaxial++;
                    else bad.Add($"{g.Surface} r {Units.Mm(g.Radius ?? 0)} mm about [{Dir(a)}] through [{Pt(o)}]");
                    break;
                case "sphere" when g.AxisOrigin is Vec3 sc:
                    if (Radial(sc - ap, au).Length < PosTol) coaxial++;
                    else bad.Add($"sphere centered at [{Pt(sc)}]");
                    break;
                default:
                    other++;
                    break;
            }
        }
        if (bad.Count > 0)
        {
            yield return $"{bad.Count} new face(s) are not coaxial with the axis through [{Pt(ap)}] along [{Dir(au)}]: {string.Join("; ", bad.Take(4))}";
            yield break;
        }
        checks.Add($"{coaxial} face(s) coaxial with the axis [{Dir(au)}]" + (other > 0 ? $" ({other} freeform not checked)" : ""));
        bool full = totalRad >= 2 * Math.PI - 1e-9;
        if (full)
        {
            if (caps.Count > 0) yield return $"a 360° revolve should have no end caps, but {caps.Count} planar face(s) contain the axis";
            yield break;
        }
        var dirs = Cluster(caps);
        if (dirs.Count == 2)
        {
            double got = Math.Acos(Math.Clamp(dirs[0].Dot(dirs[1]), -1, 1));
            double want = Math.Min(totalRad, 2 * Math.PI - totalRad);
            if (Math.Abs(got - want) < 1e-5) checks.Add($"end caps {Units.Deg(totalRad)}° apart");
            else yield return $"the end caps are {Units.Deg(got)}° apart, expected {Units.Deg(want)}°";
        }
        else
        {
            checks.Add($"end-cap angle not checked ({dirs.Count} cap direction(s) found; caps merged with other faces?)");
        }
    }

    // ================================================================== chamfer

    public Task<FeatureResult> ChamferAsync(ChamferRequest q, CancellationToken ct = default) =>
        session.RunAsync("feature_chamfer", ctx =>
        {
            var d = (IModelDoc2)ctx.Part();
            string type = Norm(q.Type) switch
            {
                null or "equal" or "equal_distance" => "equal",
                "distance_distance" or "two_distances" or "distances" => "distance_distance",
                "angle_distance" or "distance_angle" => "angle_distance",
                _ => throw SwException.InvalidArgument($"Unknown chamfer type '{q.Type}'.", "Use equal, distance_distance or angle_distance."),
            };
            double d1 = Units.PositiveM(q.DistanceMm, "distanceMm");
            double d2 = d1;
            if (type == "distance_distance")
            {
                if (q.Distance2Mm is not double dd)
                    throw SwException.InvalidArgument("type 'distance_distance' needs distance2Mm (the distance along the other face).");
                d2 = Units.PositiveM(dd, "distance2Mm");
            }
            else if (q.Distance2Mm is not null)
                throw SwException.InvalidArgument($"distance2Mm only applies to type 'distance_distance' (got type '{type}').");
            double ang = Units.Rad(45);
            if (type == "angle_distance")
            {
                if (!double.IsFinite(q.AngleDeg) || q.AngleDeg <= 0 || q.AngleDeg >= 90)
                    throw SwException.InvalidArgument($"angleDeg must be between 0 and 90 (got {q.AngleDeg}).");
                ang = Units.Rad(q.AngleDeg);
            }
            if (q.Edges is null || q.Edges.Count == 0)
                throw SwException.InvalidArgument("Pass 'edges' to chamfer.", "E.g. edges: [{at:[0,20,30]}] or [{where:{curve:'line', parallelTo:'x'}, expect:4}].");
            if (q.Flip && q.FlipEdges is { Count: > 0 })
                throw SwException.InvalidArgument("Pass flip (every edge) or flipEdges (those edges), not both.");
            NoOpenSketch(d);

            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            int options = (int)swFeatureChamferOption_e.swFeatureChamferTangentPropagation |
                          (q.Flip ? (int)swFeatureChamferOption_e.swFeatureChamferFlipDirection : 0);

            List<ResolvedInfo>? resolved = null;
            FeatureOutcome Attempt(int apiType, double w, double other)
            {
                var perRef = ResolvePerRef(ctx, d, q.Edges);
                var edges = perRef.SelectMany(x => x).ToList();
                resolved = edges.Select(e => e.Info("edges")).ToList();
                var flip = IndexSet(q.FlipEdges, q.Edges.Count, "flipEdges");
                var legs = perRef.SelectMany((rs, i) => rs.Select(e => ChamferEdgeOf((IEdge)e.Obj, e.Label, flip.Contains(i)))).ToList(); // before the edges go
                var before = Snapshot.Take(d);
                d.ClearSelection2(true);
                foreach (var e in edges)
                    if (!e.Select(d, true, 0))
                        throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {e.Label}.");
                object? api = d.FeatureManager.InsertFeatureChamfer(options, apiType, w, ang, other, 0, 0, 0);
                d.ClearSelection2(true);
                // The API's flip is one switch for every edge; a flip per edge goes through the feature's definition.
                IFeature? made = null, own = null;
                if (flip.Count > 0 && (made = NewChamfer(d, before, api)) is not null)
                {
                    try { own = HoldFlips(ctx, d, made, legs, type, d1, d2, ang, null, null, null, toEnd: true); }
                    catch (SwException ex) { throw new SwException(ex.Code, ex.Message + " " + FeatureVerifier.Rollback(ctx, d, before), ex.Hint, ex); }
                }
                return Verify(ctx, d, before, ChamferSpec,
                    (main, _, checks) => ChamferIntent(ctx, d, own is null ? [main] : [made!, own], legs, type, d1, d2, ang, checks),
                    q.KeepOnFailure, api, ChamferHint);
            }

            FeatureOutcome o;
            switch (type)
            {
                case "equal" when EqualChamferBroken(session.Revision):
                    // VERIFIED live on SOLIDWORKS 2023 SP3 (S44): the equal-distance type makes a chamfer with no faces on
                    // every edge tried (convex and concave, straight and circular); distance-distance with equal legs is
                    // the same geometry, so it is used straight away and nothing is warned.
                    o = Attempt((int)swChamferType_e.swChamferDistanceDistance, d1, d1);
                    break;
                case "equal":
                    try
                    {
                        o = Attempt((int)swChamferType_e.swChamferEqualDistance, d1, d1);
                    }
                    catch (SwException ex) when (!q.KeepOnFailure && ex.Code is ErrorCodes.FeatureFailed or ErrorCodes.VerifyFailed or ErrorCodes.RebuildError)
                    {
                        // The equal-distance type is unverified; distance-distance with equal legs is the same geometry.
                        ctx.Warn($"The equal-distance chamfer type failed ({Clip(ex.Message, 200)}); used distance-distance {Units.Mm(d1)} x {Units.Mm(d1)} mm instead.");
                        o = Attempt((int)swChamferType_e.swChamferDistanceDistance, d1, d1);
                    }
                    break;
                case "distance_distance":
                    o = Attempt((int)swChamferType_e.swChamferDistanceDistance, d1, d2);
                    break;
                default:
                    o = Attempt((int)swChamferType_e.swChamferAngleDistance, d1, 0);
                    break;
            }
            Rename(ctx, o.Main, q.Name);
            // S64 (i): the legs of an equal chamfer are two dimensions, named after the rename, which the result's checks say are separate.
            if (type == "equal" && FeatureVerifier.Dimensions(o.Main).Where(x => x.Unit == "mm").Select(x => x.Name).ToList() is [var l1, var l2])
                o = o with { Checks = [.. o.Checks, $"legs {l1} and {l2} are separate dimensions: drive both to keep them equal (an equation on one leaves the other as it is)"] };
            return FeatureVerifier.Result(ctx, d, o, resolved: resolved, alsoFaces: true);
        }, RunOptions.Write(q.Doc), ct);

    private const string ChamferHint ="A distance larger than the adjacent faces fails; use smaller distances or fewer edges.";

    /// <summary>
    /// feature_chamfer with <c>edit</c>: changes an existing chamfer's edges, distances or angle, and which edges are flipped, through its
    /// definition; edges given their own distances leave it for a new chamfer right after it (one chamfer feature holds one
    /// set of distances in the 2023 API). Verified as feature_chamfer is, and put back as it was on a failure.
    /// </summary>
    public Task<FeatureResult> ChamferEditAsync(ChamferEditRequest q, CancellationToken ct = default) =>
        session.RunAsync("feature_chamfer", ctx =>
        {
            var d = (IModelDoc2)ctx.Part();
            if (string.IsNullOrWhiteSpace(q.Feature)) throw SwException.InvalidArgument("'feature' is required: the chamfer's name.");
            NoOpenSketch(d);
            var f = EntityResolver.FeatureByName(d, q.Feature.Trim())
                    ?? throw new SwException(ErrorCodes.EntityNotFound, $"No feature named '{q.Feature}'.", "feature_list shows the chamfers.");
            if (f.GetTypeName2() != "Chamfer")
                throw SwException.InvalidArgument($"'{f.Name}' is a {f.GetTypeName2()}, not a chamfer.");
            var data = (object?)f.GetDefinition() as IChamferFeatureData2
                       ?? throw new SwException(ErrorCodes.Internal, $"'{f.Name}' has no chamfer definition.");
            int apiType = data.Type;
            string type = apiType switch
            {
                (int)swChamferType_e.swChamferAngleDistance => "angle_distance",
                (int)swChamferType_e.swChamferDistanceDistance => "distance_distance",
                (int)swChamferType_e.swChamferEqualDistance => "equal",
                _ => throw new SwException(ErrorCodes.NotSupported, $"'{f.Name}' is a vertex chamfer; only edge chamfers are edited here."),
            };
            double oldD1 = data.GetEdgeChamferDistance(0);
            double oldD2 = type == "distance_distance" ? data.GetEdgeChamferDistance(1) : oldD1;
            double oldAng = type == "angle_distance" ? data.EdgeChamferAngle : Units.Rad(45);
            bool equalLegs = Math.Abs(oldD1 - oldD2) < 1e-12;

            double d1 = q.DistanceMm is double a ? Units.PositiveM(a, "distanceMm") : oldD1;
            if (type != "distance_distance" && q.Distance2Mm is not null)
                throw SwException.InvalidArgument($"distance2Mm only applies to a distance_distance chamfer; '{f.Name}' is {type}.");
            double d2 = type != "distance_distance" ? d1
                : q.Distance2Mm is double b ? Units.PositiveM(b, "distance2Mm") : q.DistanceMm is not null && equalLegs ? d1 : oldD2;
            if (type != "angle_distance" && q.AngleDeg is not null)
                throw SwException.InvalidArgument($"angleDeg only applies to an angle_distance chamfer; '{f.Name}' is {type}.");
            double ang = oldAng;
            if (q.AngleDeg is double deg)
            {
                if (!double.IsFinite(deg) || deg <= 0 || deg >= 90) throw SwException.InvalidArgument($"angleDeg must be between 0 and 90 (got {deg}).");
                ang = Units.Rad(deg);
            }
            if (q.Edges is { Count: 0 }) throw SwException.InvalidArgument("'edges' must name at least one edge (leave it out to keep the chamfer's edges).");
            int n = q.Edges?.Count ?? 0;
            foreach (var (arr, arg) in new[] { (q.DistancesMm, "distancesMm"), (q.Distances2Mm, "distances2Mm") })
                if (arr is not null && arr.Count != n)
                    throw SwException.InvalidArgument($"'{arg}' needs one value per entry of 'edges' ({n}), got {arr.Count}.");
            if (q.FlipEdges is not null && q.Edges is null)
                throw SwException.InvalidArgument("'flipEdges' indexes 'edges': pass the chamfer's edges in 'edges' as well.");
            if (type != "distance_distance" && q.Distances2Mm is not null)
                throw SwException.InvalidArgument($"distances2Mm only applies to a distance_distance chamfer; '{f.Name}' is {type}.");
            if (type == "distance_distance" && q.DistancesMm is not null && q.Distances2Mm is null && !(equalLegs && q.Distance2Mm is null))
                throw SwException.InvalidArgument($"'{f.Name}' has two distances: pass distances2Mm with distancesMm.");
            var flipIdx = IndexSet(q.FlipEdges, n, "flipEdges");

            // The chamfer's edges, and the request's, read in the model as it was before the chamfer (AccessSelections).
            List<ChamferEdge> oldSet;
            List<(ChamferEdge Edge, double D1, double D2)>? newEdges = null;
            if (!data.AccessSelections((ModelDoc2)d, null))
                throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS refused to open '{f.Name}' for editing (AccessSelections).");
            try
            {
                oldSet = ComArgs.Objects<IEdge>((object?)data.Edges)
                    .Select(e => ChamferEdgeOf(e, $"edge at [{Pt(Topology.Describe(e).Mid)}]", data.GetIsFlipped(e))).ToList();
                if (q.Edges is not null)
                    newEdges = ResolvePerRef(ctx, d, q.Edges).SelectMany((rs, i) => rs.Select(r =>
                    {
                        double e1 = q.DistancesMm is { } ds ? Units.PositiveM(ds[i], $"distancesMm[{i}]") : d1;
                        double e2 = type != "distance_distance" ? e1 : q.Distances2Mm is { } ds2 ? Units.PositiveM(ds2[i], $"distances2Mm[{i}]")
                            : q.DistancesMm is not null ? e1 : d2;
                        var e = ChamferEdgeOf((IEdge)r.Obj, r.Label, false);
                        bool flip = q.FlipEdges is not null ? flipIdx.Contains(i) : oldSet.FirstOrDefault(o => SameEdge(o, e))?.Flip ?? false;
                        return (e with { Flip = flip }, e1, e2);
                    })).ToList();
            }
            finally
            {
                data.ReleaseSelectionAccess();
            }

            // The new edge set; an edge at distances other than the chamfer's leaves it for a chamfer of its own.
            var all = newEdges ?? oldSet.Select(e => (e, d1, d2)).ToList();
            bool Own((ChamferEdge Edge, double D1, double D2) x) => Math.Abs(x.D1 - d1) > 1e-12 || Math.Abs(x.D2 - d2) > 1e-12;
            var groups = all.Where(Own).GroupBy(x => (Math.Round(x.D1, 12), Math.Round(x.D2, 12)))
                .Select(g => (D1: g.Key.Item1, D2: g.Key.Item2, Edges: g.Select(x => x.Edge).ToList())).ToList();
            var set = all.Where(x => !Own(x)).Select(x => x.Edge).ToList();
            if (set.Count == 0)
                throw SwException.InvalidArgument($"'{f.Name}' would keep no edges at its own distances.",
                    "Keep one edge at the chamfer's distances (or change them with distanceMm), or delete it with feature_delete.");

            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            var before = Snapshot.Take(d);
            double? D2Of(double v) => type == "distance_distance" || type == "equal" ? v : null;
            double? AngOf(double v) => type == "angle_distance" ? v : null;
            string Revert()
            {
                string rb = FeatureVerifier.Rollback(ctx, d, before);
                try
                {
                    ApplyChamfer(d, f, oldSet, oldD1, D2Of(oldD2), AngOf(oldAng));
                    return rb + $" '{f.Name}' was put back as it was.";
                }
                catch (SwException ex)
                {
                    return rb + $" '{f.Name}' could not be put back ({ex.Message}); doc_undo may.";
                }
            }

            IFeature? own;
            try { own = HoldFlips(ctx, d, f, set, type, d1, d2, ang, d1, D2Of(d2), AngOf(ang), toEnd: true); }
            catch (SwException ex)
            {
                throw new SwException(ex.Code, $"{ex.Message} {Revert()}", ex.Hint ?? ChamferHint, ex);
            }
            int err = f.GetErrorCode2(out bool isWarning);
            if (err != 0 && !isWarning)
                throw new SwException(ErrorCodes.RebuildError, $"feature_chamfer (edit): '{f.Name}' has rebuild error {err} ({FeatureVerifier.ErrorName(err)}). {Revert()}", ChamferHint);
            if (f.GetFaceCount() == 0)
                throw new SwException(ErrorCodes.VerifyFailed, $"feature_chamfer (edit): '{f.Name}' has no faces after the change. {Revert()}", ChamferHint);
            var checks = new List<string> { "rebuilt without errors" };
            var problems = ChamferIntent(ctx, d, own is null ? [f] : [f, own], set, type, d1, d2, ang, checks).ToList();
            if (problems.Count > 0)
                throw new SwException(ErrorCodes.VerifyFailed,
                    $"feature_chamfer (edit): '{f.Name}' doesn't match the request: {string.Join("; ", problems)}. {Revert()}", ChamferHint);

            var created = own is null ? new List<IFeature>() : [own];
            if (groups.Count > 0)
            {
                // Right after the chamfer, before any later feature: the rollback bar goes there for the new chamfers.
                d.FeatureManager.EditRollback((int)swMoveRollbackBarTo_e.swMoveRollbackBarToAfterFeature, f.Name);
                try
                {
                    int makeType = apiType == (int)swChamferType_e.swChamferEqualDistance ? (int)swChamferType_e.swChamferDistanceDistance : apiType;
                    foreach (var g in groups)
                    {
                        var gBefore = Snapshot.Take(d);
                        d.ClearSelection2(true);
                        foreach (var e in g.Edges)
                            if (EdgeAt(d, e) is not IEntity live || !live.Select4(true, d.Sel().CreateSelectData()))
                                throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {e.Label} for its own chamfer.");
                        object? api = d.FeatureManager.InsertFeatureChamfer((int)swFeatureChamferOption_e.swFeatureChamferTangentPropagation,
                            makeType, g.D1, ang, makeType == (int)swChamferType_e.swChamferAngleDistance ? 0 : g.D2, 0, 0, 0);
                        d.ClearSelection2(true);
                        IFeature? gOwn = null, made = null;
                        if (g.Edges.Any(e => e.Flip) && (made = NewChamfer(d, gBefore, api)) is not null)
                            gOwn = HoldFlips(ctx, d, made, g.Edges, type, g.D1, g.D2, ang, null, null, null, toEnd: false);
                        var o = Verify(ctx, d, gBefore, ChamferSpec,
                            (main, _, c) => ChamferIntent(ctx, d, gOwn is null ? [main] : [made!, gOwn], g.Edges, type, g.D1, g.D2, ang, c),
                            false, api, ChamferHint);
                        created.Add(o.Main);
                        if (gOwn is not null) created.Add(gOwn);
                        checks.Add($"{o.Main.Name}: {g.Edges.Count} edge(s) at {Units.Mm(g.D1)}" + (type == "distance_distance" ? $"/{Units.Mm(g.D2)}" : "") + " mm");
                        checks.AddRange(o.Checks.Where(c => c != "volume"));
                    }
                }
                catch (SwException ex)
                {
                    d.FeatureManager.EditRollback((int)swMoveRollbackBarTo_e.swMoveRollbackBarToEnd, "");
                    throw new SwException(ex.Code, $"{ex.Message} {Revert()}", ex.Hint, ex);
                }
                d.FeatureManager.EditRollback((int)swMoveRollbackBarTo_e.swMoveRollbackBarToEnd, "");
            }
            var outcome = new FeatureOutcome(f, created, before, Snapshot.Take(d), checks);
            return FeatureVerifier.Result(ctx, d, outcome, alsoFaces: true);
        }, RunOptions.Write(q.Doc), ct);

    /// <summary>SOLIDWORKS 2023 (revision 31), where the equal-distance chamfer type makes no geometry (S44); other versions untried.</summary>
    internal static bool EqualChamferBroken(string? revision) =>
        int.TryParse((revision ?? "").Split('.')[0], out int major) && major == 31;

    /// <summary>
    /// An edge to chamfer as it was before the chamfer: a line (P a point on it, U its direction) or a circle (P its centre,
    /// U its axis, R its radius); <see cref="Mid"/> finds it again, <see cref="Wedge"/> is the angle between its faces
    /// (NaN when not read), <see cref="Flip"/> whether its distances go on the other faces, <see cref="Faces"/> its two
    /// faces as they were (a leg may take one whole).
    /// </summary>
    private sealed record ChamferEdge(string Label, string Curve, Vec3 P, Vec3 U, double R, Vec3 Mid, double Wedge, bool Flip,
        IReadOnlyList<SideFace> Faces);

    /// <summary>A face beside an edge before the chamfer: its geometry, its <see cref="SideKey"/> and its description.</summary>
    private sealed record SideFace(FaceGeom G, string Key, string What);

    private static ChamferEdge ChamferEdgeOf(IEdge e, string label, bool flip)
    {
        var g = Topology.Describe(e);
        double wedge = WedgeAt(e, g.Mid);
        var faces = e.AdjacentFaces().Select(f => { var fg = Topology.Describe(f); return new SideFace(fg, SideKey(f), What(fg)); }).ToList();
        return g switch
        {
            { Curve: "line", Direction: { } u } => new ChamferEdge(label, "line", g.Start, u, 0, g.Mid, wedge, flip, faces),
            { Curve: "circle", Center: { } c, Axis: { } ax, Radius: { } r } => new ChamferEdge(label, "circle", c, ax, r, g.Mid, wedge, flip, faces),
            _ => new ChamferEdge(label, g.Curve, g.Mid, Vec3.Zero, 0, g.Mid, double.NaN, flip, faces),
        };
    }

    /// <summary>The angle between an edge's two faces at a point on it (π minus the angle between their outward normals).</summary>
    private static double WedgeAt(IEdge e, Vec3 p)
    {
        var faces = e.AdjacentFaces();
        if (faces.Count != 2) return double.NaN;
        var n1 = Topology.OutwardNormal(faces[0], Topology.Describe(faces[0]), p);
        var n2 = Topology.OutwardNormal(faces[1], Topology.Describe(faces[1]), p);
        if (n1.Length < 0.5 || n2.Length < 0.5) return double.NaN;
        return Math.PI - Math.Acos(Math.Clamp(n1.Dot(n2), -1, 1));
    }

    private static bool SameEdge(ChamferEdge a, ChamferEdge b) => a.Curve == b.Curve && a.Mid.DistanceTo(b.Mid) < 1e-7;

    /// <summary>Each edge reference resolved on its own (a query may give several edges), so indexes into it stay meaningful.</summary>
    private static List<List<Resolved>> ResolvePerRef(SwContext ctx, IModelDoc2 d, IReadOnlyList<EntityRef> refs)
    {
        var res = refs.Select((r, i) => EntityResolver.ResolveAll(ctx, d, [r], $"edges[{i}]", EntityKind.Edge)).ToList();
        var seen = new HashSet<string>();
        for (int i = 0; i < res.Count; i++)
            res[i] = res[i].Where(x => seen.Add(x.Id ?? x.Label)).ToList(); // the same edge from two references counts once
        return res;
    }

    /// <summary>A set of 0-based indexes into a list of <paramref name="count"/> entries.</summary>
    private static HashSet<int> IndexSet(IReadOnlyList<int>? idx, int count, string arg)
    {
        var set = new HashSet<int>();
        foreach (int i in idx ?? [])
        {
            if (i < 0 || i >= count) throw SwException.InvalidArgument($"'{arg}' holds {i}, but 'edges' has entries 0 to {count - 1}.");
            set.Add(i);
        }
        return set;
    }

    /// <summary>The chamfer the last insert made: the API's return, else the new Chamfer feature in the tree.</summary>
    private static IFeature? NewChamfer(IModelDoc2 d, Snapshot before, object? api) =>
        api as IFeature ?? Snapshot.Take(d).Features.Where(kv => !before.Features.ContainsKey(kv.Key)).Select(kv => kv.Value)
            .FirstOrDefault(f => f.GetTypeName2() == "Chamfer");

    /// <summary>The edge of the part at <paramref name="e"/>'s mid-point with its curve type, in the model as it stands now.</summary>
    private static IEdge? EdgeAt(IModelDoc2 d, ChamferEdge e)
    {
        IEdge? best = null;
        double bestD = 1e-6;
        foreach (var b in ((IPartDoc)d).AllBodies())
            foreach (var x in b.Edges())
            {
                if (Topology.CurveKind(x.Curve()) != e.Curve) continue;
                double dist = Topology.DistanceToEdge(x, e.Mid);
                if (dist < bestD) { bestD = dist; best = x; }
            }
        return best;
    }

    /// <summary>
    /// Sets a chamfer's edges (found again by their mid-points in the model before it), each edge's flip, and the
    /// distances or angle given, through its definition. Throws FEATURE_FAILED when SOLIDWORKS refuses.
    /// </summary>
    private static void ApplyChamfer(IModelDoc2 d, IFeature f, IReadOnlyList<ChamferEdge> edges, double? d1, double? d2, double? ang)
    {
        var data = (object?)f.GetDefinition() as IChamferFeatureData2
                   ?? throw new SwException(ErrorCodes.Internal, $"'{f.Name}' has no chamfer definition.");
        if (!data.AccessSelections((ModelDoc2)d, null))
            throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS refused to open '{f.Name}' for editing (AccessSelections).");
        bool done = false;
        try
        {
            var live = edges.Select(e => EdgeAt(d, e) ?? throw new SwException(ErrorCodes.EntityNotFound,
                $"{e.Label} was not found in the model before '{f.Name}'.", "List the edges again (edge_list) and pass current ones.")).ToList();
            var current = ComArgs.Objects<IEdge>((object?)data.Edges);
            bool sameSet = current.Count == live.Count &&
                           edges.All(e => current.Any(c => Topology.CurveKind(c.Curve()) == e.Curve && Topology.DistanceToEdge(c, e.Mid) < 1e-7));
            if (!sameSet) data.Edges = ComArgs.DispatchArray(live);
            for (int i = 0; i < live.Count; i++) data.SetIsFlipped(live[i], edges[i].Flip);
            if (d1 is double a) data.SetEdgeChamferDistance(0, a);
            if (d2 is double b) data.SetEdgeChamferDistance(1, b);
            if (ang is double t) data.EdgeChamferAngle = t;
            done = f.ModifyDefinition(data, d, null);
        }
        finally
        {
            if (!done) data.ReleaseSelectionAccess();
        }
        if (!done) throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS refused the change to '{f.Name}' (ModifyDefinition).", ChamferHint);
    }

    /// <summary>The chamfer's legs (distances from the original edge along its two faces), sorted, for each accepted reading.</summary>
    internal static List<double[]> ExpectedLegs(string type, double d1, double d2, double angleRad, double wedgeRad)
    {
        var list = new List<double[]>();
        switch (type)
        {
            case "equal":
                list.Add([d1, d1]);
                break;
            case "distance_distance":
                list.Add([Math.Min(d1, d2), Math.Max(d1, d2)]);
                break;
            default:
            {
                // Triangle with the wedge angle at the original edge, leg d1 on one face and the angle at that leg's end
                // (or at the other end: both readings are accepted, and flip swaps the faces).
                double third = Math.PI - wedgeRad - angleRad;
                if (third <= 1e-6 || wedgeRad <= 1e-6) break;
                foreach (double b in new[] { d1 * Math.Sin(angleRad) / Math.Sin(third), d1 * Math.Sin(third) / Math.Sin(angleRad) })
                    list.Add([Math.Min(d1, b), Math.Max(d1, b)]);
                break;
            }
        }
        return list;
    }

    /// <summary>
    /// Where a chamfer face's two boundary curves along <paramref name="e"/> lie, as offsets from the original edge: for a
    /// line, the vector at right angles to it (3D); for a circle, the change in radius and the shift along the axis (2D,
    /// z = 0), the cross-section the cone is swept from. Each with the boundary edge it was read from.
    /// </summary>
    private static List<(Vec3 V, IEdge Edge)> LegOffsets(IFace2 face, ChamferEdge e)
    {
        var res = new List<(Vec3 V, IEdge Edge)>();
        foreach (var be in face.Edges())
        {
            var g = Topology.Describe(be);
            Vec3 v;
            if (e.Curve == "line")
            {
                if (g.Curve != "line" || g.Direction is not Vec3 dir || !dir.IsParallelTo(e.U, 1e-6)) continue;
                v = Radial(g.Start - e.P, e.U);
            }
            else
            {
                if (g.Curve != "circle" || g.Axis is not Vec3 ax || g.Center is not Vec3 c || g.Radius is not double r ||
                    !ax.IsParallelTo(e.U, 1e-6) || Radial(c - e.P, e.U).Length > PosTol) continue;
                v = new Vec3(r - e.R, (c - e.P).Dot(e.U), 0);
            }
            if (!res.Any(x => x.V.DistanceTo(v) < 1e-7)) res.Add((v, be));
        }
        return res;
    }

    /// <summary>"F12 (plane [0, 1, 0])" / "F13 (cylinder r 10)": a face beside a chamfer, with a current id.</summary>
    private static string FaceLabel(SwContext ctx, IModelDoc2 d, IFace2 f)
    {
        var g = Topology.Describe(f);
        string id = ctx.Entities.IdFor(d, f, 'F', "face", g.Surface, Topology.InteriorPoint(f));
        return $"{id} ({What(g)})";
    }

    private static string What(FaceGeom g) => g switch
    {
        { Surface: "plane", Normal: { } n } => $"plane [{Dir(n)}]",
        { Radius: { } r } => $"{g.Surface} r {Units.Mm(r)}",
        _ => g.Surface,
    };

    /// <summary>
    /// Whether leg <paramref name="v"/> (a <see cref="LegOffsets"/> offset) runs along a face of geometry <paramref name="g"/>:
    /// a plane holding it beside a line; beside a circle, a plane square to its axis (a radial leg) or a cylinder on it (an
    /// axial leg). Null where not decided (other faces).
    /// </summary>
    private static bool? Holds(FaceGeom g, ChamferEdge e, Vec3 v)
    {
        if (v.Length < 1e-9) return null;
        var u = v / v.Length;
        if (e.Curve == "line")
            return g is { Surface: "plane", Normal: { } n } ? Math.Abs(n.Dot(u)) < 1e-4 : null;
        if (e.Curve != "circle") return null;
        if (g is { Surface: "plane", Normal: { } pn } && pn.IsParallelTo(e.U, 1e-6)) return Math.Abs(u.Y) < 1e-4;
        if (g is { Surface: "cylinder", Axis: { } ax } && ax.IsParallelTo(e.U, 1e-6)) return Math.Abs(u.X) < 1e-4;
        return null;
    }

    /// <summary>
    /// The face leg <paramref name="v"/> ran along, as it was before the chamfer, when the face now beside the leg's end
    /// does not hold it: the leg took that face whole, and <paramref name="beside"/> is the face beyond (S64 (k)). Else null.
    /// </summary>
    private static SideFace? TakenWhole(ChamferEdge e, IFace2 beside, Vec3 v) =>
        Holds(Topology.Describe(beside), e, v) == false ? e.Faces.FirstOrDefault(o => Holds(o.G, e, v) == true) : null;

    /// <summary>The side (<see cref="SideKey"/>) of the face leg <paramref name="v"/> ran along: the one taken whole, if so.</summary>
    private static string LegKey(ChamferEdge e, IFace2 beside, Vec3 v) => TakenWhole(e, beside, v)?.Key ?? SideKey(beside);

    /// <summary>The direction of a face, to tell whether two edges took a distance on the same side: a plane's normal, a curved face's type, radius and axis.</summary>
    private static string SideKey(IFace2 f)
    {
        var g = Topology.Describe(f);
        if (g is { Surface: "plane", Normal: { } n }) return $"plane [{Dir(n)}]";
        var ax = g.Axis is Vec3 a ? (a.X + a.Y + a.Z < 0 ? -a : a) : Vec3.Zero;
        return $"{g.Surface} r {Units.Mm(g.Radius ?? 0)} [{Dir(ax)}]";
    }

    /// <summary>
    /// Tier B, per requested edge (a line or a circle): a chamfer face whose two boundary curves along it lie at the requested
    /// legs; then, in the checks, which face beside it took each leg and the angle the chamfer face makes with each (the
    /// cross-section triangle's angles at the legs' ends). Warns when one side took the first distance on one edge and the
    /// second on another, and when a face beside the chamfer is left a sliver.
    /// </summary>
    /// <summary>An edge's chamfer face: its two legs (offsets from the original edge), the face beside each, and which leg took the first distance.</summary>
    private sealed record EdgeRead(IFace2 Face, Vec3[] V, IFace2?[] Beside, int First);

    private static List<double[]> ExpectedLegs(ChamferEdge e, string type, double d1, double d2, double ang) =>
        e.Curve is "line" or "circle" && double.IsFinite(e.Wedge) ? ExpectedLegs(type, d1, d2, ang, e.Wedge) : [];

    /// <summary>The face among <paramref name="faces"/> chamfering <paramref name="e"/> at the expected legs; <paramref name="seen"/> gets the legs of the others tried.</summary>
    private static EdgeRead? ReadEdge(List<IFace2> faces, ChamferEdge e, List<double[]> expect, double d1, double d2, List<string> seen)
    {
        foreach (var face in faces)
        {
            var offsets = LegOffsets(face, e);
            if (offsets.Count != 2) continue;
            var dist = offsets.Select(x => x.V.Length).OrderBy(x => x).ToList();
            if (dist[1] > 10 * Math.Max(d1, d2) + 1e-3) continue; // the chamfer face of another edge
            seen.Add($"{Units.Mm(dist[0])}/{Units.Mm(dist[1])}");
            if (!expect.Any(x => Math.Abs(x[0] - dist[0]) < RadiusTol && Math.Abs(x[1] - dist[1]) < RadiusTol)) continue;
            var v = offsets.Select(x => x.V).ToArray();
            var beside = offsets.Select(x => x.Edge.AdjacentFaces().FirstOrDefault(nb => !SameFace(nb, face))).ToArray();
            return new EdgeRead(face, v, beside, Math.Abs(v[0].Length - d1) <= Math.Abs(v[1].Length - d1) ? 0 : 1);
        }
        return null;
    }

    /// <summary>Per edge, the side (<see cref="SideKey"/>) of the face that took the first distance, then the other's; null where not read or the legs are equal.</summary>
    private static List<(string First, string Second)?> Sides(IEnumerable<IFeature> chamfers, IReadOnlyList<ChamferEdge> edges, string type,
        double d1, double d2, double ang)
    {
        var faces = chamfers.SelectMany(FeatureFaces).ToList();
        return edges.Select(e => ReadEdge(faces, e, ExpectedLegs(e, type, d1, d2, ang), d1, d2, []) is { } r &&
                                 Math.Abs(r.V[0].Length - r.V[1].Length) > RadiusTol && r.Beside[r.First] is { } a && r.Beside[1 - r.First] is { } b
            ? ((string, string)?)(LegKey(e, a, r.V[r.First]), LegKey(e, b, r.V[1 - r.First])) : null).ToList();
    }

    /// <summary>
    /// Sets each edge's flip on chamfer <paramref name="f"/> (and the distances or angle given) and reads each edge's side back
    /// (S51). SOLIDWORKS 2023 keeps one flip for chamfer edges that meet at a corner: setting it on one sets it on the others.
    /// So, when the flips differ, the side each edge is to take is read with none flipped (that face, or the other for a
    /// flipped edge), and an edge left on the wrong side moves to a chamfer of its own right after <paramref name="f"/>,
    /// flipped there until it takes that side. Throws VERIFY_FAILED when an edge can't be brought to it (the caller rolls
    /// back). Returns that chamfer, or null; the rollback bar ends at the end, or right after the last chamfer (<paramref name="toEnd"/> false).
    /// </summary>
    private static IFeature? HoldFlips(SwContext ctx, IModelDoc2 d, IFeature f, IReadOnlyList<ChamferEdge> edges, string type,
        double d1, double d2, double ang, double? setD1, double? setD2, double? setAng, bool toEnd)
    {
        if (edges.All(e => e.Flip == edges[0].Flip))
        {
            ApplyChamfer(d, f, edges, setD1, setD2, setAng);
            return null;
        }
        ApplyChamfer(d, f, edges.Select(e => e with { Flip = false }).ToList(), setD1, setD2, setAng);
        var target = Sides([f], edges, type, d1, d2, ang).Select((s, i) => s is { } x ? (edges[i].Flip ? x.Second : x.First) : null).ToList();
        List<int> Off(IFeature g, IReadOnlyList<ChamferEdge> es, IReadOnlyList<string?> ts) =>
            Sides([g], es, type, d1, d2, ang).Select((s, i) => (s, i)).Where(x => ts[x.i] is { } t && x.s?.First != t).Select(x => x.i).ToList();
        void Settle(IFeature g, IReadOnlyList<ChamferEdge> es, IReadOnlyList<string?> ts)
        {
            ApplyChamfer(d, g, es, null, null, null);
            var off = Off(g, es, ts);
            if (off.Count == 0) return;
            var toggled = es.Select((e, i) => off.Contains(i) ? e with { Flip = !e.Flip } : e).ToList();
            ApplyChamfer(d, g, toggled, null, null, null);
            off = Off(g, toggled, ts);
            if (off.Count > 0)
                throw new SwException(ErrorCodes.VerifyFailed, $"feature_chamfer: {string.Join(", ", off.Select(i => es[i].Label))} took the first " +
                    $"distance on the side not asked for in '{g.Name}', flipped or not.", "Chamfer that edge on its own, with flip if needed.");
        }

        ApplyChamfer(d, f, edges, null, null, null);
        var moved = Off(f, edges, target);
        if (moved.Count == 0) return null;
        var kept = Enumerable.Range(0, edges.Count).Where(i => !moved.Contains(i)).ToList();
        if (kept.Count == 0)
            throw new SwException(ErrorCodes.VerifyFailed, $"feature_chamfer: no edge of '{f.Name}' took the side asked for.", "Chamfer the edges one by one.");
        Settle(f, kept.Select(i => edges[i]).ToList(), kept.Select(i => target[i]).ToList());

        var mine = moved.Select(i => edges[i]).ToList();
        IFeature? own = null;
        d.FeatureManager.EditRollback((int)swMoveRollbackBarTo_e.swMoveRollbackBarToAfterFeature, f.Name);
        try
        {
            var before = Snapshot.Take(d);
            d.ClearSelection2(true);
            foreach (var e in mine)
                if (EdgeAt(d, e) is not IEntity live || !live.Select4(true, d.Sel().CreateSelectData()))
                    throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {e.Label} for a chamfer of its own.");
            int apiType = type == "angle_distance" ? (int)swChamferType_e.swChamferAngleDistance : (int)swChamferType_e.swChamferDistanceDistance;
            object? api = d.FeatureManager.InsertFeatureChamfer((int)swFeatureChamferOption_e.swFeatureChamferTangentPropagation,
                apiType, d1, ang, type == "angle_distance" ? 0 : d2, 0, 0, 0);
            d.ClearSelection2(true);
            own = NewChamfer(d, before, api)
                  ?? throw new SwException(ErrorCodes.FeatureFailed, $"feature_chamfer: SOLIDWORKS made no chamfer for {string.Join(", ", mine.Select(e => e.Label))} on its own.");
            Settle(own, mine, moved.Select(i => target[i]).ToList());
            int err = own.GetErrorCode2(out bool isWarning);
            if ((err != 0 && !isWarning) || own.GetFaceCount() == 0)
                throw new SwException(ErrorCodes.RebuildError, $"feature_chamfer: '{own.Name}' has rebuild error {err} ({FeatureVerifier.ErrorName(err)}).", ChamferHint);
        }
        finally
        {
            if (toEnd) d.FeatureManager.EditRollback((int)swMoveRollbackBarTo_e.swMoveRollbackBarToEnd, "");
            else d.FeatureManager.EditRollback((int)swMoveRollbackBarTo_e.swMoveRollbackBarToAfterFeature, (own ?? f).Name);
        }
        ctx.Warn($"SOLIDWORKS keeps one flip for chamfer edges that meet at a corner: {string.Join(", ", mine.Select(e => e.Label))} moved to " +
                 $"'{own.Name}', a chamfer of its own right after '{f.Name}', to take the side asked for. Edit each chamfer on its own.");
        return own;
    }

    private static IEnumerable<string> ChamferIntent(SwContext ctx, IModelDoc2 d, IReadOnlyList<IFeature> chamfers, IReadOnlyList<ChamferEdge> edges, string type,
        double d1, double d2, double ang, List<string> checks)
    {
        var faces = chamfers.SelectMany(FeatureFaces).ToList();
        int notChecked = 0, ok = 0;
        var sides = new List<(string Edge, string First, string Second, string FirstFace)>();
        var perEdge = new List<string>();
        foreach (var e in edges)
        {
            var expect = ExpectedLegs(e, type, d1, d2, ang);
            if (expect.Count == 0) { notChecked++; continue; }
            var seen = new List<string>();
            if (ReadEdge(faces, e, expect, d1, d2, seen) is not { } h)
            {
                yield return $"no chamfer face with legs {string.Join(" or ", expect.Select(x => $"{Units.Mm(x[0])}/{Units.Mm(x[1])}"))} mm along {e.Label}" +
                             (seen.Count == 0 ? "" : $" (found legs {string.Join(", ", seen.Take(4))} mm)");
                continue;
            }
            ok++;
            var v = h.V;
            var beside = h.Beside;
            int first = h.First, second = 1 - first;
            string Name(int i) => beside[i] is not { } nb ? "a face not read"
                : TakenWhole(e, nb, v[i]) is { } o ? $"a face taken whole ({o.What}; the leg ends on {FaceLabel(ctx, d, nb)})" : FaceLabel(ctx, d, nb);
            double At(int i) // the cross-section triangle's angle at the end of leg i
            {
                var toEdge = -v[i];
                var along = v[1 - i] - v[i];
                return Math.Acos(Math.Clamp(toEdge.Dot(along) / (toEdge.Length * along.Length), -1, 1));
            }
            string n1 = Name(first), n2 = Name(second);
            perEdge.Add($"{e.Label}: {Units.Mm(v[first].Length)} mm along {n1}, {Units.Mm(v[second].Length)} mm along {n2}; " +
                        $"the chamfer face meets the first at {Units.Deg(At(first))}° and the second at {Units.Deg(At(second))}°");
            if (Math.Abs(v[0].Length - v[1].Length) > RadiusTol && beside[first] is { } bf && beside[second] is { } bs)
                sides.Add((e.Label, LegKey(e, bf, v[first]), LegKey(e, bs, v[second]), n1));
        }
        if (ok > 0) checks.Add($"legs measured on {ok} edge(s)");
        checks.AddRange(perEdge);
        if (notChecked > 0) checks.Add($"{notChecked} edge(s) not leg-checked (not a line or a circle, or its faces not read)");

        // One side took the first distance on one edge and the second on another: the swap a mirrored or patterned edge gets.
        var mixed = sides.SelectMany(a => sides.Where(b => b.Edge != a.Edge && b.Second == a.First).Select(b => (a, b))).FirstOrDefault();
        if (mixed.a.Edge is not null)
            ctx.Warn($"The first distance went on {mixed.a.First} for {mixed.a.Edge} but on the other face for {mixed.b.Edge}, which took the " +
                     "second there. If the edges should match, flip one with flipEdges (feature_chamfer, or its edit of an existing chamfer).");

        // A face beside the chamfer left under 0.01 mm²: a distance typed just under that face's width.
        var slivers = new List<IFace2>();
        foreach (var cf in faces)
            foreach (var be in cf.Edges())
                foreach (var nb in be.AdjacentFaces())
                    if (!faces.Any(x => SameFace(x, nb)) && !slivers.Any(x => SameFace(x, nb)) && nb.GetArea() < 1e-8)
                        slivers.Add(nb);
        foreach (var s in slivers)
            ctx.Warn($"{FaceLabel(ctx, d, s)} beside the chamfer is left a sliver of {Units.Mm2(s.GetArea())} mm²: a distance just under " +
                     "that face's width. Use the width itself to take the face away, or a clearly smaller distance.");
    }

    // ================================================================== shell

    public Task<FeatureResult> ShellAsync(ShellRequest q, CancellationToken ct = default) =>
        session.RunAsync("feature_shell", ctx =>
        {
            var d = (IModelDoc2)ctx.Part();
            var part = ctx.Part();
            double t = Units.PositiveM(q.ThicknessMm, "thicknessMm");
            NoOpenSketch(d);
            var remove = q.RemoveFaces is { Count: > 0 } ? EntityResolver.ResolveAll(ctx, d, q.RemoveFaces, "removeFaces", EntityKind.Face) : [];
            var removed = remove.Select(r => (IFace2)r.Obj).ToList();
            var solids = part.Bodies(swBodyType_e.swSolidBody, visibleOnly: false);
            if (solids.Count == 0) throw SwException.InvalidArgument("The part has no solid body to shell.");

            // The planar faces that stay: the shell puts a wall at the thickness behind (inward) or in front of (outward) each.
            var kept = new List<(Vec3 N, double D)>();
            foreach (var b in solids)
                foreach (var f in b.Faces())
                {
                    if (removed.Any(r => SameFace(r, f))) continue;
                    var g = Topology.Describe(f);
                    if (g.Surface != "plane" || g.Normal is not Vec3 n || PointOn(f) is not Vec3 p) continue;
                    kept.Add((n, n.Dot(p)));
                }

            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            var before = Snapshot.Take(d);
            d.ClearSelection2(true);
            foreach (var r in remove)
                if (!r.Select(d, true, 0))
                    throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {r.Label}.");
            d.InsertFeatureShell(t, q.Outward); // void: the new feature is found by the snapshot difference
            d.ClearSelection2(true);
            var o = Verify(ctx, d, before, ShellSpec, (_, _, checks) => ShellIntent(ctx, part, kept, t, q.Outward, checks), q.KeepOnFailure, null,
                "A thickness at or above the thinnest wall or the smallest fillet radius fails; use a thinner wall or remove other faces.");
            Rename(ctx, o.Main, q.Name);
            return FeatureVerifier.Result(ctx, d, o, resolved: remove.Select(r => r.Info("removeFaces")).ToList());
        }, RunOptions.Write(q.Doc), ct);

    /// <summary>Tier B: walls at the thickness from the original planar faces (inside them, or outside for outward).</summary>
    private static IEnumerable<string> ShellIntent(SwContext ctx, IPartDoc part, List<(Vec3 N, double D)> kept, double t, bool outward,
        List<string> checks)
    {
        if (kept.Count == 0) { checks.Add("walls not checked (no planar faces kept)"); yield break; }
        var planes = new List<(Vec3 N, double D)>();
        foreach (var b in part.Bodies(swBodyType_e.swSolidBody, visibleOnly: false))
            foreach (var f in b.Faces())
            {
                var g = Topology.Describe(f);
                if (g.Surface == "plane" && g.Normal is Vec3 n && PointOn(f) is Vec3 p) planes.Add((n, n.Dot(p)));
            }
        int matched = 0;
        foreach (var (n, dist) in kept)
        {
            // Inward: the inner wall faces the cavity (normal -n) at n·x = D - t. Outward: the new skin at n·x = D + t.
            var (en, ed) = outward ? (n, dist + t) : (-n, -(dist - t));
            if (planes.Any(p => p.N.Dot(en) > 1 - 1e-9 && Math.Abs(p.D - ed) < PosTol)) matched++;
        }
        if (matched == 0)
        {
            yield return $"no wall found {Units.Mm(t)} mm {(outward ? "outside" : "inside")} any of the {kept.Count} kept planar faces";
            yield break;
        }
        checks.Add($"{matched}/{kept.Count} walls at {Units.Mm(t)} mm {(outward ? "outside" : "inside")} the original faces");
        if (matched < kept.Count)
            ctx.Warn($"Only {matched} of {kept.Count} planar faces got a wall at {Units.Mm(t)} mm (thin regions may have merged).");
    }

    // ================================================================== hole

    public Task<FeatureResult> HoleAsync(HoleRequest q, CancellationToken ct = default)
    {
        int n = q.Points?.Count ?? 0;
        var timeout = TimeSpan.FromSeconds(Math.Max(session.Options.DefaultTimeout.TotalSeconds, 20 + 8 * n));
        return session.RunAsync("feature_hole", ctx =>
        {
            var d = (IModelDoc2)ctx.Part();
            var plan = HolePlan.Parse(q.Type, q.Standard, q.Size, q.DiameterMm, q.Fit, q.End, q.DepthMm, Experimental);
            if (q.Points is null || q.Points.Count == 0)
                throw SwException.InvalidArgument("Pass 'points': the hole centers [[x,y,z], …] in model mm, on a planar face.");
            if (q.Points.Count > 50) throw SwException.InvalidArgument($"At most 50 points per call (got {q.Points.Count}).");
            var points = q.Points.Select((p, i) => Units.PointM(p, $"points[{i}]")).ToList();
            double minGap = Units.M(plan.Primary.DiameterMm);
            for (int i = 1; i < points.Count; i++)
                for (int j = 0; j < i; j++)
                    if (points[i].DistanceTo(points[j]) < minGap)
                        throw SwException.InvalidArgument(
                            $"points[{j}] and points[{i}] are {Units.Mm(points[i].DistanceTo(points[j]))} mm apart, less than the hole diameter ({plan.Primary.DiameterMm} mm).",
                            "Overlapping holes are not supported; space the points at least one diameter apart.");
            NoOpenSketch(d);

            // An explicit face is resolved once, then re-found through its persistent reference (each hole changes it).
            byte[]? facePersist = null;
            string? faceLabel = null;
            var resolved = new List<ResolvedInfo>();
            if (q.Face is not null)
            {
                var fr = EntityResolver.Resolve(ctx, d, q.Face, "face", EntityKind.Face);
                var fg = Topology.Describe((IFace2)fr.Obj);
                if (fg.Surface != "plane" || fg.Normal is null)
                    throw SwException.InvalidArgument($"'face' ({fr.Label}) is a {fg.Surface} face; holes need a planar face.");
                facePersist = ComArgs.Bytes((object?)d.Extension.GetPersistReference3(fr.Obj))
                              ?? throw new SwException(ErrorCodes.Internal, $"No persistent reference for {fr.Label}.");
                faceLabel = fr.Label;
                resolved.Add(fr.Info("face"));
            }

            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            var first = Snapshot.Take(d);
            double throughDepth = first.Box is { Length: 6 } bx
                ? new Vec3(bx[3] - bx[0], bx[4] - bx[1], bx[5] - bx[2]).Length + 0.001 : 1.0;
            const string hint = "The point must lie on a planar face with material behind it (the hole goes against the face normal); " +
                                "check the size, the depth and that through_all meets material.";

            var mains = new List<IFeature>();
            var checksAll = new List<string>();
            Snapshot last = first;
            for (int i = 0; i < points.Count; i++)
            {
                try
                {
                    FeatureOutcome MakeHole(HoleCall call)
                    {
                        string arg = $"points[{i}]";
                        var (face, center, nrm, label) = HoleFace(ctx, d, q.Points[i], points[i], arg, facePersist, faceLabel, resolved);
                        var before = Snapshot.Take(d);
                        SelectFaceAt(ctx, d, face, center, nrm, label);
                        double depth = call.DepthMm is double dm ? Units.M(dm) : throughDepth;
                        var v = call.Values;
                        object? api = d.FeatureManager.HoleWizard5(call.GenericType, call.Standard, call.Fastener, call.Size, (short)call.EndType,
                            Units.M(call.DiameterMm), depth, -1, v[0], v[1], v[2], v[3], v[4], v[5], v[6], v[7], v[8], v[9], v[10], v[11],
                            "", false, true, true, true, true, false);
                        d.ClearSelection2(true);
                        return Verify(ctx, d, before, HoleSpec, (main, _, checks) => HoleIntent(ctx, main, call, center, nrm, i, checks),
                            q.KeepOnFailure, api, hint);
                    }

                    FeatureOutcome o;
                    if (plan.Fallback is { } fb)
                    {
                        try { o = MakeHole(plan.Primary); }
                        catch (SwException ex) when (!q.KeepOnFailure && ex.Code is ErrorCodes.FeatureFailed or ErrorCodes.VerifyFailed or ErrorCodes.RebuildError)
                        {
                            ctx.Warn($"points[{i}]: the experimental Hole Wizard tapped hole failed ({Clip(ex.Message, 200)}); made the Ø{Units.Mm(Units.M(fb.DiameterMm))} mm tap-drill hole instead.");
                            o = MakeHole(fb);
                        }
                    }
                    else
                    {
                        o = MakeHole(plan.Primary);
                    }
                    mains.Add(o.Main);
                    checksAll.AddRange(o.Checks);
                    last = o.After;
                    Rename(ctx, o.Main, string.IsNullOrWhiteSpace(q.Name) ? null : points.Count == 1 ? q.Name : $"{q.Name}{i + 1}");
                }
                catch (SwException ex) when (i > 0 && !q.KeepOnFailure)
                {
                    string rb = FeatureVerifier.Rollback(ctx, d, first);
                    throw new SwException(ex.Code, $"points[{i}]: {ex.Message} The holes made for points[0..{i - 1}] were removed as well ({rb})", ex.Hint, ex);
                }
            }
            if (plan.Note is not null) ctx.Warn(plan.Note);
            var placements = mains.Select(HolePlacement).OfType<PlacementSketch>().ToList();
            if (PlacementWarning(placements) is { } placing) ctx.Warn(placing);
            var outcome = new FeatureOutcome(mains[0], mains, first, last, checksAll.Distinct().ToList());
            return FeatureVerifier.Result(ctx, d, outcome, resolved: resolved, placementSketches: placements.Count == 0 ? null : placements);
        }, RunOptions.Write(q.Doc) with { Timeout = timeout }, ct);
    }

    /// <summary>
    /// One warning for the placement sketches not fully defined (S38), naming each with its hole, then the way out once
    /// (S48 c: it was one ~220-character sentence per hole). Null when every one is fully defined.
    /// </summary>
    private static string? PlacementWarning(IReadOnlyList<PlacementSketch> placements)
    {
        static string State(string c) => c == "under" ? "under defined" : $"not fully defined ({c})";
        var loose = placements.Where(p => p.Constrained != "fully").ToList();
        if (loose.Count == 0) return null;
        const string Out = "sketch_constrain its point(s) from the origin until it reads fully, then sketch_finish.";
        if (loose.Count == 1)
            return $"{loose[0].Feature}: its placement sketch '{loose[0].Sketch}' is {State(loose[0].Constrained)}, so the hole " +
                   $"(and a pattern of it) can move: sketch_edit it, {Out}";
        bool same = loose.All(p => p.Constrained == loose[0].Constrained);
        string list = string.Join(", ", loose.Select(p => $"'{p.Sketch}' of {p.Feature}" + (same ? "" : $" {State(p.Constrained)}")));
        return $"The placement sketches {list} are {(same ? State(loose[0].Constrained) : "not fully defined")}, so those holes " +
               $"(and a pattern of them) can move: sketch_edit each, {Out}";
    }

    /// <summary>
    /// The sketch that places a Hole Wizard hole, read after it is made (S38). Of the hole's two sketches it is the one
    /// with points and no segment other than construction geometry; the other is the hole's profile.
    /// </summary>
    private static PlacementSketch? HolePlacement(IFeature hole)
    {
        foreach (var c in Tree.Children(hole))
        {
            if (c.GetTypeName2() is not ("ProfileFeature" or "3DProfileFeature")) continue;
            if ((object?)c.GetSpecificFeature2() is not ISketch sk) continue;
            if (sk.Segments().Any(s => !s.ConstructionGeometry)) continue;
            if (ComArgs.Objects<ISketchPoint>((object?)sk.GetSketchPoints2()).Count == 0) continue;
            return new PlacementSketch { Feature = hole.Name, Sketch = c.Name, Constrained = AsmParse.ConstrainedName(sk.GetConstrainedStatus()) };
        }
        return null;
    }

    /// <summary>
    /// The planar face a hole starts on (the explicit 'face', else the face under the point) and the hole center: the
    /// point projected onto that face. A point whose projection falls outside the face is an error.
    /// </summary>
    private static (IFace2 Face, Vec3 Center, Vec3 Normal, string Label) HoleFace(SwContext ctx, IModelDoc2 d, double[] pointMm, Vec3 p,
        string arg, byte[]? facePersist, string? faceLabel, List<ResolvedInfo> resolved)
    {
        IFace2 face;
        string label;
        if (facePersist is not null)
        {
            var obj = (object?)d.Extension.GetObjectByPersistReference3(facePersist, out int status);
            face = status == 0 && obj is IFace2 f ? f
                : throw new SwException(ErrorCodes.EntityStale, $"'face' ({faceLabel}) no longer resolves (status {status}) after the previous hole.",
                    "Leave 'face' out to use the face under each point.");
            label = faceLabel!;
        }
        else
        {
            var r = EntityResolver.Resolve(ctx, d, new EntityRef { Type = "face", At = pointMm }, arg, EntityKind.Face);
            face = (IFace2)r.Obj;
            label = r.Label;
            if (resolved.Count < 12) resolved.Add(r.Info(arg));
        }
        var g = Topology.Describe(face);
        if (g.Surface != "plane" || g.Normal is not Vec3 n)
            throw SwException.InvalidArgument($"{arg} lies on a {g.Surface} face ({label}); holes need a planar face.",
                "Pick a point on a flat face, or pass 'face'.");
        var cp = face.ClosestPoint(p);
        if (cp.Length < 3) throw new SwException(ErrorCodes.Internal, $"Could not project {arg} onto {label}.");
        var c = Vec3.From(cp);
        var off = p - c;
        if (Radial(off, n).Length > PosTol)
            throw SwException.InvalidArgument($"{arg} [{TopoQuery.Fmt(pointMm)}] is not over {label} (its nearest point is [{Pt(c)}], on the boundary).",
                "Put the hole center inside the face, or leave 'face' out to use the face under each point.");
        if (off.Length > 1e-5) ctx.Warn($"{arg} was {Units.Mm(off.Length)} mm off {label}; the hole starts at [{Pt(c)}].");
        return (face, c, n, label);
    }

    /// <summary>
    /// Selects the face with the pick point at the hole center (Hole Wizard places the hole exactly there). A ray along
    /// the face normal picks in model space; SelectByID2 with coordinates picks through the screen, so its pick point
    /// is rounded to a pixel (live: 0.1-0.15 mm off at normal zoom) and is only the fallback. The pick point is read
    /// back and the first method that hits the center wins.
    /// </summary>
    private static void SelectFaceAt(SwContext ctx, IModelDoc2 d, IFace2 face, Vec3 c, Vec3 n, string label)
    {
        Vec3? best = null;
        foreach (var how in new[] { "ray", "point" })
        {
            d.ClearSelection2(true);
            var s = c + n * 1e-4; // 0.1 mm in front of the face, looking back at it
            bool ok = how == "ray"
                ? d.Extension.SelectByRay(s.X, s.Y, s.Z, -n.X, -n.Y, -n.Z, 1e-5, (int)swSelectType_e.swSelFACES, false, 0, 0)
                : d.Extension.SelectByID2("", "FACE", c.X, c.Y, c.Z, false, 0, null, 0);
            if (!ok || !SelectedIs(d, face)) continue;
            var sp = ComArgs.Doubles((object?)d.Sel().GetSelectionPoint2(1, -1));
            if (sp.Length < 3) return; // no pick point to check: the hole check will tell where it went
            var at = Vec3.From(sp);
            if (at.DistanceTo(c) <= 1e-7) return;
            best ??= at;
            if (how == "point")
            {
                ctx.Warn($"The face was picked at [{Pt(at)}] instead of [{Pt(c)}]; the hole check will tell where it went.");
                return;
            }
        }
        d.ClearSelection2(true);
        throw new SwException(ErrorCodes.FeatureFailed,
            best is { } b ? $"Could not pick {label} exactly at [{Pt(c)}] mm for the hole (closest pick [{Pt(b)}])."
                          : $"Could not select {label} at [{Pt(c)}] mm for the hole.",
            "Move the point away from the face's edges, or check that nothing else covers the face there.");
    }

    private static bool SelectedIs(IModelDoc2 d, IFace2 face)
    {
        var sm = d.Sel();
        if (sm.GetSelectedObjectCount2(-1) != 1) return false;
        return (object?)sm.GetSelectedObject6(1, -1) is IFace2 f && SameFace(f, face);
    }

    /// <summary>A cylinder or cone of a hole: radius (m), axial range along the drill direction (m from the face).</summary>
    private sealed record HoleSurface(string Kind, double R, double T0, double T1, double HalfAngle);

    /// <summary>Tier B: the hole's cylinders are coaxial with the center line, of the planned diameter, and (blind) as deep as asked.</summary>
    private static IEnumerable<string> HoleIntent(SwContext ctx, IFeature main, HoleCall call, Vec3 center, Vec3 n, int index, List<string> checks)
    {
        var drill = -n;
        var surfaces = new List<HoleSurface>();
        var offAxis = new List<string>();
        foreach (var f in FeatureFaces(main))
        {
            var g = Topology.Describe(f);
            if (g.Surface is not ("cylinder" or "cone") || g.Axis is not Vec3 a || g.AxisOrigin is not Vec3 o || g.Radius is not double r) continue;
            if (!a.IsParallelTo(n, 1e-6) || Radial(o - center, n).Length > HoleAxisTol)
            {
                offAxis.Add($"{g.Surface} Ø{Units.Mm(2 * r)} about [{Dir(a)}] through [{Pt(o)}]");
                continue;
            }
            var (t0, t1) = AxialRange(f, center, drill);
            surfaces.Add(new HoleSurface(g.Surface, r, t0, t1, g.HalfAngle ?? 0));
        }
        string where = $"[{Pt(center)}]";
        var cyl = surfaces.Where(s => s.Kind == "cylinder").ToList();
        if (cyl.Count == 0)
        {
            yield return $"no cylinder coaxial with the hole center {where} along [{Dir(drill)}]" +
                         (offAxis.Count == 0 ? "" : $" (found {string.Join("; ", offAxis.Take(3))})");
            yield break;
        }
        if (cyl.Any(c => c.T1 < -PosTol))
        {
            yield return $"the hole at {where} points out of the material (it should go along [{Dir(drill)}])";
            yield break;
        }
        string found = string.Join(", ", cyl.Select(c => $"Ø{Units.Mm(2 * c.R)} x {Units.Mm(c.T1 - c.T0)}").Distinct().Take(6));
        double rMin = Units.M(call.MinDiameterMm) / 2 - RadiusTol, rMax = Units.M(call.MaxDiameterMm) / 2 + RadiusTol;
        double rWant = Units.M(call.DiameterMm) / 2;
        var through = cyl.Where(c => c.R >= rMin && c.R <= rMax).OrderBy(c => Math.Abs(c.R - rWant)).FirstOrDefault();
        if (through is null)
        {
            yield return $"no Ø{(call.MinDiameterMm == call.MaxDiameterMm ? $"{call.DiameterMm}" : $"{call.MinDiameterMm}..{call.MaxDiameterMm}")} mm cylinder at {where} (found {found} mm)";
            yield break;
        }
        if (Math.Abs(through.R - rWant) > RadiusTol)
            ctx.Warn($"points[{index}]: the hole is Ø{Units.Mm(2 * through.R)} mm, not the planned Ø{call.DiameterMm} mm (SOLIDWORKS used its own table).");
        string desc = $"hole {index + 1}: Ø{Units.Mm(2 * through.R)} mm at {where}";

        switch (call.Kind)
        {
            case "counterbore":
            {
                var cb = cyl.Where(c => c.R > through.R + RadiusTol && Math.Abs(c.T0) < HoleAxisTol).OrderByDescending(c => c.R).FirstOrDefault();
                if (cb is null) { yield return $"no counterbore (a wider coaxial cylinder at the face) at {where} (found {found} mm)"; yield break; }
                desc += $", c'bore Ø{Units.Mm(2 * cb.R)} x {Units.Mm(cb.T1 - cb.T0)} mm";
                if (call.CboreDiameterMm is double cbd && Math.Abs(2 * cb.R - Units.M(cbd)) > 2 * RadiusTol)
                    ctx.Warn($"points[{index}]: the counterbore is Ø{Units.Mm(2 * cb.R)} mm, not the planned Ø{cbd} mm.");
                break;
            }
            case "countersink":
            {
                var cs = surfaces.Where(s => s.Kind == "cone").OrderBy(s => s.T0).FirstOrDefault();
                if (cs is null) { yield return $"no countersink cone at {where} (found {found} mm)"; yield break; }
                double incl = Units.Deg(2 * cs.HalfAngle);
                desc += $", c'sink {incl}°";
                if (call.CsinkAngleDeg is double want && cs.HalfAngle > 0 && Math.Abs(incl - want) > 0.01)
                    ctx.Warn($"points[{index}]: the countersink angle reads {incl}°, not the planned {want}°.");
                break;
            }
        }
        if (call.DepthMm is double dep && call.Kind is "drill" or "clearance" or "tapped")
        {
            if (Math.Abs(through.T0) > HoleAxisTol || Math.Abs(through.T1 - through.T0 - Units.M(dep)) > HoleAxisTol)
            {
                yield return $"the Ø{Units.Mm(2 * through.R)} mm cylinder at {where} runs {Units.Mm(through.T0)}..{Units.Mm(through.T1)} mm deep, expected 0..{dep} mm";
                yield break;
            }
            desc += $", {dep} mm deep";
        }
        else
        {
            desc += $", {Units.Mm(cyl.Max(c => c.T1))} mm long";
        }
        checks.Add(desc);
    }

    /// <summary>The axial range a face covers along <paramref name="dir"/> from <paramref name="origin"/> (its edges' end and mid points).</summary>
    private static (double T0, double T1) AxialRange(IFace2 f, Vec3 origin, Vec3 dir)
    {
        double t0 = double.MaxValue, t1 = double.MinValue;
        foreach (var e in f.Edges())
        {
            var g = Topology.Describe(e);
            foreach (var p in new[] { g.Start, g.End, g.Mid })
            {
                double t = (p - origin).Dot(dir);
                t0 = Math.Min(t0, t);
                t1 = Math.Max(t1, t);
            }
        }
        return t0 > t1 ? (0, 0) : (t0, t1);
    }

    // ================================================================== linear pattern

    public Task<FeatureResult> LinearPatternAsync(LinearPatternRequest q, CancellationToken ct = default) =>
        session.RunAsync("feature_pattern_linear", ctx =>
        {
            var d = (IModelDoc2)ctx.Part();
            if (q.Count < 1 || q.Count > 1000) throw SwException.InvalidArgument($"count must be between 1 and 1000, the seed included (got {q.Count}).");
            double s1 = Units.PositiveM(q.SpacingMm, "spacingMm");
            bool two = !string.IsNullOrWhiteSpace(q.Direction2);
            int n1 = q.Count, n2 = 1;
            double s2 = s1;
            if (two)
            {
                n2 = q.Count2 ?? throw SwException.InvalidArgument("direction2 needs count2 (instances in direction 2, the seed row included).");
                if (n2 < 1 || n2 > 1000) throw SwException.InvalidArgument($"count2 must be between 1 and 1000 (got {n2}).");
                s2 = Units.PositiveM(q.Spacing2Mm ?? throw SwException.InvalidArgument("direction2 needs spacing2Mm."), "spacing2Mm");
            }
            else if (q.Count2 is not null || q.Spacing2Mm is not null)
                throw SwException.InvalidArgument("count2 and spacing2Mm need direction2 (e.g. \"+z\").");
            if (n1 * n2 < 2) throw SwException.InvalidArgument("The pattern needs at least 2 instances (count includes the seed).");
            NoOpenSketch(d);
            var seeds = Seeds(d, q.Features, "features");
            var dir1 = PatternDirection(ctx, d, q.Direction, q.DirectionRef, "direction");
            DirSpec? dir2 = two ? PatternDirection(ctx, d, q.Direction2, null, "direction2") : null;
            if (dir2 is not null && dir2.U.IsParallelTo(dir1.U, Units.Rad(1)))
                throw SwException.InvalidArgument("direction2 is parallel to direction.", "Pick two different directions, e.g. +x and +z.");
            var seedSigs = Signatures(seeds.SelectMany(FeatureFaces), out double seedArea);
            var seedFaces = ReadSeedFaces(seeds);
            var bodiesBefore = CopySolidBodies(d);

            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            var before = Snapshot.Take(d);
            // S165: a direction of count 1 has no instance to prove its sense, and SOLIDWORKS keeps the flag for a count
            // raised later. Along a model axis (a standard plane's normal, which SOLIDWORKS runs +) the flag is set to
            // the sign asked and not searched; along a reference the sense stays unproven and the result says so.
            bool one1 = dir1.SignGiven && n1 == 1, one2 = dir2 is { SignGiven: true } && n2 == 1;
            bool init1 = one1 && dir1.Principal && dir1.U.X + dir1.U.Y + dir1.U.Z < 0;
            bool init2 = one2 && dir2!.Principal && dir2.U.X + dir2.U.Y + dir2.U.Z < 0;
            bool given1 = dir1.SignGiven && !one1, given2 = dir2 is { SignGiven: true } && !one2;
            bool flip1 = init1, flip2 = init2;
            const string hint = "Instances must land on the body (cuts) or touch it (bosses); check spacing, count and direction.";
            // SOLIDWORKS picks its own sense along a direction reference (a plane's normal, an edge's parameterisation).
            // The instance positions tell which sense came out; a wrong one is deleted and redone flipped. A sense that
            // produced nothing usable (every cut instance off the part, say) is retried flipped too: the position check
            // of the retry decides whether that is the requested direction.
            bool signs = given1 || given2;
            var tried = new List<(bool, bool)>();
            // Instances that leave no faces (a cut off the part) say nothing of the sense they ran in. A pattern that
            // leaves a whole direction without one found instance is taken back and that direction tried the other way;
            // 'unproven' is the sense to go back to when the other way is no better (S41).
            (bool, bool)? unproven = null;
            bool final = false; // making 'unproven' again: taken as it comes, with its warnings
            while (true)
            {
                tried.Add((flip1, flip2));
                d.ClearSelection2(true);
                if (!dir1.Select(d, 1)) throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {dir1.Label} as direction 1.");
                if (dir2 is not null && !dir2.Select(d, 2)) throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {dir2.Label} as direction 2.");
                SelectSeeds(d, seeds, 4);
                object? api = d.FeatureManager.FeatureLinearPattern5(n1, s1, n2, s2, flip1, flip2, "", "", false, false,
                    false, false, false, false, false, false, false, false, 0, 0, false, false);
                d.ClearSelection2(true);

                Hypothesis? best = null;
                var empty = new List<(int I, int J)>(); // S125: instances that formed nothing
                bool untold = false; // S326: some left no face of their own, and what they changed could not be read
                int unlooked = 0; // S331: instances not looked at, so not known to have formed
                bool reversed = false;
                (bool, bool)? other = null;
                int instances = n1 * n2 - 1;
                FeatureOutcome o;
                try
                {
                    o = Verify(ctx, d, before, LinearSpec, (main, _, checks) =>
                    {
                        var faces = FeatureFaces(main);
                        if (!CanCheckPositions(seedSigs, faces, checks))
                        {
                            if (faces.Count == 0) return ["it has no faces of its own, and the seed has none that can tell where its instances lie"];
                            // After a failed sense the direction must be proven by positions; without them, give up.
                            return tried.Count > 1 ? ["the default sense failed and the flipped one could not be position-checked"] : [];
                        }
                        var res = Signatures(faces, out double resArea);
                        var hyps = LinearHypotheses(seedSigs, res, dir1.U, s1, n1, dir2?.U, s2, n2);
                        var h = BestOf(hyps);
                        var places = GridSample(n1, n2).ToList();
                        List<Rigid> CopiesAt(Hypothesis x, IEnumerable<(int I, int J)> at) => at
                            .Select(ij => Rigid.Translate(dir1.U * (ij.I * s1 * x.S1) + (dir2?.U ?? Vec3.Zero) * (ij.J * s2 * x.S2))).ToList();
                        // S329: copies that hide each other's end faces, the last ones off the body or in a wall, leave no face
                        // that tells the sense: it is told by where material changed instead.
                        SenseTrace? trace = null;
                        bool bothFit = false;
                        bool clearly = h.Matched > hyps[0].Matched;
                        var open = hyps.Where(x => x.Matched == h.Matched && (n1 > 1 || x.S1 > 0)).ToList();
                        if (h.Matched < h.Total && open.Count > 1 &&
                            MaterialTraces(d, seedFaces, bodiesBefore, places, open.Select(x => CopiesAt(x, places)).ToList()) is { } traces)
                        {
                            var (told, both1, both2) = SenseByMaterial(open.Select(x => (x.S1, x.S2)).ToList(), traces);
                            // The material fits both senses: along a model axis the flag says which ran; along a reference nothing
                            // does, until the other way is tried.
                            bothFit = (both1 && !dir1.Principal) || (both2 && !dir2!.Principal);
                            if (!bothFit)
                            {
                                var ran = open[told];
                                int r1 = both1 ? RanSense(dir1, flip1) : ran.S1, r2 = both2 ? RanSense(dir2!, flip2) : ran.S2;
                                told = Math.Max(0, open.FindIndex(x => x.S1 == r1 && x.S2 == r2));
                                h = open[told];
                                trace = traces[told];
                                clearly |= told > 0;
                            }
                        }
                        best = h;
                        if (h.Matched == 0 && bothFit && !final && !q.KeepOnFailure && given1 && !tried.Contains((!flip1, flip2)))
                        {
                            other = (!flip1, flip2); // the other way may tell: when it is proven the wrong one, this was the one asked for
                            return [];
                        }
                        if (h.Matched == 0 && trace is not { Points: > 0 } && !(final && bothFit))
                            return [$"no instance faces at the expected offsets ({n1} x {Units.Mm(s1)} mm along ±[{Dir(dir1.U)}]" +
                                    (dir2 is null ? "" : $", {n2} x {Units.Mm(s2)} mm along ±[{Dir(dir2.U)}]") + ")" +
                                    (bothFit ? ", and what it changed fits both senses of the direction" : "")];
                        if (!final && clearly && Reversed(h, dir1, dir2))
                        {
                            reversed = true;
                            return []; // redone below with the flip
                        }
                        if (!final && !q.KeepOnFailure && h.Matched < h.Total)
                        {
                            // Found(first): an instance beyond the seed's own row along that direction changed material, or left
                            // faces, where this hypothesis puts it, which proves the direction's sense. A face the direction does
                            // not move is there for the seed's own row too, and proves nothing where material could be read (S329).
                            bool Found(bool first)
                            {
                                if (trace is { } t && (first ? t.Along1 : t.Along2)) return true;
                                var step = Rigid.Translate(first ? dir1.U * s1 : dir2!.U * s2);
                                var moved = seedSigs.Where(s => !Same(s, Apply(s, step))).ToList();
                                return Score(trace is null || moved.Count == 0 ? seedSigs : moved, res,
                                    CopiesAt(h, places.Where(ij => first ? ij.I > 0 : ij.J > 0))).Matched > 0;
                            }
                            bool lost1 = dir1.SignGiven && n1 > 1 && !Found(true), lost2 = dir2 is { SignGiven: true } && n2 > 1 && !Found(false);
                            var flipped = (lost1 ? !flip1 : flip1, lost2 ? !flip2 : flip2);
                            if ((lost1 || lost2) && !tried.Contains(flipped))
                            {
                                other = flipped;
                                return []; // taken back below, and that direction tried the other way
                            }
                        }
                        // S331: the positions above are a sample; with more instances than it, all are looked at for what formed nothing.
                        List<(int I, int J)> looked = [];
                        if (h.Matched < h.Total || places.Count < instances)
                        {
                            (empty, untold, looked) = EmptyInstances(d, seedFaces, bodiesBefore, seedSigs, res, h, dir1.U, s1, n1, dir2?.U, s2, n2);
                            unlooked = instances - looked.Count;
                        }
                        if (empty.Count == instances) (empty, untold) = ([], true); // the volume changed, so one of them did it
                        // S167: the area ratio is over the instances that formed, and the empty places are named in both lines.
                        string? nothing = empty.Count == 0 ? null : EmptyNote(empty.Select(e => (e.I + 1, e.J + 1)).ToList(), n2 > 1);
                        List<Rigid> Copies(bool formed) => CopiesAt(h, places.Where(ij => !formed || !empty.Contains(ij)));
                        if (h.Matched == 0 && trace is not null) checks.Add("no instance left a face of its own: the direction's sense is told by where material changed");
                        // S347: the faces are counted over the places that formed: one off the body "has" those in a shared plane.
                        var counted = h;
                        if (empty.Count > 0)
                        {
                            var formed = places.Except(empty).ToList();
                            if (formed.Count == 0) formed = looked.Except(empty).Take(8).ToList();
                            var (matched, total) = Score(seedSigs, res, CopiesAt(h, formed));
                            counted = h with { Matched = matched, Total = total };
                        }
                        List<Rigid> Every() => CopiesAt(h, Enumerable.Range(0, n1).SelectMany(i => Enumerable.Range(0, n2).Select(j => (I: i, J: j))).Skip(1));
                        CopiesCheck(ctx, d, seedFaces, seedArea, resArea, instances, empty.Count, Copies, Every, h, counted, checks,
                            $"{n1} x {Units.Mm(s1)} mm along [{Dir(dir1.U * h.S1)}]" +
                            (dir2 is null ? "" : $" and {n2} x {Units.Mm(s2)} mm along [{Dir(dir2.U * h.S2)}]"), nothing);
                        return [];
                    }, q.KeepOnFailure, api, hint);
                }
                catch (SwException ex) when (signs && seedSigs.Count > 0 && !q.KeepOnFailure &&
                                             ex.Code is ErrorCodes.FeatureFailed or ErrorCodes.RebuildError or ErrorCodes.VerifyFailed)
                {
                    bool stuck = NewFeatures(d, before);
                    // The other way of an unproven direction failed outright: back to the one that placed some instances.
                    if (!final && !stuck && unproven is { } back)
                    {
                        (flip1, flip2) = back;
                        final = true;
                        continue;
                    }
                    var next = final ? null : NextSense(tried, given1, given2, flip1, flip2);
                    if (next is null || stuck)
                        throw tried.Count > 1
                            ? new SwException(ex.Code, ex.Message + $" (tried {tried.Count} senses of the direction)", ex.Hint, ex)
                            : ex;
                    (flip1, flip2) = next.Value;
                    continue;
                }

                if (other is { } flipped)
                {
                    string rb = FeatureVerifier.Rollback(ctx, d, before);
                    if (NewFeatures(d, before))
                        throw new SwException(ErrorCodes.FeatureFailed,
                            $"The pattern left instances out and could not be removed to try the direction the other way: {rb}");
                    unproven = (flip1, flip2);
                    (flip1, flip2) = flipped;
                    continue;
                }
                if (reversed && best is not null)
                {
                    var fix = (given1 && best.S1 < 0 ? !flip1 : flip1, given2 && best.S2 < 0 ? !flip2 : flip2);
                    string rb = FeatureVerifier.Rollback(ctx, d, before);
                    if (NewFeatures(d, before))
                        throw new SwException(ErrorCodes.FeatureFailed, $"The pattern came out reversed and could not be removed to redo it: {rb}");
                    if (tried.Contains(fix))
                    {
                        // The requested sense is the one that left instances out: made again and kept, with its warnings.
                        if (unproven is { } back && back == fix)
                        {
                            (flip1, flip2) = back;
                            final = true;
                            continue;
                        }
                        throw new SwException(ErrorCodes.VerifyFailed,
                            "feature_pattern_linear: along the requested direction the pattern produced nothing usable; only the opposite " +
                            $"direction does. {rb}", "Check the direction's sign, the spacing and the count: the instances must land on the body.");
                    }
                    (flip1, flip2) = fix;
                    continue;
                }
                var actual = best is null ? dir1.U : dir1.U * best.S1;
                var extra = new List<string> { PerInstance(o.After.Volume - o.Before.Volume, n1 * n2 - 1, empty.Count,
                    empty.Count == 0 ? null : EmptyNote(empty.Select(e => (e.I + 1, e.J + 1)).ToList(), n2 > 1), untold, unlooked) };
                if (final) extra.Add("the other sense of the direction was tried too: it is the requested one that leaves instances out");
                if (flip1 != init1 || flip2 != init2) extra.Add("direction flipped (SOLIDWORKS' default ran the other way)");
                if (one1) SingleSense(ctx, o.Main, 1, dir1, flip1, extra);
                if (one2) SingleSense(ctx, o.Main, 2, dir2!, flip2, extra);
                if (BoxGrowth(o, actual, dir1.Principal) is { } grew) extra.Add(grew);
                if (extra.Count > 0) o = o with { Checks = [.. o.Checks, .. extra] };
                Rename(ctx, o.Main, q.Name);
                var echo = new List<ResolvedInfo>();
                if (dir1.Info is not null) echo.Add(dir1.Info);
                return FeatureVerifier.Result(ctx, d, o, null, actual, echo.Count == 0 ? null : echo);
            }
        }, RunOptions.Write(q.Doc) with { Timeout = TimeSpan.FromSeconds(Math.Max(session.Options.DefaultTimeout.TotalSeconds, 120)) }, ct);

    /// <summary>A pattern direction: what to select, the unit vector, and whether the caller gave its sign.</summary>
    private sealed record DirSpec(Func<IModelDoc2, int, bool> Selector, Vec3 U, bool SignGiven, string Label, ResolvedInfo? Info, bool Principal)
    {
        public bool Select(IModelDoc2 d, int mark) => Selector(d, mark);
    }

    private static DirSpec PatternDirection(SwContext ctx, IModelDoc2 d, string? axis, EntityRef? reference, string arg)
    {
        Vec3? want = string.IsNullOrWhiteSpace(axis) ? null : AxisSpec.Parse(axis!, arg);
        if (reference is null)
        {
            if (want is not Vec3 w)
                throw SwException.InvalidArgument($"Pass '{arg}' (\"+x\", \"-y\", …){(arg == "direction" ? " or 'directionRef' (an edge, axis or planar face)" : "")}.");
            string plane = PrincipalPlane(w) ?? throw SwException.InvalidArgument(
                $"'{arg}' must be a model axis (+x, -x, +y, -y, +z, -z)." + (arg == "direction" ? " For other directions pass directionRef (a straight edge, axis or planar face)." : ""));
            var feat = EntityResolver.StandardPlane(d, plane)
                       ?? throw new SwException(ErrorCodes.EntityNotFound, $"The standard {plane} plane was not found.", "feature_list shows the planes.");
            return new DirSpec((doc, mark) => feat.Select2(true, mark), w, true, $"{axis} (normal of {feat.Name})", null, true);
        }
        var r = EntityResolver.Resolve(ctx, d, reference, arg + "Ref", EntityKind.Edge, EntityKind.Axis, EntityKind.Face, EntityKind.Plane);
        Vec3 u = r.Obj switch
        {
            IEdge e when Topology.Describe(e) is { Curve: "line", Direction: Vec3 ed } => ed,
            IEdge => throw SwException.InvalidArgument($"{r.Label} is not straight; a pattern direction needs a straight edge, an axis or a planar face."),
            IFace2 f when Topology.Describe(f) is { Surface: "plane", Normal: Vec3 fn } => fn,
            IFace2 => throw SwException.InvalidArgument($"{r.Label} is not planar; a pattern direction needs a planar face (its normal), an edge or an axis."),
            IFeature f when f.Specific() is IRefAxis => AxisLine(ctx, d, r, null, arg + "Ref", false, false).U,
            IFeature f when f.Specific() is IRefPlane => PlaneOf(r).M,
            _ => throw SwException.InvalidArgument($"{r.Label} can't give a pattern direction; use a straight edge, an axis or a planar face."),
        };
        bool signGiven = false;
        if (want is Vec3 w2)
        {
            // With a reference the axis only says which way along it: the sense that points toward that axis. The
            // reference need not be parallel to it, only not square to it (S41).
            double along = u.Normalized().Dot(w2.Normalized());
            if (Math.Abs(along) < Math.Sin(Units.Rad(1)))
                throw SwException.InvalidArgument($"'{arg}' [{Dir(w2)}] is square to {r.Label} [{Dir(u)}], so it can't say which way along it.",
                    $"Give a model axis the reference runs partly along (\"+x\" … \"-z\"): the pattern follows the reference toward that side. " +
                    $"Or leave '{arg}' out for the reference's own direction.");
            if (along < 0) u = -u;
            signGiven = true;
        }
        return new DirSpec((doc, mark) => r.Select(doc, true, mark), u, signGiven, r.Label, r.Info(arg + "Ref"), false);
    }

    private static string? PrincipalPlane(Vec3 w) =>
        Math.Abs(Math.Abs(w.X) - 1) < 1e-9 ? "right" : Math.Abs(Math.Abs(w.Y) - 1) < 1e-9 ? "top" : Math.Abs(Math.Abs(w.Z) - 1) < 1e-9 ? "front" : null;

    /// <summary>The next untried (flip1, flip2), flipping only directions whose sign the caller gave; null when none is left.</summary>
    private static (bool, bool)? NextSense(List<(bool, bool)> tried, bool given1, bool given2, bool f1, bool f2)
    {
        (bool, bool)[] order = [(given1 ? !f1 : f1, given2 ? !f2 : f2), (given1 ? !f1 : f1, f2), (f1, given2 ? !f2 : f2)];
        foreach (var c in order)
            if (!tried.Contains(c)) return c;
        return null;
    }

    /// <summary>
    /// S165: a direction of count 1 with a sign. Along a model axis its flag was set to that sign: read back, a check
    /// line; not kept, or along a reference (no instance to prove which way SOLIDWORKS runs it), a warning.
    /// </summary>
    private static void SingleSense(SwContext ctx, IFeature pattern, int k, DirSpec dir, bool flip, List<string> checks)
    {
        if (dir.Principal)
        {
            bool? kept = null;
            try
            {
                if ((object?)pattern.GetDefinition() is ILinearPatternFeatureData data)
                    kept = (k == 1 ? data.D1ReverseDirection : data.D2ReverseDirection) == flip;
            }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { }
            if (kept == true)
            {
                checks.Add($"direction {k} (count 1) set to run along [{Dir(dir.U)}] when its count is raised");
                return;
            }
        }
        ctx.Warn($"Direction {k} has count 1, so no instance proves which way SOLIDWORKS runs it along {dir.Label}: a count " +
                 "raised later (dimension_set) may go the other way. Make the pattern with a count of 2 or more there to have it checked.");
    }

    /// <summary>True when features created since <paramref name="before"/> are still in the tree (a rollback was incomplete).</summary>
    private static bool NewFeatures(IModelDoc2 d, Snapshot before) =>
        Snapshot.Take(d).Features.Keys.Any(id => !before.Features.ContainsKey(id));

    /// <summary>The sense along <paramref name="dir"/> (a model axis) a pattern with this flag ran in: SOLIDWORKS runs a standard plane's normal + (S165).</summary>
    private static int RanSense(DirSpec dir, bool flip) => dir.U.X + dir.U.Y + dir.U.Z > 0 != flip ? 1 : -1;

    /// <summary>A reversal the caller can fix: a direction whose sign was given came out opposite.</summary>
    private static bool Reversed(Hypothesis best, DirSpec d1, DirSpec? d2) =>
        (d1.SignGiven && best.S1 < 0) || (d2 is { SignGiven: true } && best.S2 < 0);

    private static List<Hypothesis> LinearHypotheses(List<FaceSig> seed, List<FaceSig> result, Vec3 u1, double s1, int n1, Vec3? u2, double s2, int n2)
    {
        var list = new List<Hypothesis>();
        int[] signs2 = n2 > 1 && u2 is not null ? [1, -1] : [1];
        foreach (int a in new[] { 1, -1 })
            foreach (int b in signs2)
            {
                var xf = GridSample(n1, n2).Select(ij => Rigid.Translate(u1 * (ij.I * s1 * a) + (u2 ?? Vec3.Zero) * (ij.J * s2 * b)));
                var (m, t) = Score(seed, result, xf);
                list.Add(new Hypothesis(a, b, m, t));
            }
        return list;
    }

    /// <summary>Instance indices to check: all for small patterns, else the first, middle and last ones.</summary>
    private static IEnumerable<(int I, int J)> GridSample(int n1, int n2)
    {
        foreach (int i in Sample(n1))
            foreach (int j in Sample(n2))
                if (i != 0 || j != 0) yield return (i, j);
    }

    private static int[] Sample(int n) => n <= 8 ? Enumerable.Range(0, n).ToArray() : new[] { 0, 1, 2, 3, n / 2, n - 3, n - 2, n - 1 }.Distinct().ToArray();

    /// <summary>Boss patterns that stick out: how far the model box grew along a model axis (information).</summary>
    private static string? BoxGrowth(FeatureOutcome o, Vec3 dir, bool principal)
    {
        if (!principal || o.After.Volume <= o.Before.Volume || o.Before.Box is not { Length: 6 } b || o.After.Box is not { Length: 6 } a) return null;
        int k = Math.Abs(dir.X) > 0.5 ? 0 : Math.Abs(dir.Y) > 0.5 ? 1 : 2;
        double grew = dir.X + dir.Y + dir.Z > 0 ? a[k + 3] - b[k + 3] : b[k] - a[k];
        return grew > PosTol ? $"model grew {Units.Mm(grew)} mm along [{Dir(dir)}]" : null;
    }

    // ================================================================== circular pattern

    public Task<FeatureResult> CircularPatternAsync(CircularPatternRequest q, CancellationToken ct = default) =>
        session.RunAsync("feature_pattern_circular", ctx =>
        {
            var d = (IModelDoc2)ctx.Part();
            if (q.Count < 2 || q.Count > 1000) throw SwException.InvalidArgument($"count must be between 2 and 1000, the seed included (got {q.Count}).");
            double a = q.TotalAngleDeg;
            if (!double.IsFinite(a) || a <= 0) throw SwException.InvalidArgument($"totalAngleDeg must be positive (got {a}).");
            double step;
            if (q.EqualSpacing)
            {
                if (a > 360 + 1e-9) throw SwException.InvalidArgument($"totalAngleDeg must be at most 360 with equalSpacing (got {a}).");
                step = a >= 360 - 1e-9 ? 2 * Math.PI / q.Count : Units.Rad(a) / (q.Count - 1);
            }
            else
            {
                if ((q.Count - 1) * a > 360 + 1e-9)
                    throw SwException.InvalidArgument($"{q.Count} instances {a}° apart go past 360°.", "Lower the count or the angle (without equalSpacing, totalAngleDeg is the angle between instances).");
                step = Units.Rad(a);
            }
            if (q.Axis is null) throw SwException.InvalidArgument("'axis' is required: an axis {name:'Axis1'}, a cylindrical face {type:'face', at:[…]} or an edge.");
            NoOpenSketch(d);
            var seeds = Seeds(d, q.Features, "features");
            var axisRef = EntityResolver.Resolve(ctx, d, q.Axis, "axis", EntityKind.Axis, EntityKind.Face, EntityKind.Edge);
            var (ap, au) = AxisLine(ctx, d, axisRef, null, "axis", allowCircle: true, allowFace: true);
            var seedFaces = seeds.SelectMany(FeatureFaces).ToList();
            var seedSigs = Signatures(seedFaces, out double seedArea);
            var ownFaces = ReadSeedFaces(seeds);
            var bodiesBefore = CopySolidBodies(d);
            // S326: the copies that formed nothing (their numbers from the seed, 1-based; unnamed when the sense is not known).
            var empty = new List<int>();
            bool untold = false, named = false;
            int unlooked = 0; // S331
            string? Nothing() => empty.Count == 0 ? null
                : named ? EmptyNote(empty.Select(k => (k, 1)).ToList(), false) : $"{empty.Count} formed nothing";
            // S223: where the seed lies, to name the side of the first copy, and a point in each seed face to tell the senses apart
            // when the signatures cannot (a rib's planes through the axis).
            var seedCentre = FacesCentre(seedFaces);
            var seedPoints = seedFaces.Take(8).Select(Topology.InteriorPoint).ToList();

            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            var before = Snapshot.Take(d);
            // A full circle looks the same both ways round. A partial one goes in SOLIDWORKS' own sense, or the other with
            // reverse; without reverse, when that sense yields nothing usable (the instances miss the part), the other sense
            // is tried once (the result reports it). The checks name the sense found about the axis as read (S73).
            bool partial = !(q.EqualSpacing && a >= 360 - 1e-9);
            bool flip = q.Reverse;
            FeatureOutcome o;
            while (true)
            {
                d.ClearSelection2(true);
                if (!axisRef.Select(d, true, 1)) throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {axisRef.Label} as the axis.");
                SelectSeeds(d, seeds, 4);
                object? api = d.FeatureManager.FeatureCircularPattern5(q.Count, Units.Rad(a), flip, "", false, q.EqualSpacing, false, false,
                    false, false, 1, 0, "", false);
                d.ClearSelection2(true);
                try
                {
                    o = Verify(ctx, d, before, CircularSpec, (main, _, checks) =>
                    {
                        var faces = FeatureFaces(main);
                        if (!CanCheckPositions(seedSigs, faces, checks)) return [];
                        var res = Signatures(faces, out double resArea);
                        var hyps = new List<Hypothesis>();
                        foreach (int s in new[] { 1, -1 })
                        {
                            var xf = Sample(q.Count).Where(k => k > 0).Select(k => Rigid.Rotate(ap, au, s * k * step));
                            var (m, t) = Score(seedSigs, res, xf);
                            hyps.Add(new Hypothesis(s, 1, m, t));
                        }
                        var best = BestOf(hyps);
                        if (best.Matched == 0)
                            return [$"no instance faces at the expected rotations ({q.Count - 1} x {Units.Deg(step)}° about [{Dir(au)}] through [{Pt(ap)}])"];
                        int sense = hyps[0].Matched == hyps[1].Matched ? 0 : best.S1;
                        if (sense == 0 && partial) sense = SenseByPoints(seedPoints, faces, ap, au, step, q.Count);
                        Vec3? toward = null;
                        if (sense != 0 && seedCentre is Vec3 c && Radial(c - ap, au.Normalized()) is { Length: > PosTol } radial)
                            toward = Rigid.Rotate(Vec3.Zero, au, sense * step).Dir(radial);
                        int turn = sense == 0 ? best.S1 : sense;
                        var copies = Sample(q.Count).Where(k => k > 0).Select(k => Rigid.Rotate(ap, au, turn * k * step)).ToList();
                        // S331: every copy is looked at for what formed nothing, not the sample that tells the sense.
                        var every = Enumerable.Range(1, q.Count - 1).Select(k => Rigid.Rotate(ap, au, turn * k * step)).ToList();
                        (var nothing, untold, var skipped) = ChangedNothing(d, ownFaces, bodiesBefore, every, MissingFaces(seedSigs, res, every));
                        unlooked = skipped.Count;
                        empty = nothing.Select(k => k + 2).ToList();
                        named = sense != 0;
                        if (empty.Count == q.Count - 1) (empty, untold) = ([], true); // the volume changed, so one of them did it
                        // S347: the faces and their area over the copies that formed.
                        List<Rigid> Copies(bool formed)
                        {
                            if (!formed || empty.Count == 0) return copies;
                            var at = Sample(q.Count).Where(k => k > 0 && !empty.Contains(k + 1)).ToList();
                            if (at.Count == 0) at = Enumerable.Range(1, q.Count - 1).Where(k => !empty.Contains(k + 1)).Take(8).ToList();
                            return at.Select(k => Rigid.Rotate(ap, au, turn * k * step)).ToList();
                        }
                        var counted = best;
                        if (empty.Count > 0)
                        {
                            var (matched, total) = Score(seedSigs, res, Copies(true));
                            counted = best with { Matched = matched, Total = total };
                        }
                        CopiesCheck(ctx, d, ownFaces, seedArea, resArea, q.Count - 1, empty.Count, Copies, () => every, best, counted, checks,
                            CircularPatternSense.Describe(au, q.Count, Units.Deg(step), sense, toward), Nothing());
                        return [];
                    }, q.KeepOnFailure, api, "Instances must land on the body; check the axis, the count and the angle" +
                       (q.Reverse ? ", or drop reverse." : "."));
                    break;
                }
                catch (SwException ex) when (partial && !flip && !q.KeepOnFailure && seedSigs.Count > 0 &&
                                             ex.Code is ErrorCodes.FeatureFailed or ErrorCodes.RebuildError or ErrorCodes.VerifyFailed &&
                                             !NewFeatures(d, before))
                {
                    flip = true;
                }
            }
            o = o with { Checks = [.. o.Checks, PerInstance(o.After.Volume - o.Before.Volume, q.Count - 1, empty.Count, Nothing(), untold, unlooked), .. flip && !q.Reverse ? ["rotation sense flipped, as reverse:true (SOLIDWORKS' default missed the part)"] : Array.Empty<string>()] };
            Rename(ctx, o.Main, q.Name);
            return FeatureVerifier.Result(ctx, d, o, resolved: [axisRef.Info("axis")]);
        }, RunOptions.Write(q.Doc) with { Timeout = TimeSpan.FromSeconds(Math.Max(session.Options.DefaultTimeout.TotalSeconds, 120)) }, ct);

    // ================================================================== mirror

    public Task<FeatureResult> MirrorAsync(MirrorRequest q, CancellationToken ct = default) =>
        session.RunAsync("feature_mirror", ctx =>
        {
            var d = (IModelDoc2)ctx.Part();
            if (q.Plane is null) throw SwException.InvalidArgument("'plane' is required: a plane {name:'right'} or a planar face {at:[x,y,z]}.");
            NoOpenSketch(d);
            bool byBodies = q.Bodies is { Count: > 0 };
            if (byBodies && q.Features is { Count: > 0 }) throw SwException.InvalidArgument("Pass 'features' or 'bodies', not both.");
            if (!byBodies && q.Merge)
                throw SwException.InvalidArgument("'merge' is for 'bodies'; a feature's copy always joins the body it touches.");
            if (byBodies)
            {
                var plane = EntityResolver.Resolve(ctx, d, q.Plane, "plane", EntityKind.Plane, EntityKind.Face);
                return MirrorBodies(ctx, d, q, plane, PlaneOf(plane));
            }
            var seeds = Seeds(d, q.Features, "features");
            var planeRef = EntityResolver.Resolve(ctx, d, q.Plane, "plane", EntityKind.Plane, EntityKind.Face);
            var (q0, m) = PlaneOf(planeRef);
            var seedSigs = Signatures(seeds.SelectMany(FeatureFaces), out double seedArea);
            var seedFaces = ReadSeedFaces(seeds);

            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            var before = Snapshot.Take(d);
            d.ClearSelection2(true);
            SelectSeeds(d, seeds, 1);
            if (!planeRef.Select(d, true, 2)) throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {planeRef.Label} as the mirror plane.");
            object? api = d.FeatureManager.InsertMirrorFeature2(false, false, false, false, 0);
            d.ClearSelection2(true);

            var o = Verify(ctx, d, before, MirrorSpec, (main, _, checks) =>
            {
                var faces = FeatureFaces(main);
                if (!CanCheckPositions(seedSigs, faces, checks)) return [];
                var res = Signatures(faces, out double resArea);
                var (matched, total) = Score(seedSigs, res, [Rigid.Reflect(q0, m)]);
                if (matched == 0) return [$"no mirrored face is the reflection of a seed face about the plane through [{Pt(q0)}] with normal [{Dir(m)}]"];
                // Every seed face found reflected: an area difference only says the faces merge differently from the seed's
                // (a face that merges into the body on one side and not the other), not that the copy is wrong (S84 a).
                var h = new Hypothesis(1, 1, matched, total);
                string about = $"reflected about [{Dir(m)}] through [{Pt(q0)}]";
                if (matched == total)
                {
                    AreaNote(checks, seedArea, resArea);
                    PositionsCheck(ctx, h, checks, about);
                }
                else CopiesCheck(ctx, d, seedFaces, seedArea, resArea, 1, 0, _ => [Rigid.Reflect(q0, m)], () => [Rigid.Reflect(q0, m)], h, h, checks, about);
                return [];
            }, q.KeepOnFailure, api, "The mirrored copy must touch the body; check the plane. A body of its own (merge:false): mirror it with 'bodies'.");
            Rename(ctx, o.Main, q.Name);
            return FeatureVerifier.Result(ctx, d, o, resolved: [planeRef.Info("plane")]);
        }, RunOptions.Write(q.Doc), ct);

    // ================================================================== shared helpers

    /// <summary>Tier A plus the tool's own hint on errors that carry none.</summary>
    private static FeatureOutcome Verify(SwContext ctx, IModelDoc2 d, Snapshot before, FeatureSpec spec,
        Func<IFeature, Snapshot, List<string>, IEnumerable<string>>? intent, bool keep, object? api, string hint)
    {
        try
        {
            return FeatureVerifier.Check(ctx, d, before, spec, intent, keep, api);
        }
        catch (SwException ex) when (ex.Hint is null)
        {
            throw new SwException(ex.Code, ex.Message, hint, ex);
        }
    }

    private static void NoOpenSketch(IModelDoc2 d)
    {
        if (d.SketchManager.ActiveSketch is ISketch open)
            throw new SwException(ErrorCodes.SketchState, $"Sketch '{((IFeature)open).Name}' is open.", "Finish it with sketch_finish first.");
    }

    private static void Rename(SwContext ctx, IFeature f, string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;
        f.Name = name;
        if (f.Name != name) ctx.Warn($"Could not rename '{f.Name}' to '{name}' (the name may be in use).");
    }

    private static List<IFace2> FeatureFaces(IFeature f) => ComArgs.Objects<IFace2>((object?)f.GetFaces());

    private static bool SameFace(IFace2 a, IFace2 b) => ReferenceEquals(a, b) || a.IsSame(b);

    /// <summary>Some point on a face (the closest to the origin), for plane offsets.</summary>
    private static Vec3? PointOn(IFace2 f)
    {
        var p = f.ClosestPoint(Vec3.Zero);
        return p.Length >= 3 ? Vec3.From(p) : null;
    }

    /// <summary>The area-weighted centre of the faces' tessellation (S223), null when none could be read.</summary>
    private static Vec3? FacesCentre(IEnumerable<IFace2> faces)
    {
        var sum = Vec3.Zero;
        double weight = 0;
        foreach (var f in faces)
        {
            var tess = ComArgs.Doubles((object?)f.GetTessTriangles(true));
            for (int i = 0; i + 8 < tess.Length; i += 9)
            {
                Vec3 a = Vec3.From(tess, i), b = Vec3.From(tess, i + 3), c = Vec3.From(tess, i + 6);
                double area = (b - a).Cross(c - a).Length / 2;
                sum += (a + b + c) / 3 * area;
                weight += area;
            }
        }
        return weight > 0 ? sum / weight : null;
    }

    /// <summary>
    /// The sense of a circular pattern told by the faces themselves (S223): a thin wall's planes through the axis fit both
    /// senses as infinite planes, so each seed face's interior point is turned by the instances' angles and counted where it
    /// lands on a result face. +1 or -1 when one sense lands more points, else 0.
    /// </summary>
    private static int SenseByPoints(List<Vec3> seedPoints, List<IFace2> resultFaces, Vec3 ap, Vec3 au, double step, int count)
    {
        int Hits(int s) =>
            Sample(count).Where(k => k > 0).Select(k => Rigid.Rotate(ap, au, s * k * step))
                .Sum(x => seedPoints.Count(p => { var q = x.Pt(p); return resultFaces.Any(f => Topology.DistanceToFace(f, q) < PosTol); }));
        int plus = Hits(1), minus = Hits(-1);
        return plus > minus ? 1 : minus > plus ? -1 : 0;
    }

    /// <summary>The component of <paramref name="v"/> perpendicular to the unit vector <paramref name="u"/>.</summary>
    private static Vec3 Radial(Vec3 v, Vec3 u) => v - u * v.Dot(u);

    private static string Pt(Vec3 p) => TopoQuery.Fmt(Units.Mm(p));

    private static string Dir(Vec3 v) => TopoQuery.Fmt(Units.Unit(v.Normalized()));

    private static string Clip(string s, int max) => s.Length <= max ? s : s[..max] + "…";

    internal static string? Norm(string? s) =>
        string.IsNullOrWhiteSpace(s) ? null : s.Trim().ToLowerInvariant().Replace('-', '_').Replace(' ', '_');

    /// <summary>Distinct unit directions.</summary>
    private static List<Vec3> Cluster(List<Vec3> dirs)
    {
        var res = new List<Vec3>();
        foreach (var v in dirs)
            if (!res.Any(r => r.Dot(v) > 1 - 1e-9)) res.Add(v);
        return res;
    }

    private static bool IsCenterline(ISketchSegment s) => s.ConstructionGeometry && s.GetType() == (int)swSketchSegments_e.swSketchLINE;

    /// <summary>A sketch line in model space: start point and unit direction.</summary>
    private static (Vec3 P, Vec3 U) SketchLine(ISketchSegment seg, Xform s2m)
    {
        if (seg.GetType() != (int)swSketchSegments_e.swSketchLINE)
            throw SwException.InvalidArgument($"Sketch segment {seg.GetName()} is not a straight line, so it can't be an axis.");
        var line = (ISketchLine)seg;
        var a = (object?)line.GetStartPoint2() as ISketchPoint;
        var b = (object?)line.GetEndPoint2() as ISketchPoint;
        if (a is null || b is null) throw new SwException(ErrorCodes.Internal, $"Could not read the end points of {seg.GetName()}.");
        var pa = s2m.ApplyPoint(new Vec3(a.X, a.Y, a.Z));
        var pb = s2m.ApplyPoint(new Vec3(b.X, b.Y, b.Z));
        if (pa.DistanceTo(pb) < 1e-12) throw SwException.InvalidArgument($"Sketch line {seg.GetName()} has zero length.");
        return (pa, (pb - pa).Normalized());
    }

    /// <summary>
    /// A bare name that is no feature or plane (e.g. "Line3") means a segment of the profile sketch; segment references
    /// without a sketch name default to the profile sketch (it is closed by then, so "the open sketch" would not work).
    /// </summary>
    private static EntityRef AxisRefFor(IModelDoc2 d, EntityRef a, string profileSketch)
    {
        string? type = Norm(a.Type);
        bool segment = type is "sketch_segment" or "segment" or "sketchsegment";
        bool bareName = type is null && a.Id is null && a.Where is null && a.At is null && !string.IsNullOrWhiteSpace(a.Name) &&
                        EntityResolver.StandardPlane(d, a.Name!) is null && EntityResolver.FeatureByName(d, a.Name!) is null;
        if (!segment && !bareName) return a;
        return new EntityRef { Type = "sketch_segment", Name = a.Name, Sketch = a.Sketch ?? profileSketch, TolMm = a.TolMm, Strict = a.Strict };
    }

    /// <summary>An axis line (point, unit direction) from a reference axis, straight or circular edge, round face or sketch line.</summary>
    private static (Vec3 P, Vec3 U) AxisLine(SwContext ctx, IModelDoc2 d, Resolved r, string? sketchName, string arg, bool allowCircle, bool allowFace)
    {
        switch (r.Obj)
        {
            case IFeature f when f.Specific() is IRefAxis ax:
            {
                var p = ComArgs.Doubles((object?)ax.GetRefAxisParams());
                if (p.Length < 6) throw new SwException(ErrorCodes.Internal, $"Could not read the geometry of {r.Label}.");
                var a = new Vec3(p[0], p[1], p[2]);
                var b = new Vec3(p[3], p[4], p[5]);
                if (a.DistanceTo(b) < 1e-12) throw new SwException(ErrorCodes.Internal, $"{r.Label} has no direction.");
                return (a, (b - a).Normalized());
            }
            case IEdge e:
            {
                var g = Topology.Describe(e);
                if (g.Curve == "line" && g.Direction is Vec3 u) return (g.Start, u);
                if (allowCircle && g.Curve == "circle" && g.Center is Vec3 c && g.Axis is Vec3 ca) return (c, ca);
                throw SwException.InvalidArgument($"'{arg}' ({r.Label}) is a {g.Curve} edge; use a straight{(allowCircle ? " or circular" : "")} edge.");
            }
            case IFace2 face when allowFace:
            {
                var g = Topology.Describe(face);
                if (g.Surface is "cylinder" or "cone" && g.AxisOrigin is Vec3 o && g.Axis is Vec3 fa) return (o, fa);
                throw SwException.InvalidArgument($"'{arg}' ({r.Label}) is a {g.Surface} face; an axis needs a cylindrical or conical face.");
            }
            case ISketchSegment seg:
                return SketchLine(seg, SketchService.SketchToModel(EntityResolver.SketchFor(ctx, d, sketchName)));
        }
        throw SwException.InvalidArgument($"'{arg}' resolved to {r.Label}, which is not an axis.",
            "Use a reference axis {name:'Axis1'}, a straight edge" + (allowFace ? ", a cylindrical face" : "") + " or a sketch centerline.");
    }

    /// <summary>A plane (point, unit normal) from a reference plane or a planar face.</summary>
    private static (Vec3 Q, Vec3 M) PlaneOf(Resolved r)
    {
        switch (r.Obj)
        {
            case IFeature f when f.Specific() is IRefPlane rp:
            {
                var t = ComArgs.Doubles((object?)rp.Transform?.ArrayData);
                if (t.Length < 12) throw new SwException(ErrorCodes.Internal, $"Could not read the frame of {r.Label}.");
                // The plane's normal is the transform's Z row; its origin the translation.
                return (new Vec3(t[9], t[10], t[11]), new Vec3(t[6], t[7], t[8]).Normalized());
            }
            case IFace2 face:
            {
                var g = Topology.Describe(face);
                if (g.Surface != "plane" || g.Normal is not Vec3 n || PointOn(face) is not Vec3 p)
                    throw SwException.InvalidArgument($"{r.Label} is a {g.Surface} face; this needs a plane or a planar face.");
                return (p, n);
            }
        }
        throw SwException.InvalidArgument($"{r.Label} is not a plane or a planar face.");
    }

    /// <summary>The profile sketch: the server's open sketch (closed now), the named one, or the last finished one.</summary>
    private static (IFeature Feature, ISketch Sketch) ProfileSketch(SwContext ctx, IModelDoc2 d, string? name)
    {
        var entry = ctx.DocEntry;
        var sm = d.SketchManager;
        if (sm.ActiveSketch is ISketch open)
        {
            string openName = ((IFeature)open).Name;
            if (entry.ServerSketch != openName)
                throw new SwException(ErrorCodes.SketchState, $"Sketch '{openName}' is open, but this server didn't open it.",
                    "Ask the user to exit the sketch first.");
            if (name is not null && !string.Equals(name, openName, StringComparison.OrdinalIgnoreCase))
                throw new SwException(ErrorCodes.SketchState, $"Sketch '{openName}' is open; finish it before revolving '{name}'.");
            if (open.Is3D()) throw SwException.InvalidArgument("A 3D sketch can't be revolved.");
            sm.InsertSketch(true); // close it: features and mass properties need it closed
            if (sm.ActiveSketch is not null) throw new SwException(ErrorCodes.SketchState, $"Sketch '{openName}' did not close.");
            entry.ServerSketch = null;
            entry.LastSketch = openName;
            name = openName;
        }
        name ??= entry.LastSketch ?? throw SwException.InvalidArgument("No sketch to revolve.",
            "Pass 'sketch' (e.g. \"Sketch1\"), or draw the profile and a centerline with sketch_start / sketch_add first.");
        var feat = EntityResolver.FeatureByName(d, name)
                   ?? throw new SwException(ErrorCodes.EntityNotFound, $"No sketch named '{name}'.", "feature_list shows the sketches.");
        if (feat.Specific() is not ISketch sk || EntityResolver.FeatureKind(feat) != EntityKind.Sketch)
            throw SwException.InvalidArgument($"'{name}' is a {feat.GetTypeName2()}, not a sketch.");
        return (feat, sk);
    }

    /// <summary>The features to pattern or mirror, by name (solid features with faces), de-duplicated.</summary>
    private static List<IFeature> Seeds(IModelDoc2 d, IReadOnlyList<string>? names, string arg)
    {
        if (names is null || names.Count == 0)
            throw SwException.InvalidArgument($"'{arg}' must name at least one feature, e.g. [\"Boss-Extrude2\"].", "feature_list shows the feature names.");
        if (names.Count > 50) throw SwException.InvalidArgument($"At most 50 features per call (got {names.Count}).");
        var list = new List<IFeature>();
        for (int i = 0; i < names.Count; i++)
        {
            string n = names[i]?.Trim() ?? "";
            if (n.Length == 0) throw SwException.InvalidArgument($"{arg}[{i}] is empty.");
            var f = EntityResolver.FeatureByName(d, n)
                    ?? throw new SwException(ErrorCodes.EntityNotFound, $"No feature named '{n}'.", "feature_list shows the names (Hole Wizard names contain Ø).");
            var kind = EntityResolver.FeatureKind(f);
            if (kind != EntityKind.Feature)
                throw SwException.InvalidArgument($"'{f.Name}' is a {EntityResolver.KindName(kind)}; '{arg}' takes solid features such as Boss-Extrude2 or Cut-Extrude1.");
            if (f.GetFaceCount() == 0) throw SwException.InvalidArgument($"'{f.Name}' ({f.GetTypeName2()}) has no faces to copy.");
            if (list.Any(x => x.GetID() == f.GetID())) continue;
            list.Add(f);
        }
        return list;
    }

    private static void SelectSeeds(IModelDoc2 d, List<IFeature> seeds, int mark)
    {
        foreach (var f in seeds)
            if (!f.Select2(true, mark))
                throw new SwException(ErrorCodes.FeatureFailed, $"Could not select feature '{f.Name}'.");
    }

    // ------------------------------------------------------------------ instance positions (Tier B of patterns and mirror)

    /// <summary>
    /// A face's position-defining geometry: a plane (unit normal, a point on it), a cylinder (axis, a point on the axis,
    /// radius) or a sphere (center, radius). Instances of a pattern are the seed faces moved by the pattern transforms.
    /// </summary>
    private readonly record struct FaceSig(char Kind, Vec3 A, Vec3 P, double R);

    private sealed record Hypothesis(int S1, int S2, int Matched, int Total);

    private static List<FaceSig> Signatures(IEnumerable<IFace2> faces, out double area)
    {
        var list = new List<FaceSig>();
        area = 0;
        foreach (var f in faces)
        {
            area += f.GetArea();
            var g = Topology.Describe(f);
            switch (g.Surface)
            {
                case "plane" when g.Normal is Vec3 n && PointOn(f) is Vec3 p:
                    list.Add(new FaceSig('p', n, p, 0));
                    break;
                case "cylinder" when g.Axis is Vec3 a && g.AxisOrigin is Vec3 o && g.Radius is double r:
                    list.Add(new FaceSig('c', a, o, r));
                    break;
                case "sphere" when g.AxisOrigin is Vec3 c && g.Radius is double sr:
                    list.Add(new FaceSig('s', Vec3.Zero, c, sr));
                    break;
            }
        }
        return list;
    }

    private static bool CanCheckPositions(List<FaceSig> seed, List<IFace2> resultFaces, List<string> checks)
    {
        if (seed.Count == 0) { checks.Add("instance positions not checked (the seed has no planar, cylindrical or spherical faces)"); return false; }
        if (resultFaces.Count > MaxSignatureFaces) { checks.Add($"instance positions not checked ({resultFaces.Count} faces)"); return false; }
        return true;
    }

    private static FaceSig Apply(FaceSig s, Rigid x) => s.Kind switch
    {
        'p' or 'c' => s with { A = x.Dir(s.A), P = x.Pt(s.P) },
        _ => s with { P = x.Pt(s.P) },
    };

    private static bool Same(FaceSig a, FaceSig b)
    {
        if (a.Kind != b.Kind) return false;
        return a.Kind switch
        {
            'p' => a.A.Dot(b.A) > 1 - 1e-9 && Math.Abs(a.A.Dot(b.P - a.P)) < PosTol,
            'c' => Math.Abs(a.R - b.R) < RadiusTol && a.A.IsParallelTo(b.A, 1e-6) && Radial(b.P - a.P, a.A.Normalized()).Length < PosTol,
            _ => Math.Abs(a.R - b.R) < RadiusTol && a.P.DistanceTo(b.P) < PosTol,
        };
    }

    /// <summary>How many (instance transform, seed face) pairs have a matching face in the result.</summary>
    private static (int Matched, int Total) Score(List<FaceSig> seed, List<FaceSig> result, IEnumerable<Rigid> transforms)
    {
        int matched = 0, total = 0;
        foreach (var x in transforms)
            foreach (var s in seed)
            {
                total++;
                var t = Apply(s, x);
                if (result.Any(r => Same(t, r))) matched++;
            }
        return (matched, total);
    }

    /// <summary>The best-scoring hypothesis; ties keep the earlier (the intended) one.</summary>
    private static Hypothesis BestOf(List<Hypothesis> hs) => hs.Aggregate((best, h) => h.Matched > best.Matched ? h : best);

    private static void PositionsCheck(SwContext ctx, Hypothesis h, List<string> checks, string what, string? emptyNote = null)
    {
        checks.Add($"instance faces at the expected positions: {h.Matched}/{h.Total} ({what})");
        if (h.Matched < h.Total) ctx.Warn(NotFoundWarning(h.Matched, h.Total, emptyNote));
    }

    /// <summary>S167: the not-found line; <paramref name="emptyNote"/> (<see cref="EmptyNote"/>) names the instances that formed nothing.</summary>
    internal static string NotFoundWarning(int matched, int total, string? emptyNote = null) =>
        FormattableString.Invariant($"{total - matched} of {total} instance faces were not found where expected ") +
        (emptyNote is null ? "(instances may merge with each other or the body)." : $"({emptyNote}; other instances may merge with each other or the body).");

    /// <summary>S167: the instance places (1-based; a grid as (i, j)) that formed nothing, as a phrase for the check lines.</summary>
    internal static string EmptyNote(IReadOnlyList<(int I, int J)> places, bool grid) =>
        $"{(places.Count == 1 ? "place" : "places")} {EmptyPlaces(places, grid)} formed nothing"; // places are ints: no culture in them

    /// <summary>
    /// The volume change (m³) per pattern instance (compare it with the seed's own change). S125: the <paramref name="empty"/>
    /// instances that formed nothing are named by <paramref name="emptyNote"/> and left out of the average (places as
    /// dimension_set's warning counts them, the seed being place 1; a grid as (i, j)). S326: none is given when some left no
    /// face of their own and what they changed could not be read (<paramref name="untold"/>). S331: nor when the point limits
    /// left <paramref name="unlooked"/> of them not looked at.
    /// </summary>
    internal static string PerInstance(double volume, int instances, int empty = 0, string? emptyNote = null, bool untold = false, int unlooked = 0)
    {
        if (unlooked > 0)
            return FormattableString.Invariant($"volume change {Units.Mm3(volume)} mm³ over {instances} instance(s), none given per instance: only {instances - unlooked} of them were looked at") +
                   (emptyNote is null ? "" : $"; {emptyNote}");
        if (untold)
            return FormattableString.Invariant($"volume change {Units.Mm3(volume)} mm³ over {instances} instance(s), none given per instance: some left no face of their own") +
                   " (hidden by another copy or the body, or not formed)" + (emptyNote is null ? "" : $"; {emptyNote}");
        string tail = emptyNote is null ? $"({instances} instance(s))"
            : $"({instances - empty} of {instances} instance(s); {LeftOut(emptyNote)})";
        return FormattableString.Invariant($"volume change per instance {Units.Mm3(volume / Math.Max(1, instances - empty))} mm³ {tail}");
    }

    /// <summary>
    /// The area and position lines of a pattern or mirror. Instances are congruent copies of the seed, so their faces' total
    /// area is (instances × the seed's) unless they merge. S217: where the area or a position is off, copies found whole on
    /// the body (<see cref="CopiesWhole"/>) are said to coincide with what is there, in the checks; any other keeps its warnings.
    /// </summary>
    /// <param name="copies">The instances' transforms: all of them, or (true) without the <paramref name="empty"/> that formed nothing. A sample of a large pattern.</param>
    /// <param name="every">The transforms of every instance, not a sample.</param>
    /// <param name="placed">The faces found over the places, those that formed nothing among them; <paramref name="h"/> over those that formed.</param>
    private static void CopiesCheck(SwContext ctx, IModelDoc2 d, SeedFaces? seed, double seedArea, double resArea, int instances, int empty,
        Func<bool, List<Rigid>> copies, Func<List<Rigid>> every, Hypothesis placed, Hypothesis h, List<string> checks, string what, string? emptyNote = null)
    {
        int formed = instances - empty;
        string whatAll = what;
        if (empty > 0) what += "; places that formed nothing left out"; // S347: of the faces counted
        string? area = AreaWarning(seedArea, resArea, formed, emptyNote);
        if (h.Matched == h.Total && empty > 0 && placed.Matched < placed.Total)
        {
            // S347: only places that formed nothing miss faces. S217: a copy whole at every place was there already, no fault.
            if (CopiesWhole(d, seed, every()))
            {
                if (area is not null) checks.Add(CoincideNote(resArea / (seedArea * formed), formed, seed!.SharedCount, emptyNote));
                checks.Add($"instance faces at the expected positions: {placed.Total}/{placed.Total} ({whatAll}; {placed.Total - placed.Matched} of them coincide with geometry already there)");
                return;
            }
            ctx.Warn(NothingWarning(emptyNote!));
        }
        if (area is null && h.Matched == h.Total) { PositionsCheck(ctx, h, checks, what); return; }
        // A large pattern's positions are sampled: its copies are not all known to be whole.
        var all = copies(false);
        bool whole = all.Count == instances && CopiesWhole(d, seed, all);
        bool wholeFormed = whole || (area is not null && empty > 0 && all.Count == instances && CopiesWhole(d, seed, copies(true)));
        if (area is not null && wholeFormed)
            checks.Add(CoincideNote(resArea / (seedArea * formed), formed, seed!.SharedCount, emptyNote));
        else if (area is not null) ctx.Warn(area);
        if (whole && h.Matched < h.Total)
            checks.Add($"instance faces at the expected positions: {h.Total}/{h.Total} ({what}; {h.Total - h.Matched} of them coincide with geometry already there)");
        else PositionsCheck(ctx, h, checks, what, emptyNote);
    }

    /// <summary>S347: the warning of places that formed nothing, where every face of the others was found.</summary>
    private static string NothingWarning(string emptyNote) => $"{emptyNote} (off the body, or what they would make is there already).";

    /// <summary>S347: <see cref="EmptyNote"/> (or "2 formed nothing") with the verb its number of places takes.</summary>
    internal static string LeftOut(string emptyNote) =>
        emptyNote + (emptyNote.StartsWith("place ", StringComparison.Ordinal) || emptyNote.StartsWith("1 ", StringComparison.Ordinal) ? " and is" : " and are") + " left out";

    /// <summary>S167: the area line over the instances that formed (<paramref name="instances"/>), the empty ones named; null when the area is as many copies as that.</summary>
    internal static string? AreaWarning(double seedArea, double resArea, int instances, string? emptyNote = null)
    {
        if (seedArea <= 0 || instances <= 0) return null;
        double ratio = resArea / (seedArea * instances);
        return Math.Abs(ratio - 1) > 1e-3
            ? FormattableString.Invariant($"The new faces' area is {Math.Round(ratio, 3)} x {instances} seed copies") +
              (emptyNote is null ? "" : $" ({LeftOut(emptyNote)})") + ": instances overlap, merge or are clipped."
            : null;
    }

    /// <summary>A mirror whose faces all matched: the copy's area against the seed's, as a check rather than a warning.</summary>
    private static void AreaNote(List<string> checks, double seedArea, double resArea)
    {
        if (seedArea <= 0) return;
        double ratio = resArea / seedArea;
        if (Math.Abs(ratio - 1) > 1e-3)
            checks.Add($"the copy's faces have {Math.Round(ratio, 3)} x the seed's area: faces merge differently from the seed's; the instance faces match");
    }

    /// <summary>A rigid motion (rotation or reflection matrix plus translation) acting on column vectors.</summary>
    private sealed class Rigid
    {
        private readonly double[] _m; // 3x3 row-major
        private readonly Vec3 _t;

        private Rigid(double[] m, Vec3 t)
        {
            _m = m;
            _t = t;
        }

        public Vec3 Dir(Vec3 v) => new(_m[0] * v.X + _m[1] * v.Y + _m[2] * v.Z, _m[3] * v.X + _m[4] * v.Y + _m[5] * v.Z,
            _m[6] * v.X + _m[7] * v.Y + _m[8] * v.Z);

        public Vec3 Pt(Vec3 p) => Dir(p) + _t;

        public static Rigid Translate(Vec3 t) => new([1, 0, 0, 0, 1, 0, 0, 0, 1], t);

        /// <summary>Rotation by <paramref name="angle"/> (right hand) about the line through <paramref name="c"/> along <paramref name="axis"/>.</summary>
        public static Rigid Rotate(Vec3 c, Vec3 axis, double angle)
        {
            var u = axis.Normalized();
            double cs = Math.Cos(angle), sn = Math.Sin(angle), k = 1 - cs;
            double[] m =
            [
                cs + u.X * u.X * k, u.X * u.Y * k - u.Z * sn, u.X * u.Z * k + u.Y * sn,
                u.Y * u.X * k + u.Z * sn, cs + u.Y * u.Y * k, u.Y * u.Z * k - u.X * sn,
                u.Z * u.X * k - u.Y * sn, u.Z * u.Y * k + u.X * sn, cs + u.Z * u.Z * k,
            ];
            var r = new Rigid(m, Vec3.Zero);
            return new Rigid(m, c - r.Dir(c));
        }

        /// <summary>The motion back: the matrix is orthogonal (a rotation or a reflection), so its transpose undoes it.</summary>
        public Rigid Inverse()
        {
            var back = new Rigid([_m[0], _m[3], _m[6], _m[1], _m[4], _m[7], _m[2], _m[5], _m[8]], Vec3.Zero);
            return new Rigid(back._m, back.Dir(_t) * -1);
        }

        /// <summary>Reflection about the plane through <paramref name="q"/> with normal <paramref name="normal"/>.</summary>
        public static Rigid Reflect(Vec3 q, Vec3 normal)
        {
            var n = normal.Normalized();
            double[] m =
            [
                1 - 2 * n.X * n.X, -2 * n.X * n.Y, -2 * n.X * n.Z,
                -2 * n.Y * n.X, 1 - 2 * n.Y * n.Y, -2 * n.Y * n.Z,
                -2 * n.Z * n.X, -2 * n.Z * n.Y, 1 - 2 * n.Z * n.Z,
            ];
            return new Rigid(m, n * (2 * q.Dot(n)));
        }
    }
}

// ====================================================================== hole planning (pure)

/// <summary>One HoleWizard5 call and what its result must show. Lengths in mm; <see cref="Values"/> in API units.</summary>
internal sealed record HoleCall
{
    /// <summary>drill | clearance | counterbore | countersink | tapped.</summary>
    public required string Kind { get; init; }
    public required int GenericType { get; init; }
    public required int Standard { get; init; }
    public required int Fastener { get; init; }
    public required string Size { get; init; }
    public required int EndType { get; init; }
    /// <summary>The diameter passed to the API: drill, clearance (fit) or tap-drill diameter.</summary>
    public required double DiameterMm { get; init; }
    /// <summary>Blind depth; null = through all.</summary>
    public double? DepthMm { get; init; }
    /// <summary>Value1..Value12 (meters / radians); unused slots are -1 (zeros give a wrong hole).</summary>
    public required double[] Values { get; init; }
    /// <summary>Accepted diameter of the main cylinder (a clearance fit range, else the diameter itself).</summary>
    public required double MinDiameterMm { get; init; }
    public required double MaxDiameterMm { get; init; }
    public double? CboreDiameterMm { get; init; }
    public double? CboreDepthMm { get; init; }
    public double? CsinkDiameterMm { get; init; }
    public double? CsinkAngleDeg { get; init; }
}

/// <summary>
/// Turns feature_hole arguments into Hole Wizard calls. Verified live: the ANSI-metric drill-size recipe. Best guesses:
/// ISO/inch drills, clearance (ISO 273 diameters), counterbore and countersink (Value1/Value2 = diameter and
/// depth/angle), and the tapped hole (experimental; by default it is made as its tap-drill hole).
/// </summary>
internal sealed record HolePlan(HoleCall Primary, HoleCall? Fallback, string? Note)
{
    private static readonly double[] Unused = Enumerable.Repeat(-1.0, 12).ToArray();

    /// <summary>ISO 273 clearance holes for metric screws: close (fine), normal (medium), loose (coarse), mm.</summary>
    internal static readonly IReadOnlyDictionary<double, (double Close, double Normal, double Loose)> Clearance =
        new Dictionary<double, (double, double, double)>
        {
            [1.6] = (1.7, 1.8, 2.0), [2] = (2.2, 2.4, 2.6), [2.5] = (2.7, 2.9, 3.1), [3] = (3.2, 3.4, 3.6), [3.5] = (3.7, 3.9, 4.2),
            [4] = (4.3, 4.5, 4.8), [5] = (5.3, 5.5, 5.8), [6] = (6.4, 6.6, 7.0), [8] = (8.4, 9.0, 10.0), [10] = (10.5, 11.0, 12.0),
            [12] = (13.0, 13.5, 14.5), [14] = (15.0, 15.5, 16.5), [16] = (17.0, 17.5, 18.5), [18] = (19.0, 20.0, 21.0),
            [20] = (21.0, 22.0, 24.0), [22] = (23.0, 24.0, 26.0), [24] = (25.0, 26.0, 28.0), [27] = (28.0, 30.0, 32.0),
            [30] = (31.0, 33.0, 35.0), [33] = (34.0, 36.0, 38.0), [36] = (37.0, 39.0, 42.0),
        };

    /// <summary>ISO metric coarse thread pitches, mm.</summary>
    internal static readonly IReadOnlyDictionary<double, double> CoarsePitch = new Dictionary<double, double>
    {
        [1.6] = 0.35, [2] = 0.4, [2.5] = 0.45, [3] = 0.5, [3.5] = 0.6, [4] = 0.7, [5] = 0.8, [6] = 1.0, [8] = 1.25, [10] = 1.5,
        [12] = 1.75, [14] = 2.0, [16] = 2.0, [18] = 2.5, [20] = 2.5, [22] = 2.5, [24] = 3.0, [27] = 3.0, [30] = 3.5, [33] = 3.5, [36] = 4.0,
    };

    /// <summary>Counterbores for ISO 4762 socket head cap screws (DIN 974-1 style): diameter, depth, mm.</summary>
    internal static readonly IReadOnlyDictionary<double, (double D, double Depth)> Counterbore = new Dictionary<double, (double, double)>
    {
        [1.6] = (3.5, 1.8), [2] = (4.4, 2.3), [2.5] = (5.5, 2.9), [3] = (6.5, 3.4), [4] = (8.0, 4.4), [5] = (10.0, 5.4), [6] = (11.0, 6.4),
        [8] = (15.0, 8.6), [10] = (18.0, 10.6), [12] = (20.0, 12.6), [14] = (24.0, 14.6), [16] = (26.0, 16.6), [18] = (30.0, 18.6),
        [20] = (33.0, 20.6), [22] = (36.0, 22.8), [24] = (40.0, 24.8), [27] = (46.0, 27.8), [30] = (50.0, 30.8), [33] = (54.0, 33.8),
        [36] = (58.0, 36.8),
    };

    /// <summary>90° countersinks for ISO 10642 countersunk socket screws: top diameter, mm.</summary>
    internal static readonly IReadOnlyDictionary<double, double> Countersink = new Dictionary<double, double>
    {
        [3] = 6.9, [4] = 9.2, [5] = 11.4, [6] = 13.7, [8] = 18.1, [10] = 22.6, [12] = 27.1, [14] = 31.0, [16] = 33.8, [20] = 40.5,
    };

    public static HolePlan Parse(string? type, string? standard, string? size, double? diameterMm, string? fit, string? end, double? depthMm,
        bool experimental)
    {
        string kind = PartFeatureService.Norm(type) switch
        {
            null or "drill" or "simple" or "plain" => "drill",
            "clearance" or "clearance_hole" => "clearance",
            "counterbore" or "cbore" or "counter_bore" => "counterbore",
            "countersink" or "csink" or "counter_sink" => "countersink",
            "tapped" or "tap" or "threaded" => "tapped",
            _ => throw SwException.InvalidArgument($"Unknown hole type '{type}'.", "Use drill, clearance, counterbore, countersink or tapped."),
        };
        string std = PartFeatureService.Norm(standard) switch
        {
            null or "ansi_metric" or "ansimetric" or "metric" => "ansi_metric",
            "iso" => "iso",
            "ansi_inch" or "ansiinch" or "inch" => "ansi_inch",
            _ => throw SwException.InvalidArgument($"Unknown standard '{standard}'.", "Use ansi_metric (default), iso or ansi_inch."),
        };
        string fitName = PartFeatureService.Norm(fit) switch
        {
            null or "normal" or "medium" => "normal",
            "close" or "fine" => "close",
            "loose" or "coarse" => "loose",
            _ => throw SwException.InvalidArgument($"Unknown fit '{fit}'.", "Use close, normal or loose."),
        };
        string endName = PartFeatureService.Norm(end) switch
        {
            null or "blind" => "blind",
            "through_all" or "through" or "thru_all" or "thru" => "through_all",
            _ => throw SwException.InvalidArgument($"Unknown end '{end}'.", "Use blind (with depthMm) or through_all."),
        };
        double? depth = null;
        if (endName == "blind")
        {
            if (depthMm is not double dm || !double.IsFinite(dm) || dm <= 0)
                throw SwException.InvalidArgument("end 'blind' needs depthMm > 0 (the depth of the full-diameter part, without the drill tip).",
                    "Or pass end: through_all.");
            depth = dm;
        }
        if (diameterMm is double dd && (!double.IsFinite(dd) || dd <= 0 || dd > 500))
            throw SwException.InvalidArgument($"diameterMm must be a positive diameter in mm (got {dd}).");
        // VERIFIED live: HoleWizard5 returns nothing with swEndCondThroughAll (1) whatever the depth; swEndCondThroughAllBoth (9)
        // makes the through-all hole (there is no material on the other side of the start face).
        int endType = endName == "blind" ? (int)swEndConditions_e.swEndCondBlind : (int)swEndConditions_e.swEndCondThroughAllBoth;
        int stdIndex = std switch
        {
            "iso" => (int)swWzdHoleStandards_e.swStandardISO,
            "ansi_inch" => (int)swWzdHoleStandards_e.swStandardAnsiInch,
            _ => (int)swWzdHoleStandards_e.swStandardAnsiMetric,
        };

        if (kind == "drill")
        {
            double dia = diameterMm ?? DrillSize(size)
                ?? throw SwException.InvalidArgument("A drill hole needs diameterMm (or size like \"Ø6\").");
            if (diameterMm is double given && DrillSize(size) is double fromSize && Math.Abs(given - fromSize) > 1e-9)
                throw SwException.InvalidArgument($"size '{size}' and diameterMm {given} disagree.", "Pass one of them.");
            string sizeName = std == "ansi_inch" && !string.IsNullOrWhiteSpace(size) && DrillSize(size) is null ? size!.Trim() : DrillName(dia);
            int fastener = std switch
            {
                "iso" => (int)swWzdHoleStandardFastenerTypes_e.swStandardISODrillSizes,
                "ansi_inch" => (int)swWzdHoleStandardFastenerTypes_e.swStandardAnsiInchAllDrillSizes,
                _ => (int)swWzdHoleStandardFastenerTypes_e.swStandardAnsiMetricDrillSizes,
            };
            return new HolePlan(Drill(dia, depth, endType, stdIndex, fastener, sizeName, "drill"), null,
                std == "ansi_metric" ? null : $"Drill holes in the {std} standard are not verified yet (the ANSI-metric recipe is); the geometry was checked.");
        }

        if (std == "ansi_inch")
            throw new SwException(ErrorCodes.NotSupported, $"{kind} holes in ansi_inch are not supported yet.",
                "Use ansi_metric or iso with a metric size (\"M5\"), or a drill hole with diameterMm.");
        var (major, pitch) = MetricSize(size)
            ?? throw SwException.InvalidArgument($"A {kind} hole needs a metric size like \"M5\"{(kind == "tapped" ? " or \"M6x0.75\"" : "")} (got '{size}').");
        if (!Clearance.TryGetValue(major, out var cl))
            throw SwException.InvalidArgument($"Size M{F(major)} is not in the table (M1.6 to M36).", "Use a drill hole with diameterMm for other sizes.");
        double fitDia = fitName switch { "close" => cl.Close, "loose" => cl.Loose, _ => cl.Normal };
        string sizeLabel = $"M{F(major)}";

        switch (kind)
        {
            case "clearance":
            {
                double dia = diameterMm ?? fitDia;
                var call = new HoleCall
                {
                    Kind = kind, GenericType = (int)swWzdGeneralHoleTypes_e.swWzdHole, Standard = stdIndex,
                    Fastener = std == "iso" ? (int)swWzdHoleStandardFastenerTypes_e.swStandardISOScrewClearances
                        : (int)swWzdHoleStandardFastenerTypes_e.swStandardAnsiMetricScrewClearances,
                    Size = sizeLabel, EndType = endType, DiameterMm = dia, DepthMm = depth, Values = Unused,
                    MinDiameterMm = diameterMm ?? cl.Close, MaxDiameterMm = diameterMm ?? cl.Loose,
                };
                return new HolePlan(call, null, null); // live-verified (diameter and faces)
            }
            case "counterbore":
            {
                if (!Counterbore.TryGetValue(major, out var cb)) throw SwException.InvalidArgument($"No counterbore size for M{F(major)}.");
                double dia = diameterMm ?? fitDia;
                var v = (double[])Unused.Clone();
                v[0] = Units.M(cb.D);     // Value1: counterbore diameter
                v[1] = Units.M(cb.Depth); // Value2: counterbore depth
                var call = new HoleCall
                {
                    Kind = kind, GenericType = (int)swWzdGeneralHoleTypes_e.swWzdCounterBore, Standard = stdIndex,
                    Fastener = std == "iso" ? (int)swWzdHoleStandardFastenerTypes_e.swStandardISOSocketHeadCap
                        : (int)swWzdHoleStandardFastenerTypes_e.swStandardAnsiMetricSocketHeadCapScrew,
                    Size = sizeLabel, EndType = endType, DiameterMm = dia, DepthMm = depth, Values = v,
                    MinDiameterMm = diameterMm ?? cl.Close, MaxDiameterMm = diameterMm ?? cl.Loose, CboreDiameterMm = cb.D, CboreDepthMm = cb.Depth,
                };
                return new HolePlan(call, null, null); // live-verified (diameter and faces)
            }
            case "countersink":
            {
                if (!Countersink.TryGetValue(major, out var cs)) throw SwException.InvalidArgument($"No countersink size for M{F(major)} (M3 to M20).");
                double dia = diameterMm ?? fitDia;
                var v = (double[])Unused.Clone();
                v[0] = Units.M(cs);   // Value1: countersink diameter
                v[1] = Units.Rad(90); // Value2: countersink angle
                var call = new HoleCall
                {
                    Kind = kind, GenericType = (int)swWzdGeneralHoleTypes_e.swWzdCounterSink, Standard = stdIndex,
                    Fastener = std == "iso" ? (int)swWzdHoleStandardFastenerTypes_e.swStandardISOSocketCTSKFlatHead
                        : (int)swWzdHoleStandardFastenerTypes_e.swStandardAnsiMetricFlatSocket82,
                    Size = sizeLabel, EndType = endType, DiameterMm = dia, DepthMm = depth, Values = v,
                    MinDiameterMm = diameterMm ?? cl.Close, MaxDiameterMm = diameterMm ?? cl.Loose, CsinkDiameterMm = cs, CsinkAngleDeg = 90,
                };
                return new HolePlan(call, null, null); // live-verified (diameter and faces)
            }
            default: // tapped
            {
                double p = pitch ?? CoarsePitch[major];
                double tapDrill = diameterMm ?? Math.Round(major - p, 2);
                if (tapDrill >= major) throw SwException.InvalidArgument($"The tap drill (Ø{F(tapDrill)}) must be smaller than the thread (M{F(major)}).");
                var drill = Drill(tapDrill, depth, endType, (int)swWzdHoleStandards_e.swStandardAnsiMetric,
                    (int)swWzdHoleStandardFastenerTypes_e.swStandardAnsiMetricDrillSizes, DrillName(tapDrill), "tapped");
                if (!experimental)
                    return new HolePlan(drill, null,
                        $"Tapped M{F(major)}x{F(p)}: made as the Ø{F(tapDrill)} mm tap-drill hole without thread geometry (the Hole Wizard tapped-hole " +
                        "recipe is unverified; SWMCP_EXPERIMENTAL=1 tries it).");
                var v = (double[])Unused.Clone();
                double l = Units.M(depth ?? 2 * major);
                v[0] = l;                   // best guess, mirrors the one call that produced a tap drill: thread depth,
                v[1] = Units.M(tapDrill);   // tap-drill diameter,
                v[2] = l;                   // tap-drill depth
                var tap = drill with
                {
                    GenericType = (int)swWzdGeneralHoleTypes_e.swWzdTap,
                    Standard = stdIndex,
                    Fastener = std == "iso" ? (int)swWzdHoleStandardFastenerTypes_e.swStandardISOTappedHole
                        : (int)swWzdHoleStandardFastenerTypes_e.swStandardAnsiMetricTappedHole,
                    Size = $"M{F(major)}x{F(p)}",
                    Values = v,
                };
                return new HolePlan(tap, drill, "Tapped holes use an experimental Hole Wizard recipe; check the faces (thread depth may differ).");
            }
        }
    }

    private static HoleCall Drill(double dia, double? depth, int endType, int std, int fastener, string size, string kind) => new()
    {
        Kind = kind, GenericType = (int)swWzdGeneralHoleTypes_e.swWzdHole, Standard = std, Fastener = fastener, Size = size,
        EndType = endType, DiameterMm = dia, DepthMm = depth, Values = Unused, MinDiameterMm = dia, MaxDiameterMm = dia,
    };

    /// <summary>Hole Wizard drill-size names: "Ø6.0", "Ø6.6", "Ø6.25". The Ø must be U+00D8 (feature names contain it too).</summary>
    internal static string DrillName(double dia) => "Ø" + dia.ToString("0.0##", CultureInfo.InvariantCulture);

    /// <summary>"Ø6", "Ø6.0", "⌀6", "6", "6mm" → 6; anything else → null.</summary>
    internal static double? DrillSize(string? size)
    {
        if (string.IsNullOrWhiteSpace(size)) return null;
        var m = Regex.Match(size.Trim(), @"^[Øø⌀]?\s*(\d+(?:\.\d+)?)\s*(?:mm)?$", RegexOptions.IgnoreCase);
        return m.Success ? double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) : null;
    }

    /// <summary>"M5" → (5, null); "M6x0.75" → (6, 0.75); anything else → null.</summary>
    internal static (double Major, double? Pitch)? MetricSize(string? size)
    {
        if (string.IsNullOrWhiteSpace(size)) return null;
        var m = Regex.Match(size.Trim(), @"^M\s*(\d+(?:\.\d+)?)\s*(?:[x×*]\s*(\d+(?:\.\d+)?))?$", RegexOptions.IgnoreCase);
        if (!m.Success) return null;
        double major = double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
        double? pitch = m.Groups[2].Success ? double.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) : null;
        if (pitch is <= 0) return null;
        return (major, pitch);
    }

    private static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
}
