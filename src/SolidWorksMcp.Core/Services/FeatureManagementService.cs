using System.Diagnostics;
using System.Globalization;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Prefs;
using SolidWorksMcp.Core.Verify;

namespace SolidWorksMcp.Core.Services;

// ---------------------------------------------------------------------------------------------------- DTOs

/// <summary>The type-specific definition of a feature (IFeature.GetDefinition), in mm / degrees. Unset fields are omitted.</summary>
public sealed class FeatureDefinition
{
    /// <summary>extrude | revolve | fillet | chamfer | shell | hole | linear_pattern | circular_pattern | helix.</summary>
    public required string Kind { get; init; }
    /// <summary>Revolve: one_direction | mid_plane | two_direction …; fillet: constant_radius …; chamfer: angle_distance …; hole: e.g. hole_blind; helix: its definedBy.</summary>
    public string? Type { get; init; }
    public bool? Cut { get; init; }
    public bool? Thin { get; init; }
    /// <summary>blind | through_all | through_all_both | mid_plane | up_to_next | up_to_vertex | up_to_surface | offset_from_surface | up_to_body …</summary>
    public string? EndCondition { get; init; }
    /// <summary>Extrude depth (mid_plane: the total thickness); hole depth.</summary>
    public double? DepthMm { get; init; }
    public bool? BothDirections { get; init; }
    public string? EndCondition2 { get; init; }
    public double? Depth2Mm { get; init; }
    public bool? Reverse { get; init; }
    public double? DraftDeg { get; init; }
    public bool? DraftOutward { get; init; }
    /// <summary>Revolve angle; chamfer angle; circular pattern angle (the total when equalSpacing, else between instances).</summary>
    public double? AngleDeg { get; init; }
    public double? Angle2Deg { get; init; }
    public double? RadiusMm { get; init; }
    public int? EdgeCount { get; init; }
    public bool? Propagate { get; init; }
    public double? DistanceMm { get; init; }
    public double? Distance2Mm { get; init; }
    public double? ThicknessMm { get; init; }
    public bool? Outward { get; init; }
    public int? FacesRemoved { get; init; }
    public string? Standard { get; init; }
    public string? FastenerType { get; init; }
    /// <summary>Hole Wizard size, e.g. "Ø6.0" or "M6x1.0".</summary>
    public string? Size { get; init; }
    public double? DiameterMm { get; init; }
    public double? DrillAngleDeg { get; init; }
    /// <summary>Pattern: instances in direction 1 (the seed included); hole: number of hole positions.</summary>
    public int? Instances { get; init; }
    public double? SpacingMm { get; init; }
    public bool? EqualSpacing { get; init; }
    public int? Count2 { get; init; }
    public double? Spacing2Mm { get; init; }
    public bool? Reverse2 { get; init; }
    /// <summary>Helix: pitch per turn (spiral: the gap between turns).</summary>
    public double? PitchMm { get; init; }
    /// <summary>Helix: turns (a number, not a length).</summary>
    public double? Revolutions { get; init; }
    public double? HeightMm { get; init; }
    /// <summary>Helix: counter-clockwise about the sketch normal from SOLIDWORKS' zero (top plane +Z, front +X, right −Z).</summary>
    public double? StartAngleDeg { get; init; }
    public bool? Clockwise { get; init; }
    /// <summary>Helix taper: > 0 widens, &lt; 0 narrows.</summary>
    public double? TaperDeg { get; init; }
    /// <summary>Helix: where the curve starts, read from the curve (a sweep profile lies there).</summary>
    public double[]? StartMm { get; init; }
}

public sealed class FeatureInfoResult : ToolResult
{
    public required string Name { get; init; }
    public required string Type { get; init; }
    public int? Error { get; init; }
    public string? ErrorName { get; init; }
    public bool? Warning { get; init; }
    public bool? Suppressed { get; init; }
    public bool? RolledBack { get; init; }
    /// <summary>Features this one depends on (its sketch, the body it modifies, …).</summary>
    public IReadOnlyList<string>? Parents { get; init; }
    /// <summary>Features that depend on this one (deleting it needs deleteChildren).</summary>
    public IReadOnlyList<string>? Children { get; init; }
    /// <summary>Absorbed sub-features (profile sketches, hole sketches).</summary>
    public IReadOnlyList<string>? SubFeatures { get; init; }
    public int? FaceCount { get; init; }
    public IReadOnlyList<DimensionInfo>? Dimensions { get; init; }
    public FeatureDefinition? Definition { get; init; }
    /// <summary>S185: what it holds of another component or file, and whether it still follows it; none: left out.</summary>
    public IReadOnlyList<ExternalReferenceInfo>? ExternalReferences { get; init; }
}

/// <summary>A feature that a delete removed (or, for a dry run, would remove).</summary>
public sealed class RemovedFeature
{
    public required string Name { get; init; }
    public required string Type { get; init; }
    /// <summary>requested | child of X | absorbed by X | goes with X | also removed.</summary>
    public required string Why { get; init; }
}

public sealed class FeatureDeleteResult : ToolResult
{
    public bool? DryRun { get; init; }
    public required IReadOnlyList<RemovedFeature> Removed { get; init; }
    /// <summary>Dry run without deleteChildren: the dependent features that make the real call refuse.</summary>
    public IReadOnlyList<string>? Dependents { get; init; }
    /// <summary>Absorbed sketches that stay in the model (deleteAbsorbed=false).</summary>
    public IReadOnlyList<string>? KeptAbsorbed { get; init; }
    /// <summary>The equations on the dimensions (or the suppression) of the features that go (S54), as they read before.</summary>
    public IReadOnlyList<string>? Equations { get; init; }
    /// <summary>True when those equations were deleted too (deleteEquations; a dry run: would be); else they are kept.</summary>
    public bool? EquationsDeleted { get; init; }
    /// <summary>S215: with deleteEquations, the equations on the features listed as going that are still in the document.</summary>
    public IReadOnlyList<string>? KeptEquations { get; init; }
    /// <summary>
    /// S185: the references of parts that stay, in the open assemblies, into what goes, e.g. "cover-1: Sketch3 (Point1@Sketch2 of
    /// 'plate-1')": they no longer follow it.
    /// </summary>
    public IReadOnlyList<string>? ReferencedBy { get; init; }
    public double? VolumeDeltaMm3 { get; init; }
    public ModelState? Model { get; init; }
}

public sealed class SuppressionChange
{
    public required string Name { get; init; }
    /// <summary>State in the active configuration before the call.</summary>
    public bool Previous { get; init; }
    public bool Suppressed { get; init; }
}

public sealed class FeatureSuppressResult : ToolResult
{
    /// <summary>this | all.</summary>
    public required string Configs { get; init; }
    public required IReadOnlyList<SuppressionChange> Features { get; init; }
    /// <summary>S272: with configs 'all', the other configurations where a feature's state changed ('Features' reads the active one).</summary>
    public IReadOnlyList<string>? ChangedIn { get; init; }
    /// <summary>Other features whose state changed with them (dependents follow a suppressed parent).</summary>
    public IReadOnlyList<string>? AlsoChanged { get; init; }
    public double? VolumeDeltaMm3 { get; init; }
    public ModelState? Model { get; init; }
}

public sealed class FeatureRenameResult : ToolResult
{
    public string? Previous { get; init; }
    public string? Name { get; init; }
    public string? Type { get; init; }
    /// <summary>The feature's dimensions under the new name (D1@NewName).</summary>
    public IReadOnlyList<DimensionInfo>? Dimensions { get; init; }
    /// <summary>S149 (a): one row per entry of 'renames', instead of the four above.</summary>
    public IReadOnlyList<FeatureRenamed>? Renamed { get; init; }
}

public sealed class FeatureRenamed
{
    public required string Previous { get; init; }
    public required string Name { get; init; }
    public required string Type { get; init; }
    public IReadOnlyList<DimensionInfo>? Dimensions { get; init; }
}

/// <summary>S182: a feature moved to another place in the tree, read back from it.</summary>
public sealed class FeatureReorderResult : ToolResult
{
    public required string Feature { get; init; }
    /// <summary>Where it stands now: "after X", or "first".</summary>
    public required string Place { get; init; }
    /// <summary>The feature after it now (none: it is the last).</summary>
    public string? Next { get; init; }
    /// <summary>Where it stood before the call.</summary>
    public required string Previous { get; init; }
    /// <summary>The folder it is in now: SOLIDWORKS puts it in the target's.</summary>
    public string? Folder { get; init; }
    /// <summary>True when it stood there already and nothing was done.</summary>
    public bool? Unchanged { get; init; }
    public double? VolumeDeltaMm3 { get; init; }
    public ModelState? Model { get; init; }
    /// <summary>Every feature with a rebuild error or warning after the move, those from before it included (the warnings tell which).</summary>
    public IReadOnlyList<FeatureError>? FeatureErrors { get; init; }
}

public sealed class FeatureRollbackResult : ToolResult
{
    /// <summary>end | after X | before X.</summary>
    public required string Bar { get; init; }
    /// <summary>Features now rolled back (inactive), in tree order.</summary>
    public IReadOnlyList<string>? RolledBack { get; init; }
    public double? VolumeDeltaMm3 { get; init; }
    public ModelState? Model { get; init; }
    /// <summary>
    /// S312: every active feature with a rebuild error or warning after the move, those from before it included (the warnings
    /// tell which are new); a rolled-back one is left out, as it is in no volume given here.
    /// </summary>
    public IReadOnlyList<FeatureError>? FeatureErrors { get; init; }
}

public sealed class DimensionListResult : ToolResult
{
    public required IReadOnlyList<DimensionInfo> Dimensions { get; init; }
    public int Total { get; init; }
    public bool? Truncated { get; init; }
}

/// <summary>One dimension_set entry.</summary>
[System.ComponentModel.Description("{name:'D1@Boss-Extrude1', value:30}")]
public sealed class DimensionValue
{
    [System.ComponentModel.Description("Dimension name from dimension_list, e.g. D1@Boss-Extrude1 or D2@Sketch1.")]
    public required string Name { get; set; }

    [System.ComponentModel.Description("New value: mm for lengths, degrees for angles, a whole number for counts.")]
    public required double Value { get; set; }
}

public sealed class DimensionChange
{
    public required string Name { get; init; }
    /// <summary>mm | deg | count | scalar (no unit).</summary>
    public required string Unit { get; init; }
    public double Previous { get; init; }
    /// <summary>The value read back after the rebuild.</summary>
    public double Value { get; init; }
}

public sealed class DimensionSetResult : ToolResult
{
    /// <summary>this | all.</summary>
    public required string Configs { get; init; }
    public required IReadOnlyList<DimensionChange> Changes { get; init; }
    /// <summary>
    /// S65 (p): the open sketch the values were set in, solved there with no rebuild (which would close it): no volume
    /// change or model here; sketch_finish rebuilds and gives them.
    /// </summary>
    public string? Sketch { get; init; }
    /// <summary>With <see cref="Sketch"/>: its status after the solve (under | fully | dangling).</summary>
    public string? Constrained { get; init; }
    public double? VolumeDeltaMm3 { get; init; }
    public ModelState? Model { get; init; }
    /// <summary>S179 (b): every feature with a rebuild error or warning, when the rebuild reported problems.</summary>
    public IReadOnlyList<FeatureError>? FeatureErrors { get; init; }
}

/// <summary>A feature with a rebuild error or warning.</summary>
public sealed class FeatureError
{
    /// <summary>
    /// S179 (d), in an assembly: the path of the component whose document holds <see cref="Feature"/> ("Sub-1/Part-2"), or of
    /// the component itself when the fault is read on the component; null for the assembly's own features.
    /// </summary>
    public string? Component { get; init; }
    public required string Feature { get; init; }
    public required string Type { get; init; }
    public int Code { get; init; }
    /// <summary>The swFeatureError_e name, e.g. swFeatureErrorFilletRadiusTooBig.</summary>
    public required string Error { get; init; }
    /// <summary>S179 (c): of a sketch, or an extrude or revolve on one: whether its contour closes, crosses itself or is open.</summary>
    public string? Contour { get; init; }
    public bool? Warning { get; init; }
}

public sealed class RebuildResult : ToolResult
{
    public bool? Forced { get; init; }
    /// <summary>What EditRebuild3 / ForceRebuild3 returned, of both passes when an assembly took a second (S180).</summary>
    public bool Rebuilt { get; init; }
    public required IReadOnlyList<FeatureError> Errors { get; init; }
    /// <summary>S179 (d): the features with a rebuild warning, apart from <see cref="Errors"/>.</summary>
    public IReadOnlyList<FeatureError>? FeatureWarnings { get; init; }
    public double DurationS { get; init; }
    public ModelState? Model { get; init; }
    /// <summary>
    /// S183, an assembly: the components whose placement, or whose part's shape (one with in-context features), the rebuild changed:
    /// at most 20, those worth a warning first; <see cref="ChangesMore"/> counts the rest.
    /// </summary>
    public IReadOnlyList<AsmComponentChange>? Changes { get; init; }
    public int? ChangesMore { get; init; }
    /// <summary>Other open documents the rebuild left unsaved (clean before it) that the server may save: owned, adopted (S148 b).</summary>
    public IReadOnlyList<string>? LeftDirtyOwned { get; init; }
    /// <summary>
    /// Other open documents the rebuild left unsaved that are the user's or read-only: not the server's to save (S148 b). The
    /// first five (S149 c: a forced rebuild listed about 100); <see cref="LeftDirtyForeignCount"/> counts them all.
    /// </summary>
    public IReadOnlyList<string>? LeftDirtyForeign { get; init; }
    public int? LeftDirtyForeignCount { get; init; }
}

public sealed class UndoResult : ToolResult
{
    public int Steps { get; init; }
    /// <summary>Features that disappeared.</summary>
    public IReadOnlyList<string>? Removed { get; init; }
    /// <summary>Features that came back (an undone delete).</summary>
    public IReadOnlyList<string>? Restored { get; init; }
    /// <summary>"old → new" for undone renames.</summary>
    public IReadOnlyList<string>? Renamed { get; init; }
    /// <summary>Features the undo suppressed again (an undone unsuppress) (S114 c).</summary>
    public IReadOnlyList<string>? Suppressed { get; init; }
    /// <summary>Features the undo unsuppressed (an undone suppress, a mate's included) (S114 c).</summary>
    public IReadOnlyList<string>? Unsuppressed { get; init; }
    /// <summary>Dimensions whose value the undo changed (an undone dimension_set) (S114 c).</summary>
    public IReadOnlyList<string>? Dimensions { get; init; }
    public double? VolumeDeltaMm3 { get; init; }
    public ModelState? Model { get; init; }
    /// <summary>The sketch that is open again when the undone step was leaving it.</summary>
    public string? OpenSketch { get; init; }
}

public sealed class UnitsResult : ToolResult
{
    public required string Previous { get; init; }
    public required string Units { get; init; }
    public bool Changed { get; init; }
    public string? Message { get; init; }
}

// ---------------------------------------------------------------------------------------------------- service

/// <summary>
/// Feature management: read a feature's definition, delete / suppress / rename features, move the rollback bar, list and
/// set dimensions, and the document-level rebuild, undo and units tools. Nothing here creates features, so instead of
/// <see cref="FeatureVerifier.Check"/> every change is read back, and a change that doesn't read back is restored.
/// </summary>
public sealed partial class FeatureManagementService(SwSession session)
{
    private const double VolEps = 1e-13; // m³, as FeatureVerifier

    /// <summary>Calls that rebuild the model get at least 120 s (progress heartbeats keep clients waiting).</summary>
    private TimeSpan LongTimeout => session.Options.DefaultTimeout > TimeSpan.FromSeconds(120)
        ? session.Options.DefaultTimeout : TimeSpan.FromSeconds(120);

    // ------------------------------------------------------------------ feature_info

    public async Task<FeatureInfoResult> InfoAsync(string? doc, string feature, CancellationToken ct = default)
    {
        string name = RequireName(feature, "feature");
        return await session.RunAsync("feature_info", ctx =>
        {
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            var f = Find(d, name, "feature", planeAliases: true);
            int err = f.GetErrorCode2(out bool warn);
            var dims = FeatureVerifier.Dimensions(f);
            int faces = Try(() => f.GetFaceCount()) ?? 0;
            return new FeatureInfoResult
            {
                Doc = ctx.Title(d),
                Name = f.Name,
                Type = f.GetTypeName2(),
                Error = err == 0 ? null : err,
                ErrorName = err == 0 ? null : FeatureVerifier.ErrorName(err, f.GetTypeName2()),
                Warning = err != 0 && warn ? true : null,
                Suppressed = IsSuppressed(f) ? true : null,
                RolledBack = IsRolledBack(f) ? true : null,
                Parents = NullIfEmpty(f.ParentFeatures().Select(p => p.Name)),
                Children = NullIfEmpty(f.ChildFeatures().Select(c => c.Name)),
                SubFeatures = NullIfEmpty(Tree.Children(f).Select(c => c.Name)),
                FaceCount = faces > 0 ? faces : null,
                Dimensions = dims.Count == 0 ? null : dims,
                Definition = ReadDefinition(f),
                ExternalReferences = ExternalReferences.Of(f) is { Count: > 0 } refs
                    ? ExternalReferences.Describe(ctx, refs, d.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY) : null,
            };
        }, RunOptions.Read(doc), ct).ConfigureAwait(false);
    }

    /// <summary>The type-specific definition (null for types without a reader). Read-only: no AccessSelections.</summary>
    private static FeatureDefinition? ReadDefinition(IFeature f)
    {
        object? def;
        try { def = f.Definition(); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
        // Cut or boss from the type name ("Cut", "RevCut"): IsBossFeature() reads false for API-made boss extrudes ("ICE").
        bool cut;
        try { cut = (f.GetTypeName2() ?? "").Contains("Cut", StringComparison.OrdinalIgnoreCase); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { cut = false; }
        return def switch
        {
            IExtrudeFeatureData2 x => Extrude(x, cut),
            IRevolveFeatureData2 r => Revolve(r, cut),
            ISimpleFilletFeatureData2 s => Fillet(s),
            IChamferFeatureData2 c => Chamfer(c),
            IShellFeatureData sh => Shell(sh),
            IWizardHoleFeatureData2 h => Hole(h),
            ILinearPatternFeatureData lp => LinearPattern(lp),
            ICircularPatternFeatureData cp => CircularPattern(cp),
            IHelixFeatureData hx => Helix(f, hx),
            _ => null,
        };
    }

    private static FeatureDefinition Extrude(IExtrudeFeatureData2 x, bool cut)
    {
        int end1 = Try(() => x.GetEndCondition(true)) ?? -1;
        bool both = Try(() => x.BothDirections) == true;
        int? end2 = both ? Try(() => x.GetEndCondition(false)) : null;
        bool draft = Try(() => x.GetDraftWhileExtruding(true)) == true;
        return new FeatureDefinition
        {
            Kind = "extrude",
            Cut = cut ? true : null,
            Thin = Try(() => x.IsThinFeature()) == true ? true : null,
            EndCondition = FeatureManagementLogic.EndConditionName(end1),
            DepthMm = FeatureManagementLogic.HasDepth(end1) ? Mm(Try(() => x.GetDepth(true))) : null,
            BothDirections = both ? true : null,
            EndCondition2 = end2 is int e2 ? FeatureManagementLogic.EndConditionName(e2) : null,
            Depth2Mm = end2 is int e && FeatureManagementLogic.HasDepth(e) ? Mm(Try(() => x.GetDepth(false))) : null,
            Reverse = Try(() => x.ReverseDirection) == true ? true : null,
            DraftDeg = draft ? Deg(Try(() => x.GetDraftAngle(true))) : null,
            DraftOutward = draft && Try(() => x.GetDraftOutward(true)) == true ? true : null,
        };
    }

    private static FeatureDefinition Revolve(IRevolveFeatureData2 r, bool cut)
    {
        int type = Try(() => r.Type) ?? -1;
        bool two = type is (int)swRevolveType_e.swRevolveTypeTwoDirection or (int)swRevolveType_e.swRevolveTypeTwoDirection360Degrees;
        return new FeatureDefinition
        {
            Kind = "revolve",
            Type = FeatureManagementLogic.RevolveTypeName(type),
            Cut = cut ? true : null,
            Thin = Try(() => r.IsThinFeature()) == true ? true : null,
            AngleDeg = Deg(Try(() => r.GetRevolutionAngle(true))),
            Angle2Deg = two ? Deg(Try(() => r.GetRevolutionAngle(false))) : null,
            Reverse = Try(() => r.ReverseDirection) == true ? true : null,
        };
    }

    private static FeatureDefinition Fillet(ISimpleFilletFeatureData2 s) => new()
    {
        Kind = "fillet",
        Type = FeatureManagementLogic.FilletTypeName(Try(() => s.Type) ?? -1),
        RadiusMm = PosMm(Try(() => s.DefaultRadius)),
        // Without AccessSelections (a read must not roll the model back); unverified whether the count needs it.
        EdgeCount = Try(() => s.GetEdgeCount()) is int n and > 0 ? n : null,
        Propagate = Try(() => s.PropagateToTangentFaces) == true ? true : null,
    };

    private static FeatureDefinition Chamfer(IChamferFeatureData2 c)
    {
        int type = Try(() => c.Type) ?? -1;
        return new FeatureDefinition
        {
            Kind = "chamfer",
            Type = FeatureManagementLogic.ChamferTypeName(type),
            DistanceMm = PosMm(Try(() => c.GetEdgeChamferDistance(0))),
            Distance2Mm = type == (int)swChamferType_e.swChamferDistanceDistance ? PosMm(Try(() => c.GetEdgeChamferDistance(1))) : null,
            AngleDeg = type == (int)swChamferType_e.swChamferAngleDistance ? Deg(Try(() => c.EdgeChamferAngle)) : null,
            EdgeCount = Try(() => c.GetEdgeCount()) is int n and > 0 ? n : null,
            Propagate = Try(() => c.TangentPropagation) == true ? true : null,
        };
    }

    private static FeatureDefinition Shell(IShellFeatureData s) => new()
    {
        Kind = "shell",
        ThicknessMm = PosMm(Try(() => s.Thickness)),
        Outward = Try(() => s.Direction) is int dir && dir != 0 ? true : null, // unverified: 0 = inward
        FacesRemoved = Try(() => s.FacesRemovedCount),
    };

    private static FeatureDefinition Hole(IWizardHoleFeatureData2 h)
    {
        int end = Try(() => h.EndCondition) ?? -1;
        double? dia = PosMm(Try(() => h.Diameter)) ?? PosMm(Try(() => h.HoleDiameter));
        return new FeatureDefinition
        {
            Kind = "hole",
            Type = FeatureManagementLogic.HoleTypeName(Try(() => h.Type) ?? -1),
            Standard = TryS(() => h.Standard) ?? FeatureManagementLogic.HoleStandardName(Try(() => h.Standard2) ?? -1),
            FastenerType = TryS(() => h.FastenerType),
            Size = TryS(() => h.FastenerSize),
            DiameterMm = dia,
            EndCondition = end < 0 ? null : FeatureManagementLogic.EndConditionName(end),
            DepthMm = end == (int)swEndConditions_e.swEndCondBlind ? PosMm(Try(() => h.Depth)) ?? PosMm(Try(() => h.HoleDepth)) : null,
            DrillAngleDeg = Try(() => h.DrillAngle) is double a && a > 0 ? Deg(a) : null,
            Instances = Try(() => h.GetSketchPointCount()) is int n and > 0 ? n : null,
        };
    }

    private static FeatureDefinition LinearPattern(ILinearPatternFeatureData p)
    {
        bool two = Try(() => p.IsDirection2Specified()) == true;
        return new FeatureDefinition
        {
            Kind = "linear_pattern",
            Instances = Try(() => p.D1TotalInstances),
            SpacingMm = PosMm(Try(() => p.D1Spacing)),
            Reverse = Try(() => p.D1ReverseDirection) == true ? true : null,
            Count2 = two ? Try(() => p.D2TotalInstances) : null,
            Spacing2Mm = two ? PosMm(Try(() => p.D2Spacing)) : null,
            Reverse2 = two && Try(() => p.D2ReverseDirection) == true ? true : null,
        };
    }

    private static FeatureDefinition CircularPattern(ICircularPatternFeatureData p)
    {
        bool two = Try(() => p.Direction2) == true;
        return new FeatureDefinition
        {
            Kind = "circular_pattern",
            Instances = Try(() => p.TotalInstances),
            AngleDeg = Deg(Try(() => p.Spacing)),
            EqualSpacing = Try(() => p.EqualSpacing) == true ? true : null,
            Reverse = Try(() => p.ReverseDirection) == true ? true : null,
            Count2 = two ? Try(() => p.TotalInstances2) : null,
            Angle2Deg = two ? Deg(Try(() => p.Spacing2)) : null,
        };
    }

    /// <summary>A helix or spiral, with its start point read from the curve (where a dimension_set of the start angle put it).</summary>
    private static FeatureDefinition Helix(IFeature f, IHelixFeatureData h)
    {
        int by = Try(() => h.DefinedBy) ?? -1;
        bool tapered = Try(() => h.Taper) == true;
        double? taper = tapered ? Deg(Try(() => h.TaperAngle)) : null;
        return new FeatureDefinition
        {
            Kind = "helix",
            Type = by switch { 0 => "pitch_revolutions", 1 => "height_revolutions", 2 => "height_pitch", 3 => "spiral", _ => null },
            PitchMm = Mm(Try(() => h.Pitch)),
            Revolutions = Try(() => h.Revolution) is double n && double.IsFinite(n) ? Math.Round(n, 6) + 0.0 : null,
            HeightMm = by == 3 ? null : Mm(Try(() => h.Height)),
            StartAngleDeg = Deg(Try(() => h.StartingAngle)),
            Clockwise = Try(() => h.Clockwise) == true ? true : null,
            Reverse = Try(() => h.ReverseDirection) == true ? true : null,
            TaperDeg = taper is double t && Try(() => h.TaperOutward) == false ? -t : taper,
            StartMm = AdvancedFeatureService.HelixStart(f) is Vec3 s ? Units.Mm(s) : null,
        };
    }

    // ------------------------------------------------------------------ feature_delete

    private sealed record Dependent(IFeature Feature, int Id, string Parent);

    /// <summary>A feature a delete is expected to remove, and why (requested | child of X | absorbed by X).</summary>
    private sealed record Planned(IFeature Feature, int Id, string Why);

    public async Task<FeatureDeleteResult> DeleteAsync(string? doc, IReadOnlyList<string> features, bool deleteChildren = false,
        bool deleteAbsorbed = false, bool dryRun = false, bool deleteEquations = false, CancellationToken ct = default)
    {
        var names = FeatureManagementLogic.RequireNames(features, "features");
        // A dry run changes nothing, so it may look at any document (the user's too).
        var options = (dryRun ? RunOptions.Read(doc) : RunOptions.Write(doc)) with { Timeout = LongTimeout };
        return await session.RunAsync("feature_delete", ctx =>
        {
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            RequireNoOpenSketch(ctx, d, "features can't be deleted while it is open");
            var targets = DistinctById(names.Select(n => Find(d, n, "features")));
            foreach (var t in targets) RefuseSystem(d, t, "deleted");
            var plan = DeletePlan(targets, deleteChildren, deleteAbsorbed, out var dependents, out var keepAbsorbed, out bool nested);
            // Checked before anything is removed, and said by the dry run in the same words: a refusal changes nothing (S64 d).
            SwException? refusal = dependents.Count > 0 && !deleteChildren
                ? SwException.InvalidArgument(
                    $"{Quote(targets.Select(t => t.Name))} {(targets.Count == 1 ? "has" : "have")} dependent features: " +
                    $"{Quote(dependents.Select(x => x.Feature.Name), 10)}. Deleting only the requested feature(s) would leave them broken.",
                    "Pass deleteChildren=true to delete them too (dryRun=true lists everything first), or delete or suppress them yourself" +
                    (dependents.Any(x => keepAbsorbed.Any(a => a.Id == x.Id)) ? "; deleteAbsorbed=true deletes the sketches of the features that go." : "."))
                : null;

            if (dryRun)
            {
                if (refusal is not null) ctx.Warn($"The real call would refuse it and change nothing: {refusal.ToAgentText()}");
                var onPlan = EquationsOn(ctx, d, plan.Select(p => p.Feature.Name).ToList(), deleteEquations, true);
                var into = ReferencesInto(ctx, d, plan);
                WarnReferences(ctx, into, dryRun: true);
                return new FeatureDeleteResult
                {
                    Doc = ctx.Title(d),
                    DryRun = true,
                    Removed = plan.Select(p => Row(p.Feature, p.Why)).ToList(),
                    Dependents = !deleteChildren && dependents.Count > 0 ? dependents.Select(x => x.Feature.Name).ToList() : null,
                    KeptAbsorbed = keepAbsorbed.Count > 0 ? keepAbsorbed.Select(x => x.Feature.Name).ToList() : null,
                    Equations = onPlan.Count > 0 ? onPlan.Select(e => e.Text).ToList() : null,
                    EquationsDeleted = deleteEquations && onPlan.Count > 0 ? true : null,
                    ReferencedBy = into.Count > 0 ? into.Select(h => h.Text).ToList() : null,
                };
            }
            if (refusal is not null) throw refusal;

            var reasons = plan.ToDictionary(p => p.Id, p => p.Why);
            var requested = targets.Select(SafeId).ToHashSet();
            var before = Snapshot.Take(d);
            var known = NamesInTree(d);
            bool offTree = false; // a planned feature the tree does not show is looked up in GetFeatures too
            foreach (var p in plan.Concat(keepAbsorbed)) offTree |= known.TryAdd(p.Id, (SafeName(p.Feature), SafeType(p.Feature)));
            var owners = SubFeatureOwners(d);
            var errorsBefore = ErrorMap(d);
            var held = ReferencesInto(ctx, d, plan); // texts only: no object of what goes is kept (S304)
            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false); // the What's Wrong box is modal
            // S304: the dimensions looked up so far (each equation's, at the start of the write) are released before they go.
            StaDispatcher.ReleaseUnused();
            bool ok;
            using var step = new UndoStep(d); // whatever the call deletes, in however many passes, is one undo step
            d.ClearSelection2(true);
            try
            {
                foreach (var t in targets)
                    if (!t.Select2(true, 0))
                        throw new SwException(ErrorCodes.FeatureFailed, $"Could not select '{t.Name}'; nothing was deleted.");
                // nested: every child of a target is planned, so the option removes no more than the plan (S64 d).
                int opt = (deleteChildren || nested ? (int)swDeleteSelectionOptions_e.swDelete_Children : 0) |
                          (deleteAbsorbed ? (int)swDeleteSelectionOptions_e.swDelete_Absorbed : 0);
                ok = d.Extension.DeleteSelection2(opt);
            }
            finally
            {
                d.ClearSelection2(true);
            }
            RebuildIfNeeded(d);

            HashSet<int> Gone()
            {
                var now = NamesInTree(d).Keys.ToHashSet();
                if (offTree) now.UnionWith(Snapshot.Take(d).Features.Keys);
                return known.Keys.Where(id => !now.Contains(id)).ToHashSet();
            }
            var gone = Gone();
            if (gone.Count == 0)
                throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS deleted nothing (DeleteSelection2 returned {ok}).",
                    "feature_info shows the feature's state; system features can't be deleted.");
            if (plan.Any(p => !gone.Contains(p.Id)) && DeleteLeftovers(d, plan.Select(p => p.Id).ToHashSet()))
            {
                RebuildIfNeeded(d);
                gone = Gone();
            }
            // A failed delete changes nothing, as any other failed feature call (S64 d, S215).
            var left = plan.Where(p => p.Why == "requested" && !gone.Contains(p.Id)).Select(p => known[p.Id].Name).ToList();
            if (left.Count > 0)
                throw new SwException(ErrorCodes.VerifyFailed,
                    $"{Quote(left)} still {(left.Count == 1 ? "exists" : "exist")} after the delete. " +
                    PutBack(d, step, () => Gone().Select(id => known[id].Name).ToList(), before.Volume),
                    "SOLIDWORKS may refuse to delete a feature that others reference, or one another feature made; feature_info shows its " +
                    "parents and children. Delete the others without it.");
            var after = Snapshot.Take(d);
            var removed = new List<RemovedFeature>();
            foreach (var id in known.Keys.Where(gone.Contains))
            {
                string why;
                if (reasons.TryGetValue(id, out var r)) why = r;
                else
                {
                    bool absorbed = owners.TryGetValue(id, out var o) && gone.Contains(o.Id);
                    why = absorbed ? $"absorbed by {o.Name}" : "also removed";
                    // A child's absorbed sketches go with the child whatever deleteAbsorbed says: listed with their why, not
                    // warned. A requested feature that was to keep its sketches and lost one is still warned about.
                    // A body's cut list item goes with the body; a feature's own folders (a Mirror Part's bodies, planes and
                    // their end tags: RefPlaneFtrFolder, FtrFolder …) go with the feature.
                    bool folder = known[id].Type.EndsWith("Folder", StringComparison.Ordinal);
                    bool expected = (absorbed && (deleteAbsorbed || folder || !requested.Contains(o.Id))) || known[id].Type == "CutListFolder";
                    if (!expected) ctx.Warn($"SOLIDWORKS also removed '{known[id].Name}' ({why}), which was not planned.");
                }
                removed.Add(new RemovedFeature { Name = known[id].Name, Type = known[id].Type, Why = why });
            }
            foreach (var p in plan)
                if (!gone.Contains(p.Id))
                    ctx.Warn($"'{known[p.Id].Name}' ({p.Why}) was expected to go but is still in the model.");
            // Before the rebuild errors are read: deleting the equations clears the error they leave on 'Equations'.
            var onRemoved = EquationsOn(ctx, d, removed.Select(x => x.Name).ToList(), deleteEquations, false);
            // Of all the dry run listed: those on a feature that stayed too.
            var keptEquations = deleteEquations && d.GetEquationMgr() is IEquationMgr em && em.GetCount() > 0
                ? EquationBindings.OnFeatures(PropertiesService.ReadEquations(em), known.Where(kv => gone.Contains(kv.Key) || reasons.ContainsKey(kv.Key)).Select(kv => kv.Value.Name))
                : [];
            WarnNewErrors(ctx, d, errorsBefore);
            held.RemoveAll(h => !removed.Any(x => x.Name == h.Cause));
            WarnReferences(ctx, held, dryRun: false);
            var entry = ctx.DocEntry;
            if (entry.LastSketch is { } last && removed.Any(x => x.Name == last)) entry.LastSketch = null;
            var kept = keepAbsorbed.Where(a => !gone.Contains(a.Id)).Select(a => known[a.Id].Name).ToList();
            bool part = IsPart(d);
            return new FeatureDeleteResult
            {
                Doc = ctx.Title(d),
                Removed = removed,
                KeptAbsorbed = kept.Count == 0 ? null : kept,
                Equations = onRemoved.Count > 0 ? onRemoved.Select(e => e.Text).ToList() : null,
                EquationsDeleted = deleteEquations && onRemoved.Count > 0 ? !onRemoved.Any(e => keptEquations.Any(k => EquationText.SameLhs(k.Lhs, e.Lhs))) : null,
                KeptEquations = keptEquations.Count > 0 ? keptEquations.Select(e => e.Text).ToList() : null,
                ReferencedBy = held.Count > 0 ? held.Select(h => h.Text).ToList() : null,
                VolumeDeltaMm3 = part ? Units.Mm3(after.Volume - before.Volume) : null,
                Model = part ? after.ToState() : null,
            };
        }, options, ct).ConfigureAwait(false);
    }

    /// <summary>S185: the references of parts that stay, in the open assemblies, into what <paramref name="plan"/> takes out.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static List<ExternalReferences.Hit> ReferencesInto(SwContext ctx, IModelDoc2 d, IReadOnlyList<Planned> plan) =>
        ExternalReferences.Into(ctx, d, plan.Select(p => (SafeName(p.Feature), SafeType(p.Feature) == "Reference")).ToList());

    private static void WarnReferences(SwContext ctx, IReadOnlyList<ExternalReferences.Hit> held, bool dryRun)
    {
        if (held.Count == 0) return;
        ctx.Warn($"{held.Count} feature(s) of parts that stay {(dryRun ? "refer to what would go and would lose it" : "referred to what went and have lost it")}: {string.Join("; ", held.Take(6).Select(h => h.Text))}" +
                 $"{(held.Count > 6 ? $"; and {held.Count - 6} more" : "")}. " +
                 (dryRun ? "Tie them to their own part first to keep them." : "Tie them to their own part, or doc_undo; model_review lists them."));
    }

    /// <summary>
    /// The features by id, as the tree shows them, with the names a message can still give once they are gone. Not
    /// IFeatureManager.GetFeatures: with a flange added it gives another Sheet-Metal feature in place of the tree's (S215).
    /// </summary>
    private static Dictionary<int, (string Name, string Type)> NamesInTree(IModelDoc2 d)
    {
        var map = new Dictionary<int, (string, string)>();
        foreach (var f in Tree.WalkAll(d))
            if (SafeId(f) is int id && id >= 0 && !map.ContainsKey(id)) map[id] = (SafeName(f), SafeType(f));
        return map;
    }

    /// <summary>
    /// S215: deletes the <paramref name="planned"/> features DeleteSelection2 left, the last in the tree first, each only when
    /// nothing that stays uses it. A cut that goes as the child of a deleted boss leaves its sketch, swDelete_Absorbed given
    /// or not, when the sketch is no child of the boss (live on 2023 SP3). True when it deleted any.
    /// </summary>
    private static bool DeleteLeftovers(IModelDoc2 d, IReadOnlySet<int> planned)
    {
        var deleted = new HashSet<int>();
        foreach (var f in DistinctById(Tree.WalkAll(d).ToList()).Where(f => planned.Contains(SafeId(f))).Reverse().ToList())
        {
            int id = SafeId(f);
            if (id < 0 || f.ChildFeatures().Any(c => !deleted.Contains(SafeId(c)))) continue;
            d.ClearSelection2(true);
            if (f.Select2(false, 0) && d.Extension.DeleteSelection2(0)) deleted.Add(id);
        }
        d.ClearSelection2(true);
        return deleted.Count > 0;
    }

    /// <summary>Undoes a delete that failed its check, and says whether the model is as it was, or what is still gone.</summary>
    private static string PutBack(IModelDoc2 d, UndoStep step, Func<List<string>> gone, double volume)
    {
        if (step.End()) d.EditUndo2(1);
        RebuildIfNeeded(d);
        var missing = gone();
        if (missing.Count > 0) return $"The undo did not bring back all that went with it; gone: {Quote(missing, 10)}.";
        return Math.Abs(Snapshot.Take(d).Volume - volume) > VolEps
            ? "What it had removed was put back, but the volume is not what it was: check it with model_info."
            : "What it had removed was put back; nothing is deleted.";
    }

    /// <summary>
    /// Records all that follows as one SOLIDWORKS undo step until <see cref="End"/>. With nothing changed no step is left (live
    /// on 2023 SP3: FinishRecordingUndoObject2 then returns false, and an undo takes back the step before).
    /// </summary>
    private sealed class UndoStep : IDisposable
    {
        private readonly IModelDoc2 _d;
        private bool _open = true;

        public UndoStep(IModelDoc2 d)
        {
            _d = d;
            d.Extension.StartRecordingUndoObject();
        }

        /// <summary>Ends the recording; true when it left an undo step.</summary>
        public bool End()
        {
            if (!_open) return false;
            _open = false;
            return _d.Extension.FinishRecordingUndoObject2("Delete", false);
        }

        public void Dispose()
        {
            try { End(); }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* the delete itself is done and checked */ }
        }
    }

    /// <summary>
    /// The equations on the dimensions (or the suppression) of <paramref name="features"/>, the features a delete removes
    /// (S54). Deleted when <paramref name="delete"/> and not <paramref name="dryRun"/>; kept ones are warned about, as are
    /// other equations that use those dimensions on their right-hand side (they stay: they drive dimensions that stay).
    /// </summary>
    private static List<EquationRow> EquationsOn(SwContext ctx, IModelDoc2 d, IReadOnlyList<string> features, bool delete, bool dryRun)
    {
        if (d.GetEquationMgr() is not IEquationMgr em || em.GetCount() <= 0) return [];
        var all = PropertiesService.ReadEquations(em);
        var on = EquationBindings.OnFeatures(all, features);
        var users = EquationBindings.UsersOf(all, features, on);
        if (users.Count > 0)
            ctx.Warn($"{users.Count} other equation(s) use dimensions of the features that {(dryRun ? "would go" : "went")} and " +
                     $"{(dryRun ? "would" : "will")} not evaluate: {string.Join("; ", users.Take(6).Select(e => e.Text))}.");
        if (on.Count == 0) return on;
        if (delete && !dryRun)
        {
            var left = PropertiesService.RemoveEquations(d, em, on, out _);
            if (left.Count > 0)
                ctx.Warn($"Could not delete {left.Count} of the {on.Count} equations on the deleted features: " +
                         $"{string.Join("; ", left.Take(6).Select(e => e.Text))}. equation_list shows them; equation_delete takes a list.");
        }
        else if (!delete)
            ctx.Warn($"{on.Count} equation(s) drive dimensions of the features that {(dryRun ? "would go" : "went")}, and " +
                     $"{(dryRun ? "would stay" : "stay")}: {string.Join("; ", on.Take(6).Select(e => e.Text))}{(on.Count > 6 ? $"; and {on.Count - 6} more" : "")}. " +
                     "They bind by name: a feature given that name later takes them over. deleteEquations:true removes them.");
        return on;
    }

    /// <summary>
    /// What deleting <paramref name="targets"/> removes: the targets; every feature that depends on them, transitively
    /// (only with deleteChildren, else <paramref name="dependents"/> makes the call refuse); and the absorbed sub-features
    /// (profile sketches) of the targets (only with deleteAbsorbed, else they are returned in <paramref name="kept"/>). A
    /// deleted child's absorbed sketches go with it whatever deleteAbsorbed says (VERIFIED, S31), so they are planned.
    /// </summary>
    /// <remarks>
    /// <paramref name="nested"/>: a target is the parent of another feature the plan removes (a plane, the boss sketched on
    /// it and the boss's mirror). Without swDelete_Children SOLIDWORKS then deleted the parent alone and left the rest,
    /// a failure that had changed the model (S64 d, live on 2023 SP3), so the delete passes that option. A kept absorbed
    /// sketch that is the child of another target (its plane) is a dependent: it can't stay once its parent goes.
    /// </remarks>
    private static List<Planned> DeletePlan(IReadOnlyList<IFeature> targets, bool deleteChildren, bool deleteAbsorbed,
        out List<Dependent> dependents, out List<Planned> kept, out bool nested)
    {
        var plan = targets.Select(t => new Planned(t, SafeId(t), "requested")).ToList();
        var ids = plan.Select(p => p.Id).ToHashSet();
        var absorbed = new List<Planned>();
        void AbsorbedOf(IFeature owner, List<Planned> into)
        {
            foreach (var c in Tree.Children(owner))
                if (SafeId(c) is int id && id >= 0 && ids.Add(id)) into.Add(new Planned(c, id, $"absorbed by {owner.Name}"));
        }
        foreach (var t in targets) AbsorbedOf(t, absorbed);
        var planned = plan.Select(p => p.Id).Concat(deleteAbsorbed ? absorbed.Select(a => a.Id) : []).ToHashSet();
        // Absorbed sketches that go are walked too: a second feature made from a consumed sketch is its child.
        dependents = Dependents(targets, deleteAbsorbed ? absorbed.Select(a => a.Feature).ToList() : [], planned, out nested);
        if (deleteChildren)
        {
            var depIds = dependents.Select(x => x.Id).ToHashSet();
            absorbed.RemoveAll(a => depIds.Contains(a.Id)); // a kept sketch whose parent goes goes as its child
            foreach (var x in dependents)
            {
                ids.Add(x.Id);
                plan.Add(new Planned(x.Feature, x.Id, $"child of {x.Parent}"));
            }
            // A deleted child's own sketches go with it, deleteAbsorbed or not.
            var childSketches = new List<Planned>();
            foreach (var x in dependents) AbsorbedOf(x.Feature, childSketches);
            plan.AddRange(childSketches);
        }
        // S328: a feature's own folders (an inserted or mirrored part's bodies, planes and sketches) go with it, so none is kept.
        var folders = absorbed.Where(a => SafeType(a.Feature).EndsWith("Folder", StringComparison.Ordinal)).ToList();
        plan.AddRange(deleteAbsorbed ? absorbed : folders);
        // S215: a base flange takes the Sheet-Metal feature with it when nothing else is made on that one.
        var going = plan.Select(p => p.Id).ToHashSet();
        foreach (var flange in plan.Where(p => SafeType(p.Feature) == "SMBaseFlange").ToList())
            foreach (var sheet in ComArgs.Objects<IFeature>((object?)flange.Feature.GetParents()).Where(f => SafeType(f) == "SheetMetal"))
                if (SafeId(sheet) is int id && id >= 0 && !going.Contains(id) && sheet.ChildFeatures().All(c => going.Contains(SafeId(c))))
                {
                    going.Add(id);
                    plan.Add(new Planned(sheet, id, $"goes with {flange.Feature.Name}"));
                }
        kept = deleteAbsorbed ? [] : absorbed.Except(folders).ToList();
        return plan;
    }

    /// <summary>
    /// Every feature that depends on <paramref name="roots"/> (and on <paramref name="alsoRoots"/>, the absorbed sketches
    /// that go), transitively (IFeature.GetChildren), with its parent, leaving out the <paramref name="planned"/> ones and
    /// each root's own sub-features. <paramref name="nested"/>: a root has a planned feature among its children.
    /// </summary>
    private static List<Dependent> Dependents(IReadOnlyList<IFeature> roots, IReadOnlyList<IFeature> alsoRoots,
        IReadOnlySet<int> planned, out bool nested)
    {
        nested = false;
        var seen = new HashSet<int>(planned);
        var rootIds = roots.Select(SafeId).ToHashSet();
        var queue = new Queue<IFeature>(roots.Concat(alsoRoots));
        var list = new List<Dependent>();
        while (queue.Count > 0 && list.Count < 5000)
        {
            var f = queue.Dequeue();
            string parent = f.Name;
            var own = Tree.Children(f).Select(SafeId).ToHashSet();
            bool root = rootIds.Contains(SafeId(f));
            foreach (var c in f.ChildFeatures())
            {
                int id = SafeId(c);
                if (id < 0 || own.Contains(id)) continue;
                if (planned.Contains(id)) { if (root) nested = true; continue; }
                if (!seen.Add(id)) continue;
                list.Add(new Dependent(c, id, parent));
                queue.Enqueue(c);
            }
        }
        return list;
    }

    /// <summary>Sub-feature id → its owner (id, name), from the tree before a change.</summary>
    private static Dictionary<int, (int Id, string Name)> SubFeatureOwners(IModelDoc2 d)
    {
        var map = new Dictionary<int, (int, string)>();
        foreach (var f in Tree.WalkAll(d))
        {
            int owner = SafeId(f);
            if (owner < 0) continue;
            foreach (var c in Tree.Children(f))
                if (SafeId(c) is int id && id >= 0) map.TryAdd(id, (owner, f.Name));
        }
        return map;
    }

    private static RemovedFeature Row(IFeature f, string why) => new() { Name = f.Name, Type = f.GetTypeName2(), Why = why };

    // ------------------------------------------------------------------ feature_suppress_set

    public async Task<FeatureSuppressResult> SuppressAsync(string? doc, IReadOnlyList<string> features, bool suppressed,
        string? configs = "this", CancellationToken ct = default)
    {
        var names = FeatureManagementLogic.RequireNames(features, "features");
        int cfg = FeatureManagementLogic.ParseConfigs(configs);
        return await session.RunAsync("feature_suppress_set", ctx =>
        {
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            RequireNoOpenSketch(ctx, d, "changing suppression rebuilds the model, which would close it");
            var targets = DistinctById(names.Select(n => Find(d, n, "features")));
            foreach (var t in targets) RefuseSystem(d, t, suppressed ? "suppressed" : "unsuppressed");
            var order = TreeOrder(d);
            var stateBefore = SuppressionMap(d);
            var before = Snapshot.Take(d);
            var errorsBefore = ErrorMap(d);
            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);

            // Children before parents when suppressing; parents before children when unsuppressing.
            int Pos(IFeature f) => order.TryGetValue(SafeId(f), out int i) ? i : int.MaxValue;
            var ordered = suppressed ? targets.OrderByDescending(Pos).ToList() : targets.OrderBy(Pos).ToList();
            int action = suppressed ? (int)swFeatureSuppressionAction_e.swSuppressFeature : (int)swFeatureSuppressionAction_e.swUnSuppressFeature;
            var previous = targets.ToDictionary(SafeId, t => stateBefore.TryGetValue(SafeId(t), out var s) ? s.Suppressed : IsSuppressed(t));
            var configsBefore = cfg == 2 ? ConfigStates(d, targets) : null; // S272: each configuration's state, to name what changed
            var changed = new List<IFeature>();
            foreach (var t in ordered)
            {
                if (cfg == 1 && previous[SafeId(t)] == suppressed) continue; // already so in the active configuration
                if (t.SetSuppression2(action, cfg, ComArgs.Empty)) changed.Add(t);
            }
            RebuildIfNeeded(d);

            var wrong = targets.Where(t => !InState(t, cfg, suppressed)).ToList();
            if (wrong.Count > 0)
            {
                foreach (var t in Enumerable.Reverse(changed))
                {
                    int back = previous[SafeId(t)] ? (int)swFeatureSuppressionAction_e.swSuppressFeature : (int)swFeatureSuppressionAction_e.swUnSuppressFeature;
                    try { t.SetSuppression2(back, cfg, ComArgs.Empty); }
                    catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* reported below */ }
                }
                try { RebuildIfNeeded(d); }
                catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* the error below still holds */ }
                var blockers = suppressed ? [] : wrong.SelectMany(t => t.ParentFeatures()).Where(IsSuppressed).Select(p => p.Name).Distinct().ToList();
                throw new SwException(ErrorCodes.VerifyFailed,
                    $"{Quote(wrong.Select(t => t.Name))} did not become {(suppressed ? "suppressed" : "unsuppressed")}" +
                    (blockers.Count > 0 ? $" (suppressed parents: {Quote(blockers)})" : "") +
                    $". {(changed.Count == 0 ? "Nothing was changed." : "The other features were set back.")}",
                    blockers.Count > 0 ? "Unsuppress the parents in the same call (they are processed first)." : "feature_info shows the feature's parents and state.");
            }

            var after = Snapshot.Take(d);
            var targetIds = targets.Select(SafeId).ToHashSet();
            var also = SuppressionMap(d)
                .Where(kv => !targetIds.Contains(kv.Key) && stateBefore.TryGetValue(kv.Key, out var b) && b.Suppressed != kv.Value.Suppressed)
                .Select(kv => kv.Value.Name).ToList();
            WarnNewErrors(ctx, d, errorsBefore);
            var changedIn = ConfigsChanged(d, configsBefore, targets);
            if (changedIn.Count > 0)
                ctx.Warn($"Also {(suppressed ? "suppressed" : "unsuppressed")} in {Quote(changedIn)} (configs 'all'); " +
                         "'previous' is the active configuration's state only.");
            bool part = IsPart(d);
            return new FeatureSuppressResult
            {
                Doc = ctx.Title(d),
                Configs = FeatureManagementLogic.ConfigsName(cfg),
                ChangedIn = changedIn.Count == 0 ? null : changedIn,
                Features = targets.Select(t => new SuppressionChange { Name = t.Name, Previous = previous[SafeId(t)], Suppressed = IsSuppressed(t) }).ToList(),
                AlsoChanged = also.Count == 0 ? null : also,
                VolumeDeltaMm3 = part ? Units.Mm3(after.Volume - before.Volume) : null,
                Model = part ? after.ToState() : null,
            };
        }, RunOptions.Write(doc) with { Timeout = LongTimeout }, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// S272: the suppression of each target in each configuration (IsSuppressed2 with one name at a time: asked for several
    /// it answers in the document's order), or null for one configuration or when a state cannot be read.
    /// </summary>
    private static Dictionary<string, bool[]>? ConfigStates(IModelDoc2 d, List<IFeature> targets)
    {
        var names = d.ConfigNames();
        if (names.Length < 2) return null;
        var map = new Dictionary<string, bool[]>();
        try
        {
            foreach (string n in names)
            {
                var states = new bool[targets.Count];
                for (int i = 0; i < targets.Count; i++)
                {
                    if (SwExt.Bools((object?)targets[i].IsSuppressed2((int)swInConfigurationOpts_e.swSpecifyConfiguration, new[] { n })) is not [bool s])
                        return null;
                    states[i] = s;
                }
                map[n] = states;
            }
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
        return map;
    }

    /// <summary>S272: the configurations besides the active one where a target's state now differs from <paramref name="before"/>.</summary>
    private static List<string> ConfigsChanged(IModelDoc2 d, Dictionary<string, bool[]>? before, List<IFeature> targets)
    {
        if (before is null) return [];
        var after = ConfigStates(d, targets);
        if (after is null) return [];
        string current = d.ConfigurationManager?.ActiveConfiguration?.Name ?? "";
        return before.Keys.Where(n => n != current && after.TryGetValue(n, out var a) && !a.SequenceEqual(before[n])).ToList();
    }

    /// <summary>True when <paramref name="f"/> has the wanted state in the active configuration, or in every one (cfg 2).</summary>
    private static bool InState(IFeature f, int cfg, bool suppressed)
    {
        if (IsSuppressed(f) != suppressed) return false;
        if (cfg != 2) return true;
        bool[] all;
        try { all = f.SuppressionStates(cfg); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return true; } // the active configuration was checked
        return all.All(s => s == suppressed);
    }

    // ------------------------------------------------------------------ feature_rename

    public async Task<FeatureRenameResult> RenameAsync(string? doc, string feature, string newName, CancellationToken ct = default)
    {
        string name = RequireName(feature, "feature");
        string target = FeatureManagementLogic.ValidateNewName(newName);
        return await session.RunAsync("feature_rename", ctx =>
        {
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            var row = Rename(ctx, d, [(Find(d, name, "feature"), target)])[0];
            return new FeatureRenameResult { Doc = ctx.Title(d), Previous = row.Previous, Name = row.Name, Type = row.Type, Dimensions = row.Dimensions };
        }, RunOptions.Write(doc), ct).ConfigureAwait(false);
    }

    /// <summary>S149 (a): several renames, all or none; features of the list may take each other's names.</summary>
    public async Task<FeatureRenameResult> RenameManyAsync(string? doc, IReadOnlyList<FeatureRenameInput> renames, CancellationToken ct = default)
    {
        if (renames is null || renames.Count == 0) throw SwException.InvalidArgument("'renames' must contain at least one {name, to}.");
        if (renames.Count > 100) throw SwException.InvalidArgument($"'renames' has {renames.Count} entries (at most 100 per call).");
        var wanted = renames.Select((r, i) => (
            Name: RequireName(r?.Name, $"renames[{i}].name"),
            To: FeatureManagementLogic.ValidateNewName(r?.To, $"renames[{i}].to"))).ToList();
        return await session.RunAsync("feature_rename", ctx =>
        {
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            var found = wanted.Select((w, i) => (Find(d, w.Name, $"renames[{i}].name"), w.To)).ToList();
            return new FeatureRenameResult { Doc = ctx.Title(d), Renamed = Rename(ctx, d, found) };
        }, RunOptions.Write(doc), ct).ConfigureAwait(false);
    }

    /// <summary>Checks every rename before the first, then renames and reads the names back; one that is not kept undoes them all.</summary>
    private static List<FeatureRenamed> Rename(SwContext ctx, IModelDoc2 d, List<(IFeature Feature, string To)> renames)
    {
        var list = renames.Select(r => (r.Feature, Previous: r.Feature.Name, r.To)).ToList();
        var ignoreCase = StringComparer.OrdinalIgnoreCase;
        var sources = new HashSet<string>(ignoreCase);
        var targets = new HashSet<string>(ignoreCase);
        foreach (var r in list)
        {
            if (!sources.Add(r.Previous)) throw SwException.InvalidArgument($"'renames' lists the feature '{r.Previous}' twice.", "Nothing was renamed.");
            if (!targets.Add(r.To)) throw SwException.InvalidArgument($"'renames' gives the name '{r.To}' to two features.", "Nothing was renamed.");
        }
        var changed = list.Where(r => !string.Equals(r.Previous, r.To, StringComparison.Ordinal)).ToList();
        bool exchange = false; // a new name another feature of the list still has: all go through a temporary one
        foreach (var r in changed)
        {
            var holder = EntityResolver.FeatureByName(d, r.To);
            if (holder is null || ignoreCase.Equals(holder.Name, r.Previous)) continue;
            if (!sources.Contains(holder.Name))
                throw SwException.InvalidArgument($"A feature named '{holder.Name}' already exists.",
                    "Choose another name (feature names are unique, ignoring case). Nothing was renamed.");
            exchange = true;
        }

        void Aside()
        {
            string tag = Guid.NewGuid().ToString("N")[..8];
            for (int i = 0; i < changed.Count; i++) changed[i].Feature.Name = $"rename-{tag}-{i}";
        }
        if (exchange) Aside();
        foreach (var r in changed)
        {
            r.Feature.Name = r.To;
            string now = r.Feature.Name;
            if (string.Equals(now, r.To, StringComparison.Ordinal)) continue;
            if (changed.Count > 1) Aside(); // the old names are free again before any goes back
            foreach (var back in changed)
                if (!string.Equals(back.Feature.Name, back.Previous, StringComparison.Ordinal)) back.Feature.Name = back.Previous;
            throw new SwException(ErrorCodes.VerifyFailed,
                $"SOLIDWORKS kept the name '{now}' instead of '{r.To}' (for '{r.Previous}'); no name is changed.",
                "The name may be invalid or reserved; try another one.");
        }

        if (changed.Count > 0)
        {
            var map = changed.ToDictionary(r => r.Previous, r => r.To, StringComparer.Ordinal);
            var entry = ctx.DocEntry;
            if (entry.LastSketch is { } last && map.TryGetValue(last, out var newLast)) entry.LastSketch = newLast;
            if (entry.ServerSketch is { } server && map.TryGetValue(server, out var newServer)) entry.ServerSketch = newServer;
            ctx.NoUndoStep(); // S79 (b): a rename is no SOLIDWORKS undo step
        }
        return list.Select(r =>
        {
            var dims = FeatureVerifier.Dimensions(r.Feature);
            return new FeatureRenamed
            {
                Previous = r.Previous,
                Name = r.Feature.Name,
                Type = r.Feature.GetTypeName2(),
                Dimensions = dims.Count == 0 ? null : dims,
            };
        }).ToList();
    }

    // ------------------------------------------------------------------ feature_reorder

    /// <summary>
    /// S182: moves a feature, with the sketches it absorbs, just before or after another one. ReorderFeature's answer is not
    /// taken: it is false for a move that was made and broke a feature, and it can be true with the feature elsewhere (both
    /// live, 2023 SP3), so the tree is read back. A move to the wrong place or one that breaks a feature is moved back.
    /// </summary>
    public async Task<FeatureReorderResult> ReorderAsync(string? doc, string feature, string? before = null, string? after = null,
        CancellationToken ct = default)
    {
        string name = RequireName(feature, "feature");
        bool ahead = !string.IsNullOrWhiteSpace(before);
        if (ahead != string.IsNullOrWhiteSpace(after)) throw SwException.InvalidArgument("Pass either 'before' or 'after', the name of one feature.");
        string arg = ahead ? "before" : "after";
        return await session.RunAsync("feature_reorder", ctx =>
        {
            var d = (IModelDoc2)ctx.Part();
            RequireNoOpenSketch(ctx, d, "moving a feature rebuilds the model, which would close it");
            var f = Find(d, name, "feature");
            var target = Find(d, (ahead ? before! : after!).Trim(), arg);
            var owners = SubFeatureOwners(d);
            var rows = TreeRows(d, owners);
            var order = FeatureOrder.Features(rows);
            RequireInHistory(d, f, owners, order);
            RequireInHistory(d, target, owners, order);
            string moved = f.Name, at = target.Name;
            if (moved == at) throw SwException.InvalidArgument($"'{moved}' can't go {arg} itself.");
            if (BelowBar(d) is { Count: > 0 } below)
                throw new SwException(ErrorCodes.NotSupported,
                    $"The rollback bar is not at the end: {Quote(below)} {(below.Count == 1 ? "is" : "are")} not built, so what a move does to them can't be checked.",
                    "Call feature_rollback {to:'end'} first.");

            var expected = FeatureOrder.Moved(order, moved, at, ahead);
            string previous = FeatureOrder.Place(order, moved);
            var snapBefore = Snapshot.Take(d);
            if (expected.SequenceEqual(order))
            {
                ctx.NoUndoStep(change: false);
                return Reordered(ctx, d, rows, moved, previous, snapBefore, snapBefore, null, unchanged: true);
            }

            var errorsBefore = ErrorMap(d);
            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false); // the What's Wrong box is modal
            bool said = d.Extension.ReorderFeature(moved, at, (int)(ahead ? swMoveLocation_e.swMoveBefore : swMoveLocation_e.swMoveAfter));
            RebuildIfNeeded(d);

            var now = TreeRows(d, SubFeatureOwners(d));
            var nowOrder = FeatureOrder.Features(now);
            if (!nowOrder.SequenceEqual(expected))
            {
                if (now.SequenceEqual(rows)) throw ReorderRefusal(f, moved, arg, at, order, expected, owners);
                string stood = FeatureOrder.Place(nowOrder, moved);
                string put = MoveBack(d, moved, rows, errorsBefore);
                throw new SwException(ErrorCodes.VerifyFailed,
                    $"SOLIDWORKS put '{moved}' {stood} instead of {arg} '{at}' (ReorderFeature returned {said}). {put}",
                    "Name the feature on the other side of that place instead (before one, after the other); feature_list shows the order.");
            }
            var broken = WithContours(d, NewErrors(errorsBefore, ErrorMap(d))).Where(e => e.Warning != true).ToList();
            if (broken.Count > 0)
            {
                string errs = string.Join("; ", broken.Take(6).Select(e => $"{e.Feature}: {e.Error}{(e.Contour is null ? "" : $" ({e.Contour})")}"));
                string put = MoveBack(d, moved, rows, errorsBefore);
                throw new SwException(ErrorCodes.RebuildError, $"With '{moved}' {arg} '{at}', features break: {errs}. {put}",
                    "A feature it passed uses an edge or face that the move takes away or changes; feature_info shows what each one uses.");
            }
            ctx.NoUndoStep(); // live: EditUndo2 after a move takes back the step before it
            if (!said) ctx.Warn("ReorderFeature returned false, but the feature is where it was asked and no feature has a new error.");
            var faults = WarnActiveFaults(ctx, d, errorsBefore);
            if (d.ConfigNames().Length > 1)
                ctx.Warn("The order is the same in every configuration; the volume and the errors were read in the active one only.");
            return Reordered(ctx, d, now, moved, previous, snapBefore, Snapshot.Take(d), faults.Count > 0 ? faults : null, unchanged: false);
        }, RunOptions.Write(doc) with { Timeout = LongTimeout }, ct).ConfigureAwait(false);
    }

    private static FeatureReorderResult Reordered(SwContext ctx, IModelDoc2 d, List<FeatureOrder.Row> rows, string moved, string previous,
        Snapshot before, Snapshot after, IReadOnlyList<FeatureError>? errors, bool unchanged)
    {
        var order = FeatureOrder.Features(rows);
        return new FeatureReorderResult
        {
            Doc = ctx.Title(d),
            Feature = moved,
            Place = FeatureOrder.Place(order, moved),
            Next = order.ElementAtOrDefault(order.IndexOf(moved) + 1),
            Previous = previous,
            Folder = FeatureOrder.FolderOf(rows, moved),
            Unchanged = unchanged ? true : null,
            VolumeDeltaMm3 = Units.Mm3(after.Volume - before.Volume),
            Model = after.ToState(),
            FeatureErrors = errors,
        };
    }

    /// <summary>The model history without what features absorb, the folders among it with their end marks.</summary>
    private static List<FeatureOrder.Row> TreeRows(IModelDoc2 d, Dictionary<int, (int Id, string Name)> owners) =>
        Tree.Walk(d).SkipWhile(f => f.GetTypeName2() != "OriginProfileFeature").Skip(1)
            .Select(f => (Feature: f, Type: f.GetTypeName2()))
            .Where(x => x.Type == "FtrFolder" || (!Tree.SystemTypes.Contains(x.Type) && !owners.ContainsKey(SafeId(x.Feature))))
            .Select(x => new FeatureOrder.Row(x.Feature.Name, x.Type == "FtrFolder")).ToList();

    private static void RequireInHistory(IModelDoc2 d, IFeature f, Dictionary<int, (int Id, string Name)> owners, List<string> order)
    {
        if (f.GetTypeName2() == "FtrFolder")
            throw SwException.InvalidArgument($"'{f.Name}' is a folder, not a feature.", "Name a feature in it: one moved next to it goes into the folder.");
        RefuseSystem(d, f, "moved, nor another feature next to it");
        if (owners.TryGetValue(SafeId(f), out var owner))
            throw SwException.InvalidArgument($"'{f.Name}' is part of '{owner.Name}' and moves with it.", $"Pass '{owner.Name}'.");
        if (!order.Contains(f.Name))
            throw SwException.InvalidArgument($"'{f.Name}' is not part of the model history.", "feature_list shows the order.");
    }

    /// <summary>Why SOLIDWORKS left the tree as it was: the features the move would pass that the feature uses, or that use it.</summary>
    private static SwException ReorderRefusal(IFeature f, string moved, string arg, string at, List<string> order, List<string> expected,
        Dictionary<int, (int Id, string Name)> owners)
    {
        var (passed, up) = FeatureOrder.Passed(order, expected, moved);
        // A feature's own sketch holds references of its own: its parents count, and its name says where to look.
        List<(IFeature Feature, string? Via)> own = [(f, null), .. Tree.Children(f).Select(c => (c, (string?)c.Name))];
        var links = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var (g, via) in own)
            foreach (var other in up ? g.ParentFeatures() : g.ChildFeatures())
            {
                bool part = owners.TryGetValue(SafeId(other), out var owner);
                string holder = part ? owner.Name : other.Name;
                if (passed.Contains(holder)) links[holder] = (up ? via : part ? other.Name : null) ?? links.GetValueOrDefault(holder);
            }
        string why = string.Join("; ", passed.Where(links.ContainsKey).Take(6).Select(p =>
            (up ? $"'{moved}' depends on '{p}'" : $"'{p}' depends on '{moved}'") + (links[p] is { } via ? $" (through '{via}')" : "")));
        return new SwException(ErrorCodes.FeatureFailed,
            $"SOLIDWORKS refused to move '{moved}' {arg} '{at}': " +
            (why.Length > 0 ? $"{why}." : "it gives no reason, and no feature in between reads as a parent or child of it.") + " Nothing was changed.",
            why.Length == 0 ? "feature_info shows what each feature uses. Or make it again at that place: feature_rollback, then the feature."
            : up ? $"A feature can't stand before one it uses. Make it again on geometry from before that one: feature_rollback {{to:'{at}'{(arg == "before" ? ", before:true" : "")}}}, " +
                   "sketch on a face or plane there, then feature_rollback {to:'end'}."
            : "A feature can't stand after one that uses it: move that one first, or name a place before it.");
    }

    /// <summary>
    /// Puts <paramref name="moved"/> back where <paramref name="rows"/> had it, folder included, by the neighbours it had: a
    /// move leaves no undo step. Checked by the tree and the rebuild errors; returns what to tell.
    /// </summary>
    private static string MoveBack(IModelDoc2 d, string moved, List<FeatureOrder.Row> rows, Dictionary<int, ErrorState> errorsBefore)
    {
        var order = FeatureOrder.Features(rows);
        int i = order.IndexOf(moved);
        var ways = new List<(string Target, swMoveLocation_e Where)>();
        if (i > 0) ways.Add((order[i - 1], swMoveLocation_e.swMoveAfter));
        if (i < order.Count - 1) ways.Add((order[i + 1], swMoveLocation_e.swMoveBefore));
        else ways.Add(("", swMoveLocation_e.swMoveToEnd));
        if (FeatureOrder.FolderOf(rows, moved) is { } folder) ways.Add((folder, swMoveLocation_e.swMoveToFolder));
        List<FeatureOrder.Row> now = [];
        foreach (var (target, where) in ways)
        {
            d.Extension.ReorderFeature(moved, target, (int)where);
            RebuildIfNeeded(d);
            now = TreeRows(d, SubFeatureOwners(d));
            if (!now.SequenceEqual(rows)) continue;
            var left = NewErrors(errorsBefore, ErrorMap(d));
            return left.Count == 0 ? $"'{moved}' was moved back; the tree is as it was."
                : $"'{moved}' was moved back, but {Quote(left.Select(e => e.Feature))} still {(left.Count == 1 ? "has" : "have")} a rebuild error.";
        }
        return $"'{moved}' could not be moved back: it stands {FeatureOrder.Place(FeatureOrder.Features(now), moved)}, and was {FeatureOrder.Place(order, moved)}.";
    }

    // ------------------------------------------------------------------ feature_rollback

    public async Task<FeatureRollbackResult> RollbackAsync(string? doc, string to, bool before = false, CancellationToken ct = default)
    {
        string target = RequireName(to, "to");
        bool toEnd = target.Equals("end", StringComparison.OrdinalIgnoreCase);
        if (toEnd && before) throw SwException.InvalidArgument("'before' needs a feature in 'to', not 'end'.");
        return await session.RunAsync("feature_rollback", ctx =>
        {
            var d = (IModelDoc2)ctx.Part();
            RequireNoOpenSketch(ctx, d, "moving the rollback bar would close it");
            IFeature? f = toEnd ? null : Find(d, target, "to");
            bool origin = f is not null && f.GetTypeName2() == "OriginProfileFeature";
            if (f is not null && !origin) RefuseSystem(d, f, "a rollback position");
            if (origin && before) throw SwException.InvalidArgument("The rollback bar can't go before the origin.", "Use after the origin to roll back every feature.");
            var history = History(d);
            int first = toEnd ? history.Count : origin ? 0 : FirstRolledBack(history, f!, before);
            var snapBefore = Snapshot.Take(d);
            var errorsBefore = ErrorMap(d); // a rolled-back feature's code is that of its last build
            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false); // the What's Wrong box is modal

            int location = toEnd ? (int)swMoveRollbackBarTo_e.swMoveRollbackBarToEnd
                : before ? (int)swMoveRollbackBarTo_e.swMoveRollbackBarToBeforeFeature : (int)swMoveRollbackBarTo_e.swMoveRollbackBarToAfterFeature;
            bool ok = d.FeatureManager.EditRollback(location, toEnd ? "" : f!.Name);

            history = History(d);
            var mismatch = history.Select((h, i) => (h, i)).Where(x => IsRolledBack(x.h) != (x.i >= first)).Select(x => x.h.Name).ToList();
            if (mismatch.Count > 0)
            {
                try { d.FeatureManager.EditRollback((int)swMoveRollbackBarTo_e.swMoveRollbackBarToPreviousPosition, ""); }
                catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* reported below */ }
                throw new SwException(ok ? ErrorCodes.VerifyFailed : ErrorCodes.FeatureFailed,
                    $"The rollback bar is not where requested (EditRollback returned {ok}); unexpected state: {Quote(mismatch, 8)}. " +
                    "Tried to move it back to its previous position.",
                    "feature_list shows each feature's rolledBack flag.");
            }
            if (!ok) ctx.Warn("EditRollback returned false, but every feature is in the requested state.");
            var rolled = history.Where(IsRolledBack).Select(h => h.Name).ToList();
            if (rolled.Count > 0)
                ctx.Warn($"{rolled.Count} feature(s) below the rollback bar are inactive, and new features are inserted at the bar. " +
                         "Call feature_rollback {to:'end'} when done.");
            var faults = WarnActiveFaults(ctx, d, errorsBefore);
            var after = Snapshot.Take(d);
            ctx.NoUndoStep(); // the rollback bar moved: EditUndo2 would take back the step before it
            return new FeatureRollbackResult
            {
                Doc = ctx.Title(d),
                Bar = toEnd ? "end" : $"{(before ? "before" : "after")} {f!.Name}",
                RolledBack = rolled.Count == 0 ? null : rolled,
                VolumeDeltaMm3 = Units.Mm3(after.Volume - snapBefore.Volume),
                Model = after.ToState(),
                FeatureErrors = faults.Count > 0 ? faults : null,
            };
        }, RunOptions.Write(doc) with { Timeout = LongTimeout }, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// S312: the active features with a rebuild error or warning after the bar moved. A new one is warned of by itself
    /// (<see cref="WarnNewErrors"/>), those that read the same before the move in one line that says so.
    /// </summary>
    private static List<FeatureError> WarnActiveFaults(SwContext ctx, IModelDoc2 d, Dictionary<int, ErrorState> before)
    {
        var fresh = WarnNewErrors(ctx, d, before).Select(e => e.Feature).ToHashSet(StringComparer.Ordinal);
        var faults = OwnErrors(d).Where(e => EntityResolver.FeatureByName(d, e.Feature) is not { } f || !IsRolledBack(f)).ToList();
        var old = faults.Where(e => !fresh.Contains(e.Feature)).Select(e => e.Feature).ToList();
        if (old.Count > 0) ctx.Warn($"{old.Count} feature(s) had the same rebuild error or warning before this move (featureErrors): {Quote(old, 8)}.");
        return faults;
    }

    /// <summary>The model history: features after the origin in tree order, without system folders.</summary>
    private static List<IFeature> History(IModelDoc2 d)
    {
        var all = Tree.Walk(d).ToList();
        int origin = all.FindIndex(x => x.GetTypeName2() == "OriginProfileFeature");
        return all.Skip(origin + 1).Where(x => !Tree.SystemTypes.Contains(x.GetTypeName2())).ToList();
    }

    /// <summary>
    /// S214 (c): the features below a rollback bar that is not at the end, in tree order; none with it at the end, and none
    /// while a sketch is edited, when the features after it read as rolled back with no bar moved.
    /// </summary>
    internal static List<string> BelowBar(IModelDoc2 d)
    {
        if (d.SketchInEdit() is not null) return [];
        var history = History(d);
        return history.Count == 0 || !IsRolledBack(history[^1]) ? [] : history.Where(IsRolledBack).Select(f => f.Name).ToList();
    }

    /// <summary>Index in <paramref name="history"/> of the first feature that must be rolled back for this bar position.</summary>
    private static int FirstRolledBack(List<IFeature> history, IFeature f, bool before)
    {
        int id = SafeId(f);
        int i = history.FindIndex(h => SafeId(h) == id);
        if (i >= 0)
        {
            if (!before) return i + 1;
            // The history lists the sketches a feature absorbs just before it, and SOLIDWORKS puts the bar before
            // them too: "before Extrude1" rolls back Sketch1 with it (S67).
            while (i > 0 && TryRef(() => history[i - 1].GetOwnerFeature()) is { } o && SafeId(o) == id) i--;
            return i;
        }
        // An absorbed sub-feature: the bar goes just before its owner, so the owner is rolled back either way.
        var owner = TryRef(() => f.GetOwnerFeature());
        int j = owner is null ? -1 : history.FindIndex(h => SafeId(h) == SafeId(owner));
        if (j >= 0) return j;
        throw SwException.InvalidArgument($"'{f.Name}' is not part of the model history, so the rollback bar can't go there.",
            "Pass a feature after the origin (feature_list shows the order), or 'end'.");
    }

    // ------------------------------------------------------------------ dimension_list

    public async Task<DimensionListResult> DimensionListAsync(string? doc, string? feature = null, string? sketch = null,
        int limit = 100, int offset = 0, CancellationToken ct = default)
    {
        if (limit is < 1 or > 1000) throw SwException.InvalidArgument($"limit must be between 1 and 1000 (got {limit}).");
        if (offset < 0) throw SwException.InvalidArgument($"offset must be ≥ 0 (got {offset}).");
        return await session.RunAsync("dimension_list", ctx =>
        {
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            var scope = new List<IFeature>();
            if (!string.IsNullOrWhiteSpace(sketch))
            {
                var s = Find(d, sketch.Trim(), "sketch");
                if (EntityResolver.FeatureKind(s) != EntityKind.Sketch)
                    throw SwException.InvalidArgument($"'{s.Name}' is a {s.GetTypeName2()}, not a sketch.", "Pass it as 'feature' instead.");
                scope.Add(s);
            }
            if (!string.IsNullOrWhiteSpace(feature))
            {
                var f = Find(d, feature.Trim(), "feature", planeAliases: true);
                scope.Add(f);
                scope.AddRange(Tree.Children(f)); // the absorbed sketch carries the profile's dimensions
            }
            bool whole = scope.Count == 0;
            if (whole) scope.AddRange(Tree.WalkAll(d).Where(f => !Tree.SystemTypes.Contains(f.GetTypeName2())));
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var all = new List<DimensionInfo>();
            var equations = ActiveEquations(d);
            foreach (var f in scope)
                foreach (var di in FeatureVerifier.Dimensions(f))
                    if (seen.Add(di.Name)) all.Add(FeatureManagementLogic.WithEquation(di, equations));
            // S115: the whole assembly also lists its part components' dimensions, by the names dimension_set takes there.
            if (whole && !IsPart(d))
                foreach (var di in ComponentDimensions(ctx, d))
                    if (seen.Add(di.Name)) all.Add(FeatureManagementLogic.WithEquation(di, equations));
            var page = all.Skip(offset).Take(limit).ToList();
            return new DimensionListResult
            {
                Doc = ctx.Title(d),
                Dimensions = page,
                Total = all.Count,
                Truncated = offset + page.Count < all.Count ? true : null,
            };
        }, RunOptions.Read(doc), ct).ConfigureAwait(false);
    }

    /// <summary>
    /// S115: each part component's dimensions as 'D1@Boss-Extrude1@cube-1' (the name dimension_set takes in the assembly), the
    /// value read through the assembly, so a configuration of the component shows. A name the assembly does not resolve is left
    /// out (a part inside a subassembly); a suppressed or lightweight component is warned of, not listed.
    /// </summary>
    private static List<DimensionInfo> ComponentDimensions(SwContext ctx, IModelDoc2 asm)
    {
        var rows = new List<DimensionInfo>();
        var skipped = new List<string>();
        var byPart = new Dictionary<string, List<DimensionInfo>>(StringComparer.OrdinalIgnoreCase);
        foreach (var c in ((IAssemblyDoc)asm).Components(false))
        {
            string name = TryRef(() => c.Name2) ?? "";
            if (name.Length == 0) continue;
            if (TryRef(() => c.GetModelDoc2() as IModelDoc2) is not { } md)
            {
                skipped.Add(name);
                continue;
            }
            if (md.GetType() != (int)swDocumentTypes_e.swDocPART) continue;
            string key = TryRef(() => md.GetPathName()) is { Length: > 0 } path ? path : md.GetTitle();
            if (!byPart.TryGetValue(key, out var own))
                byPart[key] = own = Tree.WalkAll(md).Where(f => !Tree.SystemTypes.Contains(f.GetTypeName2()))
                    .SelectMany(FeatureVerifier.Dimensions).DistinctBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToList();
            foreach (var di in own)
            {
                string full = $"{di.Name}@{name}";
                if (asm.DimensionNamed(full) is not { } dim) continue;
                var row = FeatureVerifier.Dimension(dim);
                rows.Add(new DimensionInfo { Name = full, Value = row.Value, Unit = row.Unit, Driven = row.Driven, Tolerance = row.Tolerance, Role = di.Role });
            }
        }
        if (skipped.Count > 0)
            ctx.Warn($"{skipped.Count} component(s) not listed, suppressed or lightweight (their parts are not loaded): {Quote(skipped, 8)}.");
        return rows;
    }

    // ------------------------------------------------------------------ dimension_set

    private sealed record PlannedValue(IDimension Dim, string Name, int Type, double Previous, double Api);

    public async Task<DimensionSetResult> DimensionSetAsync(string? doc, IReadOnlyList<DimensionValue> values, string? configs = "this",
        CancellationToken ct = default)
    {
        var items = FeatureManagementLogic.RequireValues(values);
        int cfg = FeatureManagementLogic.ParseConfigs(configs); // also a swSetValueInConfiguration_e value (1 this, 2 all)
        return await session.RunAsync("dimension_set", ctx =>
        {
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            // S65 (p): the server's open sketch takes its own dimensions (set there, below); the user's is still refused.
            var open = d.SketchInEdit();
            if (open is not null && ctx.DocEntry.ServerSketch != ((IFeature)open).Name)
                RequireNoOpenSketch(ctx, d, "dimension_set rebuilds the model, which would close it");

            // Resolve and check everything before changing anything.
            var equations = ActiveEquations(d);
            bool part = IsPart(d);
            var plan = new List<PlannedValue>();
            foreach (var (name, value) in items)
            {
                var dim = d.DimensionNamed(name)
                          ?? throw new SwException(ErrorCodes.EntityNotFound, $"No dimension named '{name}'.",
                              "dimension_list shows the names, e.g. D1@Boss-Extrude1 (feature) or D1@Sketch1 (sketch).");
                // In an assembly the name as given: a component's dimension (D1@Boss-Extrude1@cube-1) reads back as the part's
                // own D1@Boss-Extrude1, which names neither the component nor tells two components apart (S49).
                string full = part ? FeatureVerifier.ShortName(dim.FullName) : name.Trim();
                // Before the driven check: a mate's dimension an equation drives reads as driven (S74), and it is the equation
                // that sets it.
                if (FeatureManagementLogic.EquationOn(equations, full, name) is { } equation)
                {
                    var (message, hint) = FeatureManagementLogic.EquationDrivenRefusal(full, equation);
                    throw SwException.InvalidArgument(message, hint);
                }
                if (dim.DrivenState == (int)swDimensionDrivenState_e.swDimensionDriven || Try(() => dim.IsReference()) == true)
                    throw SwException.InvalidArgument($"'{full}' is a driven (reference) dimension: it reports a value but doesn't control the geometry.",
                        "Set the driving dimension instead (dimension_list marks driven ones).");
                if (dim.ReadOnly)
                    throw SwException.InvalidArgument($"'{full}' is read-only (driven by a design table, configuration or link?).");
                if (plan.Any(p => string.Equals(p.Name, full, StringComparison.OrdinalIgnoreCase)))
                    throw SwException.InvalidArgument($"'{full}' is listed twice.");
                int type = dim.GetType();
                plan.Add(new PlannedValue(dim, full, type, dim.SystemValue, FeatureManagementLogic.ToApi(type, value, full, zero: !part && MateOf(dim) is not null)));
            }
            if (open is not null) return SetInOpenSketch(ctx, d, open, plan, cfg);

            var before = Snapshot.Take(d);
            var sketchLines = part ? SketchLinesBefore(d, plan) : [];
            double? asmBefore = part ? null : MassVolume(d);
            var stampsBefore = part ? null : OtherStamps(ctx, d);
            var errorsBefore = ErrorMap(d);
            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            var applied = new List<PlannedValue>();
            foreach (var p in plan)
            {
                int status = p.Dim.SetSystemValue3(p.Api, cfg, ComArgs.Empty);
                if (status != (int)swSetValueReturnStatus_e.swSetValue_Successful)
                {
                    string restored = RestoreValues(d, applied, cfg);
                    var e = FeatureManagementLogic.SetValueError(status, p.Name, FeatureManagementLogic.FromApi(p.Type, p.Api), FeatureManagementLogic.UnitOf(p.Type));
                    // S110: a limit mate's nominal must lie inside its limits; say so, with the limits read.
                    if (status == (int)swSetValueReturnStatus_e.swSetValue_InvalidValue && !part && LimitMateRange(d, p) is { } range
                        && FeatureManagementLogic.LimitMateRefusal(p.Name, FeatureManagementLogic.FromApi(p.Type, p.Api),
                            FeatureManagementLogic.FromApi(p.Type, range.Lo), FeatureManagementLogic.FromApi(p.Type, range.Hi),
                            FeatureManagementLogic.UnitOf(p.Type)) is { } refusal)
                        e = refusal;
                    throw new SwException(e.Code, e.Message + " " + restored, e.Hint);
                }
                applied.Add(p);
            }
            bool rebuilt = d.EditRebuild3(); // one rebuild for the whole batch

            var mismatch = plan.Where(p => !FeatureManagementLogic.SameApi(p.Type, ReadBack(d, p), p.Api)).ToList();
            var newErrors = WithContours(d, NewErrors(errorsBefore, ErrorMap(d)));
            var broken = newErrors.Where(e => e.Warning != true).ToList();
            if (mismatch.Count > 0 || broken.Count > 0)
            {
                string got = string.Join("; ", mismatch.Select(p =>
                    $"'{p.Name}' reads {FeatureManagementLogic.FromApi(p.Type, ReadBack(d, p))} {FeatureManagementLogic.UnitOf(p.Type)} instead of {FeatureManagementLogic.FromApi(p.Type, p.Api)}"));
                string errs = string.Join("; ", broken.Take(6).Select(e => $"{e.Feature}: {e.Error}{(e.Contour is null ? "" : $" ({e.Contour})")}"));
                string restored = RestoreValues(d, plan, cfg);
                if (mismatch.Count > 0)
                    throw new SwException(ErrorCodes.VerifyFailed, $"After the rebuild {got}. {restored}",
                        "Something else drives the dimension (an equation, a configuration or a relation); check dimension_list and feature_info.");
                throw new SwException(ErrorCodes.RebuildError, $"The new value(s) break features: {errs}. {restored}",
                    broken.Any(e => e.Contour is not null)
                        ? "Use values that keep that sketch's outline closed and not crossing itself; sketch_info shows its contours."
                        : "Use values that fit the geometry (e.g. a fillet radius smaller than the faces it joins).");
            }
            foreach (var e in newErrors) ctx.Warn($"'{e.Feature}' now has rebuild warning {e.Code} ({e.Error}).");
            WarnShrunkSketches(ctx, d, sketchLines);
            foreach (var p in plan.Where(p => !part && p.Api == 0))
                if (MateOf(Fresh(d, p)) is { } mate && AssemblyService.DistanceWithoutPlane(mate)) ctx.Warn(AsmMateIntent.ZeroHasNoSide($"'{mate.Name}'"));

            var after = Snapshot.Take(d);
            if (part) WarnPatterns(ctx, d, plan, after.Volume - before.Volume);
            double? asmAfter = part ? null : MassVolume(d);
            // S114 (b): a component's dimension changes the component's own document, which the assembly's undo doesn't reach.
            if (stampsBefore is not null && WarnChangedOthers(ctx, stampsBefore)) ctx.NoUndoStep();
            return new DimensionSetResult
            {
                Doc = ctx.Title(d),
                Configs = FeatureManagementLogic.ConfigsName(cfg),
                Changes = plan.Select(p => new DimensionChange
                {
                    Name = p.Name,
                    Unit = FeatureManagementLogic.UnitOf(p.Type),
                    Previous = FeatureManagementLogic.FromApi(p.Type, p.Previous),
                    Value = FeatureManagementLogic.FromApi(p.Type, ReadBack(d, p)),
                }).ToList(),
                VolumeDeltaMm3 = part ? Units.Mm3(after.Volume - before.Volume)
                    : asmBefore is double v0 && asmAfter is double v1 ? Units.Mm3(v1 - v0) : null,
                Model = part ? after.ToState() : null,
                FeatureErrors = rebuilt ? null : ProblemsOfRebuild(ctx, d),
            };
        }, RunOptions.Write(doc) with { Timeout = LongTimeout }, ct).ConfigureAwait(false);
    }

    /// <summary>
    /// S65 (p): a batch of the server's open sketch's own dimensions, set there: the sketch solves each value as SOLIDWORKS'
    /// Modify box does, with no rebuild (which would close it). Verified: every value reads back and the sketch is not made
    /// over-defined or unsolvable, else all values are set back. A batch that also holds another feature's dimension is
    /// refused before anything changes, as that one needs the rebuild.
    /// </summary>
    private static DimensionSetResult SetInOpenSketch(SwContext ctx, IModelDoc2 d, ISketch sketch, List<PlannedValue> plan, int cfg)
    {
        string name = ((IFeature)sketch).Name;
        var others = plan.Where(p => p.Name.Split('@') is not { Length: 2 } s || !s[1].Equals(name, StringComparison.OrdinalIgnoreCase))
            .Select(p => p.Name).ToList();
        if (others.Count > 0)
            throw new SwException(ErrorCodes.SketchState,
                $"Sketch '{name}' is open; {Quote(others)} {(others.Count == 1 ? "is not one of its dimensions" : "are not its dimensions")}, " +
                "and setting them rebuilds the model, which would close it. Nothing was changed.",
                $"Set the open sketch's own dimensions (D1@{name}) now, the others after sketch_finish.");

        static bool Unsolved(int s) => s is (int)swConstrainedStatus_e.swOverConstrained or (int)swConstrainedStatus_e.swNoSolution
            or (int)swConstrainedStatus_e.swInvalidSolution;
        int statusBefore = sketch.GetConstrainedStatus();
        var lines = SketchLinesBefore(d, plan);
        var applied = new List<PlannedValue>();
        foreach (var p in plan)
        {
            int status = p.Dim.SetSystemValue3(p.Api, cfg, ComArgs.Empty);
            if (status != (int)swSetValueReturnStatus_e.swSetValue_Successful)
            {
                string restored = RestoreInSketch(d, applied, cfg);
                var e = FeatureManagementLogic.SetValueError(status, p.Name, FeatureManagementLogic.FromApi(p.Type, p.Api), FeatureManagementLogic.UnitOf(p.Type));
                throw new SwException(e.Code, e.Message + " " + restored, e.Hint);
            }
            applied.Add(p);
        }

        var mismatch = plan.Where(p => !FeatureManagementLogic.SameApi(p.Type, ReadBack(d, p), p.Api)).ToList();
        int statusAfter = sketch.GetConstrainedStatus();
        if (mismatch.Count > 0 || (Unsolved(statusAfter) && !Unsolved(statusBefore)))
        {
            string got = mismatch.Count > 0
                ? string.Join("; ", mismatch.Select(p =>
                    $"'{p.Name}' reads {FeatureManagementLogic.FromApi(p.Type, ReadBack(d, p))} {FeatureManagementLogic.UnitOf(p.Type)} instead of {FeatureManagementLogic.FromApi(p.Type, p.Api)}"))
                : $"the sketch became {AsmParse.ConstrainedName(statusAfter)}";
            string restored = RestoreInSketch(d, plan, cfg);
            throw new SwException(ErrorCodes.VerifyFailed, $"After solving sketch '{name}', {got}. {restored}",
                "The value may be impossible for the sketch, or other relations or dimensions fix this geometry; check sketch_info.");
        }
        WarnShrunkSketches(ctx, d, lines);

        return new DimensionSetResult
        {
            Doc = ctx.Title(d),
            Configs = FeatureManagementLogic.ConfigsName(cfg),
            Changes = plan.Select(p => new DimensionChange
            {
                Name = p.Name,
                Unit = FeatureManagementLogic.UnitOf(p.Type),
                Previous = FeatureManagementLogic.FromApi(p.Type, p.Previous),
                Value = FeatureManagementLogic.FromApi(p.Type, ReadBack(d, p)),
            }).ToList(),
            Sketch = name,
            Constrained = SketchRelations.Constrained(AsmParse.ConstrainedName(statusAfter), SketchRelations.Dangling(sketch).Count),
        };
    }

    /// <summary>S65 (p): the previous values set back in the open sketch (solved, no rebuild) and checked; a sentence.</summary>
    private static string RestoreInSketch(IModelDoc2 d, IReadOnlyList<PlannedValue> items, int cfg)
    {
        if (items.Count == 0) return "Nothing was changed.";
        foreach (var p in items)
        {
            try { Fresh(d, p).SetSystemValue3(p.Previous, cfg, ComArgs.Empty); }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* checked below */ }
        }
        var bad = items.Where(p => !FeatureManagementLogic.SameApi(p.Type, ReadBack(d, p), p.Previous)).Select(p => p.Name).ToList();
        return bad.Count == 0 ? "The previous values were restored."
            : $"Restore incomplete: {Quote(bad)} still differ from their previous values.";
    }

    /// <summary>
    /// S324: the distance or angle mate a dimension belongs to, else null: SOLIDWORKS takes 0 for its value, and leaves 0 to the
    /// side it was on (a distance without a plane apart, which is warned of).
    /// </summary>
    private static IFeature? MateOf(IDimension dim)
    {
        try
        {
            return (object?)dim.GetFeatureOwner() is IFeature f && f.Specific() is IMate2 m
                   && m.Type is (int)swMateType_e.swMateDISTANCE or (int)swMateType_e.swMateANGLE ? f : null;
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    /// <summary>
    /// S110: the limits (API units, m or rad) of the limit distance or angle mate a dimension belongs to, read from the mate;
    /// null for any other dimension or when they can't be read. The mate is named by the dimension's second segment (D1@LimitDistance1@asm).
    /// </summary>
    private static (double Lo, double Hi)? LimitMateRange(IModelDoc2 d, PlannedValue p)
    {
        try
        {
            string[] parts = p.Dim.FullName.Split('@');
            if (parts.Length < 2 || EntityResolver.FeatureByName(d, parts[1]) is not { } feat) return null;
            object? def = feat.GetDefinition();
            double lo, hi;
            if (def is IDistanceMateFeatureData dd) (lo, hi) = (dd.MinimumDistance, dd.MaximumDistance);
            else if (def is IAngleMateFeatureData ad) (lo, hi) = (ad.MinimumAngle, ad.MaximumAngle);
            else return null;
            return double.IsFinite(lo) && double.IsFinite(hi) && lo < hi ? (lo, hi) : null;
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    /// <summary>A sketch whose dimensions dimension_set sets, the entries that set them and its lines' lengths before (m).</summary>
    private sealed record SketchLines(string Sketch, List<PlannedValue> Values, Dictionary<string, double> Before);

    /// <summary>
    /// S82 (a): the sketches of a part whose dimensions the batch sets (D1@Sketch1), each with its lines' lengths before.
    /// Read only to warn: a sketch that can't be read is left out.
    /// </summary>
    private static List<SketchLines> SketchLinesBefore(IModelDoc2 d, List<PlannedValue> plan)
    {
        var list = new List<SketchLines>();
        foreach (var g in plan.GroupBy(p => p.Name.Split('@') is { Length: >= 2 } s ? s[1] : "", StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                if (SketchNamed(d, g.Key) is { } sketch) list.Add(new SketchLines(g.Key, g.ToList(), LineLengths(sketch)));
            }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* a check, not the call's work */ }
        }
        return list;
    }

    /// <summary>S82 (a): a sketch dimension set to a value that turned the sketch inside out, a line collapsed, is warned of.</summary>
    private static void WarnShrunkSketches(SwContext ctx, IModelDoc2 d, List<SketchLines> sketches)
    {
        foreach (var s in sketches)
        {
            Dictionary<string, double> now;
            try
            {
                // Found again by name: the rebuild may have replaced the sketch object read before.
                if (SketchNamed(d, s.Sketch) is not { } sketch) continue;
                now = LineLengths(sketch);
            }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { continue; }
            var lines = s.Before.Where(kv => now.ContainsKey(kv.Key)).Select(kv => new LineLength(kv.Key, kv.Value, now[kv.Key]));
            // A length dimension explains a change up to twice its own; an angle none.
            double explained = s.Values.Where(p => FeatureManagementLogic.UnitOf(p.Type) == "mm").Sum(p => Math.Abs(p.Api - p.Previous));
            string names = string.Join(", ", s.Values.Select(p => $"'{p.Name}'"));
            string undo = "dimension_set " + string.Join(", ", s.Values.Select(p =>
                $"'{p.Name}' back to {FeatureManagementLogic.FromApi(p.Type, p.Previous).ToString(CultureInfo.InvariantCulture)}"));
            if (SketchShrink.Warning($"dimension_set of {names}", lines, explained, undo) is { } w) ctx.Warn(w);
        }
    }

    /// <summary>
    /// S156: each linear pattern whose dimension the batch set is checked instance by instance, as feature_pattern_linear
    /// checks a new one, and the instances that formed nothing are named; a count raised that left the volume unchanged is
    /// warned of for any feature. Warnings only (S42): the values stay set.
    /// </summary>
    private static void WarnPatterns(SwContext ctx, IModelDoc2 d, List<PlannedValue> plan, double volumeDeltaM3)
    {
        foreach (string name in plan.Select(p => p.Name.Split('@') is { Length: >= 2 } s ? s[1] : "")
                     .Where(n => n.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                // S166: the spacings the batch set on this pattern, named in its warning.
                var spacings = plan.Where(p => p.Name.Split('@') is { Length: >= 2 } n && n[1].Equals(name, StringComparison.OrdinalIgnoreCase)
                                               && FeatureManagementLogic.UnitOf(p.Type) == "mm" && Math.Abs(p.Api - p.Previous) > 1e-12)
                    .Select(p => (p.Name, FeatureManagementLogic.FromApi(p.Type, p.Previous), FeatureManagementLogic.FromApi(p.Type, p.Api))).ToList();
                if (EntityResolver.FeatureByName(d, name) is { } f && f.GetTypeName2() == "LPattern"
                    && PartFeatureService.CheckLinearInstances(d, f) is { } c && FeatureManagementLogic.EmptyInstancesWarning(c, spacings) is { } w)
                    ctx.Warn(w);
            }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* a check, not the call's work */ }
        }
        if (Math.Abs(volumeDeltaM3) >= 1e-12) return; // 0.001 mm³
        foreach (var p in plan.Where(p => p.Type == (int)swDimensionParamType_e.swDimensionParamTypeInteger && p.Api > p.Previous))
            ctx.Warn(FeatureManagementLogic.CountVolumeUnchanged(p.Name, p.Previous, p.Api));
    }

    private static ISketch? SketchNamed(IModelDoc2 d, string name) =>
        name.Length > 0 && EntityResolver.FeatureByName(d, name) is { } f && EntityResolver.FeatureKind(f) == EntityKind.Sketch
            ? f.Specific() as ISketch : null;

    /// <summary>Each line of a sketch by name, its length (m).</summary>
    private static Dictionary<string, double> LineLengths(ISketch sketch)
    {
        var map = new Dictionary<string, double>(StringComparer.Ordinal);
        foreach (var seg in sketch.Segments())
            if (seg.GetType() == (int)swSketchSegments_e.swSketchLINE && seg is ISketchLine l && l.SkStart() is { } a && l.SkEnd() is { } b)
                map[seg.GetName()] = Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y) + (a.Z - b.Z) * (a.Z - b.Z));
        return map;
    }

    /// <summary>An assembly's volume from its mass properties (m³), null when SOLIDWORKS gives none.</summary>
    private static double? MassVolume(IModelDoc2 d)
    {
        try
        {
            if (d.MassProps() is not { } mp) return null;
            return mp.Volume;
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    /// <summary>The update stamp of every other open document, to tell which ones a change through this one reached (S49).</summary>
    private static List<(IModelDoc2 Doc, int Stamp)> OtherStamps(SwContext ctx, IModelDoc2 d)
    {
        var list = new List<(IModelDoc2, int)>();
        foreach (var o in ctx.App.Documents())
        {
            if (ReferenceEquals(o, d)) continue;
            try { list.Add((o, o.GetUpdateStamp())); }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* a check, not the call's work */ }
        }
        return list;
    }

    /// <summary>
    /// S49: a component's dimension set through an assembly changes the component's own document (a part, a subassembly),
    /// which the assembly's result does not otherwise name; each one the call changed and left unsaved is named, always with
    /// its handle and access: a document the server had not listed yet (a part only the assembly loaded) is registered here.
    /// Returns whether the call changed any other document at all.
    /// </summary>
    internal static bool WarnChangedOthers(SwContext ctx, List<(IModelDoc2 Doc, int Stamp)> before)
    {
        bool any = false;
        foreach (var (o, stamp) in before)
        {
            try
            {
                int now = o.GetUpdateStamp();
                if (now == stamp) continue;
                any = true;
                if (!o.GetSaveFlag()) continue;
                bool listed = ctx.Documents.Find(o) is not null;
                var e = ctx.Documents.Track(o);
                // Registered by this call: its change is the server's (S57), so a later change by the user still warns.
                if (!listed) e.StampSeen = now;
                ctx.Warn($"Also changed, not saved: '{ctx.Title(o)}' ({e.Handle}, {e.Access}), a component's own document.");
            }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* a check, not the call's work */ }
        }
        return any;
    }

    /// <summary>Sets the previous values back, rebuilds and checks them; returns a sentence for the error message.</summary>
    private static string RestoreValues(IModelDoc2 d, IReadOnlyList<PlannedValue> items, int cfg)
    {
        if (items.Count == 0) return "Nothing was changed.";
        foreach (var p in items)
        {
            try { Fresh(d, p).SetSystemValue3(p.Previous, cfg, ComArgs.Empty); }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* checked below */ }
        }
        try { d.EditRebuild3(); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* checked below */ }
        var bad = items.Where(p => !FeatureManagementLogic.SameApi(p.Type, ReadBack(d, p), p.Previous)).Select(p => p.Name).ToList();
        return bad.Count == 0 ? "The previous values were restored."
            : $"Restore incomplete: {Quote(bad)} still differ from their previous values.";
    }

    /// <summary>The dimension looked up again by name (an object from before a rebuild may be stale), else the old one.</summary>
    private static IDimension Fresh(IModelDoc2 d, PlannedValue p) => d.DimensionNamed(p.Name) ?? p.Dim;

    /// <summary>The dimension's current system value (m / rad / count), NaN when it can't be read.</summary>
    private static double ReadBack(IModelDoc2 d, PlannedValue p) => SystemValue(Fresh(d, p));

    private static double SystemValue(IDimension dim)
    {
        try { return dim.SystemValue; }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return double.NaN; }
    }

    /// <summary>The document's equations as SOLIDWORKS stores them, suppressed ones excluded.</summary>
    private static List<string> ActiveEquations(IModelDoc2 d) =>
        d.EquationList().Where(e => !e.Suppressed).Select(e => e.Text).ToList();

    // ------------------------------------------------------------------ doc_rebuild

    public async Task<RebuildResult> RebuildAsync(string? doc, bool force = false, CancellationToken ct = default) =>
        await session.RunAsync("doc_rebuild", ctx =>
        {
            var d = ctx.Doc;
            RequireNoOpenSketch(ctx, d, "a rebuild would close it");
            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false); // the What's Wrong box is modal
            var dirtyBefore = OtherDocsUnsaved(ctx, d);
            var before = AssemblyService.ReadStateOrNull(ctx, d);
            var sw = Stopwatch.StartNew();
            bool ok = force ? d.ForceRebuild3(false) : d.EditRebuild3();
            // S180: one pass can take a part derived from another before its base's change reaches it: the derived part, and the
            // assembly with it, wait again. One plain pass more brought every chain tried up to date.
            if (d.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY && AssemblyService.Pending(d)) ok &= d.EditRebuild3();
            sw.Stop();
            if (d.GetType() != (int)swDocumentTypes_e.swDocDRAWING && AssemblyService.Pending(d))
            {
                var (waiting, outside) = AssemblyService.WaitingFor(ctx, d);
                ctx.Warn($"After the rebuild {AsmMath.WaitsForRebuild($"'{ctx.Title(d)}' still", waiting, outside)}.");
            }
            var after = before is null ? null : AssemblyService.ReadStateOrNull(ctx, d, before);
            var (changes, changesMore) = before is null || after is null ? (null, null) : AssemblyService.TellChanges(ctx, before, after, "rebuild", []);
            ctx.NoUndoStep(change: false);
            var (mine, theirs) = NewlyUnsaved(ctx, d, dirtyBefore);
            var faults = CollectErrors(d);
            var warnings = faults.Where(e => e.Warning == true).ToList();
            return new RebuildResult
            {
                Doc = ctx.Title(d),
                Forced = force ? true : null,
                Rebuilt = ok,
                Errors = faults.Where(e => e.Warning != true).ToList(),
                FeatureWarnings = warnings.Count > 0 ? warnings : null,
                DurationS = Math.Round(sw.Elapsed.TotalSeconds, 2),
                Model = IsPart(d) ? Snapshot.Take(d).ToState() : null,
                Changes = changes,
                ChangesMore = changesMore,
                LeftDirtyOwned = mine.Count > 0 ? mine : null,
                LeftDirtyForeign = ListTrim.First(theirs),
                LeftDirtyForeignCount = theirs.Count > 0 ? theirs.Count : null,
            };
        }, RunOptions.Write(doc) with { Timeout = LongTimeout, ReadOnlyOk = true }, ct).ConfigureAwait(false);

    /// <summary>The other open documents that hold unsaved changes now (S148 b).</summary>
    internal static List<IModelDoc2> OtherDocsUnsaved(SwContext ctx, IModelDoc2 d)
    {
        var list = new List<IModelDoc2>();
        foreach (var o in ctx.App.Documents())
        {
            if (ReferenceEquals(o, d)) continue;
            try { if (o.GetSaveFlag()) list.Add(o); }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* a check, not the call's work */ }
        }
        return list;
    }

    /// <summary>
    /// S148 (b): the documents a rebuild made unsaved (clean before it), apart: those the server may save (owned, adopted)
    /// and those it may not (the user's, read-only). A forced rebuild marks every document the assembly references.
    /// </summary>
    internal static (List<string> Mine, List<string> Theirs) NewlyUnsaved(SwContext ctx, IModelDoc2 d, List<IModelDoc2> before)
    {
        List<string> mine = [], theirs = [];
        foreach (var o in OtherDocsUnsaved(ctx, d))
        {
            if (before.Any(b => ReferenceEquals(b, o))) continue;
            var e = ctx.Documents.Track(o);
            string name = $"{ctx.Title(o)} ({e.Handle})";
            (e.Access is "owned" or "adopted" ? mine : theirs).Add(name);
        }
        return (mine, theirs);
    }

    /// <summary>
    /// The faults of the document (<see cref="OwnErrors"/>); in an assembly, a component's fault is followed into its own
    /// document, so it is named by the component's path and the feature there (S179 d).
    /// </summary>
    internal static List<FeatureError> CollectErrors(IModelDoc2 d) => Located(d, OwnErrors(d));

    /// <summary><paramref name="list"/>, faults of <paramref name="d"/>, with those of its components looked into.</summary>
    internal static List<FeatureError> Located(IModelDoc2 d, List<FeatureError> list) =>
        Located(d, list, "", new HashSet<string>(StringComparer.OrdinalIgnoreCase));

    /// <summary>
    /// Each component entry of <paramref name="list"/> gets its path, and the faults of the component's document after it.
    /// The entry itself is dropped only when one of those reads the same code, no less severe: nothing told before is lost.
    /// A document is looked into once a configuration, so a part placed many times lists its features once.
    /// </summary>
    private static List<FeatureError> Located(IModelDoc2 d, List<FeatureError> list, string prefix, HashSet<string> seen)
    {
        var comps = new Dictionary<string, IComponent2>(StringComparer.OrdinalIgnoreCase);
        if (d.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY && list.Any(e => e.Type == "Reference"))
            try { foreach (var c in ((IAssemblyDoc)d).Components(true)) comps.TryAdd(c.Name2, c); }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* the entries keep their names */ }
        var result = new List<FeatureError>();
        foreach (var e in list)
        {
            if (e.Type != "Reference" || !comps.TryGetValue(e.Feature, out var c))
            {
                result.Add(prefix.Length == 0 ? e : At(e, prefix.TrimEnd('/')));
                continue;
            }
            string path = prefix + e.Feature;
            var inner = new List<FeatureError>();
            try
            {
                // The document reads the faults of its active configuration: another one's are not this component's.
                if (c.GetModelDoc2() is IModelDoc2 m && SameConfiguration(m, c.ReferencedConfiguration) &&
                    seen.Add($"{m.GetPathName()}|{m.GetTitle()}|{c.ReferencedConfiguration}"))
                    inner = Located(m, OwnErrors(m), path + "/", seen);
            }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* not readable: the entry below stays */ }
            if (!inner.Any(i => i.Code == e.Code && (i.Warning != true || e.Warning == true))) result.Add(At(e, path));
            result.AddRange(inner);
        }
        return result;

        static FeatureError At(FeatureError e, string component) => new()
        {
            Component = e.Component ?? component, Feature = e.Feature, Type = e.Type, Code = e.Code, Error = e.Error, Contour = e.Contour,
            Warning = e.Warning,
        };
        static bool SameConfiguration(IModelDoc2 m, string? referenced) => string.IsNullOrEmpty(referenced) ||
            string.Equals(m.ConfigurationManager.ActiveConfiguration.Name, referenced, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>The What's Wrong list, completed with any feature whose own error code is set.</summary>
    private static List<FeatureError> OwnErrors(IModelDoc2 d)
    {
        var list = new List<FeatureError>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        try
        {
            foreach (var (f, code, warn) in d.Extension.WhatsWrong())
                if (seen.Add(f.Name)) list.Add(ToError(new ErrorState(f.Name, SafeType(f), code, warn)));
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* the per-feature codes below still count */ }
        foreach (var e in ErrorMap(d).Values)
            if (seen.Add(e.Name)) list.Add(ToError(e));
        return WithContours(d, list);
    }

    /// <summary>
    /// S179 (c): the faults, each of a sketch, or of an extrude or revolve on one, with what its contour is
    /// (<see cref="SketchContourState.OfFault"/>); the first ten, as a broken contour takes some 50 ms to read.
    /// </summary>
    internal static List<FeatureError> WithContours(IModelDoc2 d, List<FeatureError> list) => list.Select((e, i) =>
    {
        if (i >= 10 || e.Contour is not null || e.Type == "Reference" || e.Type.StartsWith("Mate", StringComparison.Ordinal)) return e;
        string? contour = EntityResolver.FeatureByName(d, e.Feature) is { } f ? SketchContourState.OfFault(f) : null;
        return contour is null ? e : new FeatureError
        {
            Component = e.Component, Feature = e.Feature, Type = e.Type, Code = e.Code, Error = e.Error, Contour = contour, Warning = e.Warning,
        };
    }).ToList();

    // ------------------------------------------------------------------ doc_undo

    public async Task<UndoResult> UndoAsync(string? doc, int steps = 1, CancellationToken ct = default)
    {
        if (steps is < 1 or > 50) throw SwException.InvalidArgument($"steps must be between 1 and 50 (got {steps}).");
        return await session.RunAsync("doc_undo", ctx =>
        {
            var d = ctx.Doc;
            var entry = ctx.DocEntry;
            // Refused before anything is undone: in a drawing most changes (a projected view, a note) leave the update stamp
            // as it was, so the server's steps can't be counted, and the snapshot below sees features and geometry only.
            // Live on 2023 SP3, EditUndo2 left a section view in place, and after a note it removed the note while the
            // snapshot reported that nothing changed.
            if (d.GetType() == (int)swDocumentTypes_e.swDocDRAWING)
                throw new SwException(ErrorCodes.NotSupported,
                    $"doc_undo doesn't undo in drawings ('{entry.Title}'): the server can't tell which drawing changes are its own " +
                    "undo steps, nor check what an undo took back (a view, a dimension, a note).",
                    "Remove or move what went wrong with drw_annotation_edit, drw_view_edit (move) or drw_view_delete; or ask the user to " +
                    "undo in SOLIDWORKS (Ctrl+Z), then read the drawing back with drw_info.");
            if (entry.Class is not (DocClass.Owned or DocClass.Adopted))
                throw new SwException(ErrorCodes.NotOwned, $"'{entry.Title}' is the user's document; the server doesn't undo in it.");
            RequireNoOpenSketch(ctx, d, "undo would act on the sketch edits");
            int stamp = d.GetUpdateStamp();
            if (entry.StampAfterLastOp is not int last || last != stamp)
                throw new SwException(ErrorCodes.NotOwned,
                    $"'{entry.Title}' changed after this server's last completed change (by the user, by a call that failed and " +
                    "was rolled back, or through another document), so undo could revert work that isn't the server's.",
                    "Ask the user to undo in SOLIDWORKS (Ctrl+Z), or repair the model with the feature tools (feature_delete, dimension_set).");
            int mine = entry.ServerWritesStamp == stamp ? entry.ServerWrites : 0;
            if (entry.Undo.PassedOver(steps) is var (changes, undoFirst))
            {
                // S79 (b): EditUndo2 would take back the step before them and report it, leaving them in place. S117: also
                // once an undo has taken back the step after them, or would in this call.
                string what = string.Join(", ", changes);
                // S114 (a): the server's steps are kept in order, an undo taking them off, so the one next is known.
                string prior = mine <= undoFirst ? "a step before it that isn't the server's"
                    : entry.Undo.StepAfter(undoFirst) is { } next ? $"the step before it, the server's {next}"
                    : "the step before it, which may not be the server's";
                // S114 (b): in an assembly (a component's dimension) EditUndo2 was seen to take back nothing at all.
                string effect = d.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY
                    ? $"the assembly's undo would leave the {what} in place, and may take back {prior} or nothing"
                    : $"undo would take back {prior} instead, and leave the {what} in place";
                string hint = $"Set it back with its own tool ({what}, or its _set/_delete pair); remove an earlier feature with " +
                    "feature_delete or change it with dimension_set.";
                throw undoFirst == 0
                    ? new SwException(ErrorCodes.NotSupported,
                        $"The server's last change in '{entry.Title}' ({what}) left no SOLIDWORKS undo step: {effect}.", hint)
                    : new SwException(ErrorCodes.NotSupported,
                        $"The server's change in '{entry.Title}' before its last {undoFirst} undo step(s) ({what}) left no SOLIDWORKS " +
                        $"undo step: past them {effect}.", $"Pass steps ≤ {undoFirst}. {hint}");
            }
            // S267: the server's own change ended SOLIDWORKS' undo stack (EditUndo2 after a discard took back nothing, S207).
            if (entry.Undo.EndsAt is { } ends && steps > mine)
                throw mine == 0
                    ? new SwException(ErrorCodes.NotSupported,
                        $"SOLIDWORKS' undo stack in '{entry.Title}' ends at this server's {ends}, its last change: it keeps no undo " +
                        "step for it or before it, so there is nothing to undo.",
                        "Make the change again with the sketch and feature tools, or remove a feature with feature_delete.")
                    : SwException.InvalidArgument(
                        $"Only {mine} change(s) by this server are on record in '{entry.Title}': SOLIDWORKS' undo stack ends at " +
                        $"the server's {ends} before them.", $"Pass steps ≤ {mine}.");
            if (mine == 0)
                throw new SwException(ErrorCodes.NotOwned,
                    $"No change by this server is on record in '{entry.Title}' since it was opened or last changed by someone else, " +
                    "so there is nothing of the server's to undo.",
                    "Repair the model with the feature tools instead, or ask the user to undo in SOLIDWORKS.");
            if (steps > mine)
                throw SwException.InvalidArgument(
                    $"Only {mine} change(s) by this server are on record in '{entry.Title}'; undoing {steps} step(s) could revert work that isn't the server's.",
                    $"Pass steps ≤ {mine}.");

            var before = Snapshot.Take(d);
            var namesBefore = before.Features.ToDictionary(kv => kv.Key, kv => SafeName(kv.Value));
            var suppressedBefore = SuppressionMap(d);
            var dimsBefore = DimensionValues(d);
            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false); // the What's Wrong box is modal
            d.EditUndo2(steps);
            var after = Snapshot.Take(d);
            var namesAfter = after.Features.ToDictionary(kv => kv.Key, kv => SafeName(kv.Value));
            var removed = namesBefore.Where(kv => !namesAfter.ContainsKey(kv.Key)).Select(kv => kv.Value).ToList();
            var restored = namesAfter.Where(kv => !namesBefore.ContainsKey(kv.Key)).Select(kv => kv.Value).ToList();
            var renamed = namesAfter.Where(kv => namesBefore.TryGetValue(kv.Key, out var old) && old != kv.Value)
                .Select(kv => $"{namesBefore[kv.Key]} → {kv.Value}").ToList();
            // S114 (c): an undone suppress or dimension removes no feature; name what it changed.
            var toggled = SuppressionMap(d).Where(kv => suppressedBefore.TryGetValue(kv.Key, out var b) && b.Suppressed != kv.Value.Suppressed)
                .Select(kv => kv.Value).ToList();
            var suppressed = toggled.Where(t => t.Suppressed).Select(t => t.Name).ToList();
            var unsuppressed = toggled.Where(t => !t.Suppressed).Select(t => t.Name).ToList();
            var dims = ChangedDimensions(dimsBefore, DimensionValues(d));
            double dv = after.Volume - before.Volume;
            bool geometry = Math.Abs(dv) > VolEps || after.Faces != before.Faces || after.Bodies != before.Bodies;
            if (removed.Count == 0 && restored.Count == 0 && renamed.Count == 0 && toggled.Count == 0 && dims.Count == 0 && !geometry
                && d.GetUpdateStamp() == stamp)
                throw new SwException(ErrorCodes.VerifyFailed, "Nothing changed: SOLIDWORKS had nothing to undo, or the last step can't be undone.",
                    "Check the model with feature_list.");

            if (entry.LastSketch is { } ls && !namesAfter.ContainsValue(ls)) entry.LastSketch = null;
            string? open = null;
            if (d.SketchInEdit() is ISketch sketch)
            {
                open = ((IFeature)sketch).Name;
                entry.ServerSketch = open; // the server's own step was undone, so the sketch is the server's
                entry.SketchOpened = null; // S65 (t): what it held on opening is not known here
                ctx.Warn($"Sketch '{open}' is open again (an undone step was leaving it); finish it with sketch_finish.");
            }
            // The undone steps are no longer the server's to undo; this call itself is no new step (see SwContext.AfterWrite).
            entry.ServerWrites = Math.Max(0, mine - steps);
            entry.ServerWritesStamp = d.GetUpdateStamp();
            entry.Undo.Undone(steps); // S117: a change before the last step undone is the server's last again
            ctx.UndoRecorded();
            bool part = IsPart(d);
            return new UndoResult
            {
                Doc = ctx.Title(d),
                Steps = steps,
                Removed = removed.Count == 0 ? null : removed,
                Restored = restored.Count == 0 ? null : restored,
                Renamed = renamed.Count == 0 ? null : renamed,
                Suppressed = suppressed.Count == 0 ? null : suppressed,
                Unsuppressed = unsuppressed.Count == 0 ? null : unsuppressed,
                Dimensions = dims.Count == 0 ? null : dims,
                VolumeDeltaMm3 = part ? Units.Mm3(dv) : null,
                Model = part ? after.ToState() : null,
                OpenSketch = open,
            };
        }, RunOptions.Write(doc) with { Timeout = LongTimeout }, ct).ConfigureAwait(false);
    }

    // ------------------------------------------------------------------ doc_units_set

    public async Task<UnitsResult> UnitsSetAsync(string? doc, string units, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(units)) throw SwException.InvalidArgument("'units' is required: mmgs, cgs, mks or ips.");
        int want = DocumentService.ParseUnits(units);
        if (want == 0) throw SwException.InvalidArgument($"'{units}' is not a unit system.", "Use mmgs, cgs, mks or ips.");
        return await session.RunAsync("doc_units_set", ctx =>
        {
            var d = ctx.Doc;
            var entry = ctx.DocEntry;
            if (entry.Class != DocClass.Owned)
                throw new SwException(ErrorCodes.NotOwned, $"'{entry.Title}' wasn't created by this server; doc_units_set only changes the server's own documents.",
                    "Ask the user to change the units (Tools > Options > Document Properties > Units).");
            var ext = d.Extension;
            const int pref = (int)swUserPreferenceIntegerValue_e.swUnitSystem;
            const int noOption = (int)swUserPreferenceOption_e.swDetailingNoOptionSpecified;
            int previous = ext.GetUserPreferenceInteger(pref, noOption);
            if (previous == want)
                return new UnitsResult { Doc = ctx.Title(d), Previous = DocumentService.UnitName(previous), Units = DocumentService.UnitName(want) };

            // Bare numbers in equations mean document units: with equations, rebuild and compare every dimension.
            var equations = d.EquationList().Where(e => !e.Suppressed).Select(e => e.Text).ToList();
            var dimsBefore = equations.Count > 0 ? DimensionValues(d) : null;
            ext.SetUserPreferenceInteger(pref, noOption, want);
            int now = ext.GetUserPreferenceInteger(pref, noOption);
            if (now != want)
            {
                ext.SetUserPreferenceInteger(pref, noOption, previous);
                throw new SwException(ErrorCodes.VerifyFailed, $"The unit system reads {DocumentService.UnitName(now)} after setting {DocumentService.UnitName(want)}; it was set back.");
            }
            if (dimsBefore is not null)
            {
                using var prefs = ctx.SystemPrefs();
                prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
                d.EditRebuild3();
                var changed = ChangedDimensions(dimsBefore, DimensionValues(d));
                if (changed.Count > 0)
                {
                    ext.SetUserPreferenceInteger(pref, noOption, previous);
                    d.EditRebuild3();
                    bool back = ChangedDimensions(dimsBefore, DimensionValues(d)).Count == 0 &&
                                ext.GetUserPreferenceInteger(pref, noOption) == previous;
                    throw new SwException(ErrorCodes.NotSupported,
                        $"Switching to {DocumentService.UnitName(want)} changed {Quote(changed, 6)}, because equations use numbers without units " +
                        $"({Quote(equations, 4)}). {(back ? $"Set back to {DocumentService.UnitName(previous)}." : "Setting the units back did not restore every dimension; check the model.")}",
                        "Write units into those equations (e.g. 60mm instead of 60), then retry.");
                }
            }
            ctx.NoUndoStep();
            return new UnitsResult
            {
                Doc = ctx.Title(d),
                Previous = DocumentService.UnitName(previous),
                Units = DocumentService.UnitName(now),
                Changed = true,
                Message = "Only the document's units changed; tool inputs and outputs stay in mm and degrees.",
            };
        }, RunOptions.Write(doc) with { Timeout = LongTimeout }, ct).ConfigureAwait(false);
    }

    /// <summary>Every dimension's system value (m / rad / count), by full name.</summary>
    private static Dictionary<string, double> DimensionValues(IModelDoc2 d)
    {
        var map = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (var f in Tree.WalkAll(d))
        {
            object? dd = f.GetFirstDisplayDimension();
            int guard = 0;
            while (dd is IDisplayDimension disp && guard++ < 500)
            {
                if (disp.GetDimension2(0) is IDimension dim) map.TryAdd(dim.FullName, SystemValue(dim));
                dd = f.GetNextDisplayDimension(disp);
            }
        }
        return map;
    }

    private static List<string> ChangedDimensions(Dictionary<string, double> before, Dictionary<string, double> after) =>
        before.Where(kv => after.TryGetValue(kv.Key, out double v) && Math.Abs(v - kv.Value) > 1e-9 * Math.Max(1, Math.Abs(kv.Value)))
            .Select(kv => FeatureVerifier.ShortName(kv.Key)).ToList();

    // ------------------------------------------------------------------ shared helpers

    private static string RequireName(string? value, string arg) =>
        string.IsNullOrWhiteSpace(value) ? throw SwException.InvalidArgument($"'{arg}' is required.") : value.Trim();

    /// <summary>A feature by name (exact, then case-insensitive); read tools also accept front/top/right.</summary>
    private static IFeature Find(IModelDoc2 d, string name, string arg, bool planeAliases = false)
    {
        var f = EntityResolver.FeatureByName(d, name) ?? (planeAliases ? EntityResolver.StandardPlane(d, name) : null);
        return f ?? throw new SwException(ErrorCodes.EntityNotFound, $"No feature named '{name}' ({arg}).", Suggest(d, name));
    }

    private static string Suggest(IModelDoc2 d, string name)
    {
        var names = Tree.WalkAll(d).Where(f => !Tree.SystemTypes.Contains(f.GetTypeName2())).Select(f => f.Name).Distinct().ToList();
        string stem = name.TrimEnd("0123456789 ".ToCharArray());
        var near = stem.Length == 0 ? [] : names.Where(n => n.Contains(stem, StringComparison.OrdinalIgnoreCase)).Take(6).ToList();
        if (near.Count > 0) return $"Similar names: {string.Join(", ", near)}.";
        return names.Count == 0 ? "The model has no features yet." : $"feature_list shows the names (the newest: {string.Join(", ", names.TakeLast(4))}).";
    }

    /// <summary>
    /// S179 (b): after a rebuild that reported problems, every feature with an error or warning, those from before the call
    /// included; null, with a warning, when none reads one.
    /// </summary>
    internal static List<FeatureError>? ProblemsOfRebuild(SwContext ctx, IModelDoc2 d)
    {
        var list = CollectErrors(d);
        if (list.Count > 0) return list;
        ctx.Warn("The rebuild reported problems, but no feature reads an error or warning; model_review looks further.");
        return null;
    }

    /// <summary>Origin, standard planes and system folders are never deleted, suppressed or used as a rollback position.</summary>
    private static void RefuseSystem(IModelDoc2 d, IFeature f, string what)
    {
        string type = f.GetTypeName2();
        bool standardPlane = type == "RefPlane" &&
                             new[] { "front", "top", "right" }.Any(p => EntityResolver.StandardPlane(d, p) is { } sp && SafeId(sp) == SafeId(f));
        if (Tree.SystemTypes.Contains(type) || type == "OriginProfileFeature" || standardPlane)
            throw SwException.InvalidArgument($"'{f.Name}' ({type}) is a system feature; it can't be {what}.",
                "Pass a modeling feature (feature_list shows them).");
    }

    /// <summary>Rebuilds when SOLIDWORKS reports the model out of date, so a read-back sees the new geometry.</summary>
    internal static void RebuildIfNeeded(IModelDoc2 d)
    {
        int status;
        try { status = d.Extension.NeedsRebuild2; }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { status = -1; }
        if (status != (int)swModelRebuildStatus_e.swModelRebuildStatus_FullyRebuilt) d.EditRebuild3();
    }

    private static void RequireNoOpenSketch(SwContext ctx, IModelDoc2 d, string why)
    {
        if (d.SketchInEdit() is not ISketch open) return;
        string name = ((IFeature)open).Name;
        bool ours = ctx.DocEntry.ServerSketch == name;
        throw new SwException(ErrorCodes.SketchState, $"Sketch '{name}' is open; {why}.",
            ours ? "Finish it with sketch_finish first." : "The user is editing it; ask them to exit the sketch first.");
    }

    private static List<IFeature> DistinctById(IEnumerable<IFeature> features)
    {
        var seen = new HashSet<int>();
        var list = new List<IFeature>();
        foreach (var f in features)
            if (seen.Add(SafeId(f))) list.Add(f);
        return list;
    }

    private static Dictionary<int, int> TreeOrder(IModelDoc2 d)
    {
        var order = new Dictionary<int, int>();
        int i = 0;
        foreach (var f in Tree.WalkAll(d))
            if (SafeId(f) is int id && id >= 0) order.TryAdd(id, i++);
        return order;
    }

    private static Dictionary<int, (string Name, bool Suppressed)> SuppressionMap(IModelDoc2 d)
    {
        var map = new Dictionary<int, (string, bool)>();
        foreach (var f in Tree.WalkAll(d))
        {
            int id = SafeId(f);
            if (id >= 0 && !map.ContainsKey(id) && !Tree.SystemTypes.Contains(f.GetTypeName2())) map[id] = (f.Name, IsSuppressed(f));
        }
        return map;
    }

    internal sealed record ErrorState(string Name, string Type, int Code, bool Warning);

    /// <summary>Features (sub-features included) with a rebuild error or warning, by id.</summary>
    internal static Dictionary<int, ErrorState> ErrorMap(IModelDoc2 d)
    {
        var map = new Dictionary<int, ErrorState>();
        foreach (var f in Tree.WalkAll(d))
        {
            int code;
            bool warn;
            try { code = f.GetErrorCode2(out warn); }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { continue; }
            if (code == 0) continue;
            int id = SafeId(f);
            if (id >= 0) map.TryAdd(id, new ErrorState(f.Name, SafeType(f), code, warn));
        }
        return map;
    }

    /// <summary>
    /// S93: warns "'X' now has rebuild warning|error ..." of each feature whose rebuild state is new or worse since
    /// <paramref name="before"/> (<see cref="NewErrors"/>), wherever in the tree it is. A feature a feature check of this
    /// call deferred (S84 b) and not yet reported is left to <see cref="Verify.FeatureVerifier.ReportWarnings"/>, so none
    /// is named twice. Used by the writes that make no feature of their own (sketch_finish, feature_delete, suppression).
    /// </summary>
    internal static List<FeatureError> WarnNewErrors(SwContext ctx, IModelDoc2 d, Dictionary<int, ErrorState> before)
    {
        var after = ErrorMap(d);
        foreach (var (doc, id) in ctx.DeferredWarnings)
            if (ReferenceEquals(doc, d)) after.Remove(id);
        var errors = NewErrors(before, after);
        foreach (var e in errors)
            ctx.Warn($"'{e.Feature}' now has rebuild {(e.Warning == true ? "warning" : "error")} {e.Code} ({e.Error}){DanglingIn(d, e)}.");
        return errors;
    }

    /// <summary>S154: a sketch's relations SOLIDWORKS knows as dangling, for its rebuild warning ("" for none, or not a sketch).</summary>
    private static string DanglingIn(IModelDoc2 d, FeatureError e)
    {
        if (e.Type is not ("ProfileFeature" or "3DProfileFeature")) return "";
        if (EntityResolver.FeatureByName(d, e.Feature)?.Specific() is not ISketch s) return "";
        var list = SketchRelations.Dangling(s);
        return list.Count == 0 ? "" : $"; dangling relation{(list.Count == 1 ? "" : "s")}, model reference lost: {string.Join("; ", list)}";
    }

    /// <summary>Errors that are new, or got worse (warning → error, another code), since <paramref name="before"/>.</summary>
    internal static List<FeatureError> NewErrors(Dictionary<int, ErrorState> before, Dictionary<int, ErrorState> after) =>
        after.Where(kv => !before.TryGetValue(kv.Key, out var b) || b.Code != kv.Value.Code || (b.Warning && !kv.Value.Warning))
            .Select(kv => ToError(kv.Value)).ToList();

    private static FeatureError ToError(ErrorState e) => new()
    {
        Feature = e.Name,
        Type = e.Type,
        Code = e.Code,
        Error = FeatureVerifier.ErrorName(e.Code, e.Type),
        Warning = e.Warning ? true : null,
    };

    private static bool IsPart(IModelDoc2 d) => d.GetType() == (int)swDocumentTypes_e.swDocPART;

    private static bool IsSuppressed(IFeature f)
    {
        try { return f.IsSuppressed(); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return false; }
    }

    private static bool IsRolledBack(IFeature f)
    {
        try { return f.IsRolledBack(); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return false; }
    }

    private static int SafeId(IFeature f)
    {
        try { return f.GetID(); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return -1; }
    }

    private static string SafeName(IFeature f)
    {
        try { return f.Name ?? ""; }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return ""; }
    }

    private static string SafeType(IFeature f)
    {
        try { return f.GetTypeName2() ?? ""; }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return ""; }
    }

    /// <summary>Reads an optional value: null when this feature type or state doesn't support the getter.</summary>
    private static T? Try<T>(Func<T> read) where T : struct
    {
        try { return read(); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    private static T? TryRef<T>(Func<T?> read) where T : class
    {
        try { return read(); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    private static string? TryS(Func<string?> read) => TryRef(read) is { Length: > 0 } s ? s : null;

    private static double? Mm(double? m) => m is double v && double.IsFinite(v) ? Units.Mm(v) : null;
    private static double? PosMm(double? m) => m is double v && double.IsFinite(v) && v > 0 ? Units.Mm(v) : null;
    private static double? Deg(double? rad) => rad is double v && double.IsFinite(v) ? Units.Deg(v) : null;

    private static IReadOnlyList<string>? NullIfEmpty(IEnumerable<string> items)
    {
        var list = items.Where(s => !string.IsNullOrEmpty(s)).Distinct().ToList();
        return list.Count == 0 ? null : list;
    }

    private static string Quote(IEnumerable<string> names, int max = 6)
    {
        var all = names.ToList();
        string shown = string.Join(", ", all.Take(max).Select(n => $"'{n}'"));
        return all.Count > max ? $"{shown} and {all.Count - max} more" : shown;
    }
}

// ---------------------------------------------------------------------------------------------------- pure logic

/// <summary>
/// The COM-free rules of the feature-management tools. Tested by FeatureManagementLogicTests (in the LiveTests project,
/// which sees Core's internals and the swconst enums; those tests run without SOLIDWORKS).
/// </summary>
internal static class FeatureManagementLogic
{
    /// <summary>
    /// "this" → 1, "all" → 2. The same numbers are swInConfigurationOpts_e (IFeature.SetSuppression2:
    /// swThisConfiguration / swAllConfiguration) and swSetValueInConfiguration_e (IDimension.SetSystemValue3).
    /// </summary>
    public static int ParseConfigs(string? configs) => (configs ?? "this").Trim().ToLowerInvariant() switch
    {
        "this" or "" or "active" => (int)swInConfigurationOpts_e.swThisConfiguration,
        "all" => (int)swInConfigurationOpts_e.swAllConfiguration,
        _ => throw SwException.InvalidArgument($"configs '{configs}' is not supported.", "Use 'this' (the active configuration) or 'all'."),
    };

    public static string ConfigsName(int opt) => opt == (int)swInConfigurationOpts_e.swAllConfiguration ? "all" : "this";

    /// <summary>
    /// S156: an existing linear pattern's instances that formed nothing, named, with the way out: a direction none of
    /// whose instances formed anything runs off the body in SOLIDWORKS' own sense, and its flip runs it the other way.
    /// S166: the spacings the batch set (name, mm before, mm after) are named, and the flip only when it may put the
    /// instances on the body (<see cref="LinearInstances.FlipFits"/>). Null when every instance formed.
    /// </summary>
    public static string? EmptyInstancesWarning(LinearInstances c, IReadOnlyList<(string Name, double From, double To)>? spacings = null)
    {
        if (c.Empty.Count == 0) return null;
        string shown = string.Join(", ", c.Empty.Take(8).Select(e => $"({e.I}, {e.J})")) + (c.Empty.Count > 8 ? $" and {c.Empty.Count - 8} more" : "");
        string grid = c.Count2 > 1 ? $"{c.Count1} x {c.Count2}" : $"{c.Count1}";
        string of = c.Checked < c.Count1 * c.Count2 - 1 ? $" (of {c.Checked} checked)" : "";
        string? lost = c.Lost1 && c.Lost2 ? "directions 1 and 2 run" : c.Lost1 ? "direction 1 runs" : c.Lost2 ? "direction 2 runs" : null;
        string? set = spacings is { Count: > 0 }
            ? " at the spacing set (" + string.Join(", ", spacings.Select(s =>
                  $"'{s.Name}' {s.From.ToString(CultureInfo.InvariantCulture)} to {s.To.ToString(CultureInfo.InvariantCulture)} mm")) + ")"
            : null;
        string back = set is null ? "set the count back" : "set the spacing back or lower it";
        string way = lost is null
            ? $"They fall past the body's edge or merge with it{set}: lower the count or the spacing, or flip the direction."
            : !c.FlipFits
            ? $"{char.ToUpperInvariant(lost[0])}{lost[1..]} off the body in either sense{set}: {back}."
            : $"{char.ToUpperInvariant(lost[0])}{lost[1..]} off the body in SOLIDWORKS' own sense{set}; flipped, it would run the other way: " +
              $"{back}, or feature_delete '{c.Pattern}' and make it again by feature_pattern_linear with the direction's sign " +
              "(+x, -y, ...), which runs it that way (along an edge or face reference only with a count of 2 or more " +
              "there: its instances prove the sense).";
        return $"'{c.Pattern}' ({grid}): instance(s) {shown}{of} formed nothing (no faces where the pattern puts them; " +
               $"counted along direction 1, direction 2, the seed (1, 1)). {way}";
    }

    /// <summary>S156: a count dimension raised (API values) whose rebuild left the part's volume as it was.</summary>
    public static string CountVolumeUnchanged(string name, double from, double to) =>
        $"'{name}' went from {from.ToString(CultureInfo.InvariantCulture)} to {to.ToString(CultureInfo.InvariantCulture)} and the volume " +
        "did not change: the instances added formed nothing (off the body?) or merge with it.";

    /// <summary>swEndConditions_e → the snake_case names feature_extrude uses.</summary>
    public static string EndConditionName(int end) => end switch
    {
        0 => "blind",
        1 => "through_all",
        2 => "through_next",
        3 => "up_to_vertex",
        4 => "up_to_surface",
        5 => "offset_from_surface",
        6 => "mid_plane",
        7 => "up_to_body",
        9 => "through_all_both",
        10 => "up_to_selection",
        11 => "up_to_next",
        _ => end.ToString(CultureInfo.InvariantCulture),
    };

    /// <summary>End conditions whose depth is a length the user gave (blind, mid-plane).</summary>
    public static bool HasDepth(int end) => end is (int)swEndConditions_e.swEndCondBlind or (int)swEndConditions_e.swEndCondMidPlane;

    public static string? RevolveTypeName(int type) => type switch
    {
        0 => "one_direction",
        1 => "mid_plane",
        2 => "two_direction",
        3 => "one_direction_360",
        4 => "mid_plane_360",
        5 => "two_direction_360",
        _ => null,
    };

    public static string? FilletTypeName(int type) => type switch
    {
        0 => "constant_radius",
        1 => "variable_radius",
        2 => "face",
        3 => "full_round",
        _ => null,
    };

    public static string? ChamferTypeName(int type) => type switch
    {
        (int)swChamferType_e.swChamferAngleDistance => "angle_distance",
        (int)swChamferType_e.swChamferDistanceDistance => "distance_distance",
        (int)swChamferType_e.swChamferVertex => "vertex",
        (int)swChamferType_e.swChamferEqualDistance => "equal_distance",
        _ => null,
    };

    /// <summary>swWzdHoleTypes_e → snake_case without the prefix (swHoleBlind → hole_blind).</summary>
    public static string? HoleTypeName(int type) =>
        Enum.IsDefined(typeof(swWzdHoleTypes_e), type) ? Snake(((swWzdHoleTypes_e)type).ToString()[2..]) : null;

    /// <summary>swWzdHoleStandards_e → its name without the prefix (swStandardAnsiMetric → AnsiMetric).</summary>
    public static string? HoleStandardName(int standard) =>
        Enum.IsDefined(typeof(swWzdHoleStandards_e), standard) ? ((swWzdHoleStandards_e)standard).ToString()["swStandard".Length..] : null;

    public static string Snake(string pascal)
    {
        var sb = new System.Text.StringBuilder(pascal.Length + 8);
        for (int i = 0; i < pascal.Length; i++)
        {
            char c = pascal[i];
            if (char.IsUpper(c) && i > 0 && !char.IsUpper(pascal[i - 1])) sb.Append('_');
            sb.Append(char.ToLowerInvariant(c));
        }
        return sb.ToString();
    }

    /// <summary>
    /// mm | deg | count | scalar, by swDimensionParamType_e. scalar: a number without a unit, such as a helix's revolutions
    /// (swDimensionParamTypeUnknown, shown as swScalarDimension; verified on 2023).
    /// </summary>
    public static string UnitOf(int dimType) => dimType switch
    {
        (int)swDimensionParamType_e.swDimensionParamTypeDoubleAngular => "deg",
        (int)swDimensionParamType_e.swDimensionParamTypeInteger => "count",
        (int)swDimensionParamType_e.swDimensionParamTypeUnknown => "scalar",
        _ => "mm",
    };

    /// <summary>A tool value (mm / deg / count / scalar) → the API value (m / rad / count / scalar), validated for the dimension's type; zero: 0 is a value too (a mate's dimension, S324).</summary>
    public static double ToApi(int dimType, double value, string name, bool zero = false)
    {
        if (!double.IsFinite(value)) throw SwException.InvalidArgument($"The value for '{name}' must be a finite number.");
        switch (dimType)
        {
            case (int)swDimensionParamType_e.swDimensionParamTypeDoubleAngular:
                if (value < 0 || (value == 0 && !zero) || value > 360)
                    throw SwException.InvalidArgument($"'{name}' is an angle: the value must be in {(zero ? "[" : "(")}0, 360] degrees (got {Fmt(value)}).");
                return Units.Rad(value);
            case (int)swDimensionParamType_e.swDimensionParamTypeInteger:
                if (value < 1 || Math.Abs(value - Math.Round(value)) > 1e-9)
                    throw SwException.InvalidArgument($"'{name}' is a count: the value must be a whole number ≥ 1 (got {Fmt(value)}).");
                return Math.Round(value);
            case (int)swDimensionParamType_e.swDimensionParamTypeUnknown:
                return value; // no unit: SOLIDWORKS' own status and the read-back judge the range
            default:
                if (value < 0 || (value == 0 && !zero))
                    throw SwException.InvalidArgument($"'{name}' is a length: the value must be {(zero ? ">= 0" : "> 0")} mm (got {Fmt(value)}).",
                        "To flip a direction, use the feature's reverse option instead of a negative value.");
                return Units.M(value);
        }
    }

    /// <summary>An API value → the tool value (mm / deg / count / scalar), rounded like every result.</summary>
    public static double FromApi(int dimType, double api) => !double.IsFinite(api) ? double.NaN : dimType switch
    {
        (int)swDimensionParamType_e.swDimensionParamTypeDoubleAngular => Units.Deg(api),
        (int)swDimensionParamType_e.swDimensionParamTypeInteger => Math.Round(api),
        (int)swDimensionParamType_e.swDimensionParamTypeUnknown => Math.Round(api, 6) + 0.0,
        _ => Units.Mm(api),
    };

    /// <summary>Read-back equality: counts exactly, lengths and angles to 1e-9 (m / rad), relative for large values.</summary>
    public static bool SameApi(int dimType, double actual, double expected)
    {
        if (!double.IsFinite(actual)) return false;
        if (dimType == (int)swDimensionParamType_e.swDimensionParamTypeInteger) return Math.Round(actual) == Math.Round(expected);
        return Math.Abs(actual - expected) <= 1e-9 * Math.Max(1, Math.Abs(expected));
    }

    /// <summary>What an equation assigns: "\"D1@Boss-Extrude1\" = 20mm" → D1@Boss-Extrude1 (null without '=').</summary>
    public static string? EquationTarget(string? equation)
    {
        if (string.IsNullOrWhiteSpace(equation)) return null;
        int eq = equation.IndexOf('=');
        if (eq <= 0) return null;
        string lhs = equation[..eq].Trim();
        if (lhs.Length >= 2 && lhs[0] == '"' && lhs[^1] == '"') lhs = lhs[1..^1].Trim();
        return lhs.Length == 0 ? null : lhs;
    }

    /// <summary>
    /// The equation that assigns a dimension, by the name dimension_set read back or the one it was given (letter case
    /// ignored; a qualified "D1@Boss-Extrude1@cube-1.Part" is a component's, not this document's D1@Boss-Extrude1). Null when
    /// none does.
    /// </summary>
    public static string? EquationOn(IEnumerable<string> equations, params string[] names) =>
        equations.FirstOrDefault(e => EquationTarget(e) is { } t && names.Any(n => string.Equals(t, n.Trim(), StringComparison.OrdinalIgnoreCase)));

    /// <summary>
    /// dimension_list's row for a dimension an equation drives (S95): SOLIDWORKS reads it as driven, which is the flag of a
    /// reference dimension, so the row gives the equation's text instead and no driven flag. Any other row as it is.
    /// </summary>
    public static DimensionInfo WithEquation(DimensionInfo row, IEnumerable<string> equations) =>
        EquationOn(equations, row.Name) is { } equation
            ? new DimensionInfo { Name = row.Name, Value = row.Value, Unit = row.Unit, Equation = equation.Trim(), Tolerance = row.Tolerance, Role = row.Role }
            : row;

    /// <summary>
    /// dimension_set's refusal of a dimension an equation drives (S74): the equation, the names its right-hand side uses, and
    /// the equation_set call that changes it.
    /// </summary>
    public static (string Message, string Hint) EquationDrivenRefusal(string dimension, string equation)
    {
        string text = equation.Trim();
        var uses = EquationText.References(text).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        string usesPart = uses.Count == 0 ? "" : $", which uses {string.Join(", ", uses.Select(u => $"\"{u}\""))}";
        string message = $"'{dimension}' is driven by the equation {text}{usesPart}; the next rebuild would overwrite a direct change.";
        string hint = uses.Count == 0
            ? $"Change the equation: equation_set lhs '{dimension}' with the new expression (equation_delete frees the dimension)."
            : $"Change it with equation_set: lhs '{uses.FirstOrDefault(u => !u.Contains('@')) ?? uses[0]}' for the value the equation " +
              $"uses, or lhs '{dimension}' for a new expression.";
        return (message, hint);
    }

    /// <summary>A usable feature name: trimmed, non-empty, without '@' (it separates dimension names) or quotes.</summary>
    public static string ValidateNewName(string? name, string arg = "newName")
    {
        string n = (name ?? "").Trim();
        if (n.Length == 0) throw SwException.InvalidArgument($"'{arg}' must not be empty.");
        if (n.Length > 200) throw SwException.InvalidArgument($"'{arg}' is {n.Length} characters long (at most 200).");
        if (n.Contains('@')) throw SwException.InvalidArgument($"'{arg}' must not contain '@': it separates the parts of dimension names like D1@Fillet1.");
        if (n.Contains('"') || n.Any(char.IsControl)) throw SwException.InvalidArgument($"'{arg}' must not contain quotes or control characters.");
        return n;
    }

    /// <summary>Trimmed, de-duplicated (case-insensitive) feature names; at least one, at most 100.</summary>
    public static List<string> RequireNames(IReadOnlyList<string>? names, string arg)
    {
        if (names is null || names.Count == 0) throw SwException.InvalidArgument($"'{arg}' must list at least one feature name.");
        if (names.Count > 100) throw SwException.InvalidArgument($"'{arg}' lists {names.Count} features (at most 100 per call).");
        var list = new List<string>();
        foreach (var raw in names)
        {
            string n = raw?.Trim() ?? "";
            if (n.Length == 0) throw SwException.InvalidArgument($"'{arg}' contains an empty name.");
            if (!list.Contains(n, StringComparer.OrdinalIgnoreCase)) list.Add(n);
        }
        return list;
    }

    /// <summary>Checked (name, value) pairs for dimension_set: at least one, names unique (case-insensitive), values finite.</summary>
    public static List<(string Name, double Value)> RequireValues(IReadOnlyList<DimensionValue>? values)
    {
        if (values is null || values.Count == 0)
            throw SwException.InvalidArgument("'values' must contain at least one {name, value}.", "E.g. values:[{name:'D1@Boss-Extrude1', value:30}].");
        if (values.Count > 100) throw SwException.InvalidArgument($"'values' has {values.Count} entries (at most 100 per call).");
        var list = new List<(string, double)>();
        for (int i = 0; i < values.Count; i++)
        {
            var v = values[i] ?? throw SwException.InvalidArgument($"values[{i}] is null.");
            string n = v.Name?.Trim() ?? "";
            if (n.Length == 0) throw SwException.InvalidArgument($"values[{i}].name is empty.");
            if (!double.IsFinite(v.Value)) throw SwException.InvalidArgument($"values[{i}].value must be a finite number.");
            if (list.Any(x => string.Equals(x.Item1, n, StringComparison.OrdinalIgnoreCase)))
                throw SwException.InvalidArgument($"'{n}' is listed twice in 'values'.");
            list.Add((n, v.Value));
        }
        return list;
    }

    /// <summary>
    /// S110: the refusal for a limit mate's nominal outside its limits (values in the dimension's unit), or null when the value
    /// lies inside them (the rejection has another cause).
    /// </summary>
    public static SwException? LimitMateRefusal(string name, double value, double lo, double hi, string unit)
    {
        const double tol = 1e-9;
        if (value >= lo - tol && value <= hi + tol) return null;
        return SwException.InvalidArgument(
            $"'{name}' is a limit mate's nominal: {Fmt(value)} {unit} lies outside its limits {Fmt(lo)} to {Fmt(hi)} {unit}.",
            "Set a value inside the limits, or move the limits first with dimension_tolerance_set (type limit, upper and lower deviations from the nominal).");
    }

    /// <summary>The typed error for a failed IDimension.SetSystemValue3 (swSetValueReturnStatus_e).</summary>
    public static SwException SetValueError(int status, string name, double value, string unit) => status switch
    {
        (int)swSetValueReturnStatus_e.swSetValue_InvalidValue => SwException.InvalidArgument(
            $"SOLIDWORKS rejected {Fmt(value)} {unit} for '{name}' as invalid.", "Use a value that fits the geometry."),
        (int)swSetValueReturnStatus_e.swSetValue_DrivenDimension => SwException.InvalidArgument(
            $"'{name}' is a driven dimension; SOLIDWORKS won't set it.", "Change the driving dimension or the geometry it measures."),
        (int)swSetValueReturnStatus_e.swSetValue_ModelNotLoaded => new SwException(ErrorCodes.NotSupported,
            $"'{name}' belongs to a model that isn't loaded (lightweight or suppressed).", "Resolve or unsuppress it first."),
        (int)swSetValueReturnStatus_e.swSetValue_FrozenFeatureOwner => new SwException(ErrorCodes.NotSupported,
            $"'{name}' belongs to a frozen feature (above the freeze bar).", "Move the freeze bar below that feature first."),
        _ => new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS could not set '{name}' to {Fmt(value)} {unit} (status {status})."),
    };

    private static string Fmt(double v) => v.ToString("0.######", CultureInfo.InvariantCulture);
}
