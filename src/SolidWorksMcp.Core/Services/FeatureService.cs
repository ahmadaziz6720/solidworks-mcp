using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Verify;

namespace SolidWorksMcp.Core.Services;

/// <summary>Extrude options (validated by the tool layer's types; checked again here).</summary>
public sealed record ExtrudeRequest
{
    public string? Doc { get; init; }
    public string? Sketch { get; init; }
    public bool Cut { get; init; }
    /// <summary>blind | through_all | through_all_both | mid_plane.</summary>
    public string End { get; init; } = "blind";
    public double? DepthMm { get; init; }
    /// <summary>normal | reverse | auto | "+y" | "x,y,z".</summary>
    public string? Direction { get; init; }
    public bool Merge { get; init; } = true;
    public double? DraftDeg { get; init; }
    public bool DraftOutward { get; init; }
    public string? Name { get; init; }
    public bool KeepOnFailure { get; init; }
}

/// <summary>Part features: extrude (boss/cut) and fillet in M0. Every call is verified and rolled back on failure.</summary>
public sealed partial class FeatureService(SwSession session)
{
    private static readonly FeatureSpec BossSpec = new("feature_extrude", ["Extrusion", "ICE", "Boss", "BossThin"], VolumeRule.Increase);
    private static readonly FeatureSpec CutSpec = new("feature_extrude", ["Cut", "ICE", "CutThin"], VolumeRule.Decrease);
    private static readonly FeatureSpec FilletSpec = new("feature_fillet", ["Fillet"], VolumeRule.Change);

    // ------------------------------------------------------------------ extrude

    public Task<FeatureResult> ExtrudeAsync(ExtrudeRequest q, CancellationToken ct = default) =>
        session.RunAsync("feature_extrude", ctx =>
        {
            var d = (IModelDoc2)ctx.Part();
            var entry = ctx.DocEntry;
            string end = (q.End ?? "blind").Trim().ToLowerInvariant();
            if (end is not ("blind" or "through_all" or "through_all_both" or "mid_plane"))
                throw SwException.InvalidArgument($"end '{q.End}' is not supported.", "Use blind, through_all, through_all_both or mid_plane.");
            double depth = 0;
            if (end is "blind" or "mid_plane")
            {
                if (q.DepthMm is not double dm || !double.IsFinite(dm) || dm <= 0)
                    throw SwException.InvalidArgument($"end '{end}' needs depthMm > 0.");
                depth = Units.M(dm);
            }
            if (q.DraftDeg is double dd && (!double.IsFinite(dd) || dd < 0 || dd >= 89))
                throw SwException.InvalidArgument("draftDeg must be between 0 and 89.");

            // The profile: the server's open sketch (closed first), else the named one, else the last one finished.
            var (sketchFeat, sketch) = ProfileSketch(ctx, d, q.Sketch);
            var contours = SketchService.Contours(sketch);
            if (contours.ProfileContours == 0)
                throw SwException.InvalidArgument($"Sketch '{sketchFeat.Name}' has no closed contour ({contours.Status}{(contours.Problem is null ? "" : ", " + contours.Problem)}).",
                    "Close the profile (rectangle, circle, closed polyline) before extruding.");

            var s2m = SketchService.SketchToModel(sketch);
            var origin = s2m.ApplyPoint(Vec3.Zero);
            var normal = s2m.ApplyVector(Vec3.UnitX).Cross(s2m.ApplyVector(Vec3.UnitY)).Normalized();
            var before = Snapshot.Take(d);
            var (alongNormal, oblique) = ResolveDirection(q, normal, origin, before, end);
            var capNormal = alongNormal ? normal : -normal;
            var dirModel = oblique ?? capNormal;
            // API flag: bosses go along the sketch normal by default; cuts go against it by default.
            bool dirFlag = q.Cut ? alongNormal : !alongNormal;

            bool sd = end != "through_all_both";
            int t1 = end switch
            {
                "blind" => (int)swEndConditions_e.swEndCondBlind,
                "mid_plane" => (int)swEndConditions_e.swEndCondMidPlane,
                _ => (int)swEndConditions_e.swEndCondThroughAll,
            };
            int t2 = end == "through_all_both" ? (int)swEndConditions_e.swEndCondThroughAll : (int)swEndConditions_e.swEndCondBlind;
            bool draft = q.DraftDeg is > 0;
            double draftRad = draft ? Units.Rad(q.DraftDeg!.Value) : 0;

            // A direction off the normal: a 3D sketch line along it, made the extrude's direction reference (S53).
            ISketchSegment? dirLine = oblique is Vec3 ov ? DirectionLine(d, origin, ov) : null;

            d.ClearSelection2(true);
            if (!sketchFeat.Select2(false, 0))
                throw new SwException(ErrorCodes.FeatureFailed, $"Could not select sketch '{sketchFeat.Name}'.");
            var fm = d.FeatureManager;
            object? api = q.Cut
                ? fm.FeatureCut4(sd, false, dirFlag, t1, t2, depth, depth, draft, false, q.DraftOutward, false, draftRad, 0,
                    false, false, false, false, false, true, true, true, true, false,
                    (int)swStartConditions_e.swStartSketchPlane, 0, false, false)
                : fm.FeatureExtrusion3(sd, false, dirFlag, t1, t2, depth, depth, draft, false, q.DraftOutward, false, draftRad, 0,
                    false, false, false, false, q.Merge, true, true,
                    (int)swStartConditions_e.swStartSketchPlane, 0, false);
            d.ClearSelection2(true);
            if (dirLine is not null && api is IFeature made)
            {
                try { SetDirectionReference(d, made, dirLine, dirModel); }
                catch (SwException ex) { throw new SwException(ex.Code, ex.Message + " " + FeatureVerifier.Rollback(ctx, d, before), ex.Hint, ex); }
            }

            var profile = sketch.Points().Select(sp => s2m.ApplyPoint(new Vec3(sp.X, sp.Y, sp.Z))).ToList();
            var o = FeatureVerifier.Check(ctx, d, before, q.Cut ? CutSpec : BossSpec,
                (main, after, checks) => ExtrudeIntent(main, end, depth, origin, dirModel, capNormal, oblique is null ? null : profile, q.Cut, checks),
                q.KeepOnFailure, api, q.Name);
            entry.LastSketch = null; // consumed
            o = Rename(ctx, o, q.Name);
            return FeatureVerifier.Result(ctx, d, o, sketchFeat.Name, dirModel);
        }, RunOptions.Write(q.Doc), ct);

    /// <summary>
    /// Tier B: a cap face of the new feature lies at the requested depth along the direction. The caps are parallel to
    /// the sketch plane (normal <paramref name="capNormal"/>); along an oblique direction a depth d puts them d·cos θ off
    /// it, and the profile's points moved d along the direction lie on a cap (<paramref name="profile"/>, oblique only).
    /// </summary>
    private static IEnumerable<string> ExtrudeIntent(IFeature main, string end, double depth, Vec3 origin, Vec3 dir, Vec3 capNormal,
        List<Vec3>? profile, bool cut, List<string> checks)
    {
        if (end is not ("blind" or "mid_plane")) yield break;
        var expect = end == "mid_plane" ? new[] { depth / 2, -depth / 2 } : new[] { depth };
        double cos = dir.Dot(capNormal);
        var offsets = new List<double>();
        var caps = new List<IFace2>();
        foreach (var f in ComArgs.Objects<IFace2>((object?)main.GetFaces()))
        {
            if (Topology.SurfaceKind(f.Surface()) != "plane") continue;
            var n = f.NormalVec();
            if (n.Length < 3 || !new Vec3(n[0], n[1], n[2]).IsParallelTo(capNormal, 1e-6)) continue;
            var p = Topology.InteriorPoint(f);
            offsets.Add((p - origin).Dot(capNormal) / cos); // the depth along the direction that puts a cap there
            caps.Add(f);
        }
        if (profile is not null)
        {
            // The caps' offset alone fits the normal too (a shorter extrude); the profile moved along the direction tells.
            var moved = expect.SelectMany(e => profile.Select(p => p + dir * e)).ToList();
            if (moved.Count > 0 && !moved.Any(m => caps.Any(f => Topology.DistanceToFace(f, m) < 1e-6)))
                yield return $"no cap where the profile lands moved along [{TopoQuery.Fmt(Units.Unit(dir))}]";
            else if (moved.Count > 0)
                checks.Add($"profile moved along [{TopoQuery.Fmt(Units.Unit(dir))}]");
        }
        // A cut whose far end leaves the body has no floor there (a hole through a plate, a pocket that opens through a
        // slanted underside). With no floor anywhere but where one was asked, that is the cut made as asked: it passes on
        // the volume it removed, and a check line says it broke out (S40). A floor at another depth still fails. A blind cut
        // from a plane inside the body leaves a face on that plane, where it starts (S64 a): that one counts as no floor,
        // once every face of the cut lies on the asked side of the plane (a cut gone the other way has its faces behind it).
        bool AtStart(double x) => cut && end == "blind" && Math.Abs(x) < 1e-6;
        bool brokeOutOnly = cut && offsets.All(x => AtStart(x) || expect.Any(e => Math.Abs(x - e) < 1e-6));
        if (brokeOutOnly && offsets.Any(AtStart) && !expect.All(e => offsets.Any(x => Math.Abs(x - e) < 1e-6)))
            brokeOutOnly = ComArgs.Objects<IFace2>((object?)main.GetFaces())
                .All(f => (Topology.InteriorPoint(f) - origin).Dot(capNormal) / cos > -1e-6);
        foreach (var e in expect)
        {
            if (offsets.Any(x => Math.Abs(x - e) < 1e-6)) checks.Add($"{(cut ? "floor" : "cap")} at {Units.Mm(e)} mm");
            else if (brokeOutOnly)
            {
                string? depthDim = end == "blind"
                    ? FeatureVerifier.Dimensions(main).FirstOrDefault(x => x.Unit == "mm" && Math.Abs(x.Value - Units.Mm(depth)) < 1e-6)?.Name
                    : null;
                // The cut's walls reaching the asked depth, no further: the depth is the material it crosses, an end on the
                // far face and no break-out (S84 c). Walls that stop short of it mean the depth is more than the material.
                string what = end == "blind" && WallsReach(main, origin, capNormal, cos, depth)
                    ? "through: the end lies on the far face"
                    : $"no floor at {Units.Mm(e)} mm: the cut broke out of the body before its end";
                checks.Add(what + (depthDim is null ? "" : $" ({depthDim} reads {Units.Mm(depth)} mm)"));
            }
            else
                yield return $"no {(cut ? "floor" : "cap")} face at {Units.Mm(e)} mm along [{TopoQuery.Fmt(Units.Unit(dir))}]" +
                             (offsets.Count == 0 ? "" : $" (planar faces at {string.Join(", ", offsets.Select(x => Units.Mm(x)))} mm)");
        }
    }

    /// <summary>
    /// Whether the cut's faces reach exactly <paramref name="depth"/> along the direction: the end points of their edges,
    /// measured as the caps are, reach it and not past it (S84 c).
    /// </summary>
    private static bool WallsReach(IFeature main, Vec3 origin, Vec3 capNormal, double cos, double depth)
    {
        double far = double.MinValue;
        foreach (var f in ComArgs.Objects<IFace2>((object?)main.GetFaces()))
            foreach (var edge in f.Edges())
            {
                var cp = edge.CurveParams();
                if (cp.Length < 6) continue;
                foreach (var p in new[] { Vec3.From(cp, 0), Vec3.From(cp, 3) })
                    far = Math.Max(far, (p - origin).Dot(capNormal) / cos);
            }
        return Math.Abs(far - depth) < 1e-6;
    }

    /// <summary>
    /// Whether the feature goes to the sketch normal's side, and a direction off the normal when one was given (a vector
    /// not parallel to it: the extrude goes along the vector, S53).
    /// </summary>
    private static (bool AlongNormal, Vec3? Oblique) ResolveDirection(ExtrudeRequest q, Vec3 normal, Vec3 origin, Snapshot before, string end) =>
        Side(q, normal, origin, before) switch
        {
            bool b => (b, null),
            null => Oblique(q.Direction!, normal),
        };

    private static (bool, Vec3?) Oblique(string direction, Vec3 normal)
    {
        var axis = TopoQuery.Axis(direction, "direction").Normalized();
        double dot = axis.Dot(normal);
        if (Math.Abs(dot) < 1e-6)
            throw SwException.InvalidArgument($"direction [{TopoQuery.Fmt(Units.Unit(axis))}] lies in the sketch plane; an extrude leaves the plane along the normal [{TopoQuery.Fmt(Units.Unit(normal))}] or at an angle to it.");
        if (Math.Abs(Math.Abs(dot) - 1) < 1e-9) return (dot > 0, null);
        if (Math.Abs(dot) < Math.Cos(Units.Rad(89)))
            throw SwException.InvalidArgument($"direction [{TopoQuery.Fmt(Units.Unit(axis))}] is {Units.Deg(Math.Acos(Math.Abs(dot)))}° off the sketch normal; at most 89°.");
        return (dot > 0, axis);
    }

    /// <summary>The side for the named directions (normal, reverse, auto); null for an axis or vector.</summary>
    private static bool? Side(ExtrudeRequest q, Vec3 normal, Vec3 origin, Snapshot before)
    {
        switch (q.Direction?.Trim().ToLowerInvariant())
        {
            case null or "auto" when q.Cut:
            {
                // Into the material: compare the body box against the sketch plane.
                if (before.Box is not double[] b) return false;
                double max = double.MinValue, min = double.MaxValue;
                foreach (var x in new[] { b[0], b[3] })
                    foreach (var y in new[] { b[1], b[4] })
                        foreach (var z in new[] { b[2], b[5] })
                        {
                            double s = (new Vec3(x, y, z) - origin).Dot(normal);
                            max = Math.Max(max, s);
                            min = Math.Min(min, s);
                        }
                bool plus = max > 1e-9, minus = min < -1e-9;
                if (plus && !minus) return true;
                return false; // material on the −normal side, or on both (SOLIDWORKS' own default)
            }
            case null or "auto" or "normal":
                return true;
            case "reverse":
                return false;
        }
        return null;
    }

    /// <summary>A 3D sketch with one line from <paramref name="from"/> along <paramref name="dir"/> (10 mm), drawn without inference.</summary>
    private static ISketchSegment DirectionLine(IModelDoc2 d, Vec3 from, Vec3 dir)
    {
        var sm = d.SketchManager;
        d.ClearSelection2(true);
        sm.Insert3DSketch(true);
        if (sm.ActiveSketch is not ISketch sketch)
            throw new SwException(ErrorCodes.FeatureFailed, "SOLIDWORKS did not open a 3D sketch for the direction.");
        bool addToDb = sm.AddToDB;
        ISketchSegment? line;
        try
        {
            sm.AddToDB = true;
            var to = from + dir * 0.01;
            line = sm.CreateLine(from.X, from.Y, from.Z, to.X, to.Y, to.Z);
        }
        finally
        {
            sm.AddToDB = addToDb;
            sm.Insert3DSketch(true);
        }
        if (sm.ActiveSketch is not null) throw new SwException(ErrorCodes.SketchState, $"The direction sketch '{((IFeature)sketch).Name}' did not close.");
        return line ?? throw new SwException(ErrorCodes.FeatureFailed, "Could not draw the direction line.");
    }

    /// <summary>Makes <paramref name="line"/> the extrude's direction reference, the way along <paramref name="dir"/>.</summary>
    private static void SetDirectionReference(IModelDoc2 d, IFeature f, ISketchSegment line, Vec3 dir)
    {
        var data = (object?)f.GetDefinition() as IExtrudeFeatureData2
                   ?? throw new SwException(ErrorCodes.Internal, $"'{f.Name}' has no extrude definition.");
        if (!data.AccessSelections((ModelDoc2)d, null))
            throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS refused to open '{f.Name}' for its direction (AccessSelections).");
        bool done = false;
        try
        {
            data.SetDirectionReference(line, null);
            done = f.ModifyDefinition(data, d, null);
        }
        finally
        {
            if (!done) data.ReleaseSelectionAccess();
        }
        if (!done) throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS refused the direction reference on '{f.Name}' (ModifyDefinition).");
    }

    /// <summary>The profile sketch: the server's open sketch (closed now), the named sketch, or the last finished one.</summary>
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
                throw new SwException(ErrorCodes.SketchState, $"Sketch '{openName}' is open; finish it before extruding '{name}'.");
            if (open.Is3D()) throw SwException.InvalidArgument("A 3D sketch can't be extruded.");
            sm.InsertSketch(true); // close it: features and mass properties need it closed
            if (sm.ActiveSketch is not null) throw new SwException(ErrorCodes.SketchState, $"Sketch '{openName}' did not close.");
            entry.ServerSketch = null;
            entry.LastSketch = openName;
            name = openName;
        }
        name ??= entry.LastSketch ?? throw SwException.InvalidArgument("No sketch to extrude.",
            "Pass 'sketch' (e.g. \"Sketch1\"), or draw one with sketch_start / sketch_add first.");
        var feat = EntityResolver.FeatureByName(d, name)
                   ?? throw new SwException(ErrorCodes.EntityNotFound, $"No sketch named '{name}'.", "feature_list shows the sketches.");
        if (feat.Specific() is not ISketch sk || EntityResolver.FeatureKind(feat) != EntityKind.Sketch)
            throw SwException.InvalidArgument($"'{name}' is a {feat.GetTypeName2()}, not a sketch.");
        return (feat, sk);
    }

    // ------------------------------------------------------------------ fillet

    public Task<FeatureResult> FilletAsync(string? doc, IReadOnlyList<EntityRef>? edges, IReadOnlyList<EntityRef>? faces,
        double radiusMm, bool propagate, string? name, bool keepOnFailure, CancellationToken ct = default) =>
        session.RunAsync("feature_fillet", ctx =>
        {
            var d = (IModelDoc2)ctx.Part();
            double r = Units.PositiveM(radiusMm, "radiusMm");
            if ((edges is null || edges.Count == 0) && (faces is null || faces.Count == 0))
                throw SwException.InvalidArgument("Pass 'edges' (and/or 'faces') to fillet.",
                    "E.g. edges: [{where:{curve:'line', parallelTo:'y'}, expect:4}] or [{id:'E3'}].");
            if (d.SketchManager.ActiveSketch is ISketch open)
                throw new SwException(ErrorCodes.SketchState, $"Sketch '{((IFeature)open).Name}' is open.", "Finish it with sketch_finish first.");
            var targets = new List<Resolved>();
            var resolved = new List<ResolvedInfo>();
            if (edges is { Count: > 0 })
            {
                var es = EntityResolver.ResolveAll(ctx, d, edges, "edges", EntityKind.Edge);
                targets.AddRange(es);
                resolved.AddRange(es.Select(x => x.Info("edges")));
            }
            if (faces is { Count: > 0 })
            {
                var fs = EntityResolver.ResolveAll(ctx, d, faces, "faces", EntityKind.Face);
                targets.AddRange(fs);
                resolved.AddRange(fs.Select(x => x.Info("faces")));
            }
            // S64 (c): read before the call, as a rollback disconnects the edges.
            string? jointHint = propagate ? null : TangentJointHint(ctx, d, targets);
            var blends = Blends(d, targets, r); // S124: read before the call, which changes the faces beside its edges
            var asked = AskedEdges(d, targets); // S260: read before the call too
            var before = Snapshot.Take(d);
            d.ClearSelection2(true);
            foreach (var t in targets)
                if (!t.Select(d, true, 0))
                    throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {t.Label}.");
            int options = (int)(swFeatureFilletOptions_e.swFeatureFilletUniformRadius | swFeatureFilletOptions_e.swFeatureFilletAttachEdges |
                                swFeatureFilletOptions_e.swFeatureFilletKeepFeatures);
            if (propagate) options |= (int)swFeatureFilletOptions_e.swFeatureFilletPropagate;
            object? api = d.FeatureManager.FeatureFillet3(options, r, 0, 0, (int)swFeatureFilletType_e.swFeatureFilletType_Simple, 0, 0,
                ComArgs.Empty, ComArgs.Empty, ComArgs.Empty, ComArgs.Empty, ComArgs.Empty, ComArgs.Empty, ComArgs.Empty);
            d.ClearSelection2(true);
            FeatureOutcome o;
            string? noRoundHint = null; // S290: read in the check, before a rollback disconnects the edges
            try
            {
                o = FeatureVerifier.Check(ctx, d, before, FilletSpec,
                    (main, after, checks) =>
                    {
                        noRoundHint = UnroundedHint(d, asked);
                        return FilletIntent(main, r, checks).Concat(Unrounded(d, main, asked));
                    }, keepOnFailure, api);
            }
            catch (SwException ex) when (noRoundHint is not null || jointHint is not null)
            {
                throw new SwException(ex.Code, ex.Message, noRoundHint ?? jointHint, ex);
            }
            WarnOverflow(ctx, d, blends, r);
            Rename(ctx, o.Main, name);
            return FeatureVerifier.Result(ctx, d, o, resolved: resolved);
        }, RunOptions.Write(doc), ct);

    /// <summary>
    /// S124: a face beside an edge of a constant fillet, read before the fillet by persistent references (ids are given
    /// only to the faces warned of, so the ids listed later do not move on every fillet). <c>Normal</c> and <c>OnPlane</c>
    /// (a point of the face's plane: the edge's middle) are set for a plane only.
    /// </summary>
    private sealed record Blend(byte[] Face, string FaceKind, Vec3? Normal, Vec3 OnPlane, byte[] Edge, string? EdgeId, string EdgeKind,
        double WidthM, double ReachM);

    /// <summary>The faces beside the edges of the call (and the edges of its faces), with their widths and the round's reach.</summary>
    private static List<Blend> Blends(IModelDoc2 d, IReadOnlyList<Resolved> targets, double r)
    {
        var list = new List<Blend>();
        try
        {
            byte[]? Persist(object x) => ComArgs.Bytes((object?)d.Extension.GetPersistReference3(x));
            var edges = targets.Where(t => t.Obj is IEdge).Select(t => ((IEdge)t.Obj, t.Id))
                .Concat(targets.Select(t => t.Obj).OfType<IFace2>().SelectMany(f => f.Edges()).Select(e => (e, (string?)null)));
            foreach (var (e, id) in edges)
            {
                var faces = e.AdjacentFaces();
                if (faces.Count != 2 || Persist(e) is not { } ep) continue;
                var eg = Topology.Describe(e);
                var g = faces.Select(Topology.Describe).ToArray();
                double reach = FilletOverflow.Reach(r, Topology.OutwardNormal(faces[0], g[0], eg.Mid), Topology.OutwardNormal(faces[1], g[1], eg.Mid));
                for (int i = 0; i < 2; i++)
                    if (Persist(faces[i]) is { } fp)
                        list.Add(new Blend(fp, g[i].Surface, g[i].Surface == "plane" ? g[i].Normal : null, eg.Mid, ep, id, eg.Curve, Width(faces[i], e), reach));
            }
        }
        catch (Exception ex) when (ex is System.Runtime.InteropServices.COMException or InvalidCastException or SwException)
        {
            return []; // the warning is a help only
        }
        return list;
    }

    /// <summary>
    /// How far a face reaches from an edge of it: the farthest of five points on each edge of its boundary (m). A face
    /// bounded by that edge alone (a disc's flat face beside its rim, S260 b) is read across: half the farthest distance
    /// between those points.
    /// </summary>
    private static double Width(IFace2 face, IEdge edge)
    {
        double w = 0;
        var points = new List<Vec3>();
        foreach (var b in face.Edges())
        {
            var cp = b.CurveParams();
            if (cp.Length < 8) continue;
            for (int k = 0; k <= 4; k++)
                if (b.EvalAt(cp[6] + (cp[7] - cp[6]) * k / 4) is { Length: >= 3 } p)
                {
                    points.Add(Vec3.From(p));
                    w = Math.Max(w, Topology.DistanceToEdge(edge, points[^1]));
                }
        }
        return w > 1e-9 ? w : FilletOverflow.Across(points);
    }

    /// <summary>S260: an edge of a constant fillet's call, read before the fillet: its label, persistent reference, middle and body.</summary>
    private sealed record AskedEdge(string Label, byte[] Edge, Vec3 Mid, string Body);

    private static List<AskedEdge> AskedEdges(IModelDoc2 d, IReadOnlyList<Resolved> targets)
    {
        var list = new List<AskedEdge>();
        foreach (var t in targets)
            try
            {
                if (t.Obj is not IEdge e || ComArgs.Bytes((object?)d.Extension.GetPersistReference3(e)) is not { } p) continue;
                list.Add(new AskedEdge(t.Label, p, Topology.Describe(e).Mid, (object?)e.GetBody() is IBody2 b ? b.Name : "?"));
            }
            catch (Exception ex) when (ex is System.Runtime.InteropServices.COMException or InvalidCastException or SwException)
            {
                // an edge not read is not checked
            }
        return list;
    }

    /// <summary>
    /// S260: an edge of the call still in place after the fillet got no round (SOLIDWORKS rounds one body's edges and
    /// leaves the rest with its warning 13, swFeatureErrorFilletNoEdge); the warning alone fails too.
    /// </summary>
    private static IEnumerable<string> Unrounded(IModelDoc2 d, IFeature main, List<AskedEdge> asked)
    {
        var left = asked.Where(a => StillThere(d, a)).ToList();
        bool noEdge = main.GetErrorCode2(out _) == (int)swFeatureError_e.swFeatureErrorFilletNoEdge;
        if (left.Count == 0)
        {
            if (noEdge) yield return "SOLIDWORKS' warning 13 (swFeatureErrorFilletNoEdge): an edge asked for got no round";
            yield break;
        }
        yield return FilletOverflow.NoRound(left.Select(a => (a.Label, a.Body)), asked.Except(left).Select(a => a.Body));
    }

    /// <summary>S290: the hint of a failure <see cref="Unrounded"/> named a cause of, else null.</summary>
    private static string? UnroundedHint(IModelDoc2 d, List<AskedEdge> asked)
    {
        var left = asked.Where(a => StillThere(d, a)).ToList();
        return left.Count == 0 ? null
            : FilletOverflow.NoRoundHint(left.Select(a => (a.Label, a.Body)), asked.Except(left).Select(a => a.Body));
    }

    private static bool StillThere(IModelDoc2 d, AskedEdge a)
    {
        try
        {
            var obj = (object?)d.Extension.GetObjectByPersistReference3(a.Edge, out int status);
            return status == 0 && obj is IEdge e && Topology.Describe(e).Mid.DistanceTo(a.Mid) < 1e-9;
        }
        catch (Exception ex) when (ex is System.Runtime.InteropServices.COMException or InvalidCastException or SwException)
        {
            return false;
        }
    }

    /// <summary>
    /// S124: warns of a constant fillet whose round reaches past a face it blends, or after which such a face is gone
    /// (its persistent reference no longer resolves, or a plane's resolves to a face off that plane). A warning only (S42).
    /// </summary>
    private static void WarnOverflow(SwContext ctx, IModelDoc2 d, List<Blend> blends, double r)
    {
        if (blends.Count == 0) return;
        try
        {
            var faces = new Dictionary<string, BlendedFace>(StringComparer.Ordinal);
            var gone = new Dictionary<string, bool>(StringComparer.Ordinal);
            foreach (var b in blends)
            {
                string key = Convert.ToBase64String(b.Face);
                if (!gone.TryGetValue(key, out bool g)) gone[key] = g = Gone(d, b);
                var f = new BlendedFace("", "", "", b.WidthM, b.ReachM, g);
                if (!FilletOverflow.Overflows(f)) continue;
                if (faces.TryGetValue(key, out var old) && old.ReachM - old.WidthM >= f.ReachM - f.WidthM) continue;
                string desc = b.Normal is Vec3 n ? $"plane, normal [{TopoQuery.Fmt(n.ToArray())}]" : b.FaceKind;
                faces[key] = f with
                {
                    Face = ctx.Entities.IdFor(d, b.Face, 'F', "face", b.FaceKind), Description = desc,
                    Edge = b.EdgeId ?? ctx.Entities.IdFor(d, b.Edge, 'E', "edge", b.EdgeKind),
                };
            }
            if (FilletOverflow.Warning(r, faces.Values) is string w) ctx.Warn(w);
        }
        catch (Exception ex) when (ex is System.Runtime.InteropServices.COMException or InvalidCastException or SwException)
        {
            // the warning is a help only
        }
    }

    private static bool Gone(IModelDoc2 d, Blend b)
    {
        var obj = (object?)d.Extension.GetObjectByPersistReference3(b.Face, out int status);
        if (status != 0 || obj is not IFace2 f) return true;
        if (b.Normal is not Vec3 n) return false;
        var g = Topology.Describe(f);
        return g.Surface != "plane" || g.Normal is not Vec3 m || !m.IsParallelTo(n, 1e-6) || m.Dot(n) < 0
               || Math.Abs((Topology.InteriorPoint(f) - b.OnPlane).Dot(n)) > 1e-7;
    }

    /// <summary>
    /// S64 (c): the hint of a fillet with <c>propagate</c> off that fails where an edge of the call ends tangent to an
    /// edge not in it (it fails at any radius there), or null. The edges of faces in the call count as in it. Ids are
    /// given only where a tangent joint is found, so the ids listed later do not move on every fillet.
    /// </summary>
    private static string? TangentJointHint(SwContext ctx, IModelDoc2 d, IReadOnlyList<Resolved> targets)
    {
        try
        {
            string EdgeId(IEdge e) => ctx.Entities.IdFor(d, e, 'E', "edge", Topology.CurveKind(e.Curve()), Topology.Describe(e).Mid);
            var callEdges = targets.Where(t => t.Obj is IEdge).Select(t => (Edge: (IEdge)t.Obj, Id: t.Id ?? EdgeId((IEdge)t.Obj))).ToList();
            var joints = new List<EdgeJoint>();
            foreach (var (e, id) in callEdges)
                foreach (var v in new[] { e.StartVertex(), e.EndVertex() })
                {
                    if (v is null) continue;
                    var p = Vec3.From(v.Point());
                    if (DirectionAway(e, p) is not Vec3 dir) continue;
                    foreach (var other in ComArgs.Objects<IEdge>((object?)v.GetEdges()))
                        if (DirectionAway(other, p) is Vec3 od && FilletJoints.Tangent(dir, od) && EdgeId(other) is var oid && oid != id)
                            joints.Add(new EdgeJoint(id, oid, dir, od));
                }
            if (joints.Count == 0) return null;
            var inCall = new HashSet<string>(callEdges.Select(c => c.Id), StringComparer.Ordinal);
            foreach (var f in targets.Select(t => t.Obj).OfType<IFace2>())
                foreach (var e in f.Edges()) inCall.Add(EdgeId(e));
            return FilletJoints.Hint(FilletJoints.Open(joints, inCall));
        }
        catch (Exception ex) when (ex is System.Runtime.InteropServices.COMException or InvalidCastException or SwException)
        {
            return null; // the hint is a help only: the call goes on with the usual one
        }
    }

    /// <summary>The direction an edge leaves <paramref name="p"/>, one of its ends, by a step of 1e-4 of its parameter range.</summary>
    private static Vec3? DirectionAway(IEdge e, Vec3 p)
    {
        var cp = e.CurveParams();
        if (cp.Length < 8) return null;
        double t0 = cp[6], t1 = cp[7];
        bool atStart = Vec3.From(e.EvalAt(t0)).DistanceTo(p) <= Vec3.From(e.EvalAt(t1)).DistanceTo(p);
        double t = atStart ? t0 + 1e-4 * (t1 - t0) : t1 - 1e-4 * (t1 - t0);
        var dir = Vec3.From(e.EvalAt(t)) - p;
        return dir.Length > 0 ? dir.Normalized() : null;
    }

    /// <summary>Tier B: the fillet has a round face (cylinder, or torus tube) of the requested radius.</summary>
    private static IEnumerable<string> FilletIntent(IFeature main, double r, List<string> checks)
    {
        var radii = new List<double>();
        foreach (var f in ComArgs.Objects<IFace2>((object?)main.GetFaces()))
        {
            var s = f.Surface();
            if (s is null) continue;
            if (s.IsCylinder()) radii.Add(ComArgs.Doubles((object?)s.CylinderParams)[6]);
            else if (s.IsTorus()) { var p = ComArgs.Doubles((object?)s.TorusParams); if (p.Length > 7) radii.Add(p[7]); }
            else if (s.IsSphere()) radii.Add(ComArgs.Doubles((object?)s.SphereParams)[3]);
        }
        if (radii.Any(x => Math.Abs(x - r) < 1e-6)) { checks.Add($"round face r {Units.Mm(r)} mm"); yield break; }
        if (radii.Count == 0) { checks.Add("fillet faces are freeform (radius not checked)"); yield break; }
        yield return $"no fillet face of radius {Units.Mm(r)} mm (found {string.Join(", ", radii.Select(x => Units.Mm(x)).Distinct())} mm)";
    }

    /// <summary>Renames the feature, and the dimension names its check lines give with it (S48 a: "D1@Cut-Extrude1 reads …").</summary>
    private static FeatureOutcome Rename(SwContext ctx, FeatureOutcome o, string? name)
    {
        string was = o.Main.Name;
        Rename(ctx, o.Main, name);
        string now = o.Main.Name;
        return now == was ? o : o with { Checks = o.Checks.Select(c => c.Replace($"@{was} ", $"@{now} ", StringComparison.Ordinal)).ToList() };
    }

    private static void Rename(SwContext ctx, IFeature f, string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;
        f.Name = name;
        if (f.Name != name) ctx.Warn($"Could not rename '{f.Name}' to '{name}' (the name may be in use).");
    }
}
