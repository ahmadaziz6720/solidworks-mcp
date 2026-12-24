using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Prefs;
using SolidWorksMcp.Core.Verify;

namespace SolidWorksMcp.Core.Services;

// ====================================================================== DTOs

/// <summary>The sheet-metal parameters SOLIDWORKS reports for a part (read back from its SheetMetal feature).</summary>
public sealed class SheetMetalParams
{
    public double ThicknessMm { get; init; }
    public double BendRadiusMm { get; init; }

    /// <summary>The K-factor, when the bend allowance is a K-factor.</summary>
    public double? KFactor { get; init; }

    /// <summary>k_factor | bend_table | bend_allowance | bend_deduction | bend_calculation.</summary>
    public string? BendAllowance { get; init; }
}

/// <summary>Result of the sheet-metal feature tools.</summary>
public sealed class SheetMetalResult : ToolResult, INewFaces
{
    public required FeatureRef Feature { get; init; }
    public IReadOnlyList<FeatureRef>? AlsoCreated { get; init; }
    public required Verified Verified { get; init; }
    public required ModelState Model { get; init; }
    public SheetMetalParams? Sheet { get; init; }

    /// <summary>The API variant that produced the result (unverified recipes try several).</summary>
    public string? Method { get; init; }

    /// <summary>True for tools whose API recipe is not verified live yet.</summary>
    public bool? Experimental { get; init; }

    public string? ConsumedSketch { get; init; }
    public IReadOnlyList<FaceInfo>? NewFaces { get; init; }
    public int? NewFaceCount { get; init; }
    public IReadOnlyList<DimensionInfo>? Dimensions { get; init; }
    public IReadOnlyList<ResolvedInfo>? Resolved { get; init; }
}

/// <summary>sheetmetal_flatten result: the state read back and the size of the part.</summary>
public sealed class FlattenResult : ToolResult
{
    public bool Flat { get; init; }
    public bool Previous { get; init; }
    public bool Changed { get; init; }
    public required IReadOnlyList<string> FlatPatterns { get; init; }

    /// <summary>Flat only: the flat blank's size in its own plane, along its largest face's longest edge and across it (mm).</summary>
    public double[]? FlatSizeMm { get; init; }

    /// <summary>Flat only: its extent across that face's plane (mm), the sheet thickness for one flat sheet.</summary>
    public double? ThicknessMm { get; init; }

    public BoxMm? Box { get; init; }
    public double VolumeMm3 { get; init; }

    /// <summary>S250: flattened, measured and folded again by this call, as the document is open read-only: the part is folded now.</summary>
    public bool? FoldedBack { get; init; }

    /// <summary>With foldedBack: the box of the flat (<see cref="Box"/> is the folded part's, as it is now).</summary>
    public BoxMm? FlatBox { get; init; }

    /// <summary>With foldedBack: the volume of the flat (<see cref="VolumeMm3"/> is the folded part's, as it is now).</summary>
    public double? FlatVolumeMm3 { get; init; }

    /// <summary>With foldedBack: the flat pattern's bend lines, in the model coordinates of the flat.</summary>
    public IReadOnlyList<BendLine>? BendLines { get; init; }
    public int? BendLineCount { get; init; }

    /// <summary>On a document opened read-only: whether it reads changed now (its file is not).</summary>
    public bool? Dirty { get; init; }
    public string? Message { get; init; }
    public SheetMetalParams? Sheet { get; init; }
    public IReadOnlyList<string>? Checks { get; init; }
}

/// <summary>A bend line of the flat pattern: its ends in model mm, and its length.</summary>
public sealed record BendLine(double[] From, double[] To, double LengthMm);

/// <summary>sheetmetal_export_flat result: the file written and what it was checked for.</summary>
public sealed class FlatExportResult : ToolResult
{
    public required string Path { get; init; }

    /// <summary>dxf | dwg.</summary>
    public required string Format { get; init; }

    public long SizeBytes { get; init; }

    /// <summary>What the export was asked to contain (flat-pattern geometry, bend lines).</summary>
    public required IReadOnlyList<string> Content { get; init; }

    public required ExportDetails Details { get; init; }

    /// <summary>DXF: entity counts, layers and the geometry's extents (file units).</summary>
    public DxfSummary? Dxf { get; init; }

    /// <summary>The flat blank's size in the model, mm (when the part is flat, or has no bends).</summary>
    public double[]? FlatSizeMm { get; init; }

    public bool? Replaced { get; init; }
    public string? BackupPath { get; init; }
}

/// <summary>sheetmetal_base_flange options.</summary>
public sealed record BaseFlangeRequest
{
    public string? Doc { get; init; }
    public string? Sketch { get; init; }
    public double ThicknessMm { get; init; }
    public double BendRadiusMm { get; init; }
    public double KFactor { get; init; } = 0.5;
    /// <summary>Thicken along the sketch normal instead of against it.</summary>
    public bool Reverse { get; init; }
    public bool KeepOnFailure { get; init; }
}

/// <summary>sheetmetal_edge_flange options.</summary>
public sealed record EdgeFlangeRequest
{
    public string? Doc { get; init; }
    public IReadOnlyList<EntityRef>? Edges { get; init; }
    public double LengthMm { get; init; }
    public double AngleDeg { get; init; } = 90;
    /// <summary>material_inside | material_outside | bend_outside.</summary>
    public string? Position { get; init; } = "material_inside";
    /// <summary>Null: the sheet's default bend radius.</summary>
    public double? BendRadiusMm { get; init; }
    public bool KeepOnFailure { get; init; }
}

// ====================================================================== service

/// <summary>
/// Sheet metal (DESIGN §4.8): base flange, edge flange, flatten and flat-pattern DXF/DWG export. VERIFIED recipes:
/// InsertSheetMetalBaseFlange2 on a closed, selected sketch (Sheet-Metal + Base-Flange + Flat-Pattern, V = area x
/// thickness), the FlatPattern feature's suppression for flatten/fold, and IPartDoc.ExportToDWG2 for the flat DXF. The
/// edge flange is unresolved: it tries profile sketches from IModelDoc2.InsertSketchForEdgeFlange first, then other
/// variants, and is verified by volume.
/// </summary>
public sealed partial class SheetMetalService(SwSession session)
{
    private static readonly FeatureSpec BaseFlangeSpec = new("sheetmetal_base_flange", ["SMBaseFlange"], VolumeRule.Increase);
    private static readonly FeatureSpec EdgeFlangeSpec = new("sheetmetal_edge_flange", ["EdgeFlange", "SMEdgeFlange"], VolumeRule.Increase);
    private const double KTol = 1e-6;

    private TimeSpan Long => TimeSpan.FromSeconds(Math.Max(session.Options.DefaultTimeout.TotalSeconds, 120));

    // ================================================================== sheetmetal_base_flange

    public Task<SheetMetalResult> BaseFlangeAsync(BaseFlangeRequest q, CancellationToken ct = default) =>
        session.RunAsync("sheetmetal_base_flange", ctx =>
        {
            var part = ctx.Part();
            var d = (IModelDoc2)part;
            double t = Units.PositiveM(q.ThicknessMm, "thicknessMm");
            if (!double.IsFinite(q.BendRadiusMm) || q.BendRadiusMm < 0)
                throw SwException.InvalidArgument($"bendRadiusMm must be 0 or positive (got {q.BendRadiusMm}).");
            double r = Units.M(q.BendRadiusMm);
            if (!double.IsFinite(q.KFactor) || q.KFactor <= 0 || q.KFactor > 1)
                throw SwException.InvalidArgument($"kFactor must be greater than 0 and at most 1 (got {q.KFactor}).", "0.5 puts the neutral axis mid-thickness.");
            // VERIFIED: the sketch must be closed (not in edit mode) and selected.
            var (sketchFeat, sketch, _) = BodyKit.ProfileSketch(ctx, d, q.Sketch, "make a base flange");
            var contours = SketchService.Contours(sketch);
            if (contours.ProfileContours == 0 || contours.OpenContours > 0)
                throw SwException.InvalidArgument($"Sketch '{sketchFeat.Name}' must hold closed profiles only ({contours.Status}).",
                    "A base flange here is a flat plate from a closed profile (rectangle, circle, closed polyline).");
            var (origin, normal) = BodyKit.SketchPlane(sketch);
            int side = q.Reverse ? 1 : -1;

            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            var before = Snapshot.Take(d);
            // VERIFIED: ThickenDir false thickens toward -normal, with no custom bend allowance (the part's defaults). ThickenDir
            // true did NOT change the side (live: both values thickened toward -normal), nor does
            // IBaseFlangeFeatureData.ReverseThickness; ReverseDirection does (VERIFIED: y -2..0 -> 0..2 mm), so 'reverse' flips
            // it through ModifyDefinition after the call. The plate's side is checked and the call redone once flipped. When the K-factor read back differs from the request, the call is redone once with a
            // K-factor custom bend allowance (unverified).
            bool thickenDir = false, flipped = false, custom = false;
            while (true)
            {
                var state = new FlangeState();
                CustomBendAllowance? cba = null;
                if (custom)
                {
                    cba = d.FeatureManager.CreateCustomBendAllowance();
                    cba.Type = (int)swBendAllowanceTypes_e.swBendAllowanceKFactor;
                    cba.KFactor = q.KFactor;
                }
                d.ClearSelection2(true);
                if (!sketchFeat.Select2(false, 0)) throw new SwException(ErrorCodes.FeatureFailed, $"Could not select sketch '{sketchFeat.Name}'.");
                object? api = d.FeatureManager.InsertSheetMetalBaseFlange2(t, thickenDir, r, 0.02, 0.01, false, 0, 0, 1, cba, false, 0,
                    0.0001, 0.0001, 0.5, true, false, true, true);
                d.ClearSelection2(true);
                if (q.Reverse && api is not null) ReverseThickness(d, BodyKit.NewFeatures(d, before));
                try
                {
                    var o = BodyKit.Verify(ctx, d, before, BaseFlangeSpec, (main, after, checks) =>
                        {
                            var problems = BaseFlangeIntent(d, before, after, main, origin, normal, t, side, state, checks);
                            if (problems.Count == 0) problems.AddRange(SheetIntent(ctx, d, before, q, custom, state, checks));
                            return problems;
                        },
                        q.KeepOnFailure, api, "The sketch must be a closed profile; a part that is sheet metal already may refuse a second base flange.");
                    var extra = new List<string>();
                    if (flipped) extra.Add("the thicken-direction flag was inverted (SOLIDWORKS thickened the other way)");
                    if (custom) extra.Add($"made with a custom K-factor bend allowance ({q.KFactor}): the part's default differed");
                    if (extra.Count > 0) o = o with { Checks = [.. o.Checks, .. extra] };
                    ctx.DocEntry.LastSketch = null; // consumed
                    return Result(ctx, d, o, state.Sheet, sketchFeat.Name, null,
                        method: custom ? "InsertSheetMetalBaseFlange2 with a custom bend allowance" : null);
                }
                catch (SwException) when (!q.KeepOnFailure && BodyKit.NothingNew(d, before) &&
                                          ((state.Reversed && !flipped) || (state.KMismatch && !custom)))
                {
                    if (state.Reversed && !flipped)
                    {
                        thickenDir = !thickenDir;
                        flipped = true;
                    }
                    else
                    {
                        custom = true;
                    }
                }
            }
        }, RunOptions.Write(q.Doc), ct);

    /// <summary>Flips the side the new base flange thickens to (IBaseFlangeFeatureData.ReverseDirection through ModifyDefinition).</summary>
    private static void ReverseThickness(IModelDoc2 d, IEnumerable<IFeature> created)
    {
        foreach (var f in created)
        {
            if (f.Definition() is not IBaseFlangeFeatureData data) continue;
            bool access = data.AccessSelections(d, null);
            data.ReverseDirection = !data.ReverseDirection;
            if (!f.ModifyDefinition(data, d, null) && access) data.ReleaseSelectionAccess();
            return;
        }
        // No base-flange definition found: the side check reports the result.
    }

    private sealed class FlangeState
    {
        public bool Reversed { get; set; }
        public bool KMismatch { get; set; }
        public SheetMetalParams? Sheet { get; set; }
    }

    /// <summary>
    /// Tier A (the other two features) and Tier B: SheetMetal and FlatPattern features were created with the base flange;
    /// the plate has faces at 0 and at the thickness on the requested side of the sketch plane, and ΔV = profile area x t.
    /// </summary>
    private static List<string> BaseFlangeIntent(IModelDoc2 d, Snapshot before, Snapshot after, IFeature main, Vec3 origin, Vec3 normal, double t,
        int side, FlangeState state, List<string> checks)
    {
        var problems = new List<string>();
        var types = BodyKit.NewFeatures(d, before).Select(f => f.GetTypeName2()).ToHashSet(StringComparer.Ordinal);
        foreach (var want in new[] { "SheetMetal", "FlatPattern" })
            if (!types.Contains(want)) problems.Add($"no {want} feature was created (new: {string.Join(", ", types)})");
        if (problems.Count == 0) checks.Add("SheetMetal, SMBaseFlange and FlatPattern features created");
        var planes = main.BdFaces()
            .Select(f => (G: Topology.Describe(f), P: Topology.InteriorPoint(f), A: f.GetArea()))
            .Where(x => x.G.Surface == "plane" && x.G.Normal is Vec3 n && n.IsParallelTo(normal, 1e-9))
            .Select(x => (Offset: (x.P - origin).Dot(normal), x.A))
            .ToList();
        bool At(double o) => planes.Any(p => Math.Abs(p.Offset - o) <= BodyKit.PosTol);
        if (At(0) && At(side * t))
        {
            double a = planes.Where(p => Math.Abs(p.Offset) <= BodyKit.PosTol).Sum(p => p.A);
            double dv = after.Volume - before.Volume;
            if (Math.Abs(dv - a * t) > 1e-12 + 1e-6 * a * t)
                problems.Add($"ΔV {Units.Mm3(dv)} mm³ is not the profile area x thickness ({Units.Mm2(a)} mm² x {Units.Mm(t)} mm = {Units.Mm3(a * t)} mm³)");
            else
                checks.Add($"plate {Units.Mm(t)} mm thick on the {(side > 0 ? "+" : "-")} side of the sketch normal [{BodyKit.Dir(normal)}]; " +
                           $"ΔV = {Units.Mm2(a)} mm² x {Units.Mm(t)} mm");
        }
        else if (At(0) && At(-side * t))
        {
            state.Reversed = true;
            problems.Add($"the plate was thickened to the {(side > 0 ? "-" : "+")} side of the sketch plane, not the requested one");
        }
        else
        {
            problems.Add($"no plate faces at 0 and {Units.Mm(side * t)} mm from the sketch plane (planar faces at " +
                         $"{string.Join(", ", planes.Select(p => Units.Mm(p.Offset)).Distinct().Take(6))} mm)");
        }
        return problems;
    }

    /// <summary>
    /// Tier B: the new SheetMetal feature reads back the requested thickness, bend radius and K-factor (a K-factor
    /// mismatch on the default call is retried with a custom bend allowance). Unreadable parameters are a warning: the
    /// thickness is proven by the volume anyway.
    /// </summary>
    private static List<string> SheetIntent(SwContext ctx, IModelDoc2 d, Snapshot before, BaseFlangeRequest q, bool custom, FlangeState state,
        List<string> checks)
    {
        var problems = new List<string>();
        var sm = BodyKit.NewFeatures(d, before).FirstOrDefault(f => f.GetTypeName2() == "SheetMetal") ?? SheetMetalFeature(d);
        var sheet = ReadSheet(sm);
        state.Sheet = sheet;
        if (sheet is null)
        {
            ctx.Warn("The SheetMetal feature's parameters could not be read back; thickness checked by volume only, bend radius and K-factor not checked.");
            return problems;
        }
        if (Math.Abs(sheet.ThicknessMm - q.ThicknessMm) > 1e-6) problems.Add($"the SheetMetal feature reads thickness {sheet.ThicknessMm} mm, not {q.ThicknessMm} mm");
        if (Math.Abs(sheet.BendRadiusMm - q.BendRadiusMm) > 1e-6) problems.Add($"the SheetMetal feature reads bend radius {sheet.BendRadiusMm} mm, not {q.BendRadiusMm} mm");
        bool kOk = sheet.BendAllowance == "k_factor" && sheet.KFactor is double k && Math.Abs(k - q.KFactor) <= KTol;
        if (!kOk)
        {
            if (!custom) state.KMismatch = true;
            problems.Add($"the bend allowance reads {sheet.BendAllowance}{(sheet.KFactor is double kk ? $" {kk}" : "")}, not the K-factor {q.KFactor}");
        }
        if (problems.Count == 0)
            checks.Add($"SheetMetal feature reads {sheet.ThicknessMm} mm thick, bend radius {sheet.BendRadiusMm} mm, K-factor {sheet.KFactor}");
        return problems;
    }

    // ================================================================== sheetmetal_edge_flange

    public Task<SheetMetalResult> EdgeFlangeAsync(EdgeFlangeRequest q, CancellationToken ct = default) =>
        session.RunAsync("sheetmetal_edge_flange", ctx =>
        {
            double len = Units.PositiveM(q.LengthMm, "lengthMm");
            if (!double.IsFinite(q.AngleDeg) || q.AngleDeg <= 0 || q.AngleDeg >= 180)
                throw SwException.InvalidArgument($"angleDeg must be between 0 and 180 (exclusive; got {q.AngleDeg}).");
            double angle = Units.Rad(q.AngleDeg);
            int position = FlangePosition(q.Position);
            if (q.BendRadiusMm is double br && (!double.IsFinite(br) || br < 0))
                throw SwException.InvalidArgument($"bendRadiusMm must be 0 or positive (got {br}).", "Leave it out for the sheet's default radius.");
            if (q.Edges is null || q.Edges.Count == 0)
                throw SwException.InvalidArgument("Pass 'edges': straight edges of the sheet's face, e.g. [{type:'edge', at:[25,0,0]}].");
            var part = ctx.Part();
            var d = (IModelDoc2)part;
            BodyKit.NoOpenSketch(d);
            var smFeature = SheetMetalFeature(d)
                            ?? throw SwException.InvalidArgument($"'{ctx.Title(d)}' is not a sheet-metal part (no SheetMetal feature).", "Start with sheetmetal_base_flange.");
            var sheet = ReadSheet(smFeature) ?? throw new SwException(ErrorCodes.Internal, $"Could not read the sheet-metal parameters of '{smFeature.Name}'.");
            double t = Units.M(sheet.ThicknessMm);
            double r = q.BendRadiusMm is double rr ? Units.M(rr) : Units.M(sheet.BendRadiusMm);
            if (FlatPatterns(d).Any(f => !f.IsSuppressed()))
                throw new SwException(ErrorCodes.InvalidArgument, $"'{ctx.Title(d)}' is flattened.", "Fold it first with sheetmetal_flatten {flat:false}.");
            var edgeRefs = EntityResolver.ResolveAll(ctx, d, q.Edges, "edges", EntityKind.Edge);
            var plans = edgeRefs.Select((e, i) => PlanEdge(e, t, $"edges[{i}]")).ToList();

            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            prefs.Toggle(SystemPrefIds.InputDimValOnCreate, false); // the profile's length dimension (S249): no modal Modify box
            var before = Snapshot.Take(d);
            int faultsBefore = SolidFaults(part);
            var shape = Surfaces(before.BodyList);
            var fm = d.FeatureManager;
            var ties = new List<Tie>();
            // The old call (options 129, π/2, r, 1, 0, 1, 0.5, 0, 0, 1, null) returned null without profile sketches.
            int options = (int)swInsertEdgeFlangeOptions_e.swInsertEdgeFlangeUseDefaultRelief |
                          (q.BendRadiusMm is null ? (int)swInsertEdgeFlangeOptions_e.swInsertEdgeFlangeUseDefaultRadius : 0);
            int relief = (int)swSheetMetalReliefTypes_e.swSheetMetalReliefRectangular;
            int sharp = (int)swFlangeDimTypes_e.swFlangeDimTypeOuterVirtualSharp;
            object Edges() => ComArgs.DispatchArray(plans.Select(p => (object)p.Edge));
            object? Made(object? f) => f ?? DropSketches(ctx, d, before);
            var attempts = new List<(string Label, Func<object?> Run)>
            {
                ("InsertSketchForEdgeFlange profiles + InsertSheetMetalEdgeFlange2", () =>
                {
                    ties.Clear();
                    var sketches = FlangeSketches(d, plans, len, angle, ties);
                    return Made(fm.InsertSheetMetalEdgeFlange2(Edges(), ComArgs.DispatchArray(sketches), options, angle, r, position, 0, relief, 0.5, 0, 0, sharp, null));
                }),
            };
            if (plans.Count == 1)
                attempts.Add(("InsertSketchForEdgeFlange profile + InsertSheetMetalEdgeFlange", () =>
                {
                    ties.Clear();
                    var sketch = FlangeSketches(d, plans, len, angle, ties)[0];
                    return Made(fm.InsertSheetMetalEdgeFlange((Edge)plans[0].Edge, (Feature)sketch, options, angle, r, position, 0, relief, 0.5, 0, 0, sharp, null));
                }));
            if (Math.Abs(q.AngleDeg - 90) < 1e-9)
                attempts.Add(("profile sketches on the edges' side faces + InsertSheetMetalEdgeFlange2", () =>
                {
                    ties.Clear();
                    var sketches = SideFaceSketches(d, plans, len, ties);
                    return Made(fm.InsertSheetMetalEdgeFlange2(Edges(), ComArgs.DispatchArray(sketches), options, angle, r, position, 0, relief, 0.5, 0, 0, sharp, null));
                }));
            attempts.Add(("InsertSheetMetalEdgeFlange2 without profile sketches, then the length dimension set", () =>
            {
                ties.Clear();
                ties.AddRange(plans.Select(p => new Tie(p.Ref.Label, null, "SOLIDWORKS drew the profile, which this tool does not relate to the edge")));
                var f = fm.InsertSheetMetalEdgeFlange2(Edges(), ComArgs.Empty, options, angle, r, position, 0, relief, 0.5, 0, 0, sharp, null);
                if (f is not null) SetFlangeLength(ctx, d, before, len);
                return f;
            }));
            var tried = new List<string>();
            foreach (var (label, run) in attempts)
            {
                d.ClearSelection2(true);
                if (tried.Count > 0)
                {
                    // S247: a variant made and rolled back leaves the edges' objects stale (ENTITY_STALE in the next variant).
                    edgeRefs = EntityResolver.ResolveAll(ctx, d, q.Edges, "edges", EntityKind.Edge);
                    plans.Clear();
                    plans.AddRange(edgeRefs.Select((e, i) => PlanEdge(e, t, $"edges[{i}]")));
                }
                object? api;
                try
                {
                    api = run();
                }
                catch (Exception ex) when (!ComArgs.IsDisconnect(ex) && ex is COMException or InvalidCastException or ArgumentException or SwException)
                {
                    tried.Add($"{label}: {BodyKit.Clip(ex.Message, 160)}");
                    BodyKit.CleanUp(ctx, d, before);
                    continue;
                }
                finally
                {
                    d.ClearSelection2(true);
                }
                if (BodyKit.NothingNew(d, before))
                {
                    tried.Add($"{label}: nothing created");
                    continue;
                }
                try
                {
                    FeatureOutcome o;
                    try
                    {
                        o = BodyKit.Verify(ctx, d, before, EdgeFlangeSpec,
                            (main, after, checks) => EdgeFlangeIntent(main, shape, before, after, plans, len, angle, t, r, checks), q.KeepOnFailure, api,
                            "Pick straight edges along the sheet's top or bottom face (not the thickness edges).", guessedType: true);
                    }
                    catch (SwException ex) when (q.KeepOnFailure && !BodyKit.NothingNew(d, before))
                    {
                        // S198: a kept flange's error drops the call's warnings, so its rebuild state and the body check go in it.
                        throw new SwException(ex.Code, ex.Message + KeptState(d, before, ex.Message, part, faultsBefore), ex.Hint, ex);
                    }
                    if (SolidFaults(part) is var faults && faults > faultsBefore) ctx.Warn(FaultLine(faults, faultsBefore));
                    if (tried.Count > 0) o = o with { Checks = [.. o.Checks, $"earlier variants: {BodyKit.Tried(tried)}"] };
                    o = Followed(ctx, o, ties, len);
                    return Result(ctx, d, o, ReadSheet(SheetMetalFeature(d)), null, edgeRefs.Select(e => e.Info("edges")).ToList(), label, experimental: true);
                }
                catch (SwException ex) when (!q.KeepOnFailure && ex.Code is ErrorCodes.FeatureFailed or ErrorCodes.RebuildError or ErrorCodes.VerifyFailed &&
                                             BodyKit.NothingNew(d, before))
                {
                    tried.Add($"{label}: {BodyKit.Clip(ex.Message, 200)}");
                }
            }
            throw new SwException(ErrorCodes.FeatureFailed,
                $"sheetmetal_edge_flange (experimental): no API variant made a verified flange. Tried: {BodyKit.Tried(tried)}.",
                "The edge must be a straight edge of the sheet's face; this tool's API recipe is not verified yet (vba_run is the fallback).");
        }, RunOptions.Write(q.Doc) with { Timeout = Long }, ct);

    /// <summary>
    /// A straight edge between the sheet's face and a side face as thick as the sheet. <see cref="Up"/> is the sheet face's
    /// outward normal (a 90° flange goes that way), <see cref="Out"/> the side face's outward normal.
    /// </summary>
    private sealed record EdgePlan(Resolved Ref, IEdge Edge, Vec3 S, Vec3 E, Vec3 U, double Length, IFace2 Side, Vec3 Up, Vec3 Out);

    private static EdgePlan PlanEdge(Resolved r, double t, string arg)
    {
        var e = (IEdge)r.Obj;
        var g = Topology.Describe(e);
        if (g.Curve != "line" || g.Direction is not Vec3 u)
            throw SwException.InvalidArgument($"{arg} ({r.Label}) is a {g.Curve} edge; edge flanges go on straight edges.");
        var faces = e.AdjacentFaces();
        if (faces.Count != 2) throw SwException.InvalidArgument($"{arg} ({r.Label}) does not have two faces.");
        var fg = faces.Select(Topology.Describe).ToList();
        if (fg.Any(x => x.Surface != "plane" || x.Normal is null))
            throw SwException.InvalidArgument($"{arg} ({r.Label}) is not between two planar faces.", "Pick an edge of the flat sheet.");
        // The side face is the one whose width across the edge, measured along the other face's normal, is the thickness.
        double W(int i) => BodyKit.Span([faces[i]], g.Start, fg[1 - i].Normal!.Value) is var (lo, hi) ? hi - lo : 0;
        int side = Math.Abs(W(0) - t) <= BodyKit.PosTol ? 0 : Math.Abs(W(1) - t) <= BodyKit.PosTol ? 1 : -1;
        if (side < 0)
            throw SwException.InvalidArgument($"{arg} ({r.Label}) is not an edge of the sheet's face next to its {Units.Mm(t)} mm side face.",
                "Pick a long edge on the top or bottom face of the sheet, not an edge across the thickness.");
        return new EdgePlan(r, e, g.Start, g.End, u, g.Length, faces[side], fg[1 - side].Normal!.Value, fg[side].Normal!.Value);
    }

    /// <summary>
    /// One profile sketch per edge from IModelDoc2.InsertSketchForEdgeFlange (the flange's plane through the edge at the
    /// bend angle), holding a rectangle on the edge that reaches lengthMm into the flange (best guess of what
    /// InsertSheetMetalEdgeFlange2's SketchFeats expects; whatever SOLIDWORKS drew in it is replaced; it drew nothing related
    /// to the edge, S249), tied to the edge by <see cref="TieProfile"/>.
    /// </summary>
    private static List<IFeature> FlangeSketches(IModelDoc2 d, List<EdgePlan> plans, double len, double angle, List<Tie> ties)
    {
        var list = new List<IFeature>();
        var sm = d.SketchManager;
        foreach (var p in plans)
        {
            d.ClearSelection2(true);
            var feat = d.BdSketchForEdgeFlange(p.Edge, angle, false)
                       ?? throw new SwException(ErrorCodes.FeatureFailed, $"InsertSketchForEdgeFlange made no sketch for {p.Ref.Label}.");
            if (sm.ActiveSketch is not ISketch active || ((IFeature)active).Name != feat.Name)
            {
                if (sm.ActiveSketch is not null) throw new SwException(ErrorCodes.FeatureFailed, "InsertSketchForEdgeFlange left another sketch open.");
                if (!feat.Select2(false, 0)) throw new SwException(ErrorCodes.FeatureFailed, $"Could not select '{feat.Name}'.");
                d.EditSketch();
                if (sm.ActiveSketch is not ISketch reopened || ((IFeature)reopened).Name != feat.Name)
                    throw new SwException(ErrorCodes.FeatureFailed, $"Could not edit the flange sketch '{feat.Name}'.");
            }
            try
            {
                DrawProfile(d, sm.ActiveSketch!, p, len, $"the flange sketch '{feat.Name}'", ties);
            }
            finally
            {
                BodyKit.CloseOpenSketch(d);
            }
            list.Add(feat);
        }
        d.ClearSelection2(true);
        return list;
    }

    /// <summary>
    /// Draws the flange profile in the open <paramref name="sketch"/>: a rectangle from the edge, lengthMm along the
    /// sketch-plane direction perpendicular to the edge that points away from the sheet face (+Up, else +Out). Existing
    /// entities are deleted first. The edge must lie in the sketch plane.
    /// </summary>
    private static void DrawProfile(IModelDoc2 d, ISketch sketch, EdgePlan p, double len, string what, List<Tie> ties)
    {
        var sm = d.SketchManager;
        var s2m = SketchService.SketchToModel(sketch);
        var m2s = s2m.Inverse();
        var ns = s2m.ApplyVector(Vec3.UnitX).Cross(s2m.ApplyVector(Vec3.UnitY)).Normalized();
        var o = s2m.ApplyPoint(Vec3.Zero);
        if (Math.Abs(p.U.Dot(ns)) > 1e-6 || Math.Abs((p.S - o).Dot(ns)) > BodyKit.PosTol)
            throw new SwException(ErrorCodes.FeatureFailed, $"The plane of {what} does not contain {p.Ref.Label}.");
        var w = ns.Cross(p.U).Normalized();
        double up = w.Dot(p.Up);
        if (up < -1e-6 || (Math.Abs(up) <= 1e-6 && w.Dot(p.Out) < 0)) w = -w;
        var old = sketch.Segments().Where(s => !s.ConstructionGeometry).ToList();
        if (old.Count > 0)
        {
            d.ClearSelection2(true);
            foreach (var s in old) s.Select4(true, null);
            d.EditDelete();
            d.ClearSelection2(true);
            if (sketch.Segments().Any(s => !s.ConstructionGeometry))
                throw new SwException(ErrorCodes.FeatureFailed, $"Could not clear the {old.Count} entities SOLIDWORKS drew in {what}.");
        }
        bool addToDb = sm.AddToDB;
        var lines = new ISketchSegment[4];
        var c = new[] { p.S, p.E, p.E + w * len, p.S + w * len };
        try
        {
            sm.AddToDB = true; // exact coordinates, no inferred relations
            var cs = c.Select(m2s.ApplyPoint).ToArray();
            for (int i = 0; i < 4; i++)
            {
                var a = cs[i];
                var b = cs[(i + 1) % 4];
                lines[i] = sm.CreateLine(a.X, a.Y, 0, b.X, b.Y, 0)
                           ?? throw new SwException(ErrorCodes.FeatureFailed, $"Could not draw the flange profile in {what}.");
            }
        }
        finally
        {
            sm.AddToDB = addToDb;
        }
        ties.Add(TieProfile(d, sketch, p, lines, c, len));
    }

    /// <summary>
    /// S249: ties the profile drawn by <see cref="DrawProfile"/> to its edge, so the flange follows the edge when the base
    /// changes size: the base line's ends coincident with the edge's end vertices, the sides perpendicular to it, the far
    /// side parallel, and the sides' length dimensioned (VERIFIED by a probe: so tied, a base made 140 from 100 took the
    /// flange to 140). Returns the tie (the sketch fully defined, its length dimension's name) or why it is not tied.
    /// </summary>
    private static Tie TieProfile(IModelDoc2 d, ISketch sketch, EdgePlan p, ISketchSegment[] lines, Vec3[] corners, double len)
    {
        var name = ((IFeature)sketch).Name;
        Tie No(string why) => new(p.Ref.Label, null, why);
        var ends = new[] { p.Edge.StartVertex(), p.Edge.EndVertex() };
        if (ends.Any(v => v is null)) return No("the edge has no end vertices");
        var va = ends.MinBy(v => (V(v!) - p.S).Length)!;
        var vb = ends.MinBy(v => (V(v!) - p.E).Length)!;
        if (ReferenceEquals(va, vb) || (V(va) - p.S).Length > BodyKit.PosTol || (V(vb) - p.E).Length > BodyKit.PosTol)
            return No("its end vertices are not at the profile's ends");
        if (lines[0] is not ISketchLine bl || bl.SkStart() is not ISketchPoint a || bl.SkEnd() is not ISketchPoint b)
            return No("the profile's base line has no end points");
        void Relate(string id, params object[] items)
        {
            d.ClearSelection2(true);
            foreach (var x in items)
                _ = x switch
                {
                    ISketchPoint sp => sp.Select4(true, null),
                    ISketchSegment ss => ss.Select4(true, null),
                    IEntity e => e.Select4(true, null),
                    _ => false,
                };
            d.SketchAddConstraints(id);
            d.ClearSelection2(true);
        }
        Relate("sgCOINCIDENT", a, va);
        Relate("sgCOINCIDENT", b, vb);
        Relate("sgPERPENDICULAR", lines[0], lines[1]);
        Relate("sgPERPENDICULAR", lines[0], lines[3]);
        Relate("sgPARALLEL", lines[0], lines[2]);
        // The flange length as a dimension on one side, its text beside that side (outside the profile).
        var mid = (corners[1] + corners[2]) * 0.5 + (corners[1] - corners[0]).Normalized() * (0.1 * len + 0.002);
        d.ClearSelection2(true);
        lines[1].Select4(false, null);
        var disp = (object?)d.AddDimension2(mid.X, mid.Y, mid.Z) as IDisplayDimension;
        d.ClearSelection2(true);
        string? dim = disp?.GetDimension2(0) is IDimension dd && Math.Abs(dd.SystemValue - len) <= 1e-9 ? $"{dd.Name}@{name}" : null;
        int status = sketch.GetConstrainedStatus();
        if (status != (int)swConstrainedStatus_e.swFullyConstrained)
            return No($"its sketch '{name}' is {AsmParse.ConstrainedName(status)} defined after the relations{(dim is null ? " (no length dimension)" : "")}");
        return dim is null ? No($"no length dimension was added in '{name}'") : new(p.Ref.Label, dim, null);

        static Vec3 V(IVertex v) => Vec3.From(v.Point());
    }

    /// <summary>S249: how a flange's profile was tied to its edge: <see cref="Dimension"/> its length as drawn (the flange then holds
    /// it in a sketch of its own, S287), or <see cref="Why"/> not.</summary>
    private sealed record Tie(string Edge, string? Dimension, string? Why);

    /// <summary>
    /// S249: says whether the flange follows its edge: a check when every profile is tied, else a warning. S287: the length
    /// dimensions are named as the flange's own sketches hold them after it is made: SOLIDWORKS puts the profile in a sketch
    /// of its own (drawn in Sketch8, D1@Sketch9 in the flange), so the name read while drawing named a sketch that is gone.
    /// </summary>
    private static FeatureOutcome Followed(SwContext ctx, FeatureOutcome o, List<Tie> ties, double len)
    {
        var loose = ties.Where(x => x.Why is not null).ToList();
        if (ties.Count > 0 && loose.Count == 0)
        {
            const string tied = "profile tied to the edge's end vertices, fully defined, so it follows the edge when the base changes size";
            var lengths = ProfileLengths(o.Main, len);
            if (lengths.Count == ties.Count) return o with { Checks = [.. o.Checks, $"{tied}; its length: {string.Join(", ", lengths)}"] };
            ctx.Warn($"The flange's sketches hold {lengths.Count} length dimension(s) of {Units.Mm(len)} mm for {ties.Count} edge(s), so " +
                     $"none is named here; dimension_list {{feature:'{o.Main.Name}'}} lists them.");
            return o with { Checks = [.. o.Checks, tied] };
        }
        string which = loose.Count == 0 ? "its edge" : string.Join("; ", loose.Select(x => $"{x.Edge} ({x.Why})"));
        ctx.Warn($"The flange profile is not tied to {which}: it keeps its length along the edge when the base changes size; " +
                 "relate its sketch's ends to the edge's vertices by hand.");
        return o;
    }

    /// <summary>S287: the names of the flange's length dimensions, as dimension_list gives them, from the sketches under it.</summary>
    private static List<string> ProfileLengths(IFeature flange, double len) =>
        Tree.Children(flange).Where(c => EntityResolver.FeatureKind(c) == EntityKind.Sketch)
            .SelectMany(FeatureVerifier.Dimensions)
            .Where(x => x.Unit == "mm" && Math.Abs(x.Value - Units.Mm(len)) <= 1e-6)
            .Select(x => x.Name).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>One plain profile sketch per edge on its side face (the plane of a 90° flange), drawn like <see cref="DrawProfile"/>.</summary>
    private static List<IFeature> SideFaceSketches(IModelDoc2 d, List<EdgePlan> plans, double len, List<Tie> ties)
    {
        var list = new List<IFeature>();
        var sm = d.SketchManager;
        foreach (var p in plans)
        {
            d.ClearSelection2(true);
            var side = new Resolved { Obj = p.Side, Kind = EntityKind.Face, Label = $"the side face of {p.Ref.Label}" };
            if (!side.Select(d, false, 0)) throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {side.Label}.");
            sm.InsertSketch(true);
            var sketch = sm.ActiveSketch ?? throw new SwException(ErrorCodes.FeatureFailed, $"No sketch opened on {side.Label}.");
            var feat = (IFeature)sketch;
            try
            {
                DrawProfile(d, sketch, p, len, $"the sketch on {side.Label}", ties);
            }
            finally
            {
                BodyKit.CloseOpenSketch(d);
            }
            list.Add(EntityResolver.FeatureByName(d, feat.Name) ?? feat);
        }
        d.ClearSelection2(true);
        return list;
    }

    /// <summary>When the flange call returned nothing: deletes the profile sketches made for it (only sketches), so the next variant starts clean.</summary>
    private static object? DropSketches(SwContext ctx, IModelDoc2 d, Snapshot before)
    {
        var made = BodyKit.NewFeatures(d, before);
        if (made.Count > 0 && made.All(f => f.GetTypeName2() is "ProfileFeature" or "3DProfileFeature")) FeatureVerifier.Rollback(ctx, d, before);
        return null;
    }

    /// <summary>After a flange made without a profile: sets its one linear dimension (the flange length) to <paramref name="len"/> (best guess).</summary>
    private static void SetFlangeLength(SwContext ctx, IModelDoc2 d, Snapshot before, double len)
    {
        var dims = BodyKit.NewFeatures(d, before).SelectMany(f => f.BdDimensions())
            .Where(x => x.GetType() == (int)swDimensionParamType_e.swDimensionParamTypeDoubleLinear).ToList();
        if (dims.Count != 1)
        {
            ctx.Warn($"The new flange has {dims.Count} linear dimensions, so its length could not be set; it is checked as made.");
            return;
        }
        if (Math.Abs(dims[0].SystemValue - len) <= 1e-9) return;
        dims[0].SetSystemValue3(len, (int)swSetValueInConfiguration_e.swSetValue_InThisConfiguration, ComArgs.Empty);
        d.EditRebuild3();
    }

    /// <summary>
    /// Tier B (approximate; the bend region depends on the position and the radius): ΔV ≈ length x edge length x
    /// thickness within (r + 1.5 t) x edge length x t, and the flange's faces reach about length x sin(angle) off the
    /// sheet face from its edge (S247: not the part's box, which a flange inside it, a pan's second pair, does not grow).
    /// </summary>
    private static List<string> EdgeFlangeIntent(IFeature main, List<SurfaceKey?> shape, Snapshot before, Snapshot after, List<EdgePlan> plans,
        double len, double angle, double t, double r, List<string> checks)
    {
        var problems = new List<string>();
        double dv = after.Volume - before.Volume;
        double edges = plans.Sum(p => p.Length);
        double nominal = edges * t * len, slack = edges * t * (r + 1.5 * t);
        if (Math.Abs(dv - nominal) > slack)
            problems.Add($"ΔV {Units.Mm3(dv)} mm³ is not about length x edge x thickness = {Units.Mm3(nominal)} mm³ (± {Units.Mm3(slack)} mm³ for the bend)");
        else
            checks.Add($"ΔV {Units.Mm3(dv)} mm³ ≈ {Units.Mm(len)} x {Units.Mm(edges)} x {Units.Mm(t)} mm = {Units.Mm3(nominal)} mm³ (within the bend allowance)");
        if (plans.Count > 0)
            WallReach(MadeFaces(shape, after, main), plans, len, angle, t, r, problems, checks);
        return problems;
    }

    /// <summary>
    /// S247, an edge or miter flange: the faces it made reach about length x sin(angle) off the sheet face from each edge
    /// (at least that less r + 2 t, at most length + t).
    /// </summary>
    private static void WallReach(List<IFace2> made, IReadOnlyList<EdgePlan> plans, double len, double angle, double t, double r,
        List<string> problems, List<string> checks)
    {
        var (grow, up) = FlangeReach(made, plans);
        double want = len * Math.Sin(angle);
        if (grow < want - r - 2 * t - BodyKit.PosTol || grow > len + t + BodyKit.PosTol)
            problems.Add($"the flange's new faces reach {Units.Mm(grow)} mm off the sheet face [{BodyKit.Dir(up)}] from its edge, expected about {Units.Mm(want)} mm");
        else
            checks.Add($"the flange reaches {Units.Mm(grow)} mm off the sheet face [{BodyKit.Dir(up)}] from its edge");
    }

    // ================================================================== sheetmetal_flatten

    public Task<FlattenResult> FlattenAsync(string? doc, bool flat, CancellationToken ct = default) =>
        session.RunAsync("sheetmetal_flatten", ctx =>
        {
            var part = ctx.Part();
            var d = (IModelDoc2)part;
            BodyKit.NoOpenSketch(d);
            var flats = FlatPatterns(d);
            if (flats.Count == 0)
                throw SwException.InvalidArgument($"'{ctx.Title(d)}' has no flat pattern (it is not a sheet-metal part).", "Make it with sheetmetal_base_flange first.");
            var sheet = ReadSheet(SheetMetalFeature(d));
            bool previous = flats.All(f => !f.IsSuppressed());
            var before = Snapshot.Take(d);
            var checks = new List<string>();
            // S250: on a document opened read-only the flat is measured here and folded back before the call returns.
            bool readOnly = ctx.DocEntry.ReadOnly;
            var bendSketches = flat && readOnly ? BendSketches(flats.Where(f => f.IsSuppressed())) : [];

            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            // VERIFIED: unsuppressing the FlatPattern feature flattens the part, suppressing it folds it again.
            int action = flat ? (int)swFeatureSuppressionAction_e.swUnSuppressFeature : (int)swFeatureSuppressionAction_e.swSuppressFeature;
            var changed = new List<IFeature>();
            foreach (var f in flats.Where(f => f.IsSuppressed() == flat))
                if (f.SetSuppression2(action, (int)swInConfigurationOpts_e.swThisConfiguration, ComArgs.Empty)) changed.Add(f);
            if (changed.Count > 0) RebuildIfNeeded(d);
            var wrong = flats.Where(f => f.IsSuppressed() == flat).ToList();
            var errors = flats.Where(f => !f.IsSuppressed()).Select(f => (f, Code: f.GetErrorCode2(out bool w), Warn: w))
                .Where(x => x.Code != 0 && !x.Warn).ToList();
            if (wrong.Count > 0 || (flat && errors.Count > 0))
            {
                SetBack(d, changed, flat);
                string why = wrong.Count > 0
                    ? $"{string.Join(", ", wrong.Select(f => f.Name))} did not become {(flat ? "unsuppressed (flat)" : "suppressed (folded)")}"
                    : $"the flat pattern has rebuild error {string.Join(", ", errors.Select(x => $"{x.f.Name}: {FeatureVerifier.ErrorName(x.Code)}"))}";
                throw new SwException(flat && errors.Count > 0 ? ErrorCodes.RebuildError : ErrorCodes.VerifyFailed,
                    $"{why}; the part was set back.", "feature_list shows the flat pattern's state and rebuild errors (a bend that can't flatten).");
            }
            if (flat && readOnly && changed.Count > 0) return FlatThenFolded(ctx, d, flats, changed, bendSketches, before, sheet, previous);
            var after = Snapshot.Take(d);
            checks.Add($"{string.Join(", ", flats.Select(f => f.Name))} {(flat ? "unsuppressed: flat" : "suppressed: folded")} (read back)");
            var (size, thick) = flat ? FlatSizeChecked(ctx, d, sheet, checks) : (null, null);
            if (changed.Count > 0) VolumeChecked(before, after, checks);
            return new FlattenResult
            {
                Doc = ctx.Title(d),
                Flat = flats.All(f => !f.IsSuppressed()),
                Previous = previous,
                Changed = changed.Count > 0,
                FlatPatterns = flats.Select(f => f.Name).ToList(),
                FlatSizeMm = size,
                ThicknessMm = thick,
                Box = after.TightMm(),
                VolumeMm3 = Units.Mm3(after.Volume),
                Dirty = readOnly ? d.GetSaveFlag() : null,
                Message = readOnly ? OwnerWording.FlattenedReadOnly(null, flat) : null,
                Sheet = sheet,
                Checks = checks,
            };
        }, RunOptions.Switch(doc), ct);

    /// <summary>
    /// S250: the part just flattened by this call on a document opened read-only: the flat measured, its bend lines read, then
    /// folded back, whatever the reading met, and the result says which figures are the flat's and which the part's now.
    /// </summary>
    private static FlattenResult FlatThenFolded(SwContext ctx, IModelDoc2 d, List<IFeature> flats, List<IFeature> changed,
        List<IFeature> bendSketches, Snapshot before, SheetMetalParams? sheet, bool previous)
    {
        string names = string.Join(", ", flats.Select(f => f.Name));
        var checks = new List<string>();
        Snapshot flat;
        BoxMm? flatBox;
        double[]? size;
        double? thick;
        List<BendLine> bends;
        int bendCount;
        try
        {
            flat = Snapshot.Take(d);
            flatBox = flat.TightMm(); // read from the bodies when asked: before the fold
            var warned = flats.Select(f => (f.Name, Code: f.GetErrorCode2(out _))).Where(x => x.Code != 0).ToList();
            foreach (var (name, code) in warned) ctx.Warn($"{name} built flat with rebuild warning {code} ({FeatureVerifier.ErrorName(code)}).");
            if (warned.Count == 0) checks.Add($"{names} builds, with no error or warning (read while flat)");
            (size, thick) = FlatSizeChecked(ctx, d, sheet, checks);
            VolumeChecked(before, flat, checks);
            (bends, bendCount) = ReadBendLines(bendSketches);
        }
        finally { SetBack(d, changed, flat: true); }
        var now = Snapshot.Take(d);
        bool folded = changed.All(f => f.IsSuppressed()) && Math.Abs(now.Volume - before.Volume) <= 1e-12 + 1e-6 * before.Volume;
        if (folded) checks.Add($"{names} suppressed again: folded, its volume as before the call (read back)");
        else ctx.Warn($"The part was not folded back as it was: {string.Join(", ", changed.Select(f => $"{f.Name} is {(f.IsSuppressed() ? "suppressed" : "still flat")}"))}, " +
                      $"volume {Units.Mm3(now.Volume)} mm³ for {Units.Mm3(before.Volume)} before. Its file is not changed: doc_close it and open it again.");
        return new FlattenResult
        {
            Doc = ctx.Title(d),
            Flat = flats.All(f => !f.IsSuppressed()),
            Previous = previous,
            Changed = !folded,
            FlatPatterns = flats.Select(f => f.Name).ToList(),
            FoldedBack = folded,
            FlatSizeMm = size,
            ThicknessMm = thick,
            FlatBox = flatBox,
            FlatVolumeMm3 = Units.Mm3(flat.Volume),
            BendLines = bends,
            BendLineCount = bendCount,
            Box = now.TightMm(),
            VolumeMm3 = Units.Mm3(now.Volume),
            Dirty = d.GetSaveFlag(),
            Message = OwnerWording.FlattenedReadOnly(folded, flat: true),
            Sheet = sheet,
            Checks = checks,
        };
    }

    /// <summary>Puts the flat patterns a call switched back as they were; the caller reads back whether they went.</summary>
    private static void SetBack(IModelDoc2 d, List<IFeature> changed, bool flat)
    {
        int back = flat ? (int)swFeatureSuppressionAction_e.swSuppressFeature : (int)swFeatureSuppressionAction_e.swUnSuppressFeature;
        foreach (var f in changed)
        {
            try { f.SetSuppression2(back, (int)swInConfigurationOpts_e.swThisConfiguration, ComArgs.Empty); }
            catch (COMException e) when (!ComArgs.IsDisconnect(e)) { /* read back by the caller */ }
        }
        if (changed.Count > 0) RebuildIfNeeded(d);
    }

    /// <summary>The flat's size and thickness, with the check or the warning that goes with them.</summary>
    private static (double[]? SizeMm, double? ThicknessMm) FlatSizeChecked(SwContext ctx, IModelDoc2 d, SheetMetalParams? sheet, List<string> checks)
    {
        if (MeasureFlat(d) is not { } m)
        {
            ctx.Warn("The flat's size could not be measured (no planar face, or its extremes could not be read).");
            return (null, null);
        }
        if (sheet is not null)
        {
            if (Math.Abs(m.ThicknessMm - sheet.ThicknessMm) <= Units.Mm(BodyKit.PosTol))
                checks.Add($"flat: {m.SizeMm[0]} x {m.SizeMm[1]} mm in its own plane, as thin as the sheet ({sheet.ThicknessMm} mm)");
            else
                ctx.Warn($"The flat is {m.ThicknessMm} mm thick across its largest face, not the sheet's {sheet.ThicknessMm} mm: " +
                    "it is not one flat sheet (more bodies, or a bend not unfolded), so its size is not the blank's.");
        }
        return (m.SizeMm, m.ThicknessMm);
    }

    private static void VolumeChecked(Snapshot before, Snapshot after, List<string> checks)
    {
        if (Math.Abs(after.Volume - before.Volume) > 1e-12 + 1e-4 * before.Volume)
            checks.Add($"volume {Units.Mm3(before.Volume)} → {Units.Mm3(after.Volume)} mm³ (the bend allowance changes the flat length)");
    }

    /// <summary>
    /// The bend-line sketches under folded flat patterns. A flat pattern holds two kinds of sketch, bend lines and the blank's
    /// bounding box, named in the UI language: while it is folded only the bounding box is suppressed (VERIFIED 2026-12-23 on
    /// 2023 SP3), so read this before flattening.
    /// </summary>
    private static List<IFeature> BendSketches(IEnumerable<IFeature> folded) =>
        folded.SelectMany(Tree.Children).Where(c => c.GetTypeName2() == "ProfileFeature" && !c.IsSuppressed()).ToList();

    private const int MaxBendLines = 40;

    /// <summary>The lines of the bend-line sketches in model mm, the first <see cref="MaxBendLines"/>, and how many there are. Read while flat.</summary>
    private static (List<BendLine> Lines, int Count) ReadBendLines(List<IFeature> sketches)
    {
        var lines = new List<BendLine>();
        int count = 0;
        foreach (var f in sketches)
        {
            if ((object?)f.GetSpecificFeature2() is not ISketch sk) continue;
            var s2m = SketchService.SketchToModel(sk);
            foreach (var line in sk.Segments().OfType<ISketchLine>())
            {
                if (line.SkStart() is not ISketchPoint a || line.SkEnd() is not ISketchPoint b) continue;
                count++;
                if (lines.Count >= MaxBendLines) continue;
                var from = s2m.ApplyPoint(new Vec3(a.X, a.Y, a.Z));
                var to = s2m.ApplyPoint(new Vec3(b.X, b.Y, b.Z));
                lines.Add(new BendLine(Units.Mm(from), Units.Mm(to), Units.Mm((to - from).Length)));
            }
        }
        return (lines, count);
    }

    private static void RebuildIfNeeded(IModelDoc2 d)
    {
        int status;
        try { status = d.Extension.NeedsRebuild2; }
        catch (COMException ex) when (!ComArgs.IsDisconnect(ex)) { status = -1; }
        if (status != (int)swModelRebuildStatus_e.swModelRebuildStatus_FullyRebuilt) d.EditRebuild3();
    }

    // ================================================================== sheetmetal_export_flat

    public Task<FlatExportResult> ExportFlatAsync(string? doc, string? path, bool bendLines, bool overwrite, CancellationToken ct = default)
    {
        string p = path?.Trim().Trim('"') ?? "";
        if (p.Length == 0) throw SwException.InvalidArgument("'path' is empty.", "E.g. path:'bracket_flat.dxf' (relative paths go under the output folder).");
        if (System.IO.Path.GetFileName(p) is not { Length: > 0 } name || name.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0)
            throw SwException.InvalidArgument($"'path' must name a file ('{p}').");
        string ext = System.IO.Path.GetExtension(p).ToLowerInvariant();
        if (ext.Length == 0)
        {
            p += ".dxf";
            ext = ".dxf";
        }
        if (ext is not (".dxf" or ".dwg")) throw SwException.InvalidArgument($"'{ext}' is not .dxf or .dwg.", "The flat pattern exports as DXF or DWG.");
        string file = p, format = ext[1..];
        var timeout = TimeSpan.FromSeconds(Math.Max(180, session.Options.DefaultTimeout.TotalSeconds));
        return session.RunAsync("sheetmetal_export_flat", ctx => ExportFlat(ctx, file, format, bendLines, overwrite), RunOptions.Read(doc) with { Timeout = timeout, SwitchesView = true }, ct);
    }

    private static FlatExportResult ExportFlat(SwContext ctx, string file, string format, bool bendLines, bool overwrite) =>
        ExportFlatOf(ctx, ctx.Part(), file, format, bendLines, overwrite);

    /// <summary>sheetmetal_export_flat of one part (the bound one, or one model_export_all walks to).</summary>
    internal static FlatExportResult ExportFlatOf(SwContext ctx, IPartDoc part, string file, string format, bool bendLines, bool overwrite)
    {
        var d = (IModelDoc2)part;
        if (SheetMetalFeature(d) is null)
            throw SwException.InvalidArgument($"'{ctx.Title(d)}' is not a sheet-metal part (no SheetMetal feature).", "sheetmetal_base_flange makes one; model_export writes other formats.");
        if (d.SketchManager.ActiveSketch is ISketch open)
            throw new SwException(ErrorCodes.SketchState, $"Sketch '{((IFeature)open).Name}' is open.", "Finish it with sketch_finish first.");
        // VERIFIED recipe: ExportToDWG2 takes the saved part's path.
        string modelPath = DocumentRegistry.SafePath(d);
        if (modelPath.Length == 0)
            throw new SwException(ErrorCodes.Dirty, $"'{ctx.Title(d)}' has never been saved; the flat-pattern export needs the part's file.",
                "Save it first: doc_save {mode:'as', path:'name.sldprt'}, then retry.");
        if (d.GetSaveFlag() && ctx.Documents.Track(d).OnlyFlaggedBy() is null) ctx.Warn($"'{ctx.Title(d)}' has unsaved changes; the DXF/DWG was checked against the model as it is now.");
        ctx.CheckUserCommand();
        var sheet = ReadSheet(SheetMetalFeature(d));
        var flatSize = FlatSizeNow(d, sheet);
        string full = ctx.Paths.ForWrite(file, overwrite, out string? backup);
        string? previous = ExportService.ActualFile(full);
        string? aside = previous is null ? null : MoveAside(previous);
        var content = new List<string> { "flat-pattern geometry" };
        if (bendLines) content.Add("bend lines");
        int options = 1 | (bendLines ? 4 : 0); // 1 = flat-pattern geometry, 4 = bend lines (VERIFIED)
        var start = DateTime.UtcNow;
        string? written = null;
        bool keep = false;
        // S344: the export brings the part to the front, and with no window of its own it fails on the first try and gets one.
        var front = ctx.ActiveDocOrNull;
        bool hidden = !d.Visible;
        var entry = ctx.Documents.Track(d);
        bool only = entry.OnlyServersChanges(); // S306: the change the export makes is this server's
        try
        {
            if (front is null || !DocLocator.SameDoc(front, d)) ctx.ActivateDoc(d, ctx.Title(d));
            bool ok = false;
            // VERIFIED call shape; the "no alignment / no views" VARIANTs are tried as VT_DISPATCH null, then VT_EMPTY.
            foreach (var none in new[] { ComArgs.Nothing, ComArgs.Empty })
            {
                ok = part.ExportToDWG2(full, modelPath, (int)swExportToDWG_e.swExportToDWG_ExportSheetMetal, true, none, false, false, options, none);
                if (ok || ExportService.ActualFile(full) is not null) break;
            }
            written = WaitForFile(full);
            if (!ok && written is null)
                throw new SwException(ErrorCodes.IoError, $"SOLIDWORKS could not export the flat pattern to '{full}'.",
                    "Check that the part flattens (sheetmetal_flatten flat:true shows errors) and that the folder is writable.");
            if (written is null) throw new SwException(ErrorCodes.VerifyFailed, $"SOLIDWORKS reported success but did not write '{System.IO.Path.GetFileName(full)}'.");
            var fi = new FileInfo(written);
            var problems = new List<string>();
            if (fi.Length == 0) problems.Add("the file is empty");
            if (fi.LastWriteTimeUtc < start.AddSeconds(-2)) problems.Add($"its time stamp ({fi.LastWriteTimeUtc:u}) is older than this call");
            var details = problems.Count > 0 ? new ExportDetails() : ExportFileCheck.Inspect(format, written, new ExportFileCheck.Expect(), problems);
            DxfSummary? dxf = null;
            var checks = new List<string> { $"new file written by this call ({fi.Length} bytes)" };
            if (problems.Count == 0 && format == "dxf" && details.Header == "DXF")
            {
                dxf = DxfReader.ParseFile(written);
                if (dxf.Entities.Count == 0) problems.Add("the DXF has no entities");
                else checks.AddRange(DxfChecks(ctx, dxf, flatSize, bendLines));
            }
            if (problems.Count > 0)
                throw new SwException(ErrorCodes.VerifyFailed,
                    $"The exported '{System.IO.Path.GetFileName(written)}' failed verification: {string.Join("; ", problems)}. " +
                    $"It was removed{(aside is null ? "" : " and the previous file put back")}.", "Check the flat pattern with sheetmetal_flatten.");
            details.Checks = [.. checks, .. details.Checks ?? []];
            ctx.Paths.RecordWritten(written);
            keep = true;
            return new FlatExportResult
            {
                Doc = ctx.Title(d),
                Path = written,
                Format = format,
                SizeBytes = fi.Length,
                Content = content,
                Details = details,
                Dxf = dxf,
                FlatSizeMm = flatSize,
                Replaced = previous is not null ? true : null,
                BackupPath = backup,
            };
        }
        finally
        {
            entry.NoteServersChanges(only);
            ctx.Back(d, front, hidden);
            if (keep)
            {
                if (aside is not null) TryDelete(aside);
            }
            else
            {
                var mine = written ?? ExportService.ActualFile(full);
                if (mine is not null) TryDelete(mine);
                if (aside is not null && previous is not null && !TryMove(aside, previous))
                    ctx.Warn($"The previous file could not be put back; it is at '{aside}'.");
            }
        }
    }

    /// <summary>Tier B of the DXF: its geometry's extents against the flat blank (when known), and its bend lines (on a BEND layer, or dashed).</summary>
    private static List<string> DxfChecks(SwContext ctx, DxfSummary dxf, double[]? flatSize, bool bendLines)
    {
        var checks = new List<string> { $"{dxf.Entities.Values.Sum()} entities ({string.Join(", ", dxf.Entities.OrderByDescending(e => e.Value).Take(5).Select(e => $"{e.Key} {e.Value}"))})" };
        // A blank written turned in the file is measured along its longest line, as the model's flat is (S248).
        if ((dxf.AlignedSize ?? dxf.Size) is not { } size)
        {
            checks.Add("no line/arc geometry in ENTITIES to measure (blocks are not measured)");
            return checks;
        }
        double scale = dxf.InsUnits == 1 ? 25.4 : 1; // $INSUNITS 1 = inches
        var got = size.Select(x => x * scale).OrderByDescending(x => x).ToArray();
        if (dxf.AlignedSize is not null) checks.Add($"the DXF's geometry lies turned {dxf.AlignedDeg}°; measured along its longest line");
        if (flatSize is null)
            checks.Add($"geometry {Math.Round(got[0], 4)} x {Math.Round(got[1], 4)}{(scale == 1 ? "" : " mm (from inches)")} (the folded part's flat size isn't known to compare)");
        else
        {
            var want = flatSize.OrderByDescending(x => x).ToArray();
            if (Math.Abs(got[0] - want[0]) <= 0.01 + 1e-4 * want[0] && Math.Abs(got[1] - want[1]) <= 0.01 + 1e-4 * want[1])
                checks.Add($"geometry extents {Math.Round(got[0], 4)} x {Math.Round(got[1], 4)} mm = the flat blank");
            else
                ctx.Warn($"The DXF geometry spans {Math.Round(got[0], 4)} x {Math.Round(got[1], 4)} (file units x {scale}), not the flat blank {want[0]} x {want[1]} mm.");
        }
        if (bendLines)
            checks.Add(dxf.BendLayerEntities > 0 ? $"{dxf.BendLayerEntities} entities on BEND layers (bend lines)"
                : dxf.DashedEntities > 0 ? $"{dxf.DashedEntities} dashed entities (bend lines; without a layer map SOLIDWORKS draws them as HIDDEN lines on layer 0)"
                : "no bend lines found (no BEND layer, no dashed entities)");
        return checks;
    }

    /// <summary>The flat blank's two extents (mm), in its own plane: from the flattened part, or from a folded part without bends (as thin as the sheet).</summary>
    private static double[]? FlatSizeNow(IModelDoc2 d, SheetMetalParams? sheet)
    {
        var flats = FlatPatterns(d);
        bool isFlat = flats.Count > 0 && flats.All(f => !f.IsSuppressed());
        if (MeasureFlat(d) is not { } m) return null;
        if (!isFlat && !(sheet is not null && Math.Abs(m.ThicknessMm - sheet.ThicknessMm) <= Units.Mm(BodyKit.PosTol))) return null;
        return m.SizeMm;
    }

    /// <summary>
    /// The solid bodies measured in the flat's own frame (<see cref="FlatFrame"/>, S248): the largest planar face's normal
    /// and its longest straight edge, the extents along them from IBody2.GetExtremePoint. Null when there is no planar face
    /// or an extreme point can't be read.
    /// </summary>
    private static (double[] SizeMm, double ThicknessMm)? MeasureFlat(IModelDoc2 d)
    {
        var bodies = ((IPartDoc)d).Bodies(swBodyType_e.swSolidBody, visibleOnly: false);
        IFace2? largest = null;
        Vec3 normal = Vec3.Zero;
        double area = 0;
        foreach (var f in bodies.SelectMany(b => b.Faces()))
        {
            double a = f.GetArea();
            if (a <= area * (1 + 1e-9)) continue;
            if (Topology.Describe(f) is not { Surface: "plane", Normal: Vec3 n }) continue;
            (largest, normal, area) = (f, n, a);
        }
        if (largest is null) return null;
        var lines = largest.Edges().Select(Topology.Describe).Where(g => g is { Curve: "line", Direction: not null })
            .Select(g => (g.Direction!.Value, g.Length));
        if (FlatFrame.Of(normal, lines) is not { } frame) return null;
        var axes = frame.Axes;
        var lo = new[] { double.MaxValue, double.MaxValue, double.MaxValue };
        var hi = new[] { double.MinValue, double.MinValue, double.MinValue };
        foreach (var b in bodies)
            for (int i = 0; i < 3; i++)
                foreach (var dir in new[] { axes[i], -axes[i] })
                {
                    bool ok;
                    double x, y, z;
                    try { ok = b.GetExtremePoint(dir.X, dir.Y, dir.Z, out x, out y, out z); }
                    catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return null; }
                    if (!ok) return null;
                    double t = new Vec3(x, y, z).Dot(axes[i]);
                    lo[i] = Math.Min(lo[i], t);
                    hi[i] = Math.Max(hi[i], t);
                }
        return FlatFrame.Blank(hi[0] - lo[0], hi[1] - lo[1], hi[2] - lo[2]);
    }

    private static string? WaitForFile(string full)
    {
        var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(3);
        long last = -1;
        while (true)
        {
            string? f = ExportService.ActualFile(full);
            long len = -1;
            if (f is not null)
            {
                try { len = new FileInfo(f).Length; }
                catch (IOException) { /* still being written */ }
            }
            if (f is not null && len > 0 && len == last) return f;
            if (DateTime.UtcNow >= deadline) return f;
            last = len;
            Thread.Sleep(len > 0 ? 50 : 100);
        }
    }

    private static string MoveAside(string existing)
    {
        if ((File.GetAttributes(existing) & FileAttributes.ReadOnly) != 0)
            throw new SwException(ErrorCodes.IoError, $"'{existing}' is read-only, so it isn't replaced.", "Choose another file name.");
        string aside = existing + "." + Guid.NewGuid().ToString("N")[..8] + ".swmcp-old";
        try
        {
            File.Move(existing, aside);
            return aside;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new SwException(ErrorCodes.IoError, $"'{existing}' can't be replaced: {ex.Message}", "It may be open in another program; close it or choose another name.");
        }
    }

    private static void TryDelete(string path)
    {
        try { File.Delete(path); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* best effort */ }
    }

    private static bool TryMove(string from, string to)
    {
        try
        {
            File.Move(from, to, overwrite: false);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    // ================================================================== shared

    private static IFeature? SheetMetalFeature(IModelDoc2 d) => Tree.Walk(d).FirstOrDefault(f => f.GetTypeName2() == "SheetMetal");

    private static List<IFeature> FlatPatterns(IModelDoc2 d) => Tree.Walk(d).Where(f => f.GetTypeName2() == "FlatPattern").ToList();

    /// <summary>The SheetMetal feature's thickness, bend radius and bend allowance (read only, no AccessSelections).</summary>
    private static SheetMetalParams? ReadSheet(IFeature? sheetMetal)
    {
        if (sheetMetal?.BdSheetMetalData() is not { } data) return null;
        int type = data.BendAllowanceType;
        double? k = type == (int)swBendAllowanceTypes_e.swBendAllowanceKFactor ? data.KFactor : null;
        try
        {
            // A K-factor custom bend allowance on the feature (where SOLIDWORKS keeps the bend allowance) wins.
            if (data.GetCustomBendAllowance() is { } cba && cba.Type == (int)swBendAllowanceTypes_e.swBendAllowanceKFactor)
            {
                type = cba.Type;
                k = cba.KFactor;
            }
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { /* not available: the feature's own values stand */ }
        return new SheetMetalParams
        {
            ThicknessMm = Units.Mm(data.Thickness),
            BendRadiusMm = Units.Mm(data.BendRadius),
            KFactor = k is double v ? Math.Round(v, 6) : null,
            BendAllowance = type switch
            {
                (int)swBendAllowanceTypes_e.swBendAllowanceKFactor => "k_factor",
                (int)swBendAllowanceTypes_e.swBendAllowanceBendTable => "bend_table",
                (int)swBendAllowanceTypes_e.swBendAllowanceDirect => "bend_allowance",
                (int)swBendAllowanceTypes_e.swBendAllowanceDeduction => "bend_deduction",
                (int)swBendAllowanceTypes_e.swBendAllowanceBendCalculationTable => "bend_calculation",
                _ => $"type {type}",
            },
        };
    }

    /// <summary>
    /// S198: the IBody2.Check3 faults of the part's solid bodies. Edge flanges on edges that meet at a corner, in one call,
    /// carry rebuild warning 51 and leave the body 6 faults (VERIFIED live 2026-12-20, SOLIDWORKS 2023: four edges of a
    /// plate), which the volume and the flange's own checks do not see.
    /// </summary>
    private static int SolidFaults(IPartDoc part)
    {
        int n = 0;
        foreach (var b in part.Bodies(swBodyType_e.swSolidBody, visibleOnly: false))
            try { n += b.FaultList().Count; }
            catch (COMException e) when (!ComArgs.IsDisconnect(e)) { /* not checkable */ }
        return n;
    }

    private static string FaultLine(int after, int before) =>
        $"The solid body has {after} geometry fault(s) after this flange ({before} before; model_check lists them). Edges meeting " +
        "at a corner in one call leave them: undo, then one call per edge or per pair of opposite edges, or sheetmetal_miter_flange.";

    /// <summary>S198: what a kept flange's error adds: the new features' rebuild state its message lacks, and the body check.</summary>
    private static string KeptState(IModelDoc2 d, Snapshot before, string message, IPartDoc part, int faultsBefore)
    {
        var lines = new List<string>();
        foreach (var f in BodyKit.NewFeatures(d, before))
        {
            int err = f.GetErrorCode2(out bool warn);
            if (err != 0 && !message.Contains($"'{f.Name}' has rebuild", StringComparison.Ordinal))
                lines.Add($"'{f.Name}' has rebuild {(warn ? "warning" : "error")} {err} ({FeatureVerifier.ErrorName(err)}).");
        }
        if (SolidFaults(part) is var faults && faults > faultsBefore) lines.Add(FaultLine(faults, faultsBefore));
        return lines.Count == 0 ? "" : " " + string.Join(" ", lines);
    }

    private static SheetMetalResult Result(SwContext ctx, IModelDoc2 d, FeatureOutcome o, SheetMetalParams? sheet, string? consumedSketch,
        IReadOnlyList<ResolvedInfo>? resolved, string? method = null, bool experimental = false)
    {
        var fr = FeatureVerifier.Result(ctx, d, o, consumedSketch, null, resolved);
        return new SheetMetalResult
        {
            Doc = fr.Doc,
            Feature = fr.Feature,
            AlsoCreated = fr.AlsoCreated,
            Verified = fr.Verified,
            Model = fr.Model,
            Sheet = sheet,
            Method = method,
            Experimental = experimental ? true : null,
            ConsumedSketch = fr.ConsumedSketch,
            NewFaces = fr.NewFaces is { Count: > 0 } ? fr.NewFaces : null,
            NewFaceCount = fr.NewFaceCount is > 0 ? fr.NewFaceCount : null,
            Dimensions = fr.Dimensions is { Count: > 0 } ? fr.Dimensions : null,
            Resolved = fr.Resolved,
        };
    }
}
