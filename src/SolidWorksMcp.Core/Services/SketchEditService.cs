using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Prefs;
using SolidWorksMcp.Core.Verify;
using SolidWorksMcp.Core.Win32;

namespace SolidWorksMcp.Core.Services;

// ---------------------------------------------------------------------------------------------------------- DTOs

/// <summary>One sketch segment and its geometry: [x, y] sketch mm (model [x, y, z] mm in a 3D sketch).</summary>
public sealed class SketchSegmentInfo
{
    public required string Name { get; init; }
    /// <summary>line | arc | circle | ellipse | spline | text | parabola | other.</summary>
    public required string Kind { get; init; }
    public bool? Construction { get; init; }
    public double[]? StartMm { get; init; }
    public double[]? EndMm { get; init; }
    public double[]? CenterMm { get; init; }
    /// <summary>sketch_info, an arc: the point halfway along it (S226), which tells the way it bulges.</summary>
    public double[]? MidMm { get; init; }
    public double? RadiusMm { get; init; }
    public double? MajorRadiusMm { get; init; }
    public double? MinorRadiusMm { get; init; }
    public double? LengthMm { get; init; }
    /// <summary>In 'changed' lists: the length before the call.</summary>
    public double? LengthBeforeMm { get; init; }
    public string? Text { get; init; }
    /// <summary>A text: its position, the point sketch_add's 'at' placed, the left end of its baseline (ISketchText.GetCoordinates).</summary>
    public double[]? AtMm { get; init; }
    /// <summary>A text: its character height.</summary>
    public double? HeightMm { get; init; }
    /// <summary>A text: its angle, the text format's escapement in degrees (0: along sketch +x).</summary>
    public double? AngleDeg { get; init; }
}

/// <summary>sketch_info: one relation of the sketch (S184 (a)).</summary>
public sealed class SketchRelationInfo
{
    /// <summary>
    /// "R" and 8 hex digits, from the relation's type and the entities it holds (hidden reference curves included): the same
    /// while those entities stay, whatever else is added or deleted, open or closed; read again from the sketch to find it.
    /// </summary>
    public required string Id { get; init; }
    /// <summary>coincident, collinear, useedge (a converted entity), offsetedge, ... as relationTypes names them.</summary>
    public required string Type { get; init; }
    /// <summary>
    /// What it holds, in SOLIDWORKS' order: "Line1", "Line1 end", "point [x, y]", "origin", "edge E3" / "face F2" /
    /// "vertex V1" (model geometry, ids as edge_list gives them), "Line3@Sketch1", "a point of Sketch1", a feature's name.
    /// </summary>
    public required IReadOnlyList<string> Entities { get; init; }
    /// <summary>The dimension the relation carries (an offset's), e.g. D1@Sketch2.</summary>
    public string? Dimension { get; init; }
    /// <summary>True when its model reference is lost (S154).</summary>
    public bool? Dangling { get; init; }
}

/// <summary>sketch_info: a sketch point on no segment (S226).</summary>
public sealed class SketchFreePoint
{
    /// <summary>[x, y] sketch mm ([x, y, z] in a 3D sketch), as sketch_delete {at, type:"sketch_point"} takes it.</summary>
    public required double[] AtMm { get; init; }
    /// <summary>What holds it: a dimension's name, or a relation ("coincident: edge E3, point [x, y]"); nothing: left out.</summary>
    public IReadOnlyList<string>? HeldBy { get; init; }
}

/// <summary>sketch_edit: the re-opened sketch.</summary>
public sealed class SketchReopenResult : ToolResult
{
    public required string Sketch { get; init; }
    public SketchFrame? Frame { get; init; }
    public bool? ThreeD { get; init; }
    public int Segments { get; init; }
    public int Relations { get; init; }
    /// <summary>under | fully | over | dangling (S154) | unknown | no_solution | invalid | autosolve_off.</summary>
    public required string Constrained { get; init; }
    public bool? AlreadyOpen { get; init; }
}

/// <summary>sketch_info.</summary>
public sealed class SketchInfoResult : ToolResult
{
    public required string Sketch { get; init; }
    public bool Open { get; init; }
    public bool? ThreeD { get; init; }
    public SketchFrame? Frame { get; init; }
    public required IReadOnlyList<SketchSegmentInfo> Segments { get; init; }
    public int SegmentCount { get; init; }
    public bool? Truncated { get; init; }
    public int Points { get; init; }
    /// <summary>
    /// S226: the points on no segment (at most 300), defined or not: a drawn point, a hole's position, a virtual sharp whose
    /// segment is gone. Not one that lies on a segment (a centre rectangle's centre, a live virtual sharp).
    /// </summary>
    public IReadOnlyList<SketchFreePoint>? FreePoints { get; init; }
    /// <summary>Set when there are more than <see cref="FreePoints"/> lists.</summary>
    public int? FreePointCount { get; init; }
    public int Relations { get; init; }
    public IReadOnlyDictionary<string, int>? RelationTypes { get; init; }
    /// <summary>S184 (a): each relation with what it holds, in SOLIDWORKS' order (at most 300; <see cref="Relations"/> counts all).</summary>
    public IReadOnlyList<SketchRelationInfo>? RelationList { get; init; }
    /// <summary>
    /// S184 (a): the hidden curves SOLIDWORKS keeps in the sketch for the model edges its relations and converted entities
    /// hold (their relations name the model edge); not in <see cref="Segments"/> or <see cref="SegmentCount"/>.
    /// </summary>
    public int? ReferenceCurves { get; init; }
    /// <summary>S154: relations whose model reference is lost (SOLIDWORKS' dangling), e.g. "collinear: Line1, a model edge".</summary>
    public IReadOnlyList<string>? Dangling { get; init; }
    /// <summary>S185: what it holds of another component or file, and whether it still follows it; none: left out.</summary>
    public IReadOnlyList<ExternalReferenceInfo>? ExternalReferences { get; init; }
    /// <summary>under | fully | over | dangling (fully but for <see cref="Dangling"/>) | unknown | no_solution | invalid | autosolve_off.</summary>
    public required string Constrained { get; init; }
    /// <summary>
    /// S264: what is still free while <see cref="Constrained"/> is under (at most 20): segments ("Line6"), then points that
    /// are no end of one of those ("Line1 end", a fixed line's that slides along it; "point [x, y]", one on no segment).
    /// </summary>
    public IReadOnlyList<string>? UnderDefined { get; init; }
    /// <summary>Set when more are under-defined than <see cref="UnderDefined"/> lists.</summary>
    public int? UnderDefinedCount { get; init; }
    public required ContourStatus Contours { get; init; }
    public IReadOnlyList<DimensionInfo>? Dimensions { get; init; }
}

/// <summary>sketch_dimension_add.</summary>
public sealed class SketchDimensionResult : ToolResult
{
    public required string Sketch { get; init; }
    public required string Kind { get; init; }
    /// <summary>The new driving dimension, e.g. D1@Sketch1 (the name dimension tools and equations take).</summary>
    public required DimensionInfo Dimension { get; init; }
    /// <summary>The same quantity measured on the sketch geometry after the change (mm, or deg for angular).</summary>
    public double? Measured { get; init; }
    public required string Constrained { get; init; }
    public IReadOnlyList<SketchSegmentInfo>? Changed { get; init; }
    public IReadOnlyList<string>? Checks { get; init; }
    public IReadOnlyList<ResolvedInfo>? Resolved { get; init; }
}

/// <summary>sketch_relation_add.</summary>
public sealed class SketchRelationResult : ToolResult
{
    public required string Sketch { get; init; }
    public required string Relation { get; init; }
    public int RelationsBefore { get; init; }
    public int RelationsAfter { get; init; }
    public required string Constrained { get; init; }
    /// <summary>The related segments after the relation solved.</summary>
    public IReadOnlyList<SketchSegmentInfo>? Segments { get; init; }
    /// <summary>Other segments the solver moved.</summary>
    public IReadOnlyList<SketchSegmentInfo>? Changed { get; init; }
    public IReadOnlyList<string>? Checks { get; init; }
    public IReadOnlyList<ResolvedInfo>? Resolved { get; init; }
}

/// <summary>sketch_constrain: one entry per step, in order.</summary>
public sealed class SketchConstrainStep
{
    /// <summary>1-based, as the steps were given.</summary>
    public int Step { get; init; }
    public string? Relation { get; init; }
    /// <summary>The dimension's kind (linear, angular, ...); <see cref="Dimension"/> holds its name and value.</summary>
    public string? Kind { get; init; }
    public DimensionInfo? Dimension { get; init; }
    public IReadOnlyList<string>? Checks { get; init; }
}

/// <summary>sketch_constrain.</summary>
public sealed class SketchConstrainResult : ToolResult
{
    public required string Sketch { get; init; }
    public required IReadOnlyList<SketchConstrainStep> Steps { get; init; }
    public int RelationsBefore { get; init; }
    public int RelationsAfter { get; init; }
    /// <summary>Dimensions added by the call.</summary>
    public int Dimensions { get; init; }
    public required string Constrained { get; init; }
    /// <summary>Segments whose geometry the steps changed, as they are at the end.</summary>
    public IReadOnlyList<SketchSegmentInfo>? Changed { get; init; }
    public int? ChangedCount { get; init; }
    /// <summary>Seconds the call ran in SOLIDWORKS (S55).</summary>
    public double DurationS { get; init; }
}

/// <summary>The sketch editing tools (trim, extend, offset, fillet, chamfer, pattern, mirror, convert, construction, delete).</summary>
public sealed class SketchChangeResult : ToolResult
{
    public required string Sketch { get; init; }
    public required string Operation { get; init; }
    public IReadOnlyList<SketchSegmentInfo>? Created { get; init; }
    /// <summary>Set when more segments were created than listed.</summary>
    public int? CreatedCount { get; init; }
    public IReadOnlyList<SketchSegmentInfo>? Changed { get; init; }
    /// <summary>Segments gone; sketch_delete of relations and dimensions: their ids and names (S184 (b)).</summary>
    public IReadOnlyList<string>? Removed { get; init; }
    /// <summary>offset: outward | inward | both (closed loop), left | right | both (open chain).</summary>
    public string? Side { get; init; }
    /// <summary>offset: box of the new segments [xMin, yMin, xMax, yMax] (sketch mm).</summary>
    public double[]? BoxMm { get; init; }
    public IReadOnlyList<string>? Checks { get; init; }
    public required ContourStatus Contours { get; init; }
    public string? Constrained { get; init; }
    /// <summary>offset: the dimension(s) SOLIDWORKS added for the distance, by the name dimension_set and equation_set take; convert:
    /// a face's hidden offset of 0 (role convert_offset, S147).</summary>
    public IReadOnlyList<DimensionInfo>? Dimensions { get; init; }
    public IReadOnlyList<ResolvedInfo>? Resolved { get; init; }
}

/// <summary>sketch_pattern arguments.</summary>
public sealed record SketchPatternRequest
{
    public string? Doc { get; init; }
    /// <summary>linear | circular.</summary>
    public string Kind { get; init; } = "linear";
    public IReadOnlyList<EntityRef>? Entities { get; init; }
    /// <summary>linear: instances along the direction (seed included).</summary>
    public int? CountX { get; init; }
    public double? SpacingXMm { get; init; }
    /// <summary>linear: instances along the second (perpendicular) direction (seed included).</summary>
    public int? CountY { get; init; }
    public double? SpacingYMm { get; init; }
    /// <summary>linear: direction of the first axis, degrees from sketch +x (the second is +90°).</summary>
    public double? AngleDeg { get; init; }
    /// <summary>circular: rotation center, [x, y] sketch mm or [x, y, z] model mm.</summary>
    public double[]? Center { get; init; }
    /// <summary>circular: instances (seed included).</summary>
    public int? Count { get; init; }
    /// <summary>circular: ±360 = a full circle (steps of 360/count); less: the instances span this angle (steps of
    /// angle/(count - 1)). Positive = counter-clockwise seen from the sketch normal.</summary>
    public double TotalAngleDeg { get; init; } = 360;
}

// ------------------------------------------------------------------------------------------------------- service

/// <summary>
/// Editing the sketch this server has open (sketch_start / sketch_edit): re-open and inspect sketches, add dimensions
/// and relations, trim, extend, offset, fillet, chamfer, pattern, mirror, convert edges, toggle construction and delete.
/// Every editing call compares the sketch before and after (segments by name, their geometry, relation and point
/// counts) and checks its intent on the geometry; when SOLIDWORKS changed something that fails the check, the change is
/// undone (IModelDoc2.EditUndo2) and the error says whether the sketch is back to where it was.
/// </summary>
public sealed class SketchEditService(SwSession session)
{
    private const double Tol = 1e-7;        // m: geometry comparisons (0.0001 mm)
    private const double AngTol = 1e-6;     // rad
    private const double JoinTol = 1e-8;    // m: end points that coincide
    private const int ListMax = 50;         // segments listed per result list
    private const int InfoMax = 300;        // segments listed by sketch_info
    private const int MaxInstances = 500;   // pattern instances
    private const double TrimReach = 1e-3;  // m: how far a trim pick point may lie from the segment it trims
    private const double MinPatternRadius = 1e-6; // m: circular pattern radius below which SOLIDWORKS refuses (R = 0 fails)

    private static readonly EntityKind[] SketchKinds = [EntityKind.SketchSegment, EntityKind.SketchPoint];

    // ================================================================================================== sketch_edit

    public Task<SketchReopenResult> EditAsync(string? doc, string sketch, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(sketch))
            throw SwException.InvalidArgument("'sketch' is required (its name, e.g. \"Sketch1\").", "feature_list shows the sketches.");
        return session.RunAsync("sketch_edit", ctx =>
        {
            var d = DocOf(ctx);
            var entry = ctx.DocEntry;
            var sm = d.SketchManager;
            var feat = EntityResolver.FeatureByName(d, sketch.Trim())
                       ?? throw new SwException(ErrorCodes.EntityNotFound, $"No sketch named '{sketch}'.",
                           "feature_list shows the sketches (type ProfileFeature, or 3DProfileFeature).");
            if (EntityResolver.FeatureKind(feat) != EntityKind.Sketch || feat.Specific() is not ISketch)
                throw SwException.InvalidArgument($"'{feat.Name}' is a {feat.GetTypeName2()}, not a sketch.",
                    "Pass a sketch name such as \"Sketch1\"; feature_list shows each feature's type (and its sketch as a child).");
            string name = feat.Name;
            if (sm.ActiveSketch is ISketch open)
            {
                string openName = ((IFeature)open).Name;
                bool ours = entry.ServerSketch == openName;
                if (ours && string.Equals(openName, name, StringComparison.OrdinalIgnoreCase))
                    return Reopened(ctx, d, open, openName, alreadyOpen: true);
                throw new SwException(ErrorCodes.SketchState, $"Sketch '{openName}' is open.",
                    ours ? "Finish it with sketch_finish first." : "The user is editing it; ask them to exit the sketch.");
            }
            // S199: the model as it stands before the sketch opens, for sketch_finish to report what its rebuild changed.
            entry.SketchEditedOver = d.GetType() == (int)swDocumentTypes_e.swDocPART && Snapshot.Take(d) is { } over
                ? (name, over.Volume, over.Bodies) : null;
            d.ClearSelection2(true);
            if (!feat.Select2(false, 0))
                throw new SwException(ErrorCodes.FeatureFailed, $"Could not select sketch '{name}'.");
            d.EditSketch();
            d.ClearSelection2(true);
            var now = sm.ActiveSketch
                      ?? throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS did not open sketch '{name}' for editing.",
                          "It may be suppressed, rolled back or derived; check feature_list.");
            string nowName = ((IFeature)now).Name;
            if (!string.Equals(nowName, name, StringComparison.OrdinalIgnoreCase))
            {
                if (now.Is3D()) sm.Insert3DSketch(true);
                else sm.InsertSketch(true);
                throw new SwException(ErrorCodes.VerifyFailed, $"SOLIDWORKS opened '{nowName}' instead of '{name}'; it was closed again.");
            }
            entry.ServerSketch = nowName;
            entry.SketchOpened = (nowName, false, now.Segments().Count()); // S65 (t): what sketch_finish {discard} goes back to
            return Reopened(ctx, d, now, nowName, alreadyOpen: false);
        }, RunOptions.Write(doc), ct);
    }

    private static SketchReopenResult Reopened(SwContext ctx, IModelDoc2 d, ISketch s, string name, bool alreadyOpen)
    {
        bool is3D = s.Is3D();
        return new SketchReopenResult
        {
            Doc = ctx.Title(d),
            Sketch = name,
            Frame = is3D ? null : SketchService.Frame(SketchService.SketchToModel(s)),
            ThreeD = is3D ? true : null,
            Segments = s.Segments().Count(x => !x.ConstructionGeometry), // as sketch_finish and its contours count (S123)
            Relations = RelationCount(s),
            Constrained = SketchRelations.Constrained(ConstrainedName(s.GetConstrainedStatus()), SketchRelations.Dangling(s).Count),
            AlreadyOpen = alreadyOpen ? true : null,
        };
    }

    // ================================================================================================== sketch_info

    public Task<SketchInfoResult> InfoAsync(string? doc, string? sketch, CancellationToken ct = default) =>
        session.RunAsync("sketch_info", ctx =>
        {
            var d = DocOf(ctx);
            var active = d.SketchManager.ActiveSketch;
            ISketch s;
            bool open;
            if (string.IsNullOrWhiteSpace(sketch))
            {
                s = active ?? throw new SwException(ErrorCodes.SketchState, "No sketch is open.",
                    "Pass 'sketch' (e.g. \"Sketch1\") to read a closed sketch; feature_list shows them.");
                open = true;
            }
            else
            {
                var f = EntityResolver.FeatureByName(d, sketch.Trim())
                        ?? throw new SwException(ErrorCodes.EntityNotFound, $"No sketch named '{sketch}'.", "feature_list shows the sketches.");
                if (EntityResolver.FeatureKind(f) != EntityKind.Sketch || f.Specific() is not ISketch closed)
                    throw SwException.InvalidArgument($"'{f.Name}' is a {f.GetTypeName2()}, not a sketch.");
                open = active is not null && string.Equals(((IFeature)active).Name, f.Name, StringComparison.OrdinalIgnoreCase);
                s = open ? active! : closed;
            }
            var feat = (IFeature)s;
            bool is3D = s.Is3D();
            var segs = s.Segments();
            var list = segs.Take(InfoMax).Select(x =>
            {
                var g = Read(x);
                return Info(x.GetName(), g, is3D, mid: ArcMid(x, g, is3D));
            }).ToList();
            var types = new SortedDictionary<string, int>(StringComparer.Ordinal);
            try
            {
                if (s.RelationManager is ISketchRelationManager rm)
                    foreach (var r in rm.SkRelations((int)swSketchRelationFilterType_e.swAll))
                    {
                        string t = SketchRelations.TypeName(r.GetRelationType());
                        types[t] = types.GetValueOrDefault(t) + 1;
                    }
            }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* relation listing is informational */ }
            var dims = FeatureVerifier.Dimensions(feat);
            var dangling = SketchRelations.Dangling(s);
            var modelIds = ModelIds(ctx, d);
            var (rels, refCurves) = SketchRelations.List(s, modelIds, InfoMax);
            var free = SketchRelations.FreePoints(s, modelIds);
            var (under, underCount) = SketchRelations.UnderDefined(s, segs);
            return new SketchInfoResult
            {
                Doc = ctx.Title(d),
                Sketch = feat.Name,
                Open = open,
                ThreeD = is3D ? true : null,
                Frame = is3D ? null : SketchService.Frame(SketchService.SketchToModel(s)),
                Segments = list,
                SegmentCount = segs.Count,
                Truncated = segs.Count > list.Count ? true : null,
                Points = s.Points().Count,
                FreePoints = free.Count == 0 ? null : free.Take(InfoMax).Select(p => new SketchFreePoint
                {
                    AtMm = Pt(p.At, is3D), HeldBy = p.HeldBy.Count == 0 ? null : p.HeldBy,
                }).ToList(),
                FreePointCount = free.Count > InfoMax ? free.Count : null,
                Relations = RelationCount(s),
                RelationTypes = types.Count == 0 ? null : types,
                RelationList = rels.Count == 0 ? null : rels.Select(r => new SketchRelationInfo
                {
                    Id = r.Id, Type = r.Type, Entities = r.Entities, Dimension = r.Dimension, Dangling = r.Dangling ? true : null,
                }).ToList(),
                ReferenceCurves = refCurves == 0 ? null : refCurves,
                Dangling = dangling.Count == 0 ? null : dangling,
                ExternalReferences = ExternalReferences.Of(feat) is { Count: > 0 } refs ? ExternalReferences.Describe(ctx, refs) : null,
                Constrained = SketchRelations.Constrained(ConstrainedName(s.GetConstrainedStatus()), dangling.Count),
                UnderDefined = under.Count == 0 ? null : under,
                UnderDefinedCount = underCount > under.Count ? underCount : null,
                Contours = SafeContours(s),
                Dimensions = dims.Count == 0 ? null : dims,
            };
        }, RunOptions.Read(doc), ct);

    /// <summary>
    /// S184 (a): model geometry a relation holds by the id edge_list / face_list give it, for the tools that take {id}. Null
    /// for what is not <paramref name="d"/>'s own, such as another component's edge in a part made in context (S315).
    /// </summary>
    private static Func<object, string?> ModelIds(SwContext ctx, IModelDoc2 d) => o =>
    {
        try
        {
            return !IsOf(ctx, d, o) ? null : o switch
            {
                IEdge e => ctx.Entities.IdFor(d, e, EntityResolver.Prefix(EntityKind.Edge), EntityResolver.KindName(EntityKind.Edge),
                    Topology.CurveKind(e.Curve()), Topology.Describe(e).Mid),
                IFace2 f => ctx.Entities.IdFor(d, f, EntityResolver.Prefix(EntityKind.Face), EntityResolver.KindName(EntityKind.Face),
                    Topology.SurfaceKind(f.Surface()), Topology.InteriorPoint(f)),
                IVertex v => ctx.Entities.IdFor(d, v, EntityResolver.Prefix(EntityKind.Vertex), EntityResolver.KindName(EntityKind.Vertex),
                    null, Vec3.From(v.Point())),
                _ => null,
            };
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    };

    /// <summary>
    /// Whether <paramref name="o"/>'s persistent reference leads back to it in <paramref name="d"/>. VERIFIED on 2023 SP3:
    /// for the four edges of another component that a part made in context converted, GetPersistReference3 of the part
    /// gave one reference for all four, which resolves to nothing.
    /// </summary>
    private static bool IsOf(SwContext ctx, IModelDoc2 d, object o)
    {
        if (ComArgs.Bytes((object?)d.Extension.GetPersistReference3(o)) is not { } persist) return false;
        object? back = (object?)d.Extension.GetObjectByPersistReference3(persist, out int status);
        return status == 0 && back is not null && ctx.App.IsSame(back, o) == (int)swObjectEquality.swObjectSame;
    }

    // ========================================================================================= sketch_dimension_add

    /// <summary>S65 (n): a model vertex or edge too, as SOLIDWORKS dimensions to its projection; taken by its type or id only.</summary>
    private static readonly EntityKind[] DimensionKinds =
        [EntityKind.SketchSegment, EntityKind.SketchPoint, EntityKind.Origin, EntityKind.Vertex, EntityKind.Edge];

    public Task<SketchDimensionResult> DimensionAddAsync(string? doc, IReadOnlyList<EntityRef>? entities, string kind,
        double? valueMm = null, double? valueDeg = null, double[]? textAt = null, CancellationToken ct = default)
    {
        var (k, target) = DimensionArgs(kind, entities?.Count ?? 0, valueMm, valueDeg, textAt);
        var options = RunOptions.Write(doc) with { DialogRules = [DialogRules.ModifyDimension, DialogRules.OverdefiningDimension] };
        return session.RunAsync("sketch_dimension_add", ctx =>
        {
            var d = DocOf(ctx);
            var sketch = OpenSketch(ctx, d, "sketch_dimension_add", twoD: true);
            var m2s = SketchService.SketchToModel(sketch).Inverse();
            var refs = Refs(ctx, d, sketch, m2s, entities!, "entities", k, DimensionKinds);
            if (refs.Count != entities!.Count)
                throw SwException.InvalidArgument("'entities' names the same entity twice.");
            return AddDimension(ctx, d, sketch, k, refs, target, textAt);
        }, options, ct);
    }

    /// <summary>Checks a dimension's arguments before anything runs: the kind (lower case) and the target in m or rad.</summary>
    private static (string Kind, double? Target) DimensionArgs(string? kind, int entityCount, double? valueMm, double? valueDeg, double[]? textAt)
    {
        string k = Lower(kind);
        if (k is not ("linear" or "horizontal" or "vertical" or "radial" or "diameter" or "angular"))
            throw SwException.InvalidArgument($"kind '{kind}' is not supported.", "Use linear, horizontal, vertical, radial, diameter or angular.");
        if (entityCount is < 1 or > 2)
            throw SwException.InvalidArgument($"'entities' needs 1 or 2 references (got {entityCount}).",
                "A segment {name:'Line1'}, a sketch point {at:[x,y]}, {name:'origin'}, or a model {type:'vertex'|'edge', at:[x,y,z]}.");
        double? target = null;
        if (k == "angular")
        {
            if (valueMm is not null) throw SwException.InvalidArgument("An angular dimension takes valueDeg, not valueMm.");
            if (valueDeg is double vd)
            {
                if (!double.IsFinite(vd) || vd <= 0 || vd >= 180)
                    throw SwException.InvalidArgument($"valueDeg must be between 0 and 180 (got {vd}).");
                target = Units.Rad(vd);
            }
        }
        else
        {
            if (valueDeg is not null) throw SwException.InvalidArgument($"A {k} dimension takes valueMm, not valueDeg.");
            if (valueMm is double vm) target = Units.PositiveM(vm, "valueMm");
        }
        CheckPoint(textAt, "textAt", required: false);
        return (k, target);
    }

    private static SketchDimensionResult AddDimension(SwContext ctx, IModelDoc2 d, ISketch sketch, string kind, List<Resolved> refs,
        double? target, double[]? textAt, string? step = null, Carry? carry = null)
    {
        var feat = (IFeature)sketch;
        var s2m = SketchService.SketchToModel(sketch);
        var m2s = s2m.Inverse();
        var items = refs.Select(r => DimensionItem(r, sketch, m2s)).ToList();
        CheckDimensionTargets(kind, items);
        double? expected = Measure(kind, items);
        var text = textAt is null ? DefaultTextPoint(kind, items) : ToSketch(textAt, m2s, "textAt", ctx);
        var before = carry?.State ?? SkState.Take(sketch);
        var dimsBefore = FeatureVerifier.Dimensions(feat).Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var checks = new List<string>();
        string labels = string.Join(" and ", refs.Select(r => r.Label));

        using var prefs = ctx.SystemPrefs();
        prefs.Toggle(SystemPrefIds.InputDimValOnCreate, false); // no modal Modify box on the new dimension

        // The text location is in model coordinates (verified: on the Top plane the same point given in sketch coordinates
        // picked the other angle). It decides which angle an angular dimension measures; AddDimension2 on a line or on two
        // points gives the aligned distance wherever the text is (verified).
        var at = s2m.ApplyPoint(text);
        d.ClearSelection2(true);
        SelectAll(d, refs, 0);
        var disp = kind switch
        {
            "horizontal" => (object?)d.AddHorizontalDimension2(at.X, at.Y, at.Z) as IDisplayDimension,
            "vertical" => (object?)d.AddVerticalDimension2(at.X, at.Y, at.Z) as IDisplayDimension,
            "radial" => (object?)d.AddRadialDimension2(at.X, at.Y, at.Z) as IDisplayDimension,
            "diameter" => (object?)d.AddDiameterDimension2(at.X, at.Y, at.Z) as IDisplayDimension,
            _ => (object?)d.AddDimension2(at.X, at.Y, at.Z) as IDisplayDimension,
        };
        d.ClearSelection2(true);
        if (disp is null)
        {
            if (ctx.Op.HandledDialogs.Any(h => ReferenceEquals(h.Rule, DialogRules.OverdefiningDimension)))
                throw new SwException(ErrorCodes.VerifyFailed,
                    ($"A {kind} dimension on {labels} would over-define the sketch (SOLIDWORKS offered to make it driven); nothing was added. " +
                     SketchRelations.Defining(refs, sketch, ModelIds(ctx, d))).TrimEnd(),
                    "Delete the dimension or relation that already fixes this size (sketch_info lists them; sketch_delete takes one by its id or name), or dimension something else.");
            // S228 (c): SOLIDWORKS makes no distance of 0, so entities that stand 0 apart that way get none.
            string? zero = expected is double z && z < 1e-7 && kind is "linear" or "horizontal" or "vertical"
                ? $"{labels} stand 0 mm apart{kind switch { "horizontal" => " horizontally", "vertical" => " vertically", _ => "" }} now, and SOLIDWORKS makes no dimension of 0: move one off first (sketch_edit), then dimension."
                : null;
            throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS created no {kind} dimension on {labels}.",
                zero ?? "Check that the entities can carry this dimension (sketch_info shows their kinds).");
        }
        var dim = disp.GetDimension2(0);
        if (dim is null)
        {
            bool gone = DeleteDimension(d, disp, feat, dimsBefore);
            throw new SwException(ErrorCodes.FeatureFailed, $"The new display dimension has no dimension; {Removed(gone)}.");
        }
        if (dim.DrivenState == (int)swDimensionDrivenState_e.swDimensionDriven || BecameOverDefined(sketch, before.Status))
        {
            bool gone = DeleteDimension(d, disp, feat, dimsBefore);
            throw new SwException(ErrorCodes.VerifyFailed,
                ($"A {kind} dimension on {labels} would over-define the sketch (SOLIDWORKS made it a driven reference dimension); {Removed(gone)}. " +
                 SketchRelations.Defining(refs, sketch, ModelIds(ctx, d))).TrimEnd(),
                "Delete the dimension or relation that already fixes this size (sketch_info lists them; sketch_delete takes one by its id or name), or dimension something else.");
        }
        // Two lines make two angles: the one between the rays toward the segments (Measure), and across the vertex its
        // supplement. SOLIDWORKS dimensions the one whose sector holds the text point, so when textAt was put in the
        // supplement's sector, the supplement is the angle asked for.
        bool supplement = kind == "angular" && textAt is not null && expected is double e0 &&
                          InSupplementSector(items, text) && Math.Abs(dim.SystemValue - (Math.PI - e0)) <= MeasureTol(kind);
        if (supplement)
        {
            expected = Math.PI - expected!.Value;
            // The sizes are the lines' as drawn, before the value is set: named as what they were, not as a value to use. The
            // result is read after the change, so "was" (the refusal's hint, given before any change, keeps "now"; S6).
            checks.Add($"textAt lies in the supplementary angle, so the dimension is on the angle that was {Fmt(kind, expected.Value)}, " +
                       $"not on the one between the rays, then {Fmt(kind, Math.PI - expected.Value)}");
        }
        if (expected is double e && Math.Abs(dim.SystemValue - e) > MeasureTol(kind))
        {
            // It measures something else (e.g. the other angle of two lines).
            string got = Fmt(kind, dim.SystemValue);
            bool removed = DeleteDimension(d, disp, feat, dimsBefore);
            throw new SwException(ErrorCodes.VerifyFailed,
                $"SOLIDWORKS dimensioned {got} instead of the {kind} {Fmt(kind, e)} of {labels}; {Removed(removed)}.",
                "Pass textAt next to the quantity you want (inside the angle for angular, beside the segment for a length), or use kind horizontal / vertical.");
        }

        double v0 = dim.SystemValue;
        double? measured = expected;
        if (target is double t)
        {
            int st = dim.SetSystemValue3(t, (int)swSetValueInConfiguration_e.swSetValue_InThisConfiguration, ComArgs.Empty);
            if (st != (int)swSetValueReturnStatus_e.swSetValue_Successful)
            {
                bool gone = DeleteDimension(d, disp, feat, dimsBefore);
                throw new SwException(st == (int)swSetValueReturnStatus_e.swSetValue_DrivenDimension ? ErrorCodes.VerifyFailed : ErrorCodes.FeatureFailed,
                    $"SOLIDWORKS refused the value {Fmt(kind, t)} ({SetValueStatus(st)}); {Removed(gone)}.",
                    "The value may be impossible for the sketch (e.g. it would make a segment vanish or a relation fail).");
            }
            double back = dim.SystemValue;
            var now = refs.Select(r => DimensionItem(r, sketch, m2s)).ToList();
            measured = Measure(kind, now);
            if (supplement && measured is double rays) measured = Math.PI - rays;
            // The sketch solved the value as the other angle of the two lines: the angle asked for is the one across the
            // vertex from the dimensioned one, so the fix is a textAt inside it, not another relation.
            bool otherAngle = kind == "angular" && !supplement && expected is not null && measured is double mo &&
                              Math.Abs(mo - (Math.PI - t)) <= MeasureTol(kind);
            string? problem =
                Math.Abs(back - t) > MeasureTol(kind) ? $"the dimension reads {Fmt(kind, back)}" :
                BecameOverDefined(sketch, before.Status) ? $"the sketch became {ConstrainedName(sketch.GetConstrainedStatus())}" :
                otherAngle ? $"the lines make {Fmt(kind, measured!.Value)} between the rays, so {Fmt(kind, t)} went to the angle across the vertex; the dimension was on the {Fmt(kind, expected!.Value)} between the rays, not the {Fmt(kind, Math.PI - expected.Value)}" :
                measured is double m && Math.Abs(m - t) > MeasureTol(kind) ? $"the geometry measures {Fmt(kind, m)} (the sketch did not solve to it)" :
                null;
            if (problem is not null)
            {
                try { dim.SetSystemValue3(v0, (int)swSetValueInConfiguration_e.swSetValue_InThisConfiguration, ComArgs.Empty); }
                catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* best effort */ }
                bool gone = DeleteDimension(d, disp, feat, dimsBefore);
                string hint = otherAngle
                    ? $"To set the angle that is now {Fmt(kind, Math.PI - expected!.Value)}, pass textAt inside it, e.g. textAt {SupplementTextPoint(items)} (sketch mm)."
                    : "Other relations or dimensions may fix this geometry; check sketch_info.";
                throw new SwException(ErrorCodes.VerifyFailed, $"After setting {Fmt(kind, t)}, {problem}; the old value was restored and {Removed(gone)}.", hint);
            }
            checks.Add($"value reads back {Fmt(kind, back)}");
            if (measured is double mm) checks.Add($"geometry measures {Fmt(kind, mm)}");
        }
        else
        {
            checks.Add($"driving dimension at the current size {Fmt(kind, v0)}");
        }

        var after = SkState.Take(sketch);
        if (carry is not null) carry.State = after;
        var diff = Diff(before, after);
        bool is3D = false;
        // The lines already made the asked angle across the vertex: the dimension sat on the angle between the rays, and its
        // value turned a line into the mirrored shape, where it reads back right and the geometry measures it (S42).
        if (kind == "angular" && !supplement && target is double ta && expected is double drawn && diff.Changed.Count > 0 &&
            Math.Abs(Math.PI - drawn - ta) <= SupplementNear)
            ctx.Warn($"{step}The lines made {Fmt(kind, drawn)} between the rays and already {Fmt(kind, Math.PI - drawn)} across the vertex. " +
                     $"The dimension is on the angle between the rays, so {Fmt(kind, ta)} turned " +
                     $"{string.Join(", ", diff.Changed.Take(FlipWarnMax).Select(n => $"'{n}'"))} into the mirrored shape. If the angle across " +
                     $"the vertex was the one meant, delete and redraw the segment, then pass textAt inside that angle, e.g. textAt " +
                     $"{SupplementTextPoint(items)} (sketch mm).");
        WarnFlips(ctx, before, after, diff, is3D, $"{kind} dimension", target is double tv && kind != "angular" ? Math.Abs(tv - v0) : null, step,
            Placed(kind, items));
        var info = FeatureVerifier.Dimension(dim);
        // S82 (a): the shape turned inside out with no line reversed (an angle taken across the vertex): a line collapsed.
        if (target is double ts && SketchShrink.Warning($"{kind} dimension", Lines(before, after, diff),
                kind == "angular" ? 0 : Math.Abs(ts - v0),
                $"sketch_finish, then dimension_set '{info.Name}' back to {Invariant(kind == "angular" ? Units.Deg(v0) : Units.Mm(v0))}") is { } shrunk)
            ctx.Warn(step + shrunk);
        return new SketchDimensionResult
        {
            Doc = ctx.Title(d),
            Sketch = feat.Name,
            Kind = kind,
            Dimension = info,
            Measured = measured is double ms ? (kind == "angular" ? Units.Deg(ms) : Units.Mm(ms)) : null,
            Constrained = ConstrainedName(after.Status),
            Changed = ChangedList(diff, before, after, is3D),
            Checks = checks,
            Resolved = refs.Select(r => r.Info("entities")).ToList(),
        };
    }

    /// <summary>Deletes a display dimension; true when the sketch's dimension names are back to <paramref name="before"/>.</summary>
    private static bool DeleteDimension(IModelDoc2 d, IDisplayDimension disp, IFeature sketchFeat, HashSet<string> before)
    {
        try
        {
            d.ClearSelection2(true);
            bool sel = false;
            try { sel = disp.SkAnnotation()?.Select3(false, null) == true; }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* try by name */ }
            if (!sel)
            {
                string n = disp.GetNameForSelection();
                if (!string.IsNullOrEmpty(n)) sel = d.Extension.SelectByID2(n, "DIMENSION", 0, 0, 0, false, 0, null, 0);
            }
            if (sel) d.EditDelete();
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* reported through the check below */ }
        finally
        {
            d.ClearSelection2(true);
        }
        return FeatureVerifier.Dimensions(sketchFeat).All(x => before.Contains(x.Name));
    }

    private static string Removed(bool gone) => gone ? "it was removed" : "it could not be removed (it is still in the sketch)";

    private static void CheckDimensionTargets(string kind, IReadOnlyList<Item> it)
    {
        string got = string.Join(" + ", it.Select(i => i.Kind));
        // S65 (n): SOLIDWORKS makes a dimension on model geometry alone a driven one, which sizes nothing in the sketch.
        if (it.All(i => i.R.Kind is EntityKind.Vertex or EntityKind.Edge or EntityKind.Origin) &&
            it.Any(i => i.R.Kind is EntityKind.Vertex or EntityKind.Edge))
            throw SwException.InvalidArgument($"A {kind} dimension on model geometry only ({string.Join(" and ", it.Select(i => i.R.Label))}) drives nothing in the sketch.",
                "Dimension a sketch segment or point to it; model_measure reads model sizes.");
        switch (kind)
        {
            case "radial" or "diameter":
                if (it.Count != 1 || it[0].Kind is not ("arc" or "circle"))
                    throw SwException.InvalidArgument($"A {kind} dimension needs one arc or circle (got {got}).");
                return;
            case "angular":
                if (it.Count != 2 || it.Any(i => i.Kind != "line"))
                    throw SwException.InvalidArgument($"An angular dimension needs two lines (got {got}).");
                if (Parallel(it[0], it[1]))
                    throw SwException.InvalidArgument("The two lines are parallel, so there is no angle between them.", "Use kind linear for their distance.");
                return;
        }
        if (it.Any(i => i.Kind is "other" or "external"))
            throw new SwException(ErrorCodes.NotSupported, $"sketch_dimension_add dimensions lines, arcs, circles and points (got {got}).");
        if (it.Count == 1 && it[0].Kind != "line")
            throw SwException.InvalidArgument($"A {kind} dimension of one entity needs a line (got {got}).",
                it[0].Kind is "arc" or "circle" ? "Use kind radial or diameter for arcs and circles." : "Pass two entities for a distance.");
        if (it.Count == 2 && it[0].Kind == "line" && it[1].Kind == "line" && !Parallel(it[0], it[1]))
            throw SwException.InvalidArgument($"Two non-parallel lines have an angle, not a {kind} distance.", "Use kind angular, or dimension a line and a point.");
        // S64 (r): two parallel lines on one line are 0 apart, and SOLIDWORKS makes no distance of that: it makes no dimension
        // or one it takes as driven, which the refusal then blamed on the entities or on relations.
        if (it.Count == 2 && it[0].Kind == "line" && it[1].Kind == "line" && Measure(kind, it) is double gap && gap < 1e-7)
            throw SwException.InvalidArgument($"The two lines ({string.Join(" and ", it.Select(i => i.R.Label))}) lie on one line, 0 apart, so there is no {kind} distance between them to size.",
                "Draw one of the lines off the other first, then dimension.");
    }

    /// <summary>What a dimension of <paramref name="kind"/> on these entities measures (m or rad); null when not computable.</summary>
    private static double? Measure(string kind, IReadOnlyList<Item> it)
    {
        switch (kind)
        {
            case "radial": return it is [{ Kind: "arc" or "circle" } a] ? a.Radius : null;
            case "diameter": return it is [{ Kind: "arc" or "circle" } b] ? 2 * b.Radius : null;
            case "angular": return it is [{ Kind: "line" } l1, { Kind: "line" } l2] && Rays(l1, l2) is var (_, u1, u2) ? Math.Acos(Math.Clamp(u1.Dot(u2), -1, 1)) : null;
        }
        if (it.Any(i => i.Kind is "other" or "external")) return null;
        if (it.Count == 1)
        {
            if (it[0].Kind != "line") return null;
            var dv = it[0].B - it[0].A;
            return kind switch { "linear" => dv.Length, "horizontal" => Math.Abs(dv.X), "vertical" => Math.Abs(dv.Y), _ => null };
        }
        var (x, y) = (it[0], it[1]);
        if (x.Kind == "line" && y.Kind == "line")
        {
            if (!Parallel(x, y)) return null;
            return kind switch
            {
                "linear" => PointLineDistance(y.A, x.A, x.B),
                "horizontal" when IsVertical(x) => Math.Abs(x.A.X - y.A.X),
                "vertical" when IsHorizontal(x) => Math.Abs(x.A.Y - y.A.Y),
                _ => null,
            };
        }
        if (x.Kind == "line" || y.Kind == "line")
        {
            var line = x.Kind == "line" ? x : y;
            var q = (x.Kind == "line" ? y : x).Anchor;
            return kind switch
            {
                "linear" => PointLineDistance(q, line.A, line.B),
                "horizontal" when IsVertical(line) => Math.Abs(q.X - line.A.X),
                "vertical" when IsHorizontal(line) => Math.Abs(q.Y - line.A.Y),
                _ => null,
            };
        }
        var p1 = x.Anchor;
        var p2 = y.Anchor;
        return kind switch { "linear" => p1.DistanceTo(p2), "horizontal" => Math.Abs(p1.X - p2.X), "vertical" => Math.Abs(p1.Y - p2.Y), _ => null };
    }

    /// <summary>A text location (sketch coordinates) that makes the dimension measure the requested quantity.</summary>
    private static Vec3 DefaultTextPoint(string kind, IReadOnlyList<Item> it)
    {
        const double minOff = 0.005;
        switch (kind)
        {
            case "radial" or "diameter":
            {
                var a = it[0];
                double ang = a.Kind == "arc" ? ArcMidAngle(a.A, a.B, a.C, a.Dir) : Math.PI / 4;
                return a.C + new Vec3(Math.Cos(ang), Math.Sin(ang), 0) * (a.Radius * 1.4 + 0.002);
            }
            case "angular":
            {
                var (p, u1, u2) = Rays(it[0], it[1]);
                var bisector = (u1 + u2).Normalized();
                double reach = Math.Min(Reach(it[0], p), Reach(it[1], p));
                return p + bisector * (reach > 1e-4 ? 0.5 * reach : 0.01);
            }
        }
        if (it.Count == 1)
        {
            var l = it[0];
            var mid = (l.A + l.B) / 2;
            double off = Math.Max(minOff, 0.15 * l.A.DistanceTo(l.B));
            return kind switch
            {
                "horizontal" => new Vec3(mid.X, Math.Max(l.A.Y, l.B.Y) + off, 0),
                "vertical" => new Vec3(Math.Max(l.A.X, l.B.X) + off, mid.Y, 0),
                _ => mid + Perp((l.B - l.A).Normalized()) * off,
            };
        }
        var (pa, pb) = NearestPair(it[0], it[1]);
        var m = (pa + pb) / 2;
        double dist = pa.DistanceTo(pb);
        double o = Math.Max(minOff, 0.15 * dist);
        return kind switch
        {
            "horizontal" => new Vec3(m.X, Math.Max(pa.Y, pb.Y) + o, 0),
            "vertical" => new Vec3(Math.Max(pa.X, pb.X) + o, m.Y, 0),
            _ => dist < 1e-12 ? m + new Vec3(o, o, 0) : m + Perp((pb - pa).Normalized()) * o,
        };
    }

    /// <summary>The two points a distance between the entities runs between (a line contributes the foot of the perpendicular).</summary>
    private static (Vec3, Vec3) NearestPair(Item a, Item b)
    {
        if (a.Kind == "line" && b.Kind == "line")
        {
            var mid = (a.A + a.B) / 2;
            return (mid, Foot(mid, b.A, b.B));
        }
        if (a.Kind == "line") return (Foot(b.Anchor, a.A, a.B), b.Anchor);
        if (b.Kind == "line") return (a.Anchor, Foot(a.Anchor, b.A, b.B));
        return (a.Anchor, b.Anchor);
    }

    private static double MeasureTol(string kind) => kind == "angular" ? AngTol : Tol;

    private static string Fmt(string kind, double v) => kind == "angular" ? $"{Units.Deg(v)}°" : $"{Units.Mm(v)} mm";

    private static string SetValueStatus(int st) => Enum.IsDefined(typeof(swSetValueReturnStatus_e), st)
        ? ((swSetValueReturnStatus_e)st).ToString().Replace("swSetValue_", "") : $"status {st}";

    // ========================================================================================== sketch_relation_add

    private sealed record RelSpec(string[] Ids, int Min, int Max, string Takes);

    /// <summary>Relation → SketchAddConstraints ids (all verified live; see docs/solidworks-api-notes.md §3).</summary>
    private static readonly Dictionary<string, RelSpec> RelationSpecs = new(StringComparer.Ordinal)
    {
        ["horizontal"] = new(["sgHORIZONTAL"], 1, 50, "lines, or two or more points"),
        ["vertical"] = new(["sgVERTICAL"], 1, 50, "lines, or two or more points"),
        ["coincident"] = new(["sgCOINCIDENT"], 2, 2, "a point and a point, line or arc"),
        ["collinear"] = new(["sgCOLINEAR"], 2, 50, "two or more lines"),
        ["parallel"] = new(["sgPARALLEL"], 2, 50, "two or more lines"),
        ["perpendicular"] = new(["sgPERPENDICULAR"], 2, 2, "two lines"),
        ["tangent"] = new(["sgTANGENT"], 2, 2, "an arc or circle and a line, arc or circle"),
        ["concentric"] = new(["sgCONCENTRIC"], 2, 50, "arcs/circles, or a point and an arc/circle"),
        ["equal"] = new(["sgSAMELENGTH"], 2, 50, "two or more lines, or arcs/circles"),
        ["symmetric"] = new(["sgSYMMETRIC"], 3, 3, "two points (or two like segments) and the symmetry line"),
        ["midpoint"] = new(["sgATMIDDLE"], 2, 2, "a point and a line"),
        ["intersection"] = new(["sgATINTERSECT"], 3, 3, "a point and two lines"),
        ["fix"] = new(["sgFIXED"], 1, 50, "sketch entities"),
        ["pierce"] = new(["sgATPIERCE"], 2, 2, "a sketch point and a curve that crosses the sketch plane"),
        ["merge"] = new(["sgMERGEPOINTS"], 2, 2, "two sketch points"),
    };

    private static readonly EntityKind[] RelationKinds =
    [
        EntityKind.SketchSegment, EntityKind.SketchPoint, EntityKind.Edge, EntityKind.Vertex, EntityKind.Face,
        EntityKind.Plane, EntityKind.Axis, EntityKind.Origin,
    ];

    public Task<SketchRelationResult> RelationAddAsync(string? doc, string relation, IReadOnlyList<EntityRef>? entities, CancellationToken ct = default)
    {
        var (rel, spec) = RelationArgs(relation, entities?.Count ?? 0);
        return session.RunAsync("sketch_relation_add", ctx =>
        {
            var d = DocOf(ctx);
            var sketch = OpenSketch(ctx, d, "sketch_relation_add", twoD: false);
            var m2s = sketch.Is3D() ? Xform.Identity : SketchService.SketchToModel(sketch).Inverse();
            var refs = Refs(ctx, d, sketch, m2s, entities!, "entities", RelationKinds);
            return AddRelation(ctx, d, sketch, rel, spec, refs);
        }, RunOptions.Write(doc), ct);
    }

    /// <summary>Checks a relation's name and entity count before anything runs.</summary>
    private static (string Rel, RelSpec Spec) RelationArgs(string? relation, int n)
    {
        string rel = Lower(relation);
        if (!RelationSpecs.TryGetValue(rel, out var spec))
            throw SwException.InvalidArgument($"Unknown relation '{relation}'.", $"Use one of: {string.Join(", ", RelationSpecs.Keys)}.");
        if (n < spec.Min || n > spec.Max)
            throw SwException.InvalidArgument($"'{rel}' takes {spec.Takes}: {(spec.Min == spec.Max ? $"{spec.Min}" : $"at least {spec.Min}")} entities (got {n}).");
        return (rel, spec);
    }

    private static SketchRelationResult AddRelation(SwContext ctx, IModelDoc2 d, ISketch sketch, string rel, RelSpec spec, List<Resolved> refs,
        string? step = null, Carry? carry = null)
    {
        string name = ((IFeature)sketch).Name;
        bool is3D = sketch.Is3D();
        var m2s = is3D ? Xform.Identity : SketchService.SketchToModel(sketch).Inverse();
        if (refs.Count < spec.Min)
            throw SwException.InvalidArgument($"'{rel}' needs {spec.Min} different entities; some references name the same one.");
        var items = refs.Select(r => ItemOf(r, sketch, m2s)).ToList();
        if (rel == "symmetric" && items.Count(i => i.Kind == "line") == 1 && items[^1].Kind != "line")
        {
            // The symmetry line goes last.
            int li = items.FindIndex(i => i.Kind == "line");
            var (lr, lit) = (refs[li], items[li]);
            refs.RemoveAt(li); items.RemoveAt(li);
            refs.Add(lr); items.Add(lit);
        }
        if (rel == "pierce") CheckPierceTargets(refs, sketch);
        else CheckRelationTargets(rel, items);
        bool points = items.All(i => i.Kind == "point");
        string[] ids = rel switch
        {
            // Verified: two points take the point forms; sgHORIZONTAL / sgVERTICAL ignore points.
            "horizontal" when points => ["sgHORIZPOINTS"],
            "vertical" when points => ["sgVERTPOINTS"],
            // Verified: sgMERGEPOINTS merges two segment end points but ignores a free point, which sgCOINCIDENT relates.
            "merge" => ["sgMERGEPOINTS", "sgCOINCIDENT"],
            _ => spec.Ids,
        };
        var before = carry?.State ?? SkState.Take(sketch);
        // A merge disconnects one of the two point objects (verified): find the points again through their segments.
        var locs = points ? items.Select(i => Locate(before, i.P)).ToList() : null;
        string labels = string.Join(", ", refs.Take(6).Select(r => r.Label));
        SkState? after = null;
        SkState last = before;
        bool merged = false;
        foreach (var id in ids)
        {
            d.ClearSelection2(true);
            SelectAll(d, refs, 0);
            d.SketchAddConstraints(id); // silently ignores ids that don't apply
            d.ClearSelection2(true);
            var now = last = SkState.Take(sketch);
            // Verified: sgCOINCIDENT and sgMERGEPOINTS on two segment end points merge them (one point fewer, no relation).
            merged = points && now.Points < before.Points;
            if (now.Relations > before.Relations || merged) { after = now; break; }
            if (!Diff(before, now).None || now.Points != before.Points)
            {
                string rb0 = Undo(ctx, d, name, before);
                throw new SwException(ErrorCodes.VerifyFailed, $"'{id}' moved the sketch but added no relation. {rb0}");
            }
        }
        if (after is null)
        {
            // S56: SOLIDWORKS adds nothing when the sketch already holds the relation (one it made while drawing, or one
            // added before): that is a success, said as such, and checked on the geometry like an added one.
            string? held = SketchRelations.Held(rel, refs, sketch);
            if (held is null)
                throw new SwException(ErrorCodes.VerifyFailed,
                    $"SOLIDWORKS ignored the relation '{rel}' for {labels}: no relation was added, and the sketch holds none like it.",
                    "It may not apply to these entity types, or follow from other relations (sketch_info lists them).");
            var kept = Held(ctx, d, sketch, rel, refs, m2s, before, held, labels);
            if (carry is not null) carry.State = last;
            return kept;
        }
        var checks = new List<string> { merged ? $"points merged ({before.Points} → {after.Points} sketch points)" : $"relations {before.Relations} → {after.Relations}" };
        if (rel == "merge" && !merged) checks.Add("coincident relation instead: SOLIDWORKS merges only segment end points");
        if (BecameOverDefined(sketch, before.Status))
        {
            string state = ConstrainedName(sketch.GetConstrainedStatus());
            string rb = Undo(ctx, d, name, before);
            throw new SwException(ErrorCodes.VerifyFailed, $"'{rel}' on {labels} conflicts with existing relations or dimensions (the sketch became {state}). {rb}",
                "Delete the conflicting relation or dimension first, or relate other entities.");
        }
        if (!is3D)
        {
            string? problem;
            if (merged) problem = MergeGeometry(after, locs!, checks);
            else if (rel == "pierce") problem = PierceGeometry(d, sketch, refs, checks);
            else
            {
                var nowItems = refs.Select(r => ItemOf(r, sketch, m2s)).ToList();
                if (nowItems.Any(i => i.Kind is "external" or "other")) checks.Add("geometry not checked (model geometry, or a segment of a non-parallel sketch)");
                problem = RelationGeometry(rel == "merge" ? "coincident" : rel, nowItems, checks);
            }
            if (problem is not null)
            {
                string rb = Undo(ctx, d, name, before);
                throw new SwException(ErrorCodes.VerifyFailed, $"After '{rel}' on {labels} the geometry doesn't satisfy it: {problem}. {rb}",
                    "The sketch may not solve with this relation; check sketch_info.");
            }
        }
        var diff = Diff(before, after);
        WarnFlips(ctx, before, after, diff, is3D, $"'{rel}' relation", null, step);
        if (carry is not null) carry.State = after;
        var related = refs.Where(r => r.Obj is ISketchSegment s && InSketch(s, sketch)).Select(r => ((ISketchSegment)r.Obj).GetName())
            .Where(after.Segs.ContainsKey).Distinct().ToList();
        return new SketchRelationResult
        {
            Doc = ctx.Title(d),
            Sketch = name,
            Relation = rel,
            RelationsBefore = before.Relations,
            RelationsAfter = after.Relations,
            Constrained = ConstrainedName(after.Status),
            Segments = related.Count == 0 ? null : related.Select(x => Info(x, after.Segs[x], is3D)).ToList(),
            Changed = NullIfEmpty(diff.Changed.Where(x => !related.Contains(x)).Take(ListMax).Select(x => Info(x, after.Segs[x], is3D, before.Segs[x].Length)).ToList()),
            Checks = checks,
            Resolved = refs.Select(r => r.Info("entities")).ToList(),
        };
    }

    /// <summary>
    /// A relation SOLIDWORKS ignored because the sketch already holds it: nothing changed, so nothing is undone; the
    /// geometry is checked as for an added relation.
    /// </summary>
    private static SketchRelationResult Held(SwContext ctx, IModelDoc2 d, ISketch sketch, string rel, List<Resolved> refs, Xform m2s,
        SkState before, string held, string labels)
    {
        bool is3D = sketch.Is3D();
        var checks = new List<string> { $"already held: {held}" };
        if (!is3D)
        {
            var items = refs.Select(r => ItemOf(r, sketch, m2s)).ToList();
            if (items.Any(i => i.Kind is "external" or "other")) checks.Add("geometry not checked (model geometry, or a segment of a non-parallel sketch)");
            string? problem = rel == "pierce" ? PierceGeometry(d, sketch, refs, checks) : RelationGeometry(rel == "merge" ? "coincident" : rel, items, checks);
            if (problem is not null)
                throw new SwException(ErrorCodes.VerifyFailed,
                    $"SOLIDWORKS ignored the relation '{rel}' for {labels}: no relation was added. The sketch holds it ({held}), but the geometry doesn't satisfy it: {problem}.",
                    "The sketch may not solve; check sketch_info.");
        }
        var related = refs.Where(r => r.Obj is ISketchSegment s && InSketch(s, sketch)).Select(r => ((ISketchSegment)r.Obj).GetName())
            .Where(before.Segs.ContainsKey).Distinct().ToList();
        return new SketchRelationResult
        {
            Doc = ctx.Title(d),
            Sketch = ((IFeature)sketch).Name,
            Relation = rel,
            RelationsBefore = before.Relations,
            RelationsAfter = before.Relations,
            Constrained = ConstrainedName(before.Status),
            Segments = related.Count == 0 ? null : related.Select(x => Info(x, before.Segs[x], is3D)).ToList(),
            Checks = checks,
            Resolved = refs.Select(r => r.Info("entities")).ToList(),
        };
    }

    // ============================================================================================= sketch_constrain

    private const int MaxSteps = 100;

    private sealed record Step(SketchConstraint S, string Kind, RelSpec? Spec, double? Target);

    /// <summary>
    /// A step's reference, held from the start of the call. A sketch point that ends or centers a segment is held by
    /// that segment, so a later step finds it where the solver has moved it (and after a merge replaced the point
    /// object); anything else as it was resolved.
    /// </summary>
    private sealed record Pin(Resolved R, PointLoc? Loc);

    /// <summary>
    /// The sketch as the last step left it (S55). Reading a sketch back costs about 50 ms a segment, and a step read it three
    /// times (as its start, after the add, and again as the next step's start), so 20 steps on 25 segments ran past 50 s
    /// while SOLIDWORKS spent about 10 ms on each add. A step changes the sketch only through its add, so the state read
    /// after it is the next step's start: one read a step.
    /// </summary>
    private sealed class Carry
    {
        public SkState? State { get; set; }
    }

    /// <summary>sketch_constrain's time limit: the default, or more when the steps need it (S55).</summary>
    internal static TimeSpan ConstrainTimeout(TimeSpan @default, int steps) =>
        TimeSpan.FromSeconds(Math.Max(@default.TotalSeconds, ConstrainBaseS + ConstrainStepS * steps));

    /// <summary>
    /// Seconds allowed a step, whatever its kind: every kind cost the same in the probe (the read, not the add). A step on
    /// 25 segments took about 1.7 s, resolving its references included; 5 s covers a sketch of about 80.
    /// </summary>
    private const double ConstrainStepS = 5;

    /// <summary>Seconds for the reads before the first step and after the last.</summary>
    private const double ConstrainBaseS = 30;

    /// <summary>
    /// sketch_constrain: relations and dimensions in one call, in order, each one checked as sketch_relation_add and
    /// sketch_dimension_add check it. All arguments and references are checked before the first step; a step that fails
    /// is undone as those tools undo it, the steps before it are kept and the ones after it are not run.
    /// </summary>
    public Task<SketchConstrainResult> ConstrainAsync(string? doc, IReadOnlyList<SketchConstraint>? steps, CancellationToken ct = default)
    {
        if (steps is null || steps.Count == 0)
            throw SwException.InvalidArgument("'steps' must hold at least one relation or dimension.");
        if (steps.Count > MaxSteps)
            throw SwException.InvalidArgument($"'steps' holds {steps.Count} steps; at most {MaxSteps} per call.");
        var plan = new List<Step>();
        for (int i = 0; i < steps.Count; i++)
        {
            var s = steps[i] ?? throw SwException.InvalidArgument($"'steps[{i}]' is null.");
            bool rel = !string.IsNullOrWhiteSpace(s.Relation), dim = !string.IsNullOrWhiteSpace(s.Dimension);
            if (rel == dim)
                throw SwException.InvalidArgument($"'steps[{i}]' needs either 'relation' or 'dimension' (got {(rel ? "both" : "neither")}).",
                    "e.g. {relation:'horizontal', entities:[{name:'Line1'}]} or {dimension:'linear', entities:[{name:'Line1'}], valueMm:100}.");
            try
            {
                if (rel)
                {
                    if (s.ValueMm is not null || s.ValueDeg is not null || s.TextAt is not null)
                        throw SwException.InvalidArgument("A relation takes no valueMm, valueDeg or textAt.");
                    var (r, spec) = RelationArgs(s.Relation, s.Entities?.Length ?? 0);
                    plan.Add(new Step(s, r, spec, null));
                }
                else
                {
                    var (k, target) = DimensionArgs(s.Dimension, s.Entities?.Length ?? 0, s.ValueMm, s.ValueDeg, s.TextAt);
                    plan.Add(new Step(s, k, null, target));
                }
            }
            catch (SwException ex)
            {
                throw new SwException(ex.Code, $"steps[{i}]: {ex.Message} Nothing was changed.", ex.Hint);
            }
        }
        bool anyDimension = plan.Any(p => p.Spec is null);
        var options = RunOptions.Write(doc) with
        {
            DialogRules = anyDimension ? [DialogRules.ModifyDimension, DialogRules.OverdefiningDimension] : null,
            Timeout = ConstrainTimeout(session.Options.DefaultTimeout, plan.Count),
        };
        return session.RunAsync("sketch_constrain", ctx => Constrain(ctx, plan, anyDimension), options, ct);
    }

    private static SketchConstrainResult Constrain(SwContext ctx, List<Step> plan, bool twoD)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var d = DocOf(ctx);
        var sketch = OpenSketch(ctx, d, "sketch_constrain", twoD);
        var feat = (IFeature)sketch;
        bool is3D = sketch.Is3D();
        var m2s = is3D ? Xform.Identity : SketchService.SketchToModel(sketch).Inverse();
        var start = SkState.Take(sketch);
        var dimsBefore = FeatureVerifier.Dimensions(feat).Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Every reference is resolved against the sketch as it is before the first step: a point {at:[x,y]} is where the
        // caller saw it, and a reference that does not resolve fails the call before anything changed.
        var pins = new List<List<Pin>>();
        for (int i = 0; i < plan.Count; i++)
        {
            var step = plan[i];
            var entities = step.S.Entities!;
            List<Resolved> refs;
            try { refs = Refs(ctx, d, sketch, m2s, entities, $"steps[{i}].entities", step.Spec is null ? step.Kind : null, step.Spec is null ? DimensionKinds : RelationKinds); }
            catch (SwException ex)
            {
                // Not every resolver message names the argument ("No sketch segment named 'Line99'"): say which step.
                string prefix = ex.Message.Contains($"steps[{i}]", StringComparison.Ordinal) ? "" : $"steps[{i}] ({step.Kind}): ";
                throw new SwException(ex.Code, $"{prefix}{ex.Message} Nothing was changed.", ex.Hint);
            }
            if (step.Spec is null && refs.Count != entities.Length)
                throw SwException.InvalidArgument($"'steps[{i}].entities' names the same entity twice. Nothing was changed.");
            pins.Add(refs.Select(r => PinOf(r, sketch, start, is3D)).ToList());
        }

        var done = new List<SketchConstrainStep>();
        var carry = new Carry { State = start };
        for (int i = 0; i < plan.Count; i++)
        {
            var step = plan[i];
            string what = $"{step.Kind} {(step.Spec is null ? "dimension" : "relation")}";
            try
            {
                var now = carry.State!;
                var refs = pins[i].Select(p => Unpin(sketch, p, now)).ToList();
                if (step.Spec is not null)
                {
                    var r = AddRelation(ctx, d, sketch, step.Kind, step.Spec, refs, $"Step {i + 1}: ", carry);
                    done.Add(new SketchConstrainStep { Step = i + 1, Relation = step.Kind, Checks = r.Checks });
                }
                else
                {
                    var r = AddDimension(ctx, d, sketch, step.Kind, refs, step.Target, step.S.TextAt, $"Step {i + 1}: ", carry);
                    done.Add(new SketchConstrainStep { Step = i + 1, Dimension = r.Dimension, Kind = step.Kind, Checks = r.Checks });
                }
            }
            catch (SwException ex)
            {
                string kept = done.Count == 0
                    ? "No step before it was applied"
                    : $"Steps 1-{done.Count} were applied and kept ({string.Join(", ", done.Select(StepLabel))}); continue from step {i + 1}";
                string rest = i + 1 < plan.Count ? $"; steps {i + 2}-{plan.Count} were not run" : "";
                throw new SwException(ex.Code, $"Step {i + 1} of {plan.Count} ({what}) failed: {ex.Message} {kept}{rest}.", ex.Hint);
            }
        }

        var end = carry.State!;
        var diff = Diff(start, end);
        var added = FeatureVerifier.Dimensions(feat).Where(x => !dimsBefore.Contains(x.Name)).ToList();
        return new SketchConstrainResult
        {
            Doc = ctx.Title(d),
            Sketch = feat.Name,
            Steps = done,
            RelationsBefore = start.Relations,
            RelationsAfter = end.Relations,
            Dimensions = added.Count,
            Constrained = ConstrainedName(end.Status),
            Changed = NullIfEmpty(diff.Changed.Take(ListMax).Select(n => Info(n, end.Segs[n], is3D, start.Segs[n].Length)).ToList()),
            ChangedCount = diff.Changed.Count > ListMax ? diff.Changed.Count : null,
            DurationS = Math.Round(clock.Elapsed.TotalSeconds, 1),
        };
    }

    private static string StepLabel(SketchConstrainStep s) => s.Dimension is { } dim ? dim.Name : s.Relation!;

    private static Pin PinOf(Resolved r, ISketch sketch, SkState start, bool is3D)
    {
        if (is3D || r.Obj is not ISketchPoint p || (p.GetSketch() is ISketch owner && !SameSketch(owner, sketch))) return new Pin(r, null);
        var loc = Locate(start, new Vec3(p.X, p.Y, 0));
        return new Pin(r, loc.Segment is null ? null : loc);
    }

    /// <summary>The pinned entity now: a held sketch point is taken again from its segment.</summary>
    private static Resolved Unpin(ISketch sketch, Pin pin, SkState now)
    {
        if (pin.Loc is not { Segment: string seg } loc) return pin.R;
        var s = FindSegment(sketch, seg) ?? throw new SwException(ErrorCodes.EntityStale,
            $"{pin.R.Label} was an end of {seg}, which is no longer in the sketch.", "Check the sketch with sketch_info.");
        var point = PointOf(s, loc.Which) ?? throw new SwException(ErrorCodes.EntityStale,
            $"{pin.R.Label}: the point of {seg} it was could not be read.", "Pass the point by its current position (sketch_info).");
        return new Resolved { Obj = point, Kind = EntityKind.SketchPoint, Label = pin.R.Label, Distance = pin.R.Distance };
    }

    /// <summary>A segment's start ('s'), end ('e') or center ('c') point.</summary>
    private static ISketchPoint? PointOf(ISketchSegment s, char which)
    {
        switch (s.GetType())
        {
            case (int)swSketchSegments_e.swSketchLINE when s is ISketchLine l:
                return which switch { 's' => l.SkStart(), 'e' => l.SkEnd(), _ => null };
            case (int)swSketchSegments_e.swSketchARC when s is ISketchArc a:
                return which switch { 's' => a.SkStart(), 'e' => a.SkEnd(), _ => a.SkCenter() };
            case (int)swSketchSegments_e.swSketchELLIPSE when s is ISketchEllipse e:
                return which switch { 's' => e.SkStart(), 'e' => e.SkEnd(), _ => e.SkCenter() };
            case (int)swSketchSegments_e.swSketchSPLINE when s is ISketchSpline sp:
                var pts = sp.SkFitPoints();
                return pts.Count == 0 ? null : which switch { 's' => pts[0], 'e' => pts[^1], _ => null };
            default:
                return null;
        }
    }

    private static void CheckRelationTargets(string rel, IReadOnlyList<Item> it)
    {
        if (it.Any(i => i.Kind is "external" or "other")) return; // SOLIDWORKS decides for model geometry
        string got = string.Join(" + ", it.Select(i => i.Kind));
        bool lines = it.All(i => i.Kind == "line");
        bool round(Item i) => i.Kind is "arc" or "circle";
        string? problem = rel switch
        {
            "horizontal" or "vertical" => lines || it.All(i => i.Kind == "point") && it.Count >= 2 ? null : "lines, or two or more points",
            "coincident" => it.Any(i => i.Kind == "point") ? null : "a point and a point, line or arc",
            "collinear" or "parallel" or "perpendicular" => lines ? null : "lines",
            "tangent" => it.Any(round) && it.All(i => i.Kind is "line" or "arc" or "circle") ? null : "an arc or circle and a line, arc or circle",
            "concentric" => it.Any(round) && it.All(i => round(i) || i.Kind == "point") ? null : "arcs/circles (or a point and an arc/circle)",
            "equal" => lines || it.All(round) ? null : "all lines, or all arcs/circles",
            "symmetric" => it[^1].Kind == "line" ? null : "two entities and a symmetry line",
            "midpoint" => it.Count(i => i.Kind == "point") == 1 && it.Count(i => i.Kind == "line") == 1 ? null : "a point and a line",
            "intersection" => it.Count(i => i.Kind == "point") == 1 && it.Count(i => i.Kind == "line") == 2 ? null : "a point and two lines",
            "merge" => it.All(i => i.Kind == "point") ? null : "two sketch points",
            _ => null,
        };
        if (problem is not null)
            throw SwException.InvalidArgument($"'{rel}' takes {problem} (got {got}).", "sketch_info shows each segment's kind; points are {at:[x,y]}.");
    }

    /// <summary>pierce: one point of this sketch and a curve that can cross its plane (a model edge or a segment of another sketch).</summary>
    private static void CheckPierceTargets(IReadOnlyList<Resolved> refs, ISketch sketch)
    {
        var curve = refs.FirstOrDefault(r => r.Obj is not ISketchPoint);
        bool ok = refs.Count(r => r.Obj is ISketchPoint p && (p.GetSketch() is not ISketch o || SameSketch(o, sketch))) == 1 &&
                  (curve?.Obj is IEdge || curve?.Obj is ISketchSegment s && !InSketch(s, sketch));
        if (!ok)
            throw SwException.InvalidArgument($"'pierce' takes a sketch point and a curve that crosses the sketch plane (got {string.Join(" + ", refs.Select(r => r.Label))}).",
                "The curve is a model edge ({type:'edge', at:[x,y,z]}) or a segment of another sketch ({name:'Line1', sketch:'Sketch1'}).");
    }

    /// <summary>Where a sketch point sits, found again after the call through the segment it ends or centers (or a free point).</summary>
    private sealed record PointLoc(string? Segment, char Which, Vec3 At);

    private static PointLoc Locate(SkState s, Vec3 p)
    {
        foreach (var (n, g) in s.Segs)
        {
            if (g.HasEnds && g.Start.DistanceTo(p) < JoinTol) return new(n, 's', p);
            if (g.HasEnds && g.End.DistanceTo(p) < JoinTol) return new(n, 'e', p);
            if (g.Kind is "arc" or "circle" or "ellipse" && g.Center.DistanceTo(p) < JoinTol) return new(n, 'c', p);
        }
        return new(null, 'p', p);
    }

    private static Vec3? PositionOf(SkState s, PointLoc l) =>
        l.Segment is not null && s.Segs.TryGetValue(l.Segment, out var g) ? l.Which switch { 's' => g.Start, 'e' => g.End, _ => g.Center } : null;

    /// <summary>After a merge: the segment ends that held the two points now meet.</summary>
    private static string? MergeGeometry(SkState after, IReadOnlyList<PointLoc> locs, List<string> checks)
    {
        var at = locs.Select(l => PositionOf(after, l)).ToList();
        if (at.Any(p => p is null)) return null; // a free point (merges only happen between segment end points)
        double gap = at.Max(p => p!.Value.DistanceTo(at[0]!.Value));
        if (gap > Tol) return $"the merged points are {Units.Mm(gap)} mm apart";
        checks.Add($"the segment ends meet at [{TopoQuery.Fmt(P2(at[0]!.Value))}]");
        return null;
    }

    /// <summary>pierce: the sketch point now lies on the 3D curve (checked for edges of parts and segments of 2D sketches).</summary>
    private static string? PierceGeometry(IModelDoc2 d, ISketch sketch, IReadOnlyList<Resolved> refs, List<string> checks)
    {
        var pt = (ISketchPoint)refs.First(r => r.Obj is ISketchPoint).Obj;
        var curve = refs.First(r => r.Obj is not ISketchPoint).Obj;
        var pm = SketchService.SketchToModel(sketch).ApplyPoint(new Vec3(pt.X, pt.Y, 0));
        double? dist = null;
        if (curve is IEdge e && d.GetType() == (int)swDocumentTypes_e.swDocPART && e.ClosestPoint(pm) is { Length: >= 3 } c)
            dist = new Vec3(c[0], c[1], c[2]).DistanceTo(pm);
        else if (curve is ISketchSegment s && OwnerOf(s) is ISketch owner && !owner.Is3D())
        {
            var q = SketchService.SketchToModel(owner).Inverse().ApplyPoint(pm); // the point in the other sketch's coordinates
            double inPlane = DistanceTo(Read(s), new Vec3(q.X, q.Y, 0));
            if (double.IsFinite(inPlane)) dist = Math.Sqrt(inPlane * inPlane + q.Z * q.Z);
        }
        if (dist is not double dd)
        {
            checks.Add("point-on-curve not checked (it is checked for edges of parts and lines/arcs of 2D sketches)");
            return null;
        }
        if (dd > Tol) return $"the point is {Units.Mm(dd)} mm off the curve";
        checks.Add($"the point lies on the curve, at [{TopoQuery.Fmt(Units.Mm(pm))}] model mm");
        return null;
    }

    /// <summary>Tier-B check of a relation on the solved geometry; returns the problem or null.</summary>
    private static string? RelationGeometry(string rel, IReadOnlyList<Item> it, List<string> checks)
    {
        if (it.Any(i => i.Kind is "external" or "other")) return null;
        bool lines = it.All(i => i.Kind == "line");
        bool points = it.All(i => i.Kind == "point");
        bool round(Item i) => i.Kind is "arc" or "circle";
        string L(Item i) => i.R.Label;
        switch (rel)
        {
            case "horizontal" or "vertical":
            {
                bool h = rel == "horizontal";
                if (lines)
                {
                    foreach (var l in it)
                        if (Math.Abs(h ? l.B.Y - l.A.Y : l.B.X - l.A.X) > Tol) return $"{L(l)} is not {rel}";
                    checks.Add($"{rel}: {it.Count} line(s)");
                }
                else if (points)
                {
                    if (it.Any(p => Math.Abs(h ? p.P.Y - it[0].P.Y : p.P.X - it[0].P.X) > Tol)) return $"the points are not {(h ? "level" : "plumb")}";
                    checks.Add($"{rel}: points aligned");
                }
                return null;
            }
            case "parallel" or "collinear" or "perpendicular" when lines:
            {
                var d0 = (it[0].B - it[0].A).Normalized();
                foreach (var l in it.Skip(1))
                {
                    var di = (l.B - l.A).Normalized();
                    if (rel == "perpendicular" ? Math.Abs(d0.Dot(di)) > AngTol : Math.Abs(Cross2(d0, di)) > AngTol)
                        return $"{L(l)} is not {rel} to {L(it[0])}";
                    if (rel == "collinear" && PointLineDistance(l.A, it[0].A, it[0].B) > Tol) return $"{L(l)} is parallel but not on the line of {L(it[0])}";
                }
                checks.Add(rel);
                return null;
            }
            case "equal":
            {
                double v0 = lines ? it[0].A.DistanceTo(it[0].B) : it[0].Radius;
                foreach (var x in it.Skip(1))
                    if (Math.Abs((lines ? x.A.DistanceTo(x.B) : x.Radius) - v0) > Tol) return $"{L(x)} differs from {L(it[0])}";
                checks.Add(lines ? $"equal length {Units.Mm(v0)} mm" : $"equal radius {Units.Mm(v0)} mm");
                return null;
            }
            case "concentric":
            {
                var c0 = it[0].Anchor;
                if (it.Any(x => x.Anchor.DistanceTo(c0) > Tol)) return "the centers differ";
                checks.Add("common center");
                return null;
            }
            case "coincident" or "midpoint":
            {
                var p = it.First(i => i.Kind == "point");
                var o = it.First(i => !ReferenceEquals(i, p));
                double dist = rel == "midpoint" ? p.P.DistanceTo((o.A + o.B) / 2) : o.Kind switch
                {
                    "point" => p.P.DistanceTo(o.P),
                    "line" => PointLineDistance(p.P, o.A, o.B),
                    "arc" or "circle" => Math.Abs(p.P.DistanceTo(o.C) - o.Radius),
                    _ => 0,
                };
                if (dist > Tol) return $"the point is {Units.Mm(dist)} mm off {(rel == "midpoint" ? "the midpoint of " : "")}{L(o)}";
                checks.Add(rel == "midpoint" ? "point at the midpoint" : "point on the entity");
                return null;
            }
            case "tangent":
            {
                var a = it.First(round);
                var o = it.First(i => !ReferenceEquals(i, a));
                double err = o.Kind == "line"
                    ? Math.Abs(PointLineDistance(a.C, o.A, o.B) - a.Radius)
                    : Math.Min(Math.Abs(a.C.DistanceTo(o.C) - (a.Radius + o.Radius)), Math.Abs(a.C.DistanceTo(o.C) - Math.Abs(a.Radius - o.Radius)));
                if (err > Tol) return $"{L(a)} and {L(o)} are not tangent ({Units.Mm(err)} mm off)";
                checks.Add("tangent");
                return null;
            }
            case "symmetric" when it is [{ Kind: "point" } p1, { Kind: "point" } p2, { Kind: "line" } axis]:
            {
                double err = Reflect(p1.P, axis.A, axis.B).DistanceTo(p2.P);
                if (err > Tol) return $"the points are not mirror images about {L(axis)} ({Units.Mm(err)} mm off)";
                checks.Add("points symmetric");
                return null;
            }
            case "intersection" when it.Count(i => i.Kind == "line") == 2:
            {
                var p = it.First(i => i.Kind == "point");
                var ls = it.Where(i => i.Kind == "line").ToList();
                if (LineIntersection(ls[0].A, ls[0].B, ls[1].A, ls[1].B) is not Vec3 x) return "the lines are parallel";
                if (x.DistanceTo(p.P) > Tol) return $"the point is {Units.Mm(x.DistanceTo(p.P))} mm from the intersection";
                checks.Add("point at the intersection");
                return null;
            }
        }
        return null;
    }

    // ================================================================================================== sketch_trim

    public Task<SketchChangeResult> TrimAsync(string? doc, double[]? at, CancellationToken ct = default)
    {
        CheckPoint(at, "at", required: true);
        return session.RunAsync("sketch_trim", ctx =>
        {
            var d = DocOf(ctx);
            var sketch = OpenSketch(ctx, d, "sketch_trim", twoD: true);
            var m2s = SketchService.SketchToModel(sketch).Inverse();
            var p = ToSketch(at!, m2s, "at", ctx);
            var before = SkState.Take(sketch);
            if (before.Segs.Count == 0) throw SwException.InvalidArgument("The sketch has no segments to trim.");
            var nearest = before.Segs.Select(kv => (Name: kv.Key, Dist: DistanceTo(kv.Value, p))).Where(x => double.IsFinite(x.Dist))
                .OrderBy(x => x.Dist).FirstOrDefault();
            // Verified recipe: select the segment, then SketchTrim(closest, x, y, 0) with the pick point in sketch coordinates.
            // Only lines, arcs and circles can be measured here; other kinds (splines, ellipses) are left to SketchTrim's own pick.
            bool measurable = nearest.Name is not null && nearest.Dist <= TrimReach;
            if (!measurable && !before.Segs.Values.Any(g => g.Kind is "ellipse" or "spline" or "parabola" or "other"))
                throw new SwException(ErrorCodes.EntityNotFound,
                    $"No segment within {Units.Mm(TrimReach)} mm of [{TopoQuery.Fmt(P2(p))}]" +
                    (nearest.Name is null ? "." : $"; the nearest is {nearest.Name}, {Units.Mm(nearest.Dist)} mm away."),
                    "Pass a point on the piece to remove (sketch_info lists the segments and their end points).");
            d.ClearSelection2(true);
            if (measurable && FindSegment(sketch, nearest.Name!) is { } target && !target.Select4(false, null))
                throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {nearest.Name} to trim it.");
            bool ok = d.SketchManager.SketchTrim((int)swSketchTrimChoice_e.swSketchTrimClosest, p.X, p.Y, 0); // sketch coordinates (verified)
            d.ClearSelection2(true);
            var after = SkState.Take(sketch);
            var diff = Diff(before, after);
            if (diff.None)
                throw new SwException(ErrorCodes.VerifyFailed, $"Nothing was trimmed at [{TopoQuery.Fmt(P2(p))}] (SketchTrim returned {ok}).",
                    "Pick a point on the piece to remove" +
                    (nearest.Name is null ? "." : $" (the nearest segment is {nearest.Name}, {Units.Mm(nearest.Dist)} mm away)."));
            var checks = new List<string> { measurable ? $"trimmed {nearest.Name}" : "geometry changed" };
            if (measurable)
            {
                // The picked segment is gone, shorter, or split into two pieces.
                bool shorter = !after.Segs.TryGetValue(nearest.Name!, out var g1) || g1.Length < before.Segs[nearest.Name!].Length - Tol;
                if (!shorter)
                    ctx.Warn($"{nearest.Name} is not shorter after the trim; check the result with sketch_info.");
            }
            double left = after.Segs.Values.Select(g => DistanceTo(g, p)).Where(double.IsFinite).DefaultIfEmpty(double.PositiveInfinity).Min();
            if (left > 1e-6) checks.Add("the picked piece is gone");
            else ctx.Warn("A segment still passes through the pick point (another entity crosses there?); check the result.");
            return Change(ctx, d, sketch, "trim", before, after, diff, checks);
        }, RunOptions.Write(doc), ct);
    }

    // ================================================================================================ sketch_extend

    public Task<SketchChangeResult> ExtendAsync(string? doc, EntityRef? segment, string? end = "auto", CancellationToken ct = default)
    {
        if (segment is null) throw SwException.InvalidArgument("'segment' is required, e.g. {name:'Line1'}.");
        string which = Lower(end ?? "auto");
        if (which is not ("auto" or "start" or "end")) throw SwException.InvalidArgument($"end '{end}' is not supported.", "Use auto, start or end.");
        return session.RunAsync("sketch_extend", ctx =>
        {
            var d = DocOf(ctx);
            var sketch = OpenSketch(ctx, d, "sketch_extend", twoD: true);
            string sketchName = ((IFeature)sketch).Name;
            var m2s = SketchService.SketchToModel(sketch).Inverse();
            var r = Refs(ctx, d, sketch, m2s, [segment], "segment", EntityKind.SketchSegment)[0];
            var seg = (ISketchSegment)r.Obj;
            string name = seg.GetName();
            var before = SkState.Take(sketch);
            var g = before.Segs[name];
            if (g.Kind is not ("line" or "arc"))
                throw SwException.InvalidArgument($"{r.Label} is a {g.Kind}; only lines and arcs can be extended.");
            var others = before.Segs.Where(kv => kv.Key != name).Select(kv => kv.Value).ToList();
            double aheadEnd = Ahead(g, true, others), aheadStart = Ahead(g, false, others);
            bool[] ends = which switch
            {
                "start" => [false],
                "end" => [true],
                _ => aheadEnd <= aheadStart ? [true, false] : [false, true],
            };
            foreach (bool atEnd in ends)
            {
                // The segment selected, then the pick point near the end to extend, in sketch coordinates (verified: on the
                // Top plane the model coordinates of the same point extended the other end).
                var pick = PickNear(g, atEnd);
                d.ClearSelection2(true);
                if (!SelectOne(d, r, false, 0)) throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {r.Label}.");
                bool ok = d.SketchManager.SketchExtend(pick.X, pick.Y, 0);
                d.ClearSelection2(true);
                var after = SkState.Take(sketch);
                var diff = Diff(before, after);
                if (diff.None && after.Relations == before.Relations && after.Points == before.Points) continue; // nothing ahead of this end
                var ng = after.Segs.GetValueOrDefault(name);
                bool moved = ng is not null && (atEnd ? ng.End : ng.Start).DistanceTo(atEnd ? g.End : g.Start) > Tol;
                bool kept = ng is not null && (atEnd ? ng.Start : ng.End).DistanceTo(atEnd ? g.Start : g.End) < Tol;
                if (ng is null || ng.Length <= g.Length + Tol || !moved || !kept)
                {
                    string rb = Undo(ctx, d, sketchName, before);
                    throw new SwException(ErrorCodes.VerifyFailed,
                        $"SketchExtend changed the sketch without extending the {(atEnd ? "end" : "start")} of {name} (returned {ok}). {rb}");
                }
                var checks = new List<string>
                {
                    $"{name} {Units.Mm(g.Length)} → {Units.Mm(ng.Length)} mm (its {(atEnd ? "end" : "start")} moved to [{TopoQuery.Fmt(P2(atEnd ? ng.End : ng.Start))}], the other end stayed)",
                };
                return Change(ctx, d, sketch, "extend", before, after, diff, checks, [r.Info("segment")]);
            }
            throw new SwException(ErrorCodes.VerifyFailed,
                $"{name} could not be extended: no segment lies ahead of {(which == "auto" ? "either end" : $"its {which}")}.",
                "Extend reaches the next segment along the line (or the arc's circle); draw or move the target first.");
        }, RunOptions.Write(doc), ct);
    }

    /// <summary>A point on the segment close to one end (what a user clicks with the Extend tool).</summary>
    private static Vec3 PickNear(Geo g, bool atEnd)
    {
        if (g.Kind == "line") return atEnd ? g.End + (g.Start - g.End) * 0.1 : g.Start + (g.End - g.Start) * 0.1;
        double a0 = Ang(g.Start - g.Center);
        double sweep = Sweep(g);
        double a = a0 + g.Dir * sweep * (atEnd ? 0.9 : 0.1);
        return g.Center + new Vec3(Math.Cos(a), Math.Sin(a), 0) * g.Radius;
    }

    /// <summary>Distance along the extension of one end to the nearest other segment (∞ when none is ahead).</summary>
    private static double Ahead(Geo g, bool atEnd, IReadOnlyList<Geo> others)
    {
        double best = double.PositiveInfinity;
        if (g.Kind == "line")
        {
            var o = atEnd ? g.End : g.Start;
            var dir = (atEnd ? g.End - g.Start : g.Start - g.End).Normalized();
            foreach (var x in others)
                foreach (var t in RayHits(o, dir, x))
                    best = Math.Min(best, t);
            return best;
        }
        // An arc extends along its circle, away from the end, up to where the arc itself starts again.
        var from = atEnd ? g.End : g.Start;
        int sense = atEnd ? g.Dir : -g.Dir;
        double free = 2 * Math.PI - Sweep(g);
        foreach (var x in others)
            foreach (var p in CircleHits(g.Center, g.Radius, x))
            {
                double da = NormAngle(sense * (Ang(p - g.Center) - Ang(from - g.Center)));
                if (da > 1e-9 && da < free - 1e-9) best = Math.Min(best, da * g.Radius);
            }
        return best;
    }

    // ================================================================================================ sketch_offset

    public Task<SketchChangeResult> OffsetAsync(string? doc, IReadOnlyList<EntityRef>? segments, double distanceMm, string? side = "outward",
        bool chain = false, CancellationToken ct = default)
    {
        double dist = Units.PositiveM(distanceMm, "distanceMm");
        string sd = Lower(side ?? "outward");
        if (sd is not ("outward" or "inward" or "both" or "left" or "right"))
            throw SwException.InvalidArgument($"side '{side}' is not supported.", "Use outward, inward or both for a closed loop; left, right or both for an open chain.");
        if (segments is null || segments.Count == 0)
            throw SwException.InvalidArgument("'segments' must name at least one segment (e.g. the four lines of a rectangle, or one of them with chain=true).");
        return session.RunAsync("sketch_offset", ctx =>
        {
            var d = DocOf(ctx);
            var sketch = OpenSketch(ctx, d, "sketch_offset", twoD: true);
            string sketchName = ((IFeature)sketch).Name;
            var m2s = SketchService.SketchToModel(sketch).Inverse();
            var refs = Refs(ctx, d, sketch, m2s, segments, "segments", EntityKind.SketchSegment);
            var before = SkState.Take(sketch);
            var dimsBefore = FeatureVerifier.Dimensions((IFeature)sketch).Select(x => x.Name).ToHashSet(StringComparer.Ordinal);
            var seeds = refs.Select(r => ((ISketchSegment)r.Obj).GetName()).ToList();
            var loop = (chain ? Chain(before, seeds) : seeds).Select(n => before.Segs[n]).ToList();
            bool closed = IsClosedLoop(loop);
            if (closed && sd is "left" or "right")
                throw SwException.InvalidArgument($"The segments form a closed loop, so side '{sd}' is ambiguous.", "Use side outward, inward or both.");
            if (!closed && sd is "outward" or "inward")
                throw SwException.InvalidArgument($"The segments form an open chain, which has no inside (side '{sd}').",
                    $"Use side left or right (seen along {seeds[0]} from its start to its end, as sketch_info lists them) or both; " +
                    "for a loop, pass all its segments or chain=true.");
            var ob = BoxOf(loop);
            // Verified: a positive distance offsets a closed loop outward (whatever its orientation) and an open chain to the
            // right of the first selected segment (start → end); a negative one goes the other way; bothDirections makes both.
            // The last argument adds the distance's dimension: without it the offset is held by its relation alone, so the
            // sketch reads under defined once rebuilt and no dimension can drive the distance (S43).
            double sign = sd is "inward" or "left" ? -1 : 1;
            d.ClearSelection2(true);
            SelectAll(d, refs, 0);
            bool ok = d.SketchManager.SketchOffset2(sign * dist, sd == "both", chain,
                (int)swSkOffsetCapEndType_e.swSkOffsetNoCaps, (int)swSkOffsetMakeConstructionType_e.swSkOffsetDontMakeConstruction, true);
            d.ClearSelection2(true);
            var after = SkState.Take(sketch);
            var diff = Diff(before, after);
            if (diff.Created.Count == 0)
            {
                string rb0 = diff.None && after.Relations == before.Relations ? "Nothing changed." : Undo(ctx, d, sketchName, before);
                throw new SwException(ErrorCodes.FeatureFailed, $"SketchOffset2 created no offset segments (returned {ok}). {rb0}",
                    "An inward offset larger than the loop fails; check that the segments are the ones you mean.");
            }
            var made = diff.Created.Select(n => after.Segs[n]).ToList();
            var nb = BoxOf(made);
            int matched = made.Count(m => OffsetMatches(m, loop, dist));
            string? got = closed ? Classify(ob, nb, made, dist) : OpenSide(before.Segs[seeds[0]], made, dist);
            string? problem =
                got is not null && got != sd ? (closed ? $"the result went {got} (loop {Size(ob)} → {Size(nb)} mm)" : $"the new segments lie {got} of {seeds[0]}") :
                matched == 0 ? $"none of the {made.Count} new segments lies {Units.Mm(dist)} mm from an original" :
                null;
            if (problem is not null)
            {
                string rb = Undo(ctx, d, sketchName, before);
                throw new SwException(ErrorCodes.VerifyFailed, $"The {sd} offset of {Units.Mm(dist)} mm could not be verified: {problem}. {rb}",
                    "Check that the segments form the loop or chain you mean (chain=true takes the whole connected chain).");
            }
            var checks = new List<string>
            {
                closed ? $"{got}: loop {Size(ob)} → {Size(nb)} mm" :
                got is null ? "open chain: the side was not checked (the first segment is not a line or arc)" : $"{got} of {seeds[0]} (start → end)",
                $"{matched} of {made.Count} new segments lie {Units.Mm(dist)} mm from the originals",
            };
            if (matched < made.Count) ctx.Warn($"{made.Count - matched} new segment(s) are not at {Units.Mm(dist)} mm from an original (corner arcs or joins?); check sketch_info.");
            var dims = FeatureVerifier.Dimensions((IFeature)sketch).Where(x => !dimsBefore.Contains(x.Name)).ToList();
            if (dims.Count == 0)
                ctx.Warn("SOLIDWORKS added no dimension for the offset distance: the sketch reads under defined once rebuilt and no " +
                         "dimension drives the distance; add one with sketch_dimension_add.");
            else
                checks.Add($"{string.Join(", ", dims.Select(x => $"{x.Name} = {x.Value} {x.Unit}"))} drives the distance");
            return Change(ctx, d, sketch, "offset", before, after, diff, checks, refs.Select(x => x.Info("segments")).ToList(),
                side: got ?? sd, box: [Units.Mm(nb.X0), Units.Mm(nb.Y0), Units.Mm(nb.X1), Units.Mm(nb.Y1)], dims: dims);
        }, RunOptions.Write(doc), ct);
    }

    /// <summary>
    /// Which side of an open chain's first segment the offset went: a point the distance off its middle, to the right or
    /// left of its start → end direction, lies on a new segment. Null when the first segment is not a line or an arc.
    /// </summary>
    private static string? OpenSide(Geo first, IReadOnlyList<Geo> made, double d)
    {
        Vec3 mid, tangent;
        switch (first.Kind)
        {
            case "line":
                mid = (first.Start + first.End) / 2;
                tangent = (first.End - first.Start).Normalized();
                break;
            case "arc":
            {
                double a = ArcMidAngle(first.Start, first.End, first.Center, first.Dir);
                mid = first.Center + new Vec3(Math.Cos(a), Math.Sin(a), 0) * first.Radius;
                tangent = new Vec3(-Math.Sin(a), Math.Cos(a), 0) * first.Dir;
                break;
            }
            default:
                return null;
        }
        var right = new Vec3(tangent.Y, -tangent.X, 0);
        bool OnNew(Vec3 p) => made.Any(m => DistanceTo(m, p) < Tol);
        bool r = OnNew(mid + right * d), l = OnNew(mid - right * d);
        return r && l ? "both" : r ? "right" : l ? "left" : "unclear";
    }

    private static string Classify(Box2 ob, Box2 nb, IReadOnlyList<Geo> made, double d)
    {
        double t = d - Tol;
        bool outer = nb.X0 <= ob.X0 - t && nb.X1 >= ob.X1 + t && nb.Y0 <= ob.Y0 - t && nb.Y1 >= ob.Y1 + t;
        bool Inside(Box2 b) => b.X0 >= ob.X0 + t && b.X1 <= ob.X1 - t && b.Y0 >= ob.Y0 + t && b.Y1 <= ob.Y1 - t;
        bool inner = made.Any(m => Inside(BoxOf([m])));
        if (outer && inner) return "both";
        if (outer) return "outward";
        if (Inside(nb)) return "inward";
        return "unclear";
    }

    private static bool OffsetMatches(Geo m, IReadOnlyList<Geo> orig, double d) => m.Kind switch
    {
        "line" => orig.Any(o => o.Kind == "line" && Math.Abs(Cross2((m.End - m.Start).Normalized(), (o.End - o.Start).Normalized())) < AngTol &&
                               Math.Abs(PointLineDistance(m.Start, o.Start, o.End) - d) < Tol),
        "arc" or "circle" =>
            orig.Any(o => o.Kind is "arc" or "circle" && o.Center.DistanceTo(m.Center) < Tol &&
                          (Math.Abs(m.Radius - (o.Radius + d)) < Tol || Math.Abs(m.Radius - (o.Radius - d)) < Tol)) ||
            (Math.Abs(m.Radius - d) < Tol && orig.Any(o => o.HasEnds && (o.Start.DistanceTo(m.Center) < Tol || o.End.DistanceTo(m.Center) < Tol))),
        _ => false,
    };

    /// <summary>The seeds plus every non-construction segment connected to them end to end.</summary>
    private static List<string> Chain(SkState s, IReadOnlyList<string> seeds)
    {
        var names = new List<string>(seeds);
        var seen = new HashSet<string>(seeds, StringComparer.Ordinal);
        var queue = new Queue<string>(seeds);
        while (queue.Count > 0)
        {
            var g = s.Segs[queue.Dequeue()];
            if (!g.HasEnds) continue;
            foreach (var (n, o) in s.Segs)
            {
                if (seen.Contains(n) || o.Construction || !o.HasEnds) continue;
                if (Touch(g, o)) { seen.Add(n); names.Add(n); queue.Enqueue(n); }
            }
        }
        return names;
    }

    // ================================================================================================ sketch_fillet

    public Task<SketchChangeResult> FilletAsync(string? doc, IReadOnlyList<EntityRef>? segments, double[]? at, double? radiusMm,
        IReadOnlyList<FilletCorner>? corners = null, CancellationToken ct = default)
    {
        var radii = CheckFillets(segments, at, radiusMm, corners);
        return session.RunAsync("sketch_fillet", ctx =>
        {
            var d = DocOf(ctx);
            var sketch = OpenSketch(ctx, d, "sketch_fillet", twoD: true);
            string sketchName = ((IFeature)sketch).Name;
            var m2s = SketchService.SketchToModel(sketch).Inverse();
            var before = SkState.Take(sketch);
            var checks = new List<string>();
            var resolved = new List<ResolvedInfo>();
            int done = 0;
            try
            {
                for (; done < radii.Count; done++)
                {
                    var (ra, rb, c) = FilletOne(ctx, d, sketch, sketchName, m2s, corners is null ? segments : null,
                        corners is null ? at : corners[done].At, radii[done]);
                    checks.AddRange(corners is null ? c : c.Select(x => $"corner {done + 1}: {x}"));
                    resolved.Add(ra.Info("segments"));
                    resolved.Add(rb.Info("segments"));
                }
            }
            catch (SwException ex) when (corners is not null)
            {
                // All or none: the corner that failed undid itself; the ones before it are undone here.
                string rest = done == 0 ? "" : $" The {done} fillet(s) before it were undone too: {Undo(ctx, d, sketchName, before, done)}";
                throw new SwException(ex.Code, $"Corner {done + 1} of {radii.Count} (at [{string.Join(", ", corners[done].At!.Select(Num))}]): {ex.Message}{rest}", ex.Hint);
            }
            var after = SkState.Take(sketch);
            return Change(ctx, d, sketch, "fillet", before, after, Diff(before, after), checks, resolved);
        }, RunOptions.Write(doc), ct);
    }

    /// <summary>The arguments of sketch_fillet, and the radius of each corner (m).</summary>
    private static List<double> CheckFillets(IReadOnlyList<EntityRef>? segments, double[]? at, double? radiusMm, IReadOnlyList<FilletCorner>? corners)
    {
        if (corners is null)
        {
            if (radiusMm is not double rm) throw SwException.InvalidArgument("'radiusMm' is required (or 'corners', each with its own).");
            double r = Units.PositiveM(rm, "radiusMm");
            CheckCorner(segments, at);
            return [r];
        }
        if (segments is { Count: > 0 } || at is not null || radiusMm is not null)
            throw SwException.InvalidArgument("'corners' replaces 'segments', 'at' and 'radiusMm' (each corner has its own radiusMm); pass one form.");
        if (corners.Count == 0) throw SwException.InvalidArgument("'corners' is empty.");
        var radii = new List<double>();
        for (int i = 0; i < corners.Count; i++)
        {
            if (corners[i] is not { } c) throw SwException.InvalidArgument($"'corners[{i}]' is empty: give {{at:[x,y], radiusMm}}.");
            CheckPoint(c.At, $"corners[{i}].at", required: true);
            radii.Add(Units.PositiveM(c.RadiusMm, $"corners[{i}].radiusMm"));
            for (int k = 0; k < i; k++)
                if (corners[k].At!.Length == c.At!.Length && corners[k].At!.Zip(c.At, (x, y) => Math.Abs(x - y)).All(x => x < 1e-4))
                    throw SwException.InvalidArgument($"'corners[{k}]' and 'corners[{i}]' are the same corner.");
        }
        return radii;
    }

    /// <summary>One fillet, checked: a new arc of the radius, tangent to both lines. Undoes itself when it fails.</summary>
    private static (Resolved A, Resolved B, List<string> Checks) FilletOne(SwContext ctx, IModelDoc2 d, ISketch sketch, string sketchName,
        Xform m2s, IReadOnlyList<EntityRef>? segments, double[]? at, double r)
    {
        var (a, b, _) = CornerOf(ctx, d, sketch, m2s, segments, at);
        string an = ((ISketchSegment)a.Obj).GetName(), bn = ((ISketchSegment)b.Obj).GetName();
        var before = SkState.Take(sketch);
        d.ClearSelection2(true);
        SelectAll(d, [a, b], 0);
        // KeepGeometry: never the interactive (prompting) option for corners that carry relations or dimensions.
        var made = d.SketchManager.CreateFillet(r, (int)swConstrainedCornerAction_e.swConstrainedCornerKeepGeometry);
        d.ClearSelection2(true);
        var after = SkState.Take(sketch);
        var diff = Diff(before, after);
        var arcs = diff.Created.Where(n => after.Segs[n].Kind == "arc").ToList();
        if (arcs.Count == 0)
        {
            string rb = diff.None ? "Nothing changed." : Undo(ctx, d, sketchName, before);
            throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS made no fillet arc of {Units.Mm(r)} mm between {an} and {bn}{(made is null ? "" : " (it returned a segment)")}. {rb}",
                "The radius may be too large for the segments, or they don't form a corner.");
        }
        var good = arcs.Where(n => Math.Abs(after.Segs[n].Radius - r) < Tol).ToList();
        if (good.Count == 0)
        {
            string rb = Undo(ctx, d, sketchName, before);
            throw new SwException(ErrorCodes.VerifyFailed,
                $"The fillet arc has radius {string.Join(", ", arcs.Select(n => Units.Mm(after.Segs[n].Radius)))} mm, not {Units.Mm(r)} mm. {rb}");
        }
        var arc = after.Segs[good[0]];
        var checks = new List<string> { $"arc {good[0]} r {Units.Mm(arc.Radius)} mm" };
        if (after.Segs.GetValueOrDefault(an) is { Kind: "line" } la && after.Segs.GetValueOrDefault(bn) is { Kind: "line" } lb)
        {
            bool tangent = Math.Abs(PointLineDistance(arc.Center, la.Start, la.End) - r) < Tol &&
                           Math.Abs(PointLineDistance(arc.Center, lb.Start, lb.End) - r) < Tol;
            if (tangent) checks.Add("tangent to both lines");
            else ctx.Warn("The fillet arc is not tangent to both lines; check sketch_info.");
        }
        return (a, b, checks);
    }

    // =============================================================================================== sketch_chamfer

    public Task<SketchChangeResult> ChamferAsync(string? doc, IReadOnlyList<EntityRef>? segments, double[]? at, string? type, double distanceMm,
        double? distance2Mm = null, double? angleDeg = null, CancellationToken ct = default)
    {
        string t = Lower(type ?? "equal");
        double d1 = Units.PositiveM(distanceMm, "distanceMm");
        int apiType;
        double second;
        switch (t)
        {
            case "equal":
                if (distance2Mm is not null || angleDeg is not null)
                    throw SwException.InvalidArgument("type 'equal' takes only distanceMm.", "Use distance_distance or distance_angle for unequal chamfers.");
                apiType = (int)swSketchChamferType_e.swSketchChamfer_DistanceEqual;
                second = d1;
                break;
            case "distance_distance":
                if (distance2Mm is not double dd2) throw SwException.InvalidArgument("type 'distance_distance' needs distance2Mm.");
                apiType = (int)swSketchChamferType_e.swSketchChamfer_DistanceDistance;
                second = Units.PositiveM(dd2, "distance2Mm");
                break;
            case "distance_angle":
                if (angleDeg is not double ad || !double.IsFinite(ad) || ad <= 0 || ad >= 180)
                    throw SwException.InvalidArgument("type 'distance_angle' needs angleDeg between 0 and 180.");
                apiType = (int)swSketchChamferType_e.swSketchChamfer_DistanceAngle;
                second = Units.Rad(ad);
                break;
            default:
                throw SwException.InvalidArgument($"type '{type}' is not supported.", "Use distance_distance, distance_angle or equal.");
        }
        CheckCorner(segments, at);
        return session.RunAsync("sketch_chamfer", ctx =>
        {
            var d = DocOf(ctx);
            var sketch = OpenSketch(ctx, d, "sketch_chamfer", twoD: true);
            string sketchName = ((IFeature)sketch).Name;
            var m2s = SketchService.SketchToModel(sketch).Inverse();
            var (a, b, corner) = CornerOf(ctx, d, sketch, m2s, segments, at);
            string an = ((ISketchSegment)a.Obj).GetName(), bn = ((ISketchSegment)b.Obj).GetName();
            var before = SkState.Take(sketch);
            // Verified: CreateChamfer(type, D, X) puts D on the second selected segment (distance-angle measures the angle
            // from it too) and X on the first. Selecting b, then a puts distanceMm on a, the first segment of the corner.
            d.ClearSelection2(true);
            SelectAll(d, [b, a], 0);
            var made = d.SketchManager.CreateChamfer(apiType, d1, second);
            d.ClearSelection2(true);
            var after = SkState.Take(sketch);
            var diff = Diff(before, after);
            var lines = diff.Created.Where(n => after.Segs[n].Kind == "line").ToList();
            if (lines.Count == 0)
            {
                string rb = diff.None ? "Nothing changed." : Undo(ctx, d, sketchName, before);
                throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS made no chamfer between {an} and {bn}{(made is null ? "" : " (it returned a segment)")}. {rb}",
                    "The distances may be too large for the segments, or they don't form a corner.");
            }
            var checks = new List<string>();
            var cl = after.Segs[lines[0]];
            var ga = before.Segs[an];
            var gb = before.Segs[bn];
            if (corner is Vec3 pc && ga.Kind == "line" && gb.Kind == "line")
            {
                // The chamfer end on a's line, and the one on b's.
                bool startOnA = PointLineDistance(cl.Start, ga.Start, ga.End) <= PointLineDistance(cl.End, ga.Start, ga.End);
                var (ea, eb) = startOnA ? (cl.Start, cl.End) : (cl.End, cl.Start);
                double da = ea.DistanceTo(pc), db = eb.DistanceTo(pc);
                double ang = Math.Acos(Math.Clamp((pc - ea).Normalized().Dot((eb - ea).Normalized()), -1, 1));
                bool Near(double x, double y) => Math.Abs(x - y) < Tol;
                bool onLines = PointLineDistance(ea, ga.Start, ga.End) < Tol && PointLineDistance(eb, gb.Start, gb.End) < Tol;
                bool ok = onLines && t switch
                {
                    "equal" => Near(da, d1) && Near(db, d1),
                    "distance_distance" => Near(da, d1) && Near(db, second),
                    _ => Near(da, d1) && Math.Abs(ang - second) < AngTol * 10,
                };
                string what = t == "distance_angle"
                    ? $"{Units.Mm(da)} mm along {an}, {Math.Round(Units.Deg(ang), 6)}° from {an} ({Units.Mm(db)} mm along {bn})"
                    : $"{Units.Mm(da)} mm along {an}, {Units.Mm(db)} mm along {bn}";
                if (!ok)
                {
                    string rb = Undo(ctx, d, sketchName, before);
                    throw new SwException(ErrorCodes.VerifyFailed,
                        $"The chamfer cuts the corner [{TopoQuery.Fmt(P2(pc))}] {what}, which doesn't match the request. {rb}");
                }
                checks.Add($"chamfer {lines[0]}: {what}");
            }
            else if (corner is Vec3 pc2 && t == "equal" && Math.Abs(cl.Start.DistanceTo(pc2) - d1) < Tol && Math.Abs(cl.End.DistanceTo(pc2) - d1) < Tol)
            {
                checks.Add($"chamfer {lines[0]}: both ends {Units.Mm(d1)} mm from the corner");
            }
            else
            {
                checks.Add($"chamfer line {lines[0]} created (distances checked only between two lines)");
            }
            return Change(ctx, d, sketch, "chamfer", before, after, diff, checks, [a.Info("segments"), b.Info("segments")]);
        }, RunOptions.Write(doc), ct);
    }

    // ================================================================================================ sketch_pattern

    public Task<SketchChangeResult> PatternAsync(SketchPatternRequest q, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(q);
        string kind = Lower(q.Kind);
        if (q.Entities is null || q.Entities.Count == 0) throw SwException.InvalidArgument("'entities' must name at least one segment or point to copy.");
        switch (kind)
        {
            case "linear":
            {
                int nx = q.CountX ?? 1, ny = q.CountY ?? 1;
                if (nx < 1 || ny < 1) throw SwException.InvalidArgument("countX and countY must be at least 1 (they include the seed).");
                if (nx * ny < 2) throw SwException.InvalidArgument("A pattern needs at least 2 instances (countX × countY, seed included).", "E.g. countX: 3, spacingXMm: 20.");
                if (nx * ny > MaxInstances) throw SwException.InvalidArgument($"At most {MaxInstances} instances per call.");
                if (nx > 1) Units.PositiveM(q.SpacingXMm ?? 0, "spacingXMm");
                if (ny > 1) Units.PositiveM(q.SpacingYMm ?? 0, "spacingYMm");
                if (q.AngleDeg is double ang && !double.IsFinite(ang)) throw SwException.InvalidArgument("angleDeg must be a finite number.");
                break;
            }
            case "circular":
            {
                int n = q.Count ?? q.CountX ?? 0;
                if (n < 2) throw SwException.InvalidArgument("A circular pattern needs count ≥ 2 (the seed included).");
                if (n > MaxInstances) throw SwException.InvalidArgument($"At most {MaxInstances} instances per call.");
                CheckPoint(q.Center, "center", required: true);
                if (!double.IsFinite(q.TotalAngleDeg) || q.TotalAngleDeg == 0 || Math.Abs(q.TotalAngleDeg) > 360)
                    throw SwException.InvalidArgument($"totalAngleDeg must be between -360 and 360 and not 0 (got {q.TotalAngleDeg}).",
                        "360 = a full circle; less: the instances span that angle; negative = clockwise.");
                // Verified: once count × step exceeds 360°, SOLIDWORKS spaces the instances 360°/count apart instead.
                double stepDeg = Math.Abs(q.TotalAngleDeg) / (n - 1);
                if (!FullCircle(q.TotalAngleDeg) && n * stepDeg > 360 + 1e-9)
                    throw SwException.InvalidArgument(
                        $"{n} instances spanning {q.TotalAngleDeg}° would be {Math.Round(stepDeg, 6)}° apart, but SOLIDWORKS spaces a circular sketch " +
                        $"pattern evenly around the full circle once count × step exceeds 360°; {n} instances can span at most {Math.Round(360.0 * (n - 1) / n, 6)}°.",
                        "Use totalAngleDeg 360 for an even full circle, or make each copy in its own call: count 2 with totalAngleDeg = the copy's angle (-180 to 180).");
                break;
            }
            default:
                throw SwException.InvalidArgument($"kind '{q.Kind}' is not supported.", "Use linear or circular.");
        }
        return session.RunAsync("sketch_pattern", ctx => kind == "linear" ? LinearPattern(ctx, q) : CircularPattern(ctx, q), RunOptions.Write(q.Doc), ct);
    }

    private static SketchChangeResult LinearPattern(SwContext ctx, SketchPatternRequest q)
    {
        var d = DocOf(ctx);
        var sketch = OpenSketch(ctx, d, "sketch_pattern", twoD: true);
        string sketchName = ((IFeature)sketch).Name;
        var m2s = SketchService.SketchToModel(sketch).Inverse();
        var refs = Refs(ctx, d, sketch, m2s, q.Entities!, "entities", SketchKinds);
        var before = SkState.Take(sketch);
        var seeds = SeedGeos(refs, before);
        var pointSeeds = PointSeeds(refs);
        int nx = q.CountX ?? 1, ny = q.CountY ?? 1;
        double dx = nx > 1 ? Units.M(q.SpacingXMm!.Value) : 0, dy = ny > 1 ? Units.M(q.SpacingYMm!.Value) : 0;
        double ax = Units.Rad(q.AngleDeg ?? 0), ay = ax + Math.PI / 2;
        // Verified: both angles are absolute directions from sketch +x (counter-clockwise), the spacings run along them and
        // the counts include the seed.
        d.ClearSelection2(true);
        SelectAll(d, refs, 0);
        bool ok = d.SketchManager.CreateLinearSketchStepAndRepeat(nx, ny, dx > 0 ? dx : Math.Max(dy, 0.001), dy > 0 ? dy : Math.Max(dx, 0.001),
            ax, ay, "", false, false, false, false, false);
        d.ClearSelection2(true);
        var after = SkState.Take(sketch);
        var diff = Diff(before, after);
        if (diff.Created.Count == 0 && after.Points == before.Points)
        {
            string rb0 = diff.None && after.Relations == before.Relations ? "Nothing changed." : Undo(ctx, d, sketchName, before);
            throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS created no pattern instances (returned {ok}). {rb0}",
                "Check the entities and spacing (instances may not overlap the seed).");
        }
        var made = Copies(diff, after, seeds);
        var u = new Vec3(Math.Cos(ax), Math.Sin(ax), 0);
        var v = new Vec3(Math.Cos(ay), Math.Sin(ay), 0);
        var offsets = new List<Vec3>();
        for (int ix = 0; ix < nx; ix++)
            for (int iy = 0; iy < ny; iy++)
                if (ix != 0 || iy != 0) offsets.Add(u * (ix * dx) + v * (iy * dy));
        var expected = seeds.SelectMany(s => offsets.Select(o => MapGeo(s, p => p + o))).ToList();
        bool segsOk = seeds.Count == 0 || MatchAll(made, expected);
        bool ptsOk = pointSeeds.Count == 0 || NewPointsAt(before, after, pointSeeds.SelectMany(p => offsets.Select(o => p + o)));
        if (!segsOk || !ptsOk)
        {
            string rb = Undo(ctx, d, sketchName, before);
            throw new SwException(ErrorCodes.VerifyFailed,
                $"The pattern's copies are not at the requested positions ({made.Count} segment(s) where {expected.Count} were expected" +
                $"{(pointSeeds.Count > 0 ? $", the {pointSeeds.Count * offsets.Count} point(s) {(ptsOk ? "in place" : "not all in place")}" : "")}). {rb}");
        }
        var checks = new List<string>
        {
            $"{offsets.Count} instance(s) along {Math.Round(Units.Deg(ax), 6)}°{(ny > 1 ? $" and {Math.Round(Units.Deg(ay), 6)}°" : "")}: " +
            $"{made.Count} new segment(s){(pointSeeds.Count > 0 ? $" and {pointSeeds.Count * offsets.Count} point(s)" : "")} at the predicted positions",
        };
        return Change(ctx, d, sketch, "pattern", before, after, diff, checks, refs.Select(r => r.Info("entities")).ToList());
    }

    private static SketchChangeResult CircularPattern(SwContext ctx, SketchPatternRequest q)
    {
        var d = DocOf(ctx);
        var sketch = OpenSketch(ctx, d, "sketch_pattern", twoD: true);
        string sketchName = ((IFeature)sketch).Name;
        var m2s = SketchService.SketchToModel(sketch).Inverse();
        var refs = Refs(ctx, d, sketch, m2s, q.Entities!, "entities", SketchKinds);
        var center = ToSketch(q.Center!, m2s, "center", ctx);
        int n = q.Count ?? q.CountX ?? 2;
        // The step between instances, counter-clockwise positive: a full circle is split into n steps, a partial angle is
        // spanned by the n instances (n - 1 steps).
        double step = FullCircle(q.TotalAngleDeg) ? Math.Sign(q.TotalAngleDeg) * 2 * Math.PI / n : Units.Rad(q.TotalAngleDeg) / (n - 1);
        var before = SkState.Take(sketch);
        var seeds = SeedGeos(refs, before);
        var pointSeeds = PointSeeds(refs);
        // Verified: SOLIDWORKS rotates about the middle of the selection's bounding box + R·(cos A, sin A), and
        // PatternSpacing is the angle between instances, positive = clockwise.
        var box = BoxOf(seeds, pointSeeds);
        var reference = new Vec3((box.X0 + box.X1) / 2, (box.Y0 + box.Y1) / 2, 0);
        double radius = reference.DistanceTo(center);
        // Verified: it returns False for R = 0 and for a negative A (A = 270° works where -90° fails). Never send a call
        // known to fail: after four failed calls a document faults (RPC_E_SERVERFAULT) when it is closed while active.
        if (radius < MinPatternRadius)
            throw new SwException(ErrorCodes.NotSupported,
                $"The center [{TopoQuery.Fmt(P2(center))}] is the middle of the entities' bounding box, the point SOLIDWORKS carries around the " +
                "circle; its API can't pattern about that point (radius 0).",
                "Pattern geometry whose box middle is off the center (e.g. one half of a line through it), or draw the copies with sketch_add.");
        double angle = NormAngle(Math.Atan2(center.Y - reference.Y, center.X - reference.X));
        if (!(angle > 0) || angle >= 2 * Math.PI) angle = 0; // no -0 and no 2π from rounding
        d.ClearSelection2(true);
        SelectAll(d, refs, 0);
        bool ok = d.SketchManager.CreateCircularSketchStepAndRepeat(radius, angle, n, -step, true, "", false, false, false);
        d.ClearSelection2(true);
        var after = SkState.Take(sketch);
        var diff = Diff(before, after);
        if (diff.Created.Count == 0 && after.Points == before.Points)
        {
            string rb0 = diff.None && after.Relations == before.Relations ? "Nothing changed." : Undo(ctx, d, sketchName, before);
            throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS created no pattern instances (returned {ok}). {rb0}",
                "Check the entities, count and center.");
        }
        var made = Copies(diff, after, seeds);
        var expected = Rotated(seeds, center, n, step);
        bool segsOk = seeds.Count == 0 || MatchAll(made, expected);
        bool ptsOk = pointSeeds.Count == 0 || NewPointsAt(before, after, RotatedPoints(pointSeeds, center, n, step));
        string about = $"about [{TopoQuery.Fmt(P2(center))}]";
        if (!segsOk || !ptsOk)
        {
            string rb = Undo(ctx, d, sketchName, before);
            throw new SwException(ErrorCodes.VerifyFailed,
                $"The copies are not the seeds rotated {about} in steps of {Math.Round(Units.Deg(step), 6)}° ({made.Count} segment(s) where " +
                $"{expected.Count} were expected{(pointSeeds.Count > 0 ? $", the points {(ptsOk ? "in place" : "not all in place")}" : "")}). {rb}",
                "Pattern lines, arcs, circles and points (the rotation reference of other kinds may differ), or report this case.");
        }
        var checks = new List<string>
        {
            $"{made.Count} segment cop{(made.Count == 1 ? "y" : "ies")}{(pointSeeds.Count > 0 ? $" and {pointSeeds.Count * (n - 1)} point(s)" : "")} " +
            $"rotated {about} in steps of {Math.Round(Units.Deg(Math.Abs(step)), 6)}° {(step > 0 ? "counter-clockwise" : "clockwise")}",
        };
        // Verified: SOLIDWORKS also adds one sketch point at the pattern's center.
        if (NewPointsAt(before, after, [center])) checks.Add($"SOLIDWORKS added a sketch point at the center [{TopoQuery.Fmt(P2(center))}]");
        return Change(ctx, d, sketch, "pattern", before, after, diff, checks, refs.Select(r => r.Info("entities")).ToList());
    }

    private static bool FullCircle(double totalAngleDeg) => Math.Abs(Math.Abs(totalAngleDeg) - 360) < 1e-9;

    /// <summary>The selected sketch points' positions (sketch coordinates).</summary>
    private static List<Vec3> PointSeeds(IEnumerable<Resolved> refs) =>
        refs.Where(r => r.Obj is ISketchPoint).Select(r => SketchPointPos((ISketchPoint)r.Obj)).ToList();

    private static IEnumerable<Vec3> RotatedPoints(IReadOnlyList<Vec3> points, Vec3 center, int count, double step)
    {
        foreach (var p in points)
            for (int k = 1; k < count; k++)
                yield return Rotate(p, center, k * step);
    }

    /// <summary><paramref name="p"/> turned by <paramref name="a"/> (counter-clockwise) about <paramref name="center"/>.</summary>
    private static Vec3 Rotate(Vec3 p, Vec3 center, double a)
    {
        double c = Math.Cos(a), s = Math.Sin(a);
        var v = p - center;
        return center + new Vec3(v.X * c - v.Y * s, v.X * s + v.Y * c, 0);
    }

    /// <summary>A segment moved by a rigid map of the sketch plane (a reflection reverses arcs).</summary>
    private static Geo MapGeo(Geo g, Func<Vec3, Vec3> f, bool flips = false) =>
        g with { Start = f(g.Start), End = f(g.End), Center = f(g.Center), Dir = flips ? -g.Dir : g.Dir };

    /// <summary>True when each expected position holds more sketch points than before (a new point landed there).</summary>
    private static bool NewPointsAt(SkState before, SkState after, IEnumerable<Vec3> expected) =>
        expected.All(p => after.PointsAt.Count(x => x.DistanceTo(p) < Tol * 10) > before.PointsAt.Count(x => x.DistanceTo(p) < Tol * 10));

    /// <summary>The seed segments' geometry (points are counted separately).</summary>
    private static List<Geo> SeedGeos(IEnumerable<Resolved> refs, SkState s) =>
        refs.Where(r => r.Obj is ISketchSegment).Select(r => s.Segs[((ISketchSegment)r.Obj).GetName()]).Where(g => g.Kind != "text").ToList();

    /// <summary>
    /// The created segments that are copies of the seeds: text is skipped, and so are construction helpers SOLIDWORKS may
    /// add (pattern axes, mirror links) unless a seed is construction geometry itself.
    /// </summary>
    private static List<Geo> Copies(SkDiff diff, SkState after, IReadOnlyList<Geo> seeds)
    {
        bool constructionSeeds = seeds.Any(s => s.Construction);
        return diff.Created.Select(n => after.Segs[n]).Where(g => g.Kind != "text" && (constructionSeeds || !g.Construction)).ToList();
    }

    /// <summary>The expected copies of a circular pattern: each seed turned k·step about the center (k = 1 … count - 1).</summary>
    private static List<Geo> Rotated(IReadOnlyList<Geo> seeds, Vec3 center, int count, double step)
    {
        var list = new List<Geo>();
        foreach (var s in seeds)
            for (int k = 1; k < count; k++)
            {
                double a = k * step;
                list.Add(MapGeo(s, p => Rotate(p, center, a)));
            }
        return list;
    }

    /// <summary>True when every created segment matches a distinct expected one (kind, size, anchor and end points).</summary>
    private static bool MatchAll(IReadOnlyList<Geo> made, IReadOnlyList<Geo> expected)
    {
        if (made.Count != expected.Count) return false;
        var used = new bool[expected.Count];
        foreach (var m in made)
        {
            int k = -1;
            for (int i = 0; i < expected.Count && k < 0; i++)
                if (!used[i] && SameCopy(expected[i], m))
                    k = i;
            if (k < 0) return false;
            used[k] = true;
        }
        return true;
    }

    /// <summary>
    /// A created segment is the expected copy: same kind, radius and length, the anchor in place, and the end points in
    /// place in either order (so a copy that was moved but not turned fails).
    /// </summary>
    private static bool SameCopy(Geo e, Geo m)
    {
        const double t = Tol * 10;
        if (e.Kind != m.Kind || Math.Abs(e.Radius - m.Radius) > Tol || Math.Abs(e.Length - m.Length) > t || e.Anchor.DistanceTo(m.Anchor) > t)
            return false;
        if (!e.HasEnds || !m.HasEnds) return e.HasEnds == m.HasEnds;
        return (e.Start.DistanceTo(m.Start) < t && e.End.DistanceTo(m.End) < t) || (e.Start.DistanceTo(m.End) < t && e.End.DistanceTo(m.Start) < t);
    }

    // ================================================================================================= sketch_mirror

    public Task<SketchChangeResult> MirrorAsync(string? doc, IReadOnlyList<EntityRef>? entities, EntityRef? about, CancellationToken ct = default)
    {
        if (entities is null || entities.Count == 0) throw SwException.InvalidArgument("'entities' must name at least one segment or point to mirror.");
        if (about is null) throw SwException.InvalidArgument("'about' is required: the line or centerline to mirror about, e.g. {name:'Line5'}.");
        return session.RunAsync("sketch_mirror", ctx =>
        {
            var d = DocOf(ctx);
            var sketch = OpenSketch(ctx, d, "sketch_mirror", twoD: true);
            string sketchName = ((IFeature)sketch).Name;
            var m2s = SketchService.SketchToModel(sketch).Inverse();
            var line = Refs(ctx, d, sketch, m2s, [about], "about", EntityKind.SketchSegment)[0];
            var lg = Read((ISketchSegment)line.Obj);
            if (lg.Kind != "line") throw SwException.InvalidArgument($"'about' must be a line or centerline ({line.Label} is a {lg.Kind}).");
            var refs = Refs(ctx, d, sketch, m2s, entities, "entities", SketchKinds);
            if (refs.Any(r => SameEntity(r, line))) throw SwException.InvalidArgument("'entities' must not contain the mirror line itself.");
            var before = SkState.Take(sketch);
            var seeds = SeedGeos(refs, before);
            var expected = seeds.Select(g => MapGeo(g, p => Reflect(p, lg.Start, lg.End), flips: true)).ToList();
            var pointSeeds = PointSeeds(refs);
            // Verified: the entities on mark 1 and the mirror line on mark 2. With everything on mark 0 SOLIDWORKS takes a
            // centerline of the selection as the axis (even one meant to be mirrored) and mirrors nothing about a solid line.
            d.ClearSelection2(true);
            SelectAll(d, refs, 1);
            if (!SelectOne(d, line, true, 2)) throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {line.Label}.");
            d.SketchMirror();
            d.ClearSelection2(true);
            var after = SkState.Take(sketch);
            var diff = Diff(before, after);
            if (diff.Created.Count == 0 && after.Points == before.Points)
            {
                string rb0 = diff.None && after.Relations == before.Relations ? "Nothing changed." : Undo(ctx, d, sketchName, before);
                throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS mirrored nothing about {line.Label}. {rb0}",
                    "Check that 'about' is a straight line or centerline of this sketch.");
            }
            var made = Copies(diff, after, seeds);
            bool segsOk = seeds.Count == 0 || MatchAll(made, expected);
            bool ptsOk = pointSeeds.Count == 0 || NewPointsAt(before, after, pointSeeds.Select(p => Reflect(p, lg.Start, lg.End)));
            if (!segsOk || !ptsOk)
            {
                string rb = Undo(ctx, d, sketchName, before);
                throw new SwException(ErrorCodes.VerifyFailed,
                    $"SketchMirror made {made.Count} segment(s){(pointSeeds.Count > 0 ? $" and {after.Points - before.Points} point(s)" : "")} that are not " +
                    $"the mirror images of the {seeds.Count + pointSeeds.Count} entit{(seeds.Count + pointSeeds.Count == 1 ? "y" : "ies")} about {line.Label}. {rb}");
            }
            var checks = new List<string>
            {
                $"{made.Count + pointSeeds.Count} mirror cop{(made.Count + pointSeeds.Count == 1 ? "y" : "ies")} at the reflected positions about {line.Label}",
            };
            return Change(ctx, d, sketch, "mirror", before, after, diff, checks, [.. refs.Select(r => r.Info("entities")), line.Info("about")]);
        }, RunOptions.Write(doc), ct);
    }

    // ================================================================================================ sketch_convert

    public Task<SketchChangeResult> ConvertAsync(string? doc, IReadOnlyList<EntityRef>? entities, CancellationToken ct = default)
    {
        if (entities is null || entities.Count == 0)
            throw SwException.InvalidArgument("'entities' must name at least one model edge or face, e.g. [{type:'edge', at:[x,y,z]}] or [{id:'E3'}].");
        return session.RunAsync("sketch_convert", ctx =>
        {
            var d = DocOf(ctx);
            var sketch = OpenSketch(ctx, d, "sketch_convert", twoD: false);
            string sketchName = ((IFeature)sketch).Name;
            bool is3D = sketch.Is3D();
            var m2s = is3D ? Xform.Identity : SketchService.SketchToModel(sketch).Inverse();
            // A bare model point means an edge here (the common case).
            var norm = entities.Select(e =>
            {
                if (e is null || e.Type is not null || e.Id is not null || e.Where is not null || e.At is not { Length: 3 }) return e!;
                var c = Clone(e);
                c.Type = "edge";
                return c;
            }).ToList();
            var refs = Refs(ctx, d, sketch, m2s, norm, "entities", EntityKind.Edge, EntityKind.Face, EntityKind.SketchSegment);
            foreach (var r in refs.Where(r => r.Obj is ISketchSegment))
                if ((object?)((ISketchSegment)r.Obj).GetSketch() is IFeature owner && string.Equals(owner.Name, sketchName, StringComparison.OrdinalIgnoreCase))
                    throw SwException.InvalidArgument($"{r.Label} is already in {sketchName}.", "Convert takes model edges, faces, or segments of another sketch ({name:'Line1', sketch:'Sketch1'}).");
            double edgeLength = refs.Where(r => r.Obj is IEdge).Sum(r => Topology.Describe((IEdge)r.Obj).Length);
            bool edgesOnly = refs.All(r => r.Obj is IEdge);
            var before = SkState.Take(sketch);
            var dimsBefore = FeatureVerifier.Dimensions((IFeature)sketch).Select(x => x.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            d.ClearSelection2(true);
            SelectAll(d, refs, 0);
            bool ok = d.SketchManager.SketchUseEdge3(false, false); // verified
            d.ClearSelection2(true);
            var after = SkState.Take(sketch);
            var diff = Diff(before, after);
            if (diff.Created.Count == 0)
            {
                string rb = diff.None ? "Nothing changed." : Undo(ctx, d, sketchName, before);
                throw new SwException(ErrorCodes.FeatureFailed, $"Convert Entities created no segments (returned {ok}). {rb}",
                    "Pass model edges or faces; an edge perpendicular to the sketch plane projects to a point.");
            }
            double made = diff.Created.Sum(n => after.Segs[n].Length);
            var checks = new List<string> { $"{diff.Created.Count} new segment(s), {Units.Mm(made)} mm long in total" };
            if (edgesOnly && edgeLength > 0)
            {
                if (Math.Abs(made - edgeLength) < 1e-6) checks.Add("total length equals the edges' length");
                else checks.Add($"projected: the edges are {Units.Mm(edgeLength)} mm long");
            }
            // S147: a face's loop comes tied to the face's edges by an offset of 0 whose dimension SOLIDWORKS adds and hides.
            var dims = FeatureVerifier.Dimensions((IFeature)sketch).Where(x => !dimsBefore.Contains(x.Name)).ToList();
            return Change(ctx, d, sketch, "convert", before, after, diff, checks, refs.Select(r => r.Info("entities")).ToList(), dims: dims);
        }, RunOptions.Write(doc), ct);
    }

    // ======================================================================================= sketch_construction_set

    public Task<SketchChangeResult> ConstructionSetAsync(string? doc, IReadOnlyList<EntityRef>? segments, bool construction, CancellationToken ct = default)
    {
        if (segments is null || segments.Count == 0) throw SwException.InvalidArgument("'segments' must name at least one segment.");
        return session.RunAsync("sketch_construction_set", ctx =>
        {
            var d = DocOf(ctx);
            var sketch = OpenSketch(ctx, d, "sketch_construction_set", twoD: false);
            bool is3D = sketch.Is3D();
            var m2s = is3D ? Xform.Identity : SketchService.SketchToModel(sketch).Inverse();
            var refs = Refs(ctx, d, sketch, m2s, segments, "segments", EntityKind.SketchSegment);
            var before = SkState.Take(sketch);
            var changed = new List<ISketchSegment>();
            foreach (var r in refs)
            {
                var seg = (ISketchSegment)r.Obj;
                if (seg.ConstructionGeometry == construction) continue;
                seg.ConstructionGeometry = construction;
                if (seg.ConstructionGeometry != construction)
                {
                    foreach (var c in changed) c.ConstructionGeometry = !construction;
                    throw new SwException(ErrorCodes.VerifyFailed,
                        $"{r.Label} did not become {(construction ? "construction" : "regular")} geometry; the other segments were reverted.",
                        "Text and some converted entities can't change their construction state.");
                }
                changed.Add(seg);
            }
            var after = SkState.Take(sketch);
            var diff = Diff(before, after);
            var checks = new List<string>
            {
                changed.Count == refs.Count ? $"{refs.Count} segment(s) now {(construction ? "construction" : "regular")} geometry"
                    : $"{changed.Count} changed; {refs.Count - changed.Count} already {(construction ? "construction" : "regular")}",
            };
            return Change(ctx, d, sketch, "construction_set", before, after, diff, checks, refs.Select(r => r.Info("segments")).ToList());
        }, RunOptions.Write(doc), ct);
    }

    // ================================================================================================= sketch_delete

    public Task<SketchChangeResult> DeleteAsync(string? doc, IReadOnlyList<EntityRef>? segments, CancellationToken ct = default)
    {
        if (segments is null || segments.Count == 0) throw SwException.InvalidArgument("'segments' must name at least one segment (or point) to delete.");
        int held = segments.Count(r => IsRelationRef(r) || IsDimensionRef(r));
        if (held > 0 && held < segments.Count)
            throw SwException.InvalidArgument("Relations and dimensions are deleted in a call of their own, not with segments or points.",
                "A segment's delete takes its relations and dimensions with it.");
        return session.RunAsync("sketch_delete", ctx =>
        {
            var d = DocOf(ctx);
            var sketch = OpenSketch(ctx, d, "sketch_delete", twoD: false);
            if (held > 0) return DeleteHeld(ctx, d, sketch, segments);
            string sketchName = ((IFeature)sketch).Name;
            bool is3D = sketch.Is3D();
            var m2s = is3D ? Xform.Identity : SketchService.SketchToModel(sketch).Inverse();
            var refs = Refs(ctx, d, sketch, m2s, segments, "segments", SketchKinds);
            var names = refs.Where(r => r.Obj is ISketchSegment).Select(r => ((ISketchSegment)r.Obj).GetName()).ToList();
            int points = refs.Count(r => r.Obj is ISketchPoint);
            var before = SkState.Take(sketch);
            // S86 (a): what SOLIDWORKS may remove with them (a polygon's construction circle), read before they go.
            var relsBefore = SketchRelations.All(sketch);
            var dimsBefore = FeatureVerifier.Dimensions((IFeature)sketch);
            var owners = SketchRelations.Owners(sketch.Segments());
            var freeBefore = SketchRelations.FreePoints(sketch).Select(p => p.Key).ToHashSet(StringComparer.Ordinal);
            d.ClearSelection2(true);
            SelectAll(d, refs, 0);
            d.EditDelete();
            d.ClearSelection2(true);
            var after = SkState.Take(sketch);
            var left = names.Where(after.Segs.ContainsKey).ToList();
            bool pointsGone = points == 0 || after.Points < before.Points;
            if (left.Count > 0 || !pointsGone)
            {
                var diff0 = Diff(before, after);
                string rb = diff0.None && after.Points == before.Points ? "Nothing changed." : Undo(ctx, d, sketchName, before);
                throw new SwException(ErrorCodes.VerifyFailed,
                    $"Not deleted: {(left.Count > 0 ? string.Join(", ", left) : "the point(s)")}. {rb}",
                    "A point that ends a segment goes away only with the segment.");
            }
            var diff = Diff(before, after);
            var checks = new List<string> { names.Count > 0 ? $"{names.Count} segment(s) gone" : $"{before.Points - after.Points} point(s) gone" };
            if (after.Relations < before.Relations) checks.Add($"relations {before.Relations} → {after.Relations}");
            var unasked = diff.Removed.Where(n => !names.Contains(n)).ToList();
            var dimsAfter = FeatureVerifier.Dimensions((IFeature)sketch).Select(x => x.Name).ToHashSet(StringComparer.Ordinal);
            var lostDims = dimsBefore.Where(x => !dimsAfter.Contains(x.Name))
                .Select(x => $"{x.Name} = {Num(x.Value)} {x.Unit}").ToList();
            if (unasked.Count == 0 && SketchRemoved.Dimensions(lostDims) is { } went) checks.Add(went);
            // S226: a point the segments held (a virtual sharp, a point on one of them) stays, on no segment now.
            if (SketchRemoved.Left(SketchRelations.FreePoints(sketch).Where(p => !freeBefore.Contains(p.Key))
                    .Select(p => (p.Place, p.HeldBy)).ToList()) is { } loose)
                ctx.Warn(loose);
            if (unasked.Count > 0)
            {
                var lostRels = SketchRelations.Touching(relsBefore, owners, unasked.ToHashSet(StringComparer.Ordinal));
                if (SketchRemoved.Warning(unasked.Select(n => Describe(n, before.Segs[n])).ToList(), lostRels, lostDims) is { } w)
                    ctx.Warn(w);
            }
            return Change(ctx, d, sketch, "delete", before, after, diff, checks, refs.Select(r => r.Info("segments")).ToList());
        }, RunOptions.Write(doc), ct);
    }

    /// <summary>S184 (b): a relation by the id sketch_info lists it by, {id:'R0a1b2c3d'}.</summary>
    private static readonly System.Text.RegularExpressions.Regex RelationIdForm =
        new("^R[0-9a-fA-F]{8}$", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    private static bool IsRelationRef(EntityRef r) => r.Id is { } id && RelationIdForm.IsMatch(id);

    /// <summary>S184 (b): a dimension by its name, {name:'D1@Sketch2'} (no segment's name holds an '@').</summary>
    private static bool IsDimensionRef(EntityRef r) => r.Id is null && r.Name is { } n && n.Contains('@', StringComparison.Ordinal);

    /// <summary>
    /// S184 (b): deletes relations of the open sketch by their sketch_info id and dimensions of it by their name, each one
    /// alone: a relation through ISketchRelationManager.DeleteRelation, a dimension by its display dimension selected and
    /// deleted. Everything is found before anything changes; read back by the ids and names left, and whatever else went
    /// (a relation, a dimension or a segment not named) is named in a warning.
    /// </summary>
    private static SketchChangeResult DeleteHeld(SwContext ctx, IModelDoc2 d, ISketch sketch, IReadOnlyList<EntityRef> refs)
    {
        var feat = (IFeature)sketch;
        string sk = feat.Name;
        var modelId = ModelIds(ctx, d);
        var listed = SketchRelations.List(sketch, modelId, int.MaxValue).Relations;
        var byId = SketchRelations.ById(sketch);
        var dimsBefore = FeatureVerifier.Dimensions(feat);
        static string Text(SketchRelations.Listed r) => $"{r.Id} ({r.Type}: {string.Join(", ", r.Entities)})";
        static string DimText(DimensionInfo x) => $"{x.Name} = {Num(x.Value)} {x.Unit}";
        var rels = new List<SketchRelations.Listed>();
        var dims = new List<DimensionInfo>();
        foreach (var r in refs)
        {
            if (IsRelationRef(r))
            {
                var hit = listed.FirstOrDefault(x => x.Id.Equals(r.Id, StringComparison.OrdinalIgnoreCase));
                if (hit is null || !byId.ContainsKey(hit.Id))
                    throw new SwException(ErrorCodes.EntityNotFound,
                        $"Sketch '{sk}' has no relation {r.Id}: it was deleted, or what it held changed (an id lasts as long as its entities).",
                        listed.Count == 0 ? "The sketch has no relations." : $"sketch_info lists them; now: {string.Join("; ", listed.Take(8).Select(Text))}{(listed.Count > 8 ? "; ..." : "")}.");
                if (!rels.Contains(hit)) rels.Add(hit);
                continue;
            }
            string n = r.Name!;
            string owner = n.Split('@')[1];
            if (!owner.Equals(sk, StringComparison.OrdinalIgnoreCase))
                throw SwException.InvalidArgument($"'{n}' is not a dimension of the open sketch '{sk}'.",
                    "sketch_delete deletes the open sketch's own; dimension_set changes another feature's.");
            var dim = dimsBefore.FirstOrDefault(x => x.Name.Equals(n, StringComparison.OrdinalIgnoreCase))
                ?? throw new SwException(ErrorCodes.EntityNotFound, $"Sketch '{sk}' has no dimension '{n}'.",
                    dimsBefore.Count == 0 ? "It has no dimensions." : $"Its dimensions: {string.Join(", ", dimsBefore.Select(x => x.Name))}.");
            if (!dims.Contains(dim)) dims.Add(dim);
        }

        var before = SkState.Take(sketch);
        var freeBefore = SketchRelations.FreePoints(sketch).ToDictionary(p => p.Key, p => p.HeldBy.Count, StringComparer.Ordinal);
        var rm = (ISketchRelationManager)sketch.RelationManager;
        foreach (var r in rels)
        {
            try { rm.DeleteRelation((SketchRelation)byId[r.Id]); }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* read back below */ }
        }
        foreach (var x in dims)
            if (DisplayDimension(feat, x.Name) is { } disp)
                DeleteDimension(d, disp, feat, dimsBefore.Select(y => y.Name).Where(y => y != x.Name).ToHashSet(StringComparer.Ordinal));

        var after = SkState.Take(sketch);
        var listedAfter = SketchRelations.List(sketch, modelId, int.MaxValue).Relations;
        var idsAfter = listedAfter.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
        var dimsAfter = FeatureVerifier.Dimensions(feat).Select(x => x.Name).ToHashSet(StringComparer.Ordinal);
        var left = rels.Where(x => idsAfter.Contains(x.Id)).Select(Text).Concat(dims.Where(x => dimsAfter.Contains(x.Name)).Select(x => x.Name)).ToList();
        var gone = rels.Where(x => !idsAfter.Contains(x.Id)).Select(Text).Concat(dims.Where(x => !dimsAfter.Contains(x.Name)).Select(x => x.Name)).ToList();
        if (left.Count > 0)
            throw new SwException(ErrorCodes.VerifyFailed,
                $"Not deleted: {string.Join("; ", left)}." + (gone.Count > 0 ? $" Deleted: {string.Join("; ", gone)}." : " Nothing changed."),
                "SOLIDWORKS kept it; sketch_info shows the sketch as it is now.");

        var diff = Diff(before, after);
        var checks = new List<string>();
        checks.AddRange(rels.Select(x => $"relation {Text(x)} gone"));
        checks.AddRange(dims.Select(x => $"dimension {DimText(x)} gone"));
        if (after.Relations != before.Relations) checks.Add($"relations {before.Relations} → {after.Relations}");
        // A dimension is listed as the relation that carries it (a linear one as "distance"): the two go as one.
        var namedDims = dims.Select(x => x.Name).Concat(rels.Select(x => x.Dimension).OfType<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var namedRels = listed.Where(x => rels.Contains(x) || x.Dimension is { } dn && namedDims.Contains(dn)).ToList();
        var otherRels = listed.Where(x => !namedRels.Contains(x) && !idsAfter.Contains(x.Id)).Select(x => $"relation {Text(x)}");
        var otherDims = dimsBefore.Where(x => !namedDims.Contains(x.Name) && !dimsAfter.Contains(x.Name)).Select(x => $"dimension {DimText(x)}");
        var others = otherRels.Concat(otherDims).Concat(diff.Removed.Select(x => $"segment {x}")).ToList();
        // S226: a point on no segment that lost the last thing that held it, or that the relation had put on a segment.
        if (SketchRemoved.Loose(SketchRelations.FreePoints(sketch)
                .Where(p => !freeBefore.TryGetValue(p.Key, out int held) || (held > 0 && p.HeldBy.Count == 0))
                .Select(p => (p.Place, p.HeldBy)).ToList()) is { } loose)
            checks.Add(loose);
        if (SketchRemoved.Others(others) is { } w) ctx.Warn(w);
        else checks.Add($"the other {listed.Count - namedRels.Count} relation(s) and {dimsBefore.Count(x => !namedDims.Contains(x.Name))} dimension(s) kept");
        return Change(ctx, d, sketch, "delete", before, after, diff, checks,
            removedAlso: rels.Select(x => x.Id).Concat(dims.Select(x => x.Name)).ToList());
    }

    /// <summary>The display dimension of the sketch's dimension <paramref name="name"/> (D1@Sketch2), or null.</summary>
    private static IDisplayDimension? DisplayDimension(IFeature f, string name)
    {
        object? dd = f.GetFirstDisplayDimension();
        int guard = 0;
        while (dd is IDisplayDimension disp && guard++ < 200)
        {
            if (disp.GetDimension2(0) is { } dim && FeatureVerifier.ShortName(dim.FullName).Equals(name, StringComparison.OrdinalIgnoreCase))
                return disp;
            dd = f.GetNextDisplayDimension(disp);
        }
        return null;
    }

    // ================================================================================================= shared: state

    /// <summary>Geometry of one segment (sketch coordinates in m; model coordinates in a 3D sketch).</summary>
    private sealed record Geo(string Kind, Vec3 Start, Vec3 End, Vec3 Center, double Radius, double Length, bool Construction,
        bool HasEnds, int Dir = 1, double Major = 0, double Minor = 0, string? Text = null, Vec3? At = null, double Height = double.NaN,
        double Angle = double.NaN)
    {
        /// <summary>The point that follows the segment through a pattern or mirror: the center of round segments, else the mid point.</summary>
        public Vec3 Anchor => Kind switch
        {
            "arc" or "circle" or "ellipse" => Center,
            _ => HasEnds ? (Start + End) / 2 : Center,
        };
    }

    private static Geo Read(ISketchSegment s)
    {
        bool cons = false;
        try { cons = s.ConstructionGeometry; }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* text and some converted entities */ }
        double len = 0;
        try { len = s.GetLength(); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* not measurable */ }
        switch (s.GetType())
        {
            case (int)swSketchSegments_e.swSketchLINE when s is ISketchLine l:
            {
                var a = V(l.SkStart());
                var b = V(l.SkEnd());
                return new Geo("line", a, b, (a + b) / 2, 0, len > 0 ? len : a.DistanceTo(b), cons, true);
            }
            case (int)swSketchSegments_e.swSketchARC when s is ISketchArc arc:
            {
                var c = V(arc.SkCenter());
                double r = arc.GetRadius();
                if (arc.IsCircle() != 0) return new Geo("circle", c, c, c, r, len > 0 ? len : 2 * Math.PI * r, cons, false);
                return new Geo("arc", V(arc.SkStart()), V(arc.SkEnd()), c, r, len, cons, true, arc.GetRotationDir() < 0 ? -1 : 1);
            }
            case (int)swSketchSegments_e.swSketchELLIPSE when s is ISketchEllipse e:
            {
                var c = V(e.SkCenter());
                var st = V(e.SkStart());
                var en = V(e.SkEnd());
                bool partial = st.DistanceTo(en) > 1e-12;
                return new Geo("ellipse", st, en, c, 0, len, cons, partial, e.GetRotationDir() < 0 ? -1 : 1,
                    V(e.SkMajor()).DistanceTo(c), V(e.SkMinor()).DistanceTo(c));
            }
            case (int)swSketchSegments_e.swSketchSPLINE when s is ISketchSpline sp:
            {
                var pts = sp.SkFitPoints();
                var a = pts.Count > 0 ? V(pts[0]) : Vec3.Zero;
                var b = pts.Count > 0 ? V(pts[^1]) : Vec3.Zero;
                return new Geo("spline", a, b, (a + b) / 2, 0, len, cons, pts.Count > 0);
            }
            case (int)swSketchSegments_e.swSketchTEXT:
                return ReadText(s as ISketchText, cons);
            case (int)swSketchSegments_e.swSketchPARABOLA:
                return new Geo("parabola", Vec3.Zero, Vec3.Zero, Vec3.Zero, 0, len, cons, false);
            default:
                return new Geo("other", Vec3.Zero, Vec3.Zero, Vec3.Zero, 0, len, cons, false);
        }
    }

    /// <summary>
    /// A sketch text: its position (ISketchText.GetCoordinates, sketch coordinates in m: the point InsertSketchText was
    /// given, the left end of the text's baseline) as <see cref="Geo.Center"/>, so a moved text reads as changed; its
    /// character height and angle (the format's escapement, rad) from its text format. Each is optional: what cannot be
    /// read stays out (NaN).
    /// </summary>
    private static Geo ReadText(ISketchText? t, bool cons)
    {
        string? text = null;
        Vec3? at = null;
        double height = double.NaN, angle = double.NaN;
        if (t is not null)
        {
            try { text = t.Text; }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* optional */ }
            try
            {
                if ((object?)t.GetCoordinates() is double[] { Length: >= 3 } c) at = new Vec3(c[0], c[1], c[2]);
            }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* optional */ }
            try
            {
                if ((object?)t.GetTextFormat() is ITextFormat tf)
                {
                    height = tf.CharHeight;
                    angle = tf.Escapement;
                }
            }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* optional */ }
        }
        var p = at ?? Vec3.Zero;
        return new Geo("text", p, p, p, 0, 0, cons, false, Text: text, At: at, Height: height, Angle: angle);
    }

    private static Vec3 V(ISketchPoint? p) => p is null ? Vec3.Zero : new Vec3(p.X, p.Y, p.Z);

    private static Vec3 SketchPointPos(ISketchPoint p) => new(p.X, p.Y, 0);

    /// <summary>The sketch's segments (by name), points, relation count and constrained status.</summary>
    private sealed class SkState
    {
        public required Dictionary<string, Geo> Segs { get; init; }
        public int Points { get; init; }
        /// <summary>Every sketch point's position (sketch coordinates in m; model coordinates in a 3D sketch).</summary>
        public required List<Vec3> PointsAt { get; init; }
        public int Relations { get; init; }
        public int Status { get; init; }

        public static SkState Take(ISketch s)
        {
            var segs = new Dictionary<string, Geo>(StringComparer.Ordinal);
            foreach (var seg in s.Segments()) segs[seg.GetName()] = Read(seg);
            var pts = s.Points().Select(V).ToList();
            return new SkState { Segs = segs, Points = pts.Count, PointsAt = pts, Relations = RelationCount(s), Status = s.GetConstrainedStatus() };
        }
    }

    private sealed record SkDiff(List<string> Created, List<string> Removed, List<string> Changed)
    {
        public bool None => Created.Count == 0 && Removed.Count == 0 && Changed.Count == 0;
    }

    private static SkDiff Diff(SkState a, SkState b) => new(
        b.Segs.Keys.Where(k => !a.Segs.ContainsKey(k)).ToList(),
        a.Segs.Keys.Where(k => !b.Segs.ContainsKey(k)).ToList(),
        b.Segs.Where(kv => a.Segs.TryGetValue(kv.Key, out var g) && !SameGeo(g, kv.Value)).Select(kv => kv.Key).ToList());

    private static bool SameGeo(Geo a, Geo b) =>
        a.Kind == b.Kind && a.Construction == b.Construction && a.Start.DistanceTo(b.Start) < Tol && a.End.DistanceTo(b.End) < Tol &&
        a.Center.DistanceTo(b.Center) < Tol && Math.Abs(a.Radius - b.Radius) < Tol && Math.Abs(a.Length - b.Length) < Tol;

    /// <summary>
    /// Undoes the last operation with IModelDoc2.EditUndo2(1) and checks that the sketch is back to <paramref name="before"/>.
    /// Verified: inside a sketch it undoes one offset, chamfer, pattern, mirror, relation, merge or extend and the sketch
    /// stays open. Call it only after a call that changed something: after a no-op it undoes an earlier step (once it
    /// closed the sketch). Returns a sentence for the error message ("Rolled back (undo)." when it is).
    /// </summary>
    private static string Undo(SwContext ctx, IModelDoc2 d, string sketchName, SkState before, int steps = 1)
    {
        try { d.EditUndo2(steps); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return $"Undo failed ({ex.Message}); the change was kept (check sketch_info)."; }
        var active = d.SketchManager.ActiveSketch;
        if (active is null || !string.Equals(((IFeature)active).Name, sketchName, StringComparison.OrdinalIgnoreCase))
        {
            ctx.DocEntry.ServerSketch = null;
            return "Undo also closed the sketch: re-open it with sketch_edit and check it with sketch_info.";
        }
        var now = SkState.Take(active);
        return Diff(before, now).None && now.Relations == before.Relations && now.Points == before.Points
            ? "Rolled back (undo)."
            : "Rollback incomplete: the sketch still differs from before (check sketch_info).";
    }

    private static SketchChangeResult Change(SwContext ctx, IModelDoc2 d, ISketch sketch, string op, SkState before, SkState after, SkDiff diff,
        List<string> checks, IReadOnlyList<ResolvedInfo>? resolved = null, string? side = null, double[]? box = null,
        IReadOnlyList<DimensionInfo>? dims = null, IReadOnlyList<string>? removedAlso = null)
    {
        bool is3D = sketch.Is3D();
        return new SketchChangeResult
        {
            Doc = ctx.Title(d),
            Sketch = ((IFeature)sketch).Name,
            Operation = op,
            Created = NullIfEmpty(diff.Created.Take(ListMax).Select(n => Info(n, after.Segs[n], is3D)).ToList()),
            CreatedCount = diff.Created.Count > ListMax ? diff.Created.Count : null,
            Changed = ChangedList(diff, before, after, is3D),
            Removed = NullIfEmpty((removedAlso ?? []).Concat(diff.Removed).Take(ListMax).ToList()),
            Side = side,
            BoxMm = box,
            Checks = checks.Count == 0 ? null : checks,
            Contours = SafeContours(sketch),
            Constrained = ConstrainedName(after.Status),
            Dimensions = dims is { Count: > 0 } ? dims : null,
            Resolved = resolved,
        };
    }

    private const int FlipWarnMax = 3;

    /// <summary>How close an asked angle must be to the supplement of the drawn one to read as that supplement (0.5°).</summary>
    private const double SupplementNear = 0.5 * Math.PI / 180;

    /// <summary>
    /// A dimension or relation can be satisfied by the mirrored shape, and the value then reads back right (S42). One
    /// warning names each segment whose direction reversed (a line turned by more than 90°, an arc that bends the other
    /// way) and, for a dimension whose value changed by <paramref name="valueChange"/> (m; null for a relation or an
    /// angle), each segment with an end that moved more than twice that. A warning, not a refusal: it can be what was meant.
    /// The move is measured from the sketch as it stood just before the dimension (in sketch_constrain the state the
    /// previous step left, S55). A round segment centred on a point in <paramref name="placed"/> is left out of the move
    /// check (S181): the dimension places it, and held by its ends or radius it swings further than its centre's coordinate
    /// changes; a reversal of it still counts.
    /// </summary>
    private static void WarnFlips(SwContext ctx, SkState before, SkState after, SkDiff diff, bool is3D, string cause, double? valueChange,
        string? step, IReadOnlyList<Vec3>? placed = null)
    {
        // Below 1 % of the sketch's extent a move is the solver settling, not another shape.
        double floor = 1e-5;
        if (valueChange is not null && before.PointsAt.Count > 1)
        {
            var lo = before.PointsAt.Aggregate((a, b) => new Vec3(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Min(a.Z, b.Z)));
            var hi = before.PointsAt.Aggregate((a, b) => new Vec3(Math.Max(a.X, b.X), Math.Max(a.Y, b.Y), Math.Max(a.Z, b.Z)));
            floor = Math.Max(floor, 0.01 * lo.DistanceTo(hi));
        }
        var found = new List<string>();
        foreach (string n in diff.Changed)
        {
            Geo a = before.Segs[n], b = after.Segs[n];
            if (a.Kind != b.Kind) continue;
            if (a.Kind == "line")
            {
                Vec3 da = a.End - a.Start, db = b.End - b.Start;
                if (da.Length > Tol && db.Length > Tol && da.Dot(db) < 0)
                {
                    found.Add($"'{n}' now runs the other way, from {Show(b.Start, is3D)} to {Show(b.End, is3D)} mm " +
                              $"(it ran from {Show(a.Start, is3D)} to {Show(a.End, is3D)})");
                    continue;
                }
            }
            else if (a.Kind == "arc" && a.Dir != b.Dir)
            {
                found.Add($"arc '{n}' now bends the other way");
                continue;
            }
            if (valueChange is not double dv) continue;
            if (a.Kind is "arc" or "circle" or "ellipse" && placed is not null && placed.Any(p => p.DistanceTo(a.Center) <= 10 * Tol)) continue;
            double moved = a.HasEnds ? Math.Max(a.Start.DistanceTo(b.Start), a.End.DistanceTo(b.End)) : a.Center.DistanceTo(b.Center);
            if (moved > 2 * dv + floor)
                found.Add($"'{n}' moved {Num(Units.Mm(moved))} mm for a value that changed by {Num(Units.Mm(dv))} mm");
        }
        if (found.Count == 0) return;
        string list = string.Join("; ", found.Take(FlipWarnMax)) + (found.Count > FlipWarnMax ? $"; and {found.Count - FlipWarnMax} more" : "");
        ctx.Warn($"{step}After the {cause}, {list}. The sketch may have solved to the mirrored shape: if that was not meant, delete and " +
                 "redraw the segment, then constrain the angle its lines make as drawn before the distances.");
    }

    /// <summary>
    /// The points a distance dimension places (sketch coordinates, as before the value was set): its points, and the
    /// centre of an arc or circle it measures to. The segments centred on them are not checked for their move (S181).
    /// </summary>
    private static List<Vec3> Placed(string kind, List<Item> items) =>
        kind is "radial" or "diameter" or "angular" ? [] :
        items.Where(i => i.R.Obj is ISketchPoint or ISketchSegment && i.Kind is "point" or "arc" or "circle")
             .Select(i => i.Kind == "point" ? i.P : i.C).ToList();

    private static string Num(double v) => Math.Round(v, 3).ToString(System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>"'Arc1' (construction circle, diameter 24 mm)": a segment as the delete's warning names it.</summary>
    private static string Describe(string name, Geo g) =>
        $"'{name}' ({(g.Construction ? "construction " : "")}{g.Kind}" + g.Kind switch
        {
            "circle" => $", diameter {Num(Units.Mm(2 * g.Radius))} mm)",
            "arc" => $", radius {Num(Units.Mm(g.Radius))} mm)",
            "line" => $", {Num(Units.Mm(g.Length))} mm long)",
            _ => ")",
        };

    private static string Invariant(double v) => v.ToString(System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>The lines among the changed segments, with their lengths before and after (S82 a).</summary>
    private static IEnumerable<LineLength> Lines(SkState before, SkState after, SkDiff diff) =>
        diff.Changed.Where(n => before.Segs[n].Kind == "line" && after.Segs[n].Kind == "line")
                    .Select(n => new LineLength(n, before.Segs[n].Length, after.Segs[n].Length));

    private static string Show(Vec3 p, bool is3D) => "[" + string.Join(", ", Pt(p, is3D).Select(Num)) + "]";

    private static List<SketchSegmentInfo>? ChangedList(SkDiff diff, SkState before, SkState after, bool is3D) =>
        NullIfEmpty(diff.Changed.Take(ListMax).Select(n => Info(n, after.Segs[n], is3D, before.Segs[n].Length)).ToList());

    private static List<T>? NullIfEmpty<T>(List<T> list) => list.Count == 0 ? null : list;

    private static SketchSegmentInfo Info(string name, Geo g, bool is3D, double? lengthBefore = null, Vec3? mid = null) => new()
    {
        Name = name,
        Kind = g.Kind,
        Construction = g.Construction ? true : null,
        StartMm = g.HasEnds ? Pt(g.Start, is3D) : null,
        EndMm = g.HasEnds ? Pt(g.End, is3D) : null,
        CenterMm = g.Kind is "arc" or "circle" or "ellipse" ? Pt(g.Center, is3D) : null,
        MidMm = mid is Vec3 m ? Pt(m, is3D) : null,
        RadiusMm = g.Kind is "arc" or "circle" ? Units.Mm(g.Radius) : null,
        MajorRadiusMm = g.Kind == "ellipse" ? Units.Mm(g.Major) : null,
        MinorRadiusMm = g.Kind == "ellipse" ? Units.Mm(g.Minor) : null,
        LengthMm = g.Kind == "text" ? null : Units.Mm(g.Length),
        LengthBeforeMm = lengthBefore is double lb && Math.Abs(lb - g.Length) > Tol ? Units.Mm(lb) : null,
        Text = g.Text,
        AtMm = g.At is Vec3 at ? Pt(at, is3D) : null,
        HeightMm = double.IsNaN(g.Height) ? null : Units.Mm(g.Height),
        AngleDeg = double.IsNaN(g.Angle) ? null : Math.Round(g.Angle * 180 / Math.PI, 9),
    };

    private static double[] Pt(Vec3 p, bool is3D) => is3D ? Units.Mm(p) : P2(p);

    private static double[] P2(Vec3 p) => [Units.Mm(p.X), Units.Mm(p.Y)];

    // ============================================================================================ shared: references

    private static IModelDoc2 DocOf(SwContext ctx) => ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);

    /// <summary>The open sketch, which must be the one this server opened (sketch_start / sketch_edit).</summary>
    private static ISketch OpenSketch(SwContext ctx, IModelDoc2 d, string tool, bool twoD)
    {
        var sketch = d.SketchManager.ActiveSketch
                     ?? throw new SwException(ErrorCodes.SketchState, "No sketch is open.",
                         $"{tool} works in the open sketch: open one with sketch_start, or an existing one with sketch_edit.");
        string name = ((IFeature)sketch).Name;
        if (ctx.DocEntry.ServerSketch != name)
            throw new SwException(ErrorCodes.SketchState, $"Sketch '{name}' is open, but this server didn't open it (the user is editing it).",
                "Ask the user to exit the sketch, then re-open it with sketch_edit.");
        if (twoD && sketch.Is3D())
            throw new SwException(ErrorCodes.NotSupported, $"'{name}' is a 3D sketch; {tool} works in 2D sketches.");
        return sketch;
    }

    /// <summary>
    /// Resolves references for sketch tools. Beyond <see cref="EntityResolver"/>: a bare {at:[x,y]} is a sketch point
    /// (else the segment through it), {at:[x,y,z]} is a model point projected into the sketch, a bare name that is a
    /// segment of the sketch is that segment, and {type:'sketch_segment', at:[...]} picks the segment through the point.
    /// Duplicates are removed.
    /// </summary>
    private static List<Resolved> Refs(SwContext ctx, IModelDoc2 d, ISketch sketch, Xform m2s, IReadOnlyList<EntityRef> refs, string arg,
        params EntityKind[] allowed) => Refs(ctx, d, sketch, m2s, refs, arg, null, allowed);

    /// <summary>As above; <paramref name="dimension"/> the kind of a dimension the references are for (S228 a).</summary>
    private static List<Resolved> Refs(SwContext ctx, IModelDoc2 d, ISketch sketch, Xform m2s, IReadOnlyList<EntityRef> refs, string arg,
        string? dimension, params EntityKind[] allowed)
    {
        if (refs.Count == 0) throw SwException.InvalidArgument($"'{arg}' must contain at least one entity reference.");
        // S228 (a): a horizontal or vertical distance between two entities measures to points, so an [x, y] that finds no point
        // is not handed to a segment it merely passes near.
        string? pointDim = refs.Count == 2 && dimension is "horizontal" or "vertical" ? dimension : null;
        var list = new List<Resolved>();
        for (int i = 0; i < refs.Count; i++)
            foreach (var r in Ref(ctx, d, sketch, m2s, refs[i], refs.Count == 1 ? arg : $"{arg}[{i}]", allowed, pointDim))
                if (!list.Any(x => SameEntity(x, r)))
                    list.Add(OwnedLabel(r, sketch));
        return list;
    }

    private static List<Resolved> Ref(SwContext ctx, IModelDoc2 d, ISketch sketch, Xform m2s, EntityRef? r, string arg, EntityKind[] allowed,
        string? pointDim = null)
    {
        if (r is null) throw SwException.InvalidArgument($"'{arg}' is null; pass e.g. {{name:'Line1'}} or {{at:[x,y]}}.");
        var n = Clone(r);
        bool segOk = allowed.Contains(EntityKind.SketchSegment), ptOk = allowed.Contains(EntityKind.SketchPoint);
        // S144: the origin is taken by name only, so a dimension's [x, y, z] is a model point to project as well. S65 (n): so
        // are a dimension's model vertex and edge (by their type or id), so a bare point stays a sketch point; a relation's
        // model faces, planes and axes are taken by a bare point.
        bool sketchOnly = allowed.All(k => k is EntityKind.SketchSegment or EntityKind.SketchPoint or EntityKind.Origin
            or EntityKind.Vertex or EntityKind.Edge);
        var kind = EntityResolver.ParseKind(n.Type);
        bool plain = string.IsNullOrWhiteSpace(n.Id) && n.Where is null;
        if (n.At is not null && (n.At.Length is not (2 or 3) || n.At.Any(v => !double.IsFinite(v))))
            throw SwException.InvalidArgument($"'{arg}.at' must be [x, y] (sketch mm) or [x, y, z] (model mm).");

        // A model point for a sketch entity: express it in sketch coordinates.
        if (plain && n.At is { Length: 3 } && !sketch.Is3D() && (kind is EntityKind.SketchPoint or EntityKind.SketchSegment || (kind is null && sketchOnly)))
        {
            var p = m2s.ApplyPoint(new Vec3(Units.M(n.At[0]), Units.M(n.At[1]), Units.M(n.At[2])));
            if (Math.Abs(p.Z) > 1e-6) ctx.Warn($"'{arg}.at' lies {Units.Mm(p.Z)} mm off the sketch plane; projected onto it.");
            n.At = P2(p);
        }
        // S228 (b): a relation's bare [x, y, z] in a sketch on a plane is the sketch point there first, as a bare [x, y] is;
        // with none there it names a model face, edge or vertex by its type, as before.
        else if (plain && kind is null && n.At is { Length: 3 } && ptOk && !sketch.Is3D() && string.IsNullOrWhiteSpace(n.Sketch) &&
                 n.Component is null)
        {
            var p = m2s.ApplyPoint(new Vec3(Units.M(n.At[0]), Units.M(n.At[1]), Units.M(n.At[2])));
            if (Math.Abs(p.Z) <= Units.M(n.TolMm is > 0 ? n.TolMm.Value : EntityResolver.DefaultTolMm))
            {
                var pt = Clone(n);
                pt.At = P2(p);
                pt.Type = "sketch_point";
                try { return [EntityResolver.Resolve(ctx, d, pt, arg, allowed)]; }
                catch (SwException ex) when (ex.Code == ErrorCodes.EntityNotFound) { /* no sketch point there: a model entity */ }
            }
        }

        if (plain && kind is null)
        {
            if (n.At is { Length: 2 } && (segOk || ptOk))
            {
                if (ptOk)
                {
                    n.Type = "sketch_point";
                    try { return [EntityResolver.Resolve(ctx, d, n, arg, allowed)]; }
                    catch (SwException ex) when (ex.Code == ErrorCodes.EntityNotFound && segOk) { /* not a point: the segment through it */ }
                }
                return [SegmentAt(ctx, d, sketch, n, arg, pointOk: ptOk, pointDim: pointDim)];
            }
            // A name that is a segment of the sketch is that segment; a name that is no feature either is reported as a
            // missing segment (with the sketch_info hint) rather than a missing feature.
            if (n.At is null && !string.IsNullOrWhiteSpace(n.Name) && segOk &&
                (FindSegment(SketchOf(ctx, d, sketch, n.Sketch), n.Name!) is not null ||
                 (!n.Name!.Trim().Equals("origin", StringComparison.OrdinalIgnoreCase) &&
                  EntityResolver.StandardPlane(d, n.Name) is null && EntityResolver.FeatureByName(d, n.Name) is null)))
                n.Type = "sketch_segment";
        }
        else if (plain && kind == EntityKind.SketchSegment && n.At is { Length: 2 } && string.IsNullOrWhiteSpace(n.Name))
        {
            if (!segOk) throw SwException.InvalidArgument($"'{arg}' can't be a sketch segment here.");
            return [SegmentAt(ctx, d, sketch, n, arg)];
        }
        if (n.Where is not null) return EntityResolver.ResolveAll(ctx, d, [n], arg, allowed);
        return [EntityResolver.Resolve(ctx, d, n, arg, allowed)];
    }

    private static EntityRef Clone(EntityRef r) => new()
    {
        Id = r.Id, Type = r.Type, At = r.At?.ToArray(), Name = r.Name, Where = r.Where, Expect = r.Expect,
        Component = r.Component, Sketch = r.Sketch, TolMm = r.TolMm, Strict = r.Strict,
    };

    private static ISketch SketchOf(SwContext ctx, IModelDoc2 d, ISketch open, string? name) =>
        string.IsNullOrWhiteSpace(name) ? open : EntityResolver.SketchFor(ctx, d, name);

    private static ISketchSegment? FindSegment(ISketch s, string name) =>
        s.Segments().FirstOrDefault(x => string.Equals(x.GetName(), name.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// The segment passing through a sketch point [x,y] mm (lines, arcs and circles). With <paramref name="pointOk"/> (a
    /// sketch point was sought there first and none lay within the tolerance), segments tied through it that cross at the
    /// sketch point nearest to it, within 1 mm, give that point, with a warning (S144: a centre rectangle's centre).
    /// </summary>
    private static Resolved SegmentAt(SwContext ctx, IModelDoc2 d, ISketch open, EntityRef r, string arg, bool pointOk = false,
        string? pointDim = null)
    {
        var sketch = SketchOf(ctx, d, open, r.Sketch);
        double tol = Units.M(r.TolMm is > 0 ? r.TolMm.Value : EntityResolver.DefaultTolMm);
        var p = new Vec3(Units.M(r.At![0]), Units.M(r.At[1]), 0);
        var hits = sketch.Segments().Select(s => (Seg: s, Dist: DistanceTo(Read(s), p))).Where(h => double.IsFinite(h.Dist))
            .OrderBy(h => h.Dist).ToList();
        string where = $"[{TopoQuery.Fmt(r.At)}]";
        if (hits.Count == 0)
            throw new SwException(ErrorCodes.EntityNotFound, $"'{arg}': the sketch has no line, arc or circle near {where}.", "Pass the segment by name (sketch_info lists them).");
        var best = hits[0];
        var tied = hits.Where(h => h.Dist <= best.Dist + Math.Max(1e-9, 1e-3 * tol)).ToList();
        if (tied.Count > 1 && best.Dist <= tol && pointOk && Crossing(sketch, tied.Select(h => h.Seg).ToList(), p, Math.Max(tol, 1e-3)) is { } x)
        {
            string names = string.Join(", ", tied.Select(h => h.Seg.GetName()));
            string at = TopoQuery.Fmt([Units.Mm(x.P.X), Units.Mm(x.P.Y)]);
            ctx.Warn($"{arg}: no sketch point within {Invariant(Units.Mm(tol))} mm of {where}, and {names} pass through it; used " +
                     $"the sketch point [{at}] where they cross, {Invariant(Units.Mm(x.Dist))} mm away.");
            return new Resolved { Obj = x.P, Kind = EntityKind.SketchPoint, Label = $"sketch point at [{at}] (on {names})", Distance = x.Dist };
        }
        if (tied.Count > 1 && best.Dist <= tol)
            throw new SwException(ErrorCodes.EntityAmbiguous, $"'{arg}': {tied.Count} segments pass through {where}: {string.Join(", ", tied.Take(6).Select(h => h.Seg.GetName()))}.",
                "Pass one by name, or a point on just one of them.");
        if (best.Dist > tol)
        {
            double runner = hits.Count > 1 ? hits[1].Dist : double.MaxValue;
            if (r.Strict == true || best.Dist > Math.Max(tol, 1e-3) || runner < 2 * best.Dist + 1e-4)
                throw new SwException(ErrorCodes.EntityNotFound,
                    $"'{arg}': no segment within {Units.Mm(tol)} mm of {where}; nearest: {string.Join("; ", hits.Take(3).Select(h => $"{h.Seg.GetName()} at {Units.Mm(h.Dist)} mm"))}.",
                    "Pass the segment by name (sketch_info lists them), or a point on it.");
            if (pointDim is not null)
            {
                var np = sketch.Points().Select(sp => (P: sp, Dist: new Vec3(sp.X, sp.Y, 0).DistanceTo(p))).OrderBy(x => x.Dist).FirstOrDefault();
                string nearPoint = np.P is null ? "" : $"sketch point [{TopoQuery.Fmt([Units.Mm(np.P.X), Units.Mm(np.P.Y)])}] at {Units.Mm(np.Dist)} mm; ";
                throw new SwException(ErrorCodes.EntityNotFound,
                    $"'{arg}': no sketch point within {Units.Mm(tol)} mm of {where} for the {pointDim} dimension, and no segment either; " +
                    $"nearest: {nearPoint}{best.Seg.GetName()} at {Units.Mm(best.Dist)} mm. Neither was taken.",
                    "Pass the point where it stands (sketch_info lists them), or the segment by name.");
            }
            ctx.Warn($"{arg}: no segment exactly at {where}; used {best.Seg.GetName()}, {Units.Mm(best.Dist)} mm away.");
        }
        return new Resolved { Obj = best.Seg, Kind = EntityKind.SketchSegment, Label = $"sketch segment {best.Seg.GetName()}", Distance = best.Dist };
    }

    /// <summary>S144: the sketch point nearest to <paramref name="p"/> within <paramref name="reach"/> when it lies on every one
    /// of <paramref name="segs"/> (to <see cref="SketchService.MergeTol"/>), else null.</summary>
    private static (ISketchPoint P, double Dist)? Crossing(ISketch sketch, List<ISketchSegment> segs, Vec3 p, double reach)
    {
        var near = sketch.Points().Select(sp => (P: sp, Dist: new Vec3(sp.X, sp.Y, 0).DistanceTo(p)))
            .Where(x => x.Dist <= reach).OrderBy(x => x.Dist).FirstOrDefault();
        if (near.P is null) return null;
        var at = new Vec3(near.P.X, near.P.Y, 0);
        return segs.All(s => DistanceTo(Read(s), at) <= SketchService.MergeTol) ? near : null;
    }

    /// <summary>
    /// Whether two references name one entity. A segment's name and a point's coordinates are its own sketch's (S64 e):
    /// Line1 of another sketch is not the open sketch's Line1.
    /// </summary>
    private static bool SameEntity(Resolved a, Resolved b)
    {
        if (ReferenceEquals(a.Obj, b.Obj)) return true;
        if (a.Id is not null && a.Id == b.Id) return true;
        if (a.Obj is ISketchSegment s && b.Obj is ISketchSegment t)
            return string.Equals(s.GetName(), t.GetName(), StringComparison.OrdinalIgnoreCase) && SameOwner(OwnerOf(s), OwnerOf(t));
        return a.Obj is ISketchPoint p && b.Obj is ISketchPoint q && SameOwner(p.GetSketch(), q.GetSketch()) &&
               Math.Abs(p.X - q.X) < 1e-12 && Math.Abs(p.Y - q.Y) < 1e-12 && Math.Abs(p.Z - q.Z) < 1e-12;
    }

    private static bool SameOwner(ISketch? a, ISketch? b) => a is null || b is null ? a is null && b is null : SameSketch(a, b);

    /// <summary>A segment or point of a sketch other than the open one, labelled with its sketch ("sketch segment Line1 of Sketch1").</summary>
    private static Resolved OwnedLabel(Resolved r, ISketch open)
    {
        var owner = r.Obj switch { ISketchSegment s => OwnerOf(s), ISketchPoint p => p.GetSketch(), _ => null };
        if (owner is null || SameSketch(owner, open)) return r;
        return new Resolved { Obj = r.Obj, Kind = r.Kind, Label = $"{r.Label} of {((IFeature)owner).Name}", Id = r.Id, Pick = r.Pick, Distance = r.Distance };
    }

    private static void SelectAll(IModelDoc2 d, IEnumerable<Resolved> items, int mark)
    {
        foreach (var r in items)
            if (!SelectOne(d, r, true, mark))
                throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {r.Label}.", "Check that it is visible and not suppressed.");
    }

    private static bool SelectOne(IModelDoc2 d, Resolved r, bool append, int mark)
    {
        if (r.Kind == EntityKind.Origin && r.Obj is IFeature origin)
        {
            // The origin as an external sketch point ("Point1@Origin", EXTSKETCHPOINT; verified for dimensions and
            // coincident), else the origin feature.
            if (d.Extension.SelectByID2($"Point1@{origin.Name}", "EXTSKETCHPOINT", 0, 0, 0, append, mark, null, 0)) return true;
            return origin.Select2(append, mark);
        }
        return r.Select(d, append, mark);
    }

    /// <summary>A referenced entity as dimension/relation geometry (sketch coordinates).</summary>
    private sealed record Item(Resolved R, string Kind, Vec3 P, Vec3 A, Vec3 B, Vec3 C, double Radius, int Dir)
    {
        public Vec3 Anchor => Kind is "arc" or "circle" ? C : Kind == "line" ? (A + B) / 2 : P;
    }

    private static Item ItemOf(Resolved r, ISketch open, Xform m2s)
    {
        switch (r.Obj)
        {
            case ISketchPoint p:
            {
                var at = new Vec3(p.X, p.Y, 0);
                if (p.GetSketch() is ISketch owner && !SameSketch(owner, open))
                    return Projected(r, new Geo("point", at, at, at, 0, 0, false, false), "point", owner, open, m2s);
                return new Item(r, "point", at, default, default, default, 0, 1);
            }
            case ISketchSegment s:
            {
                var g = Read(s);
                string k = g.Kind is "line" or "arc" or "circle" ? g.Kind : "other";
                if (OwnerOf(s) is ISketch owner && !SameSketch(owner, open)) return Projected(r, g, k, owner, open, m2s);
                return new Item(r, k, g.Start, g.Start, g.End, g.Center, g.Radius, g.Dir);
            }
            default:
                if (r.Kind == EntityKind.Origin)
                {
                    var o = m2s.ApplyPoint(Vec3.Zero);
                    return new Item(r, "point", new Vec3(o.X, o.Y, 0), default, default, default, 0, 1);
                }
                return External(r);
        }
    }

    private static Item External(Resolved r) => new(r, "external", default, default, default, default, 0, 1);

    /// <summary>
    /// A dimension's entity as geometry: as <see cref="ItemOf"/>, and a model vertex or edge as its projection onto the
    /// sketch plane (S65 n), which SOLIDWORKS dimensions to. Relations keep model geometry external (not checked).
    /// </summary>
    private static Item DimensionItem(Resolved r, ISketch open, Xform m2s)
    {
        if (r.Obj is IVertex v)
        {
            var q = m2s.ApplyPoint(ReferenceService.ToDoc(r).ApplyPoint(Vec3.From(v.Point())));
            return new Item(r, "point", new Vec3(q.X, q.Y, 0), default, default, default, 0, 1);
        }
        return r.Obj is IEdge e ? ModelEdge(r, e, m2s) : ItemOf(r, open, m2s);
    }

    /// <summary>
    /// S65 (n): a model edge as dimension geometry, its projection onto the sketch plane (sketch coordinates): a straight edge
    /// a line (a point where it runs along the plane's normal), a circle or arc in a parallel plane its centre and radius.
    /// Any other edge counts as external geometry.
    /// </summary>
    private static Item ModelEdge(Resolved r, IEdge e, Xform m2s)
    {
        var g = Topology.Describe(e);
        var toDoc = ReferenceService.ToDoc(r);
        Vec3 Map(Vec3 q)
        {
            var x = m2s.ApplyPoint(toDoc.ApplyPoint(q));
            return new Vec3(x.X, x.Y, 0);
        }
        var a = Map(g.Start);
        var b = Map(g.End);
        if (g.Curve == "line")
            return a.DistanceTo(b) <= Tol
                ? new Item(r, "point", a, default, default, default, 0, 1)
                : new Item(r, "line", a, a, b, default, 0, 1);
        if (g is { Curve: "circle", Center: Vec3 c, Axis: Vec3 axis, Radius: double radius })
        {
            var n = m2s.ApplyVector(toDoc.ApplyVector(axis));
            if (Math.Abs(Math.Abs(n.Z) - 1) <= 1e-9)
                return new Item(r, g.Closed ? "circle" : "arc", a, a, b, Map(c), radius, n.Z < 0 ? -1 : 1);
        }
        return External(r);
    }

    /// <summary>
    /// A segment of another sketch in this sketch's coordinates. Its coordinates are its own sketch's, so it is mapped
    /// through the model. Only a sketch on a parallel plane maps without distortion (lengths, angles and radii kept); a
    /// segment of any other sketch counts as external geometry (SOLIDWORKS relates its projection, verified for coincident).
    /// </summary>
    private static Item Projected(Resolved r, Geo g, string kind, ISketch owner, ISketch open, Xform m2s)
    {
        if (open.Is3D() || owner.Is3D() || kind == "other") return External(r);
        var o2m = SketchService.SketchToModel(owner);
        var n = m2s.ApplyVector(o2m.ApplyVector(Vec3.UnitZ));
        if (Math.Abs(Math.Abs(n.Z) - 1) > 1e-9) return External(r);
        Vec3 Map(Vec3 q)
        {
            var x = m2s.ApplyPoint(o2m.ApplyPoint(q));
            return new Vec3(x.X, x.Y, 0);
        }
        var a = Map(g.Start);
        return new Item(r, kind, a, a, Map(g.End), Map(g.Center), g.Radius, n.Z < 0 ? -g.Dir : g.Dir);
    }

    /// <summary>The sketch a segment belongs to.</summary>
    private static ISketch? OwnerOf(ISketchSegment s) => s.GetSketch();

    private static bool SameSketch(ISketch a, ISketch b) =>
        string.Equals(((IFeature)a).Name, ((IFeature)b).Name, StringComparison.OrdinalIgnoreCase);

    private static bool InSketch(ISketchSegment s, ISketch sketch) => OwnerOf(s) is not ISketch o || SameSketch(o, sketch);

    // ============================================================================================ shared: corners

    private static void CheckCorner(IReadOnlyList<EntityRef>? segments, double[]? at)
    {
        bool hasSegs = segments is { Count: > 0 };
        if (hasSegs == (at is not null))
            throw SwException.InvalidArgument(hasSegs ? "Pass either 'segments' or 'at', not both." : "Pass 'segments' (the two segments of the corner) or 'at' (the corner point).");
        if (hasSegs && segments!.Count != 2) throw SwException.InvalidArgument($"'segments' needs exactly two segments (got {segments.Count}).");
        CheckPoint(at, "at", required: false);
    }

    /// <summary>The two segments of a corner and the corner point (shared end, or the lines' intersection).</summary>
    private static (Resolved A, Resolved B, Vec3? Corner) CornerOf(SwContext ctx, IModelDoc2 d, ISketch sketch, Xform m2s,
        IReadOnlyList<EntityRef>? segments, double[]? at)
    {
        if (segments is { Count: > 0 })
        {
            var refs = Refs(ctx, d, sketch, m2s, segments, "segments", EntityKind.SketchSegment);
            if (refs.Count != 2) throw SwException.InvalidArgument("'segments' needs two different segments that meet at the corner.");
            var ga = Read((ISketchSegment)refs[0].Obj);
            var gb = Read((ISketchSegment)refs[1].Obj);
            Vec3? corner = SharedEnd(ga, gb) ?? (ga.Kind == "line" && gb.Kind == "line" ? LineIntersection(ga.Start, ga.End, gb.Start, gb.End) : null);
            return (refs[0], refs[1], corner);
        }
        var p = ToSketch(at!, m2s, "at", ctx);
        var segs = sketch.Segments().Select(s => (Seg: s, G: Read(s))).Where(x => x.G.HasEnds).ToList();
        var ends = segs.SelectMany(x => new[] { x.G.Start, x.G.End }).ToList();
        if (ends.Count == 0) throw new SwException(ErrorCodes.EntityNotFound, "The sketch has no segment end points (no corners).");
        var nearest = ends.MinBy(e => e.DistanceTo(p));
        double dist = nearest.DistanceTo(p);
        if (dist > Units.M(EntityResolver.DefaultTolMm))
        {
            if (dist > 1e-3)
                throw new SwException(ErrorCodes.EntityNotFound,
                    $"No segment end within 1 mm of [{TopoQuery.Fmt(P2(p))}]; the nearest is [{TopoQuery.Fmt(P2(nearest))}], {Units.Mm(dist)} mm away.",
                    "Pass the corner point (sketch_info lists end points), or 'segments'.");
            ctx.Warn($"'at': used the corner at [{TopoQuery.Fmt(P2(nearest))}], {Units.Mm(dist)} mm away.");
        }
        var touching = segs.Where(x => x.G.Start.DistanceTo(nearest) < JoinTol || x.G.End.DistanceTo(nearest) < JoinTol).ToList();
        var solid = touching.Where(x => !x.G.Construction).ToList();
        var pick = solid.Count == 2 ? solid : touching;
        if (pick.Count != 2)
            throw new SwException(pick.Count < 2 ? ErrorCodes.EntityNotFound : ErrorCodes.EntityAmbiguous,
                $"{pick.Count} segment(s) end at [{TopoQuery.Fmt(P2(nearest))}] ({string.Join(", ", pick.Take(6).Select(x => x.Seg.GetName()))}); a corner needs exactly two.",
                "Pass 'segments' with the two segments of the corner.");
        Resolved R(ISketchSegment s) => new() { Obj = s, Kind = EntityKind.SketchSegment, Label = $"sketch segment {s.GetName()}" };
        return (R(pick[0].Seg), R(pick[1].Seg), nearest);
    }

    private static Vec3? SharedEnd(Geo a, Geo b)
    {
        if (!a.HasEnds || !b.HasEnds) return null;
        foreach (var p in new[] { a.Start, a.End })
            if (p.DistanceTo(b.Start) < JoinTol || p.DistanceTo(b.End) < JoinTol) return p;
        return null;
    }

    private static bool Touch(Geo a, Geo b) => SharedEnd(a, b) is not null;

    // ============================================================================================ shared: geometry

    private static double Cross2(Vec3 a, Vec3 b) => a.X * b.Y - a.Y * b.X;

    private static Vec3 Perp(Vec3 v) => new(-v.Y, v.X, 0);

    private static double Ang(Vec3 v) => Math.Atan2(v.Y, v.X);

    private static double NormAngle(double a)
    {
        a %= 2 * Math.PI;
        return a < 0 ? a + 2 * Math.PI : a;
    }

    /// <summary>The arc's sweep (0, 2π] from its start, in its own direction.</summary>
    private static double Sweep(Geo g)
    {
        double a0 = Ang(g.Start - g.Center), a1 = Ang(g.End - g.Center);
        double s = NormAngle(g.Dir > 0 ? a1 - a0 : a0 - a1);
        return s < 1e-12 ? 2 * Math.PI : s;
    }

    private static double ArcMidAngle(Vec3 start, Vec3 end, Vec3 center, int dir)
    {
        var g = new Geo("arc", start, end, center, start.DistanceTo(center), 0, false, true, dir);
        return Ang(start - center) + dir * Sweep(g) / 2;
    }

    /// <summary>The point halfway along an arc as SOLIDWORKS has it now (sketch m; model m in a 3D sketch), or null.</summary>
    internal static Vec3? ArcMid(ISketchSegment s, bool is3D) => ArcMid(s, Read(s), is3D);

    /// <summary>
    /// S226: the point halfway along an arc, null for any other segment or an arc that can't be read. In a 3D sketch the arc
    /// runs from its start counter-clockwise about its normal vector, whatever its rotation direction reads (verified on
    /// 2023 for three arcs, of direction 1 and -1), over its length divided by its radius.
    /// </summary>
    private static Vec3? ArcMid(ISketchSegment s, Geo g, bool is3D)
    {
        if (g.Kind != "arc" || g.Radius <= 0) return null;
        if (!is3D)
        {
            double a = ArcMidAngle(g.Start, g.End, g.Center, g.Dir);
            return g.Center + new Vec3(Math.Cos(a), Math.Sin(a), 0) * g.Radius;
        }
        try
        {
            if (s is not ISketchArc arc || ComArgs.Doubles((object?)arc.GetNormalVector()) is not { Length: >= 3 } n) return null;
            var v = g.Start - g.Center;
            double half = g.Length / g.Radius / 2;
            return g.Center + v * Math.Cos(half) + new Vec3(n[0], n[1], n[2]).Cross(v) * Math.Sin(half);
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; /* informational */ }
    }

    private static bool OnArc(Geo g, Vec3 p)
    {
        if (g.Kind == "circle") return true;
        double a = NormAngle(g.Dir * (Ang(p - g.Center) - Ang(g.Start - g.Center)));
        return a <= Sweep(g) + 1e-9;
    }

    private static double PointLineDistance(Vec3 p, Vec3 a, Vec3 b)
    {
        var d = b - a;
        double l = Math.Sqrt(d.X * d.X + d.Y * d.Y);
        return l < 1e-15 ? Math.Sqrt((p.X - a.X) * (p.X - a.X) + (p.Y - a.Y) * (p.Y - a.Y)) : Math.Abs(Cross2(d, p - a)) / l;
    }

    private static Vec3 Foot(Vec3 p, Vec3 a, Vec3 b)
    {
        var d = b - a;
        double l2 = d.X * d.X + d.Y * d.Y;
        return l2 < 1e-30 ? a : a + d * (((p.X - a.X) * d.X + (p.Y - a.Y) * d.Y) / l2);
    }

    private static double PointSegmentDistance(Vec3 p, Vec3 a, Vec3 b)
    {
        var d = b - a;
        double l2 = d.X * d.X + d.Y * d.Y;
        if (l2 < 1e-30) return p.DistanceTo(a);
        double t = Math.Clamp(((p.X - a.X) * d.X + (p.Y - a.Y) * d.Y) / l2, 0, 1);
        return p.DistanceTo(a + d * t);
    }

    /// <summary>Distance from a sketch point to a segment (∞ for kinds this tool can't measure).</summary>
    private static double DistanceTo(Geo g, Vec3 p) => g.Kind switch
    {
        "line" => PointSegmentDistance(p, g.Start, g.End),
        "circle" => Math.Abs(p.DistanceTo(g.Center) - g.Radius),
        "arc" => OnArc(g, p) ? Math.Abs(p.DistanceTo(g.Center) - g.Radius) : Math.Min(p.DistanceTo(g.Start), p.DistanceTo(g.End)),
        _ => double.PositiveInfinity,
    };

    private static Vec3? LineIntersection(Vec3 a1, Vec3 b1, Vec3 a2, Vec3 b2)
    {
        var d1 = b1 - a1;
        var d2 = b2 - a2;
        double den = Cross2(d1, d2);
        if (Math.Abs(den) < 1e-18) return null;
        double t = Cross2(a2 - a1, d2) / den;
        return a1 + d1 * t;
    }

    private static Vec3 Reflect(Vec3 p, Vec3 a, Vec3 b)
    {
        var f = Foot(p, a, b);
        return new Vec3(2 * f.X - p.X, 2 * f.Y - p.Y, 0);
    }

    private static bool Parallel(Item a, Item b) =>
        Math.Abs(Cross2((a.B - a.A).Normalized(), (b.B - b.A).Normalized())) < AngTol;

    private static bool IsHorizontal(Item l) => Math.Abs(l.B.Y - l.A.Y) < Tol;

    private static bool IsVertical(Item l) => Math.Abs(l.B.X - l.A.X) < Tol;

    /// <summary>Intersection of two lines and the unit directions from it toward each line's segment.</summary>
    private static (Vec3 P, Vec3 U1, Vec3 U2) Rays(Item l1, Item l2)
    {
        var p = LineIntersection(l1.A, l1.B, l2.A, l2.B) ?? l1.A;
        static Vec3 Toward(Vec3 p, Item l)
        {
            var mid = (l.A + l.B) / 2;
            var v = mid - p;
            if (v.Length < 1e-9) v = l.B - p;
            if (v.Length < 1e-9) v = l.A - p;
            return v.Normalized();
        }
        return (p, Toward(p, l1), Toward(p, l2));
    }

    /// <summary>
    /// True when <paramref name="t"/> (sketch coordinates) lies in a sector of the supplementary angle of two lines:
    /// between one ray and the other ray reversed. The angle between the rays and its vertical opposite are where
    /// cross(u1, v) and cross(v, u2) have the same sign.
    /// </summary>
    private static bool InSupplementSector(IReadOnlyList<Item> it, Vec3 t)
    {
        if (it is not [{ Kind: "line" } l1, { Kind: "line" } l2]) return false;
        var (p, u1, u2) = Rays(l1, l2);
        var v = t - p;
        if (v.Length < 1e-9) return false;
        return Cross2(u1, v) * Cross2(v, u2) < 0;
    }

    /// <summary>
    /// A textAt, as "[x, y]" in sketch mm, inside the supplementary angle of two lines: on the bisector between the
    /// second line's ray and the first one's reversed, halfway along the second line's reach.
    /// </summary>
    private static string SupplementTextPoint(IReadOnlyList<Item> it)
    {
        var (p, u1, u2) = Rays(it[0], it[1]);
        double reach = Reach(it[1], p);
        var q = p + (u2 - u1).Normalized() * (reach > 1e-4 ? 0.5 * reach : 0.01);
        return FormattableString.Invariant($"[{Math.Round(Units.Mm(q.X), 3)}, {Math.Round(Units.Mm(q.Y), 3)}]");
    }

    private static double Reach(Item l, Vec3 p) => ((l.A + l.B) / 2).DistanceTo(p);

    /// <summary>Ray (unit direction) parameters where it meets a segment, t &gt; 0.</summary>
    private static IEnumerable<double> RayHits(Vec3 o, Vec3 dir, Geo g)
    {
        switch (g.Kind)
        {
            case "line":
            {
                var e = g.End - g.Start;
                double den = Cross2(dir, e);
                if (Math.Abs(den) < 1e-15) yield break;
                var w = g.Start - o;
                double t = Cross2(w, e) / den, u = Cross2(w, dir) / den;
                if (t > 1e-9 && u >= -1e-9 && u <= 1 + 1e-9) yield return t;
                yield break;
            }
            case "arc" or "circle":
            {
                var f = o - g.Center;
                double b = f.X * dir.X + f.Y * dir.Y;
                double c = f.X * f.X + f.Y * f.Y - g.Radius * g.Radius;
                double disc = b * b - c;
                if (disc < 0) yield break;
                double s = Math.Sqrt(disc);
                foreach (var t in new[] { -b - s, -b + s })
                    if (t > 1e-9 && OnArc(g, o + dir * t)) yield return t;
                yield break;
            }
        }
    }

    /// <summary>Points where a circle meets a line, arc or circle segment.</summary>
    private static IEnumerable<Vec3> CircleHits(Vec3 c, double r, Geo g)
    {
        switch (g.Kind)
        {
            case "line":
            {
                var d = g.End - g.Start;
                double len = Math.Sqrt(d.X * d.X + d.Y * d.Y);
                if (len < 1e-15) yield break;
                var u = d / len;
                foreach (var t in RayHits(g.Start - u * 1e-6, u, g with { Kind = "circle", Center = c, Radius = r }))
                {
                    double along = t - 1e-6;
                    if (along >= -1e-9 && along <= len + 1e-9) yield return g.Start + u * along;
                }
                yield break;
            }
            case "arc" or "circle":
            {
                double dist = c.DistanceTo(g.Center);
                if (dist < 1e-12 || dist > r + g.Radius || dist < Math.Abs(r - g.Radius)) yield break;
                double a = (r * r - g.Radius * g.Radius + dist * dist) / (2 * dist);
                double h = Math.Sqrt(Math.Max(0, r * r - a * a));
                var ex = (g.Center - c) / dist;
                var mid = c + ex * a;
                foreach (var p in new[] { mid + Perp(ex) * h, mid - Perp(ex) * h })
                    if (OnArc(g, p)) yield return p;
                yield break;
            }
        }
    }

    private readonly record struct Box2(double X0, double Y0, double X1, double Y1);

    /// <summary>The tight box of the segments (arcs to their extreme points) and of extra points.</summary>
    private static Box2 BoxOf(IEnumerable<Geo> gs, IEnumerable<Vec3>? points = null)
    {
        double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
        void Add(Vec3 p)
        {
            x0 = Math.Min(x0, p.X); y0 = Math.Min(y0, p.Y); x1 = Math.Max(x1, p.X); y1 = Math.Max(y1, p.Y);
        }
        foreach (var p in points ?? []) Add(p);
        foreach (var g in gs)
        {
            switch (g.Kind)
            {
                case "circle":
                    Add(g.Center - new Vec3(g.Radius, g.Radius, 0));
                    Add(g.Center + new Vec3(g.Radius, g.Radius, 0));
                    break;
                case "arc":
                    Add(g.Start);
                    Add(g.End);
                    for (int k = 0; k < 4; k++)
                    {
                        var p = g.Center + new Vec3(Math.Cos(k * Math.PI / 2), Math.Sin(k * Math.PI / 2), 0) * g.Radius;
                        if (OnArc(g, p)) Add(p);
                    }
                    break;
                case "ellipse":
                    Add(g.Center - new Vec3(g.Major, g.Major, 0));
                    Add(g.Center + new Vec3(g.Major, g.Major, 0));
                    break;
                default:
                    if (g.HasEnds) { Add(g.Start); Add(g.End); }
                    break;
            }
        }
        return x0 > x1 ? new Box2(0, 0, 0, 0) : new Box2(x0, y0, x1, y1);
    }

    private static string Size(Box2 b) => $"{Units.Mm(b.X1 - b.X0)} x {Units.Mm(b.Y1 - b.Y0)}";

    /// <summary>True when every end point meets exactly one other (or all segments are closed curves).</summary>
    private static bool IsClosedLoop(IReadOnlyList<Geo> gs)
    {
        if (gs.Count == 0) return false;
        var ends = gs.Where(g => g.HasEnds).SelectMany(g => new[] { g.Start, g.End }).ToList();
        foreach (var e in ends)
            if (ends.Count(o => o.DistanceTo(e) < JoinTol) != 2) return false;
        return true;
    }

    // ============================================================================================== shared: misc

    private static string Lower(string? s) => (s ?? "").Trim().ToLowerInvariant();

    private static void CheckPoint(double[]? p, string arg, bool required)
    {
        if (p is null)
        {
            if (required) throw SwException.InvalidArgument($"'{arg}' is required: [x, y] sketch mm or [x, y, z] model mm.");
            return;
        }
        if (p.Length is not (2 or 3) || p.Any(v => !double.IsFinite(v)))
            throw SwException.InvalidArgument($"'{arg}' must be [x, y] (sketch mm) or [x, y, z] (model mm).");
    }

    /// <summary>[x,y] sketch mm or [x,y,z] model mm (projected onto the sketch plane) → sketch coordinates in m.</summary>
    private static Vec3 ToSketch(double[] p, Xform m2s, string arg, SwContext ctx)
    {
        if (p.Length == 2) return new Vec3(Units.M(p[0]), Units.M(p[1]), 0);
        var s = m2s.ApplyPoint(new Vec3(Units.M(p[0]), Units.M(p[1]), Units.M(p[2])));
        if (Math.Abs(s.Z) > 1e-6) ctx.Warn($"'{arg}' lies {Units.Mm(s.Z)} mm off the sketch plane; projected onto it.");
        return new Vec3(s.X, s.Y, 0);
    }

    private static int RelationCount(ISketch s)
    {
        try { return s.RelationManager?.GetRelationsCount((int)swSketchRelationFilterType_e.swAll) ?? 0; }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return 0; }
    }

    private static bool BecameOverDefined(ISketch s, int before)
    {
        static bool Bad(int x) => x is (int)swConstrainedStatus_e.swOverConstrained or (int)swConstrainedStatus_e.swNoSolution
            or (int)swConstrainedStatus_e.swInvalidSolution;
        return Bad(s.GetConstrainedStatus()) && !Bad(before);
    }

    private static ContourStatus SafeContours(ISketch s)
    {
        try { return SketchService.Contours(s); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex))
        {
            return new ContourStatus { Status = "unknown", Segments = s.Segments().Count(x => !x.ConstructionGeometry), Problem = ex.Message };
        }
    }

    private static string ConstrainedName(int s) => s switch
    {
        (int)swConstrainedStatus_e.swUnderConstrained => "under",
        (int)swConstrainedStatus_e.swFullyConstrained => "fully",
        (int)swConstrainedStatus_e.swOverConstrained => "over",
        (int)swConstrainedStatus_e.swNoSolution => "no_solution",
        (int)swConstrainedStatus_e.swInvalidSolution => "invalid",
        (int)swConstrainedStatus_e.swAutosolveOff => "autosolve_off",
        _ => "unknown",
    };
}
