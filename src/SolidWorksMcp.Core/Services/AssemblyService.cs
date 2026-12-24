using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Prefs;
using SolidWorksMcp.Core.Verify;

namespace SolidWorksMcp.Core.Services;

// ====================================================================== inputs

/// <summary>A rotation for asm_insert and asm_component_move: right-hand rule about an axis in assembly space.</summary>
[Description("{axis:[x,y,z], angleDeg, pointMm?}")]
public sealed class AsmRotation
{
    [Description("Axis direction [x,y,z], assembly space.")]
    public required double[] Axis { get; set; }

    [Description("Degrees, right-hand rule about the axis.")]
    public required double AngleDeg { get; set; }

    [Description("Move only: a point on the axis, mm (default: the component origin).")]
    public double[]? PointMm { get; set; }
}

/// <summary>asm_insert options.</summary>
public sealed record AsmInsertRequest
{
    public string? Doc { get; init; }
    /// <summary>A saved .sldprt/.sldasm, or the handle/title of an open, saved document.</summary>
    public string? Path { get; init; }
    /// <summary>Where the component's origin goes, assembly mm (default [0,0,0]).</summary>
    public double[]? OriginMm { get; init; }
    public AsmRotation? Rotation { get; init; }
    /// <summary>S186: a component, at any level and suppressed or not, whose place in the assembly the new one takes.</summary>
    public string? Like { get; init; }
    public string? Configuration { get; init; }
    /// <summary>null keeps SOLIDWORKS' choice (only the first component is fixed).</summary>
    public bool? Fixed { get; init; }
    public bool KeepOnFailure { get; init; }
}

/// <summary>asm_mate_add options.</summary>
public sealed record AsmMateRequest
{
    public string? Doc { get; init; }
    /// <summary>
    /// coincident | concentric | parallel | perpendicular | tangent | distance | angle | lock | symmetric | width | hinge |
    /// gear | rack_pinion.
    /// </summary>
    public string? Type { get; init; }
    public EntityRef? A { get; init; }
    public EntityRef? B { get; init; }
    /// <summary>width: the first tab face; hinge: the first coincident entity.</summary>
    public EntityRef? C { get; init; }
    /// <summary>width: the second tab face; hinge: the second coincident entity.</summary>
    public EntityRef? D { get; init; }
    /// <summary>symmetric: the symmetry plane.</summary>
    public EntityRef? Plane { get; init; }
    /// <summary>closest | aligned | anti_aligned.</summary>
    public string? Alignment { get; init; } = "closest";
    /// <summary>distance/angle: null keeps the side the component is on (S191); true/false as given.</summary>
    public bool? Flip { get; init; }
    public double? DistanceMm { get; init; }
    public double? AngleDeg { get; init; }
    /// <summary>distance: a limit mate between these (distanceMm is where it starts).</summary>
    public double? MinMm { get; init; }
    public double? MaxMm { get; init; }
    /// <summary>angle: a limit mate between these.</summary>
    public double? MinDeg { get; init; }
    public double? MaxDeg { get; init; }
    /// <summary>gear: [a, b], e.g. tooth counts or pitch diameters (a turns b/a times as fast).</summary>
    public IReadOnlyList<double>? Ratio { get; init; }
    /// <summary>rack_pinion: rack travel per pinion revolution (π × pitch diameter).</summary>
    public double? PitchMm { get; init; }
    public bool KeepOnFailure { get; init; }
    /// <summary>
    /// S229: the assembly configurations the mate is active in: "all" (the default, what SOLIDWORKS does) or "this" (the
    /// active one; suppressed in the others).
    /// </summary>
    public string? Configs { get; init; }
}

/// <summary>asm_component_set options (null = leave as it is).</summary>
public sealed record AsmComponentSetRequest
{
    public string? Doc { get; init; }
    public string? Component { get; init; }
    public bool? Fixed { get; init; }
    public bool? Suppressed { get; init; }
    /// <summary>true resolves a lightweight component (loads its geometry); false makes it lightweight.</summary>
    public bool? Resolved { get; init; }
    public bool? Visible { get; init; }
    public string? Configuration { get; init; }
    /// <summary>A subassembly: true solves it as flexible (its components move by the top assembly's mates), false rigid.</summary>
    public bool? Flexible { get; init; }
    /// <summary>
    /// S253: the assembly configurations Configuration and Suppressed are set in: "this" (the active one, the default) or
    /// "all". With "this" the configurations left otherwise are named in a warning.
    /// </summary>
    public string? Configs { get; init; }
    /// <summary>A part: true locks its external references (it stops following other parts), false unlocks them (S185).</summary>
    public bool? LockExternalRefs { get; init; }
    /// <summary>A virtual component: save it to this file of its own (S186 c); the only change of its call.</summary>
    public string? SaveAs { get; init; }
}

/// <summary>asm_component_move options.</summary>
public sealed record AsmMoveRequest
{
    public string? Doc { get; init; }
    public string? Component { get; init; }
    /// <summary>Relative: the offset; absolute: the new origin (assembly mm).</summary>
    public double[]? TranslateMm { get; init; }
    public AsmRotation? Rotation { get; init; }
    public bool Absolute { get; init; }
}

/// <summary>asm_replace options.</summary>
public sealed record AsmReplaceRequest
{
    public string? Doc { get; init; }
    public string? Component { get; init; }
    public string? Path { get; init; }
    public bool AllInstances { get; init; }
    public bool ReattachMates { get; init; } = true;
    public string? Configuration { get; init; }
}

// ====================================================================== results

/// <summary>One component (mm). <see cref="Rotation"/> rows R with assembly point = R · part point + origin.</summary>
public sealed class AsmComponentInfo
{
    /// <summary>The component name ("bracket-1"; inside a subassembly "sub-1/bracket-1").</summary>
    public required string Name { get; init; }
    public string? Path { get; init; }
    /// <summary>The referenced configuration.</summary>
    public string? Configuration { get; init; }
    /// <summary>IComponent2.IsFixed; a child of flexible subassemblies as its node in the top assembly's tree marks it (S77).</summary>
    public bool Fixed { get; init; }
    /// <summary>resolved | lightweight | suppressed.</summary>
    public required string Suppression { get; init; }
    public bool Visible { get; init; }
    /// <summary>Where the component's origin is, assembly mm.</summary>
    public double[]? OriginMm { get; init; }
    /// <summary>3×3 rows: assembly = R · part + origin (the columns are the component's x, y, z axes in the assembly).</summary>
    public double[][]? Rotation { get; init; }
    /// <summary>The component's bounding box in assembly space.</summary>
    public BoxMm? Box { get; init; }
    /// <summary>
    /// under | fully | over | no_solution | invalid | unknown | autosolve_off (IComponent2.GetConstrainedStatus); a child
    /// of flexible subassemblies as its node in the top assembly's tree marks it (S77).
    /// </summary>
    public string? Constrained { get; init; }
    /// <summary>The number of mates of this assembly that reference the component.</summary>
    public int? Mates { get; init; }
    /// <summary>
    /// S255: the mates of this assembly that reference a component inside it and not itself (a subassembly held by its parts'
    /// faces or planes); left out when there are none.
    /// </summary>
    public int? MatesToChildren { get; init; }
    /// <summary>Subassemblies: the number of child components.</summary>
    public int? Children { get; init; }
    /// <summary>Components inside a subassembly: the parent's name.</summary>
    public string? Parent { get; init; }
    /// <summary>Subassemblies: solved as flexible (true) or rigid (false), IComponent2.Solving; null for a part.</summary>
    public bool? Flexible { get; init; }
}

public sealed class AsmInsertResult : ToolResult
{
    public required AsmComponentInfo Component { get; init; }
    /// <summary>The file inserted.</summary>
    public required string File { get; init; }
    /// <summary>Top-level components after the insert.</summary>
    public int ComponentCount { get; init; }
    public required IReadOnlyList<string> Verified { get; init; }
    public string? Message { get; init; }
}

public sealed class AsmMateEntity
{
    /// <summary>The component it belongs to (null: the assembly's own plane, axis or origin).</summary>
    public string? Component { get; init; }
    /// <summary>point | line | circle | plane | cylinder | sphere | cone | … (IMateEntity2.ReferenceType2); origin for an origin.</summary>
    public required string Kind { get; init; }
    /// <summary>The plane, axis, point or other feature it takes (e.g. "Front Plane"), as its component names it.</summary>
    public string? Name { get; init; }
    /// <summary>The face, edge or vertex it takes: an id as face_list / edge_list / vertex_list give it.</summary>
    public string? Id { get; init; }
    /// <summary>
    /// A point of it, assembly mm (S255): a face's, edge's or vertex's as the listings pick it; else SOLIDWORKS' mate entity
    /// point, for a plane or axis only when it lies on it. Left out when there is none.
    /// </summary>
    public double[]? PickMm { get; init; }
    /// <summary>S219: true when its component is gone from the assembly (no component, nothing it takes); the mate is in error.</summary>
    public bool? Gone { get; init; }
}

public sealed class AsmMateInfo
{
    public required string Name { get; init; }
    /// <summary>coincident | concentric | parallel | perpendicular | tangent | distance | angle | lock | …</summary>
    public required string Type { get; init; }
    public string? Alignment { get; init; }
    public bool? Flipped { get; init; }
    public required IReadOnlyList<AsmMateEntity> Entities { get; init; }
    public double? DistanceMm { get; init; }
    public double? AngleDeg { get; init; }
    /// <summary>The value's dimension (e.g. D1@Distance1), which dimension_set can drive.</summary>
    public string? Dimension { get; init; }
    /// <summary>A limit distance mate's minimum and maximum distance, mm (S111).</summary>
    public double? MinMm { get; init; }
    public double? MaxMm { get; init; }
    /// <summary>A limit angle mate's minimum and maximum angle, degrees (S111).</summary>
    public double? MinDeg { get; init; }
    public double? MaxDeg { get; init; }
    public int? Error { get; init; }
    public string? ErrorName { get; init; }
    public bool? Warning { get; init; }
    public bool? Suppressed { get; init; }
}

public sealed class AsmMateAddResult : ToolResult
{
    public required AsmMateInfo Mate { get; init; }
    /// <summary>The frame of the entities' points: assembly (S255).</summary>
    public string Frame { get; init; } = PointFrame.Assembly;
    public required IReadOnlyList<string> Verified { get; init; }
    /// <summary>The mated components after solving (where they went, fixed, constrained status).</summary>
    public required IReadOnlyList<AsmComponentInfo> Components { get; init; }
    /// <summary>The components the mate moved, by full name: a nested one when it moved in its subassembly (S78 a).</summary>
    public IReadOnlyList<string>? Moved { get; init; }
    /// <summary>
    /// S183: the components whose placement, or whose part's shape (one with in-context features), changed:
    /// at most 20, those worth a warning first; <see cref="ChangesMore"/> counts the rest.
    /// </summary>
    public IReadOnlyList<AsmComponentChange>? Changes { get; init; }
    public int? ChangesMore { get; init; }
    public IReadOnlyList<ResolvedInfo>? Resolved { get; init; }
    /// <summary>all | this (S229).</summary>
    public required string Configs { get; init; }
    /// <summary>The assembly configurations the mate is active in (S229), read back: the active one first.</summary>
    public IReadOnlyList<string>? Configurations { get; init; }
}

public sealed class AsmMateListResult : ToolResult
{
    public required IReadOnlyList<AsmMateInfo> Mates { get; init; }
    /// <summary>The frame of the entities' points: assembly (S255).</summary>
    public string? Frame { get; init; }
    public int Total { get; init; }
    /// <summary>Mates with a rebuild error (not warnings), and those whose component is gone (S219).</summary>
    public int InError { get; init; }
    /// <summary>S300: mates whose error is marked a warning, not counted in <see cref="InError"/>.</summary>
    public int? InWarning { get; init; }
    public bool? Truncated { get; init; }
}

public sealed class AsmComponentListResult : ToolResult
{
    public required IReadOnlyList<AsmComponentInfo> Components { get; init; }
    /// <summary>Every component at the levels read, filtered or not.</summary>
    public int Total { get; init; }
    /// <summary>With a filter (name, unconstrained): the components it kept, of which this page is a part (S149 c).</summary>
    public int? Matched { get; init; }
    public bool? Truncated { get; init; }
    /// <summary>
    /// S219 (b): true when doc_open left the assembly waiting for a rebuild and nothing changed it since, so each
    /// 'constrained' is SOLIDWORKS' of before it (a warning names what waits and doc_rebuild).
    /// </summary>
    public bool? ReadBeforeRebuild { get; init; }
}

/// <summary>The settable state of a component (asm_component_set returns it as 'previous').</summary>
public sealed class AsmComponentState
{
    public bool Fixed { get; init; }
    public required string Suppression { get; init; }
    public bool Visible { get; init; }
    public string? Configuration { get; init; }
    /// <summary>Subassemblies only (null for a part).</summary>
    public bool? Flexible { get; init; }
}

public sealed class AsmComponentSetResult : ToolResult
{
    public required AsmComponentInfo Component { get; init; }
    public required AsmComponentState Previous { get; init; }
    public required IReadOnlyList<string> Changed { get; init; }
    /// <summary>this | all (S253).</summary>
    public required string Configs { get; init; }
    /// <summary>The assembly configurations the call wrote (S253): the active one with configs 'this', each one with 'all'.</summary>
    public IReadOnlyList<string>? Configurations { get; init; }
    /// <summary>With lockExternalRefs: every external reference of the part, read after the change (S185).</summary>
    public IReadOnlyList<ExternalReferenceInfo>? ExternalReferences { get; init; }
    /// <summary>With saveAs: the file written (S186).</summary>
    public string? SavedTo { get; init; }
}

public sealed class AsmMoveResult : ToolResult
{
    public required AsmComponentInfo Component { get; init; }
    public required double[] PreviousOriginMm { get; init; }
    public required double[][] PreviousRotation { get; init; }
    /// <summary>How far the origin moved, [dx, dy, dz] mm.</summary>
    public required double[] TranslationMm { get; init; }
    /// <summary>The angle of the orientation change.</summary>
    public double RotatedDeg { get; init; }
    /// <summary>
    /// S183: the components whose placement (but the one moved), or whose part's shape, changed:
    /// at most 20, those worth a warning first; <see cref="ChangesMore"/> counts the rest.
    /// </summary>
    public IReadOnlyList<AsmComponentChange>? Changes { get; init; }
    public int? ChangesMore { get; init; }
    public required IReadOnlyList<string> Verified { get; init; }
}

public sealed class AsmInterference
{
    public required IReadOnlyList<string> Components { get; init; }
    public double VolumeMm3 { get; init; }
    /// <summary>The center of the overlap's bounding box, assembly mm (when SOLIDWORKS gives the overlap body).</summary>
    public double[]? CenterMm { get; init; }
    /// <summary>S210 (d): the overlap's box, assembly mm; absent for a pair that only touches, whose place is its center.</summary>
    public BoxMm? Box { get; init; }
    /// <summary>
    /// S194: true when a body of the pair is hidden in its part, or a component of it (or a subassembly above it) is hidden in
    /// the assembly, so the overlap is of something not shown; absent otherwise.
    /// </summary>
    public bool? Hidden { get; init; }
}

/// <summary>S208: what SOLIDWORKS listed in the whole assembly, beside a result limited to the components named.</summary>
public sealed class AsmInterferenceTotals
{
    public int Listed { get; init; }
    public int Overlapping { get; init; }
    public int? Touching { get; init; }
}

public sealed class AsmInterferenceResult : ToolResult
{
    /// <summary>The pairs given below: those SOLIDWORKS listed, less those the components filter left out.</summary>
    public int Count { get; init; }
    /// <summary>
    /// The pairs SOLIDWORKS listed (IInterferenceDetectionMgr.GetInterferences); with components named, those the filter
    /// kept (S208), the whole assembly's in <see cref="Whole"/>.
    /// </summary>
    public int Listed { get; init; }
    /// <summary>Of those listed: pairs whose bodies overlap (volume above 0).</summary>
    public int Overlapping { get; init; }
    /// <summary>Of those listed, with includeCoincident: pairs that only touch (0 mm³, faces in contact).</summary>
    public int? Touching { get; init; }
    /// <summary>S208: with components named, what SOLIDWORKS listed in the whole assembly.</summary>
    public AsmInterferenceTotals? Whole { get; init; }
    public double TotalVolumeMm3 { get; init; }
    /// <summary>The frame of the pairs' centers and boxes: assembly (S210 (d)); absent when no pair is given.</summary>
    public string? Frame { get; init; }
    public required IReadOnlyList<AsmInterference> Interferences { get; init; }
    /// <summary>
    /// S208: with several components named, the pairs that involve only one of them (a named one against one not named),
    /// not counted in <see cref="Count"/>: a clash with the rest of the assembly.
    /// </summary>
    public IReadOnlyList<AsmInterference>? WithOthers { get; init; }
    /// <summary>The components the report is limited to (null: the whole assembly).</summary>
    public IReadOnlyList<string>? Among { get; init; }
    public bool IncludeCoincident { get; init; }
    /// <summary>
    /// S209: true when the assembly was rebuilt before the check (as doc_rebuild {force}); false when it was not the
    /// server's to rebuild (the result then warns that the geometry may be older than its parts).
    /// </summary>
    public bool? Rebuilt { get; init; }
    /// <summary>Other open documents the rebuild left unsaved (clean before it) that the server may save: owned, adopted.</summary>
    public IReadOnlyList<string>? LeftDirtyOwned { get; init; }
    /// <summary>
    /// Other open documents the rebuild left unsaved that are the user's or read-only: not the server's to save. The first
    /// five (S149 c); <see cref="LeftDirtyForeignCount"/> counts them all.
    /// </summary>
    public IReadOnlyList<string>? LeftDirtyForeign { get; init; }
    public int? LeftDirtyForeignCount { get; init; }
    public IReadOnlyList<string>? Checks { get; init; }
}

public sealed class AsmReplaced
{
    public required string From { get; init; }
    public required string To { get; init; }
}

public sealed class AsmReplaceResult : ToolResult
{
    public required IReadOnlyList<AsmReplaced> Replaced { get; init; }
    public required string OldPath { get; init; }
    public required string NewPath { get; init; }
    public required IReadOnlyList<AsmComponentInfo> Components { get; init; }
    /// <summary>S259: the mates SOLIDWORKS lost that were taken to the face at the same place of the new part, and hold.</summary>
    public IReadOnlyList<string>? MatesRepointed { get; init; }
    /// <summary>Mates with an error or warning after the replacement.</summary>
    public required IReadOnlyList<AsmMateInfo> MatesInError { get; init; }
    /// <summary>The frame of those mates' points: assembly (S255).</summary>
    public string? Frame { get; init; }
    public required IReadOnlyList<string> Verified { get; init; }
}

// ====================================================================== service

/// <summary>
/// Assemblies (DESIGN §4.9): inserting, placing, mating, listing, setting, moving and replacing components, and
/// interference detection. Component bodies report part-space geometry (api notes §8), so geometry is mapped through
/// IComponent2.Transform2 — always with SOLIDWORKS' own math (MathPoint/MathVector.MultiplyTransform and
/// MathUtility.ComposeTransform), so no result depends on the unverified row/column layout of ArrayData. Every change
/// is read back; a mate is checked against its geometric intent and deleted (and the components moved back) when it
/// doesn't match.
/// </summary>
public sealed partial class AssemblyService(SwSession session)
{
    private const double PosTol = 1e-6;  // m: positions read back (component origins, mate geometry)
    private const double AxisTol = 1e-7; // unit-vector difference for axes read back (0.1 µrad)
    private const int MateMark = 1;      // AddMate5: both entities on mark 1 (VERIFIED)

    private static readonly EntityKind[] MateKinds =
        [EntityKind.Face, EntityKind.Edge, EntityKind.Vertex, EntityKind.Plane, EntityKind.Axis, EntityKind.Point, EntityKind.Origin];

    private TimeSpan Long(double seconds) => TimeSpan.FromSeconds(Math.Max(session.Options.DefaultTimeout.TotalSeconds, seconds));

    // ================================================================== asm_insert

    public Task<AsmInsertResult> InsertAsync(AsmInsertRequest q, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(q.Path))
            throw SwException.InvalidArgument("'path' is required: a saved .sldprt/.sldasm, or the handle of an open, saved document.",
                "Save a new part first with doc_save {mode:'as', path:'name.sldprt'}.");
        if (Clean(q.Like) is not null && (q.OriginMm is not null || q.Rotation is not null))
            throw SwException.InvalidArgument("'like' gives the origin and the orientation; it does not go with originMm or rotation.",
                "Pass 'like' alone, or originMm and rotation (asm_component_list reads a component's).");
        var origin = q.OriginMm is null ? Vec3.Zero : Units.PointM(q.OriginMm, "originMm");
        var rot = RotationOf(q.Rotation, "rotation", "asm_insert rotates about the component origin; asm_component_move takes pointMm.");
        return session.RunAsync("asm_insert", ctx => Insert(ctx, q, origin, rot?.R ?? AsmMath.Identity, Clean(q.Configuration)),
            RunOptions.Write(q.Doc) with { Timeout = Long(120) }, ct);
    }

    private static AsmInsertResult Insert(SwContext ctx, AsmInsertRequest q, Vec3 origin, double[] rot, string? config)
    {
        var asm = ctx.Assembly();
        var d = (IModelDoc2)asm;
        NoOpenSketch(d);
        string? likeCheck = null;
        if (Clean(q.Like) is string likeName)
        {
            // S186: Transform2 of a nested component is its place in this assembly, not in its parent, and a suppressed one's
            // follows its subassembly (VERIFIED).
            var like = EntityResolver.Component(asm, likeName);
            var at = FrameOf(ctx, like);
            string state = AsmParse.SuppressionName(like.GetSuppression2());
            if (at.Raw.Length < 12)
                throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS gave no placement for '{like.Name2}' ({state}).", "Pass originMm and rotation.");
            (origin, rot) = (at.Origin, at.R);
            likeCheck = $"placed as '{like.Name2}' ({state}) is in this assembly";
        }
        var file = ResolveFile(ctx, q.Path!, "path", step: true);
        if (SamePath(file.Full, DocumentRegistry.SafePath(d)))
            throw SwException.InvalidArgument("An assembly can't contain itself.", "Insert a part or another assembly.");
        if (file.Step && config is not null)
            throw SwException.InvalidArgument("A STEP has no configurations; omit 'configuration'.");
        config = file.Step ? null : MatchConfig(ctx, file, config);
        if (file.Open is IModelDoc2 open && Safe(() => open.GetSaveFlag(), false))
            ctx.Warn($"'{ctx.Title(open)}' has unsaved changes: the assembly shows them, but its file doesn't have them until it is saved (doc_save).");

        using var prefs = ctx.SystemPrefs();
        prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
        int before = asm.GetComponentCount(true);
        IComponent2? added;
        string? retitled = null;
        if (file.Step)
        {
            added = InsertStep(ctx, asm, file.Full, origin, prefs);
        }
        else
        {
            var openBefore = ctx.App.Documents();
            var opened = EnsureLoaded(ctx, d, file, prefs);
            try
            {
                // AddComponent5 puts the component's bounding-box center at (x, y, z) (VERIFIED); the exact placement follows.
                IComponent2? Add() => asm.AddComponent5(file.Full, (int)swAddComponentConfigOptions_e.swAddComponentConfigOptions_CurrentSelectedConfig,
                    "", false, config ?? "", origin.X, origin.Y, origin.Z);
                added = Add();
                if (added is null && DocumentRegistry.SafePath(d).Length == 0 && asm.GetComponentCount(true) == before)
                    added = AddRetitled(ctx, d, Add, out retitled);
            }
            finally
            {
                CloseLoaded(ctx, d, opened);
            }
            if (added is not null) ctx.Documents.LoadedByCall(ctx.App.Documents(), openBefore); // S306
        }
        int after = asm.GetComponentCount(true);
        IComponent2 c = added ?? throw new SwException(ErrorCodes.FeatureFailed,
            $"asm_insert: SOLIDWORKS did not insert '{file.Full}'" + (after > before ? $" ({after - before} component(s) appeared anyway; see asm_component_list)." : "."),
            "Check that the file opens in SOLIDWORKS (doc_open) and is not this assembly's parent.");

        string name = c.Name2;
        var checks = new List<string>();
        bool solidworksFixed = false;
        try
        {
            if (after != before + 1)
                throw new SwException(ErrorCodes.VerifyFailed, $"the component count went from {before} to {after}, not {before + 1}.");
            checks.Add($"component count {before} → {after}");
            if (retitled is not null)
                checks.Add($"SOLIDWORKS refuses a part made in the context of an assembly named '{retitled}' while this one is unsaved under that title: " +
                           "added under a temporary title, the title then put back");
            if (file.Step) StepChecks(ctx, c, file.Full, checks);

            string? got = Safe<string?>(() => c.ReferencedConfiguration, null);
            if (config is not null && !Eq(got, config))
            {
                c.ReferencedConfiguration = config;
                d.EditRebuild3();
                got = c.ReferencedConfiguration;
                if (!Eq(got, config))
                    throw new SwException(ErrorCodes.VerifyFailed, $"'{name}' uses configuration '{got}', not '{config}'.");
            }
            if (!string.IsNullOrEmpty(got)) checks.Add($"configuration '{got}'");

            // The first component is fixed automatically (VERIFIED). A fixed component may ignore a new transform, so it is
            // floated while it is placed and fixed again afterwards.
            bool fixedNow = c.IsFixed();
            solidworksFixed = fixedNow && q.Fixed is null;
            bool wantFixed = q.Fixed ?? fixedNow;
            if (fixedNow)
            {
                try { SetFixed(d, asm, c, false); }
                catch (SwException ex) { ctx.Warn($"Could not float '{name}' to place it ({ex.Message}); placing it as it is."); }
            }
            var (x, y, z) = AsmMath.Axes(rot);
            var frame = Place(ctx, c, new Frame(origin, x, y, z, []), checks, allowSolve: true);
            if (likeCheck is not null) checks.Add(likeCheck);
            checks.Add($"origin read back at [{Pt(frame.Origin)}] mm (within {Units.Mm(PosTol)} mm)");
            checks.Add($"axes read back: x → [{Dir(frame.X)}], y → [{Dir(frame.Y)}], z → [{Dir(frame.Z)}]");
            if (c.IsFixed() != wantFixed)
            {
                try { SetFixed(d, asm, c, wantFixed); }
                catch (SwException) when (q.Fixed is null)
                {
                    ctx.Warn($"'{name}' was fixed by SOLIDWORKS but could not be fixed again after placing it; it is floating.");
                    solidworksFixed = false;
                }
            }
            checks.Add(c.IsFixed() ? "fixed" : "floating");
        }
        catch (Exception ex) when (ex is SwException || (ex is COMException && !ComArgs.IsDisconnect(ex)))
        {
            // Anything after the component went in (a wrong placement, a configuration, a COM error) removes it again.
            string tail = q.KeepOnFailure ? "The component was kept (keepOnFailure)." : RemoveComponent(d, asm, c, before);
            var sw = ex as SwException;
            throw new SwException(sw?.Code ?? ErrorCodes.Internal, $"asm_insert: {(sw is null ? $"{ex.GetType().Name}: " : "")}{ex.Message} {tail}",
                sw?.Hint ?? "Check the file, the configuration and that nothing (mates, a fixed state) holds the component.", ex);
        }
        if (Files.StoredReferences.Warning(ComponentFiles.Inside(ctx, c)) is { } other) ctx.Warn(other); // S211
        d.GraphicsRedraw2();
        return new AsmInsertResult
        {
            Doc = ctx.Title(d),
            Component = Info(ctx, c, MateCounts(d)),
            File = file.Full,
            ComponentCount = after,
            Verified = checks,
            Message = string.Join(" ", new[]
            {
                file.Step
                    ? $"'{name}' is linked to '{System.IO.Path.GetFileName(file.Full)}' by 3D Interconnect; its part '{CompPath(c)}' " +
                      (System.IO.File.Exists(CompPath(c)) ? "is written beside the STEP." : "is not written until the assembly is saved.")
                    : null,
                solidworksFixed
                    ? $"SOLIDWORKS fixed '{name}' (the first component of an assembly is fixed); asm_component_set {{component:'{name}', fixed:false}} floats it."
                    : null,
            }.OfType<string>()) is { Length: > 0 } msg ? msg : null,
        };
    }

    /// <summary>
    /// A STEP goes in through 3D Interconnect (S61 a, VERIFIED 2026-11-16 on 2023 SP3): IAssemblyDoc.InsertImportedComponent
    /// with the preference on gives a component linked to the file (an MBimport feature, Is3DInterconnectFeature); with it
    /// off it returns 1 and nothing; AddComponent5 of a STEP returns null either way. Its part is named
    /// "&lt;step file name&gt;.SLDPRT" in SOLIDWORKS' working directory and not written until saved, so the working directory
    /// is the STEP's folder for the call. Both preferences and the working directory are restored.
    /// </summary>
    private static IComponent2 InsertStep(SwContext ctx, IAssemblyDoc asm, string step, Vec3 origin, PreferenceScope prefs)
    {
        // S5, S305: refused before anything is made. The component of an assembly STEP never passed StepChecks (its bodies are
        // its children's), and left its documents open and a file on disk.
        if (StepSchema.HasStructureInFile(step))
            throw new SwException(ErrorCodes.NotSupported,
                $"'{System.IO.Path.GetFileName(step)}' holds an assembly: SOLIDWORKS puts every part of such a STEP at the origin, unturned, when it goes in as a component.",
                "doc_open the STEP, check its places (its warnings say what can be wrong), doc_save {mode:'as'} it as a .sldasm, then asm_insert that file.");
        string partFile = step + ".SLDPRT";
        bool onDisk = System.IO.File.Exists(partFile) && !ctx.Paths.IsAsWritten(partFile); // S307: changed since is not ours
        if (onDisk || ctx.App.Documents().Any(x => SamePath(DocumentRegistry.SafePath(x), partFile) && !ctx.Documents.IsOwned(x)))
            throw new SwException(ErrorCodes.IoError,
                $"'{partFile}' is {(onDisk ? "on disk and this server did not write it, or it was changed since" : "open and not this server's")}: SOLIDWORKS gives the STEP's part that very path, and the assembly's save would write over it.",
                "If it is this STEP's part, asm_insert the .SLDPRT itself; else insert a copy of the STEP under another name or in another folder.");
        prefs.Toggle(SystemPrefIds.Enable3DInterconnect, true)
             .Toggle(SystemPrefIds.ImportAutoRunDiagnostics, false)
             .Toggle(SystemPrefIds.ImportNeutralRunDiagnostics, false);
        string cwd = ctx.App.GetCurrentWorkingDirectory() ?? "";
        ctx.App.SetCurrentWorkingDirectory(System.IO.Path.GetDirectoryName(step)!);
        int ret;
        object? comp;
        try
        {
            ret = asm.InsertImportedComponent(step, origin.X, origin.Y, origin.Z, out comp);
        }
        finally
        {
            if (cwd.Length > 0) ctx.App.SetCurrentWorkingDirectory(cwd);
        }
        if (ret != 0 || comp is not IComponent2 c)
            throw new SwException(ErrorCodes.FeatureFailed,
                $"asm_insert: SOLIDWORKS did not insert '{step}' through 3D Interconnect (InsertImportedComponent returned {ret}).",
                "The way round: doc_open the STEP (translated, not linked), doc_save it as a .sldprt, and asm_insert that file.");
        // The part the insert made (no file yet) is the server's, so doc_save and doc_close can act on it (S61 a).
        if (c.GetModelDoc2() is IModelDoc2 part && CompPath(c) is { Length: > 0 } file && !System.IO.File.Exists(file))
        {
            ctx.Documents.SetImported(part, $"created by inserting {System.IO.Path.GetFileName(step)}");
            c = WriteAndRepoint(ctx, asm, c, part, file);
        }
        return c;
    }

    /// <summary>
    /// S61 (a), VERIFIED 2026-11-21 on 2023 SP3: a 3D Interconnect component inserted after another component is not among
    /// the assembly's references (IModelDoc2.GetDependencies2 leaves it out), and the saved assembly stores its part in
    /// the assembly's own folder, written beside the STEP before or after the save alike: reopened, it is suppressed and
    /// missing. A component of the part written to disk is a plain reference and resolves. So the part is written at once
    /// and the linked component replaced by a component of that file (added first, then the linked one deleted; there are
    /// no mates yet), its transform and fixed state kept. The part keeps its link to the STEP (its MBimport feature).
    /// A write refused (the path policy) leaves the linked component, with a warning.
    /// </summary>
    private static IComponent2 WriteAndRepoint(SwContext ctx, IAssemblyDoc asm, IComponent2 c, IModelDoc2 part, string file)
    {
        var d = (IModelDoc2)asm;
        string lost = $"'{c.Name2}' may be missing when the assembly is reopened";
        if (DocumentService.TryWrite(ctx, part, file) is { } why)
        {
            ctx.Warn($"Could not write '{file}' ({why}): {lost}.");
            return c;
        }
        MathTransform xf = c.Transform2;
        bool wasFixed = c.IsFixed();
        d.ClearSelection2(true);
        bool deleted = SelectComponent(d, c, false, 0) && d.Extension.DeleteSelection2(0);
        d.ClearSelection2(true);
        if (!deleted)
        {
            ctx.Warn($"Wrote '{file}', but the linked component could not be deleted in favour of it: {lost}.");
            return c;
        }
        var n = asm.AddComponent5(file, (int)swAddComponentConfigOptions_e.swAddComponentConfigOptions_CurrentSelectedConfig, "", false, "", 0, 0, 0);
        if (n is null || !SamePath(CompPath(n), file))
            throw new SwException(ErrorCodes.FeatureFailed,
                $"asm_insert: the linked component of the STEP was deleted to be replaced by its written part '{file}', and SOLIDWORKS did not add that part; the assembly is as it was.",
                "asm_insert the written .SLDPRT itself.");
        n.Transform2 = xf;
        if (wasFixed && !n.IsFixed()) SetFixed(d, asm, n, true);
        if (n.GetModelDoc2() is IModelDoc2 m) ctx.Documents.SetClass(m, DocClass.Owned, $"written by inserting {System.IO.Path.GetFileName(file)}");
        return n;
    }

    /// <summary>A STEP component's bodies, volume and link, read back (the import may bring surfaces only, S5).</summary>
    private static void StepChecks(SwContext ctx, IComponent2 c, string step, List<string> checks)
    {
        var solids = c.Bodies(swBodyType_e.swSolidBody);
        int sheets = c.Bodies(swBodyType_e.swSheetBody).Count;
        if (solids.Count + sheets == 0)
            throw new SwException(ErrorCodes.VerifyFailed, $"'{c.Name2}' has no bodies: nothing usable came in from the STEP.",
                "Check the STEP (doc_open shows what it holds).");
        double volume = solids.Sum(b => b.MassOfBody() is { Length: > 3 } mp ? mp[3] : 0);
        checks.Add((solids.Count > 0 ? $"{solids.Count} solid bod{(solids.Count == 1 ? "y" : "ies")} ({Units.Mm3(volume):0.###} mm³)" : "no solid body") +
                   (sheets > 0 ? $", {sheets} surface bod{(sheets == 1 ? "y" : "ies")}" : ""));
        if (solids.Count == 0)
            ctx.Warn($"'{c.Name2}' came in as {sheets} surface bod{(sheets == 1 ? "y" : "ies")} and no solid: it has no mass or volume.");
        string file = System.IO.Path.GetFileName(step);
        var link = c.GetModelDoc2() is IModelDoc2 md ? Tree.Walk(md).FirstOrDefault(f => Safe(() => f.Is3DInterconnectFeature, false)) : null;
        if (link is not null)
            checks.Add($"linked to '{file}' by 3D Interconnect (feature '{link.Name}')");
        else
            ctx.Warn($"No 3D Interconnect feature was found in '{c.Name2}': it may not follow changes to '{file}'.");
    }

    // ================================================================== asm_mate_add

    public Task<AsmMateAddResult> MateAddAsync(AsmMateRequest q, CancellationToken ct = default)
    {
        var (type, typeName) = AsmParse.MateType(q.Type);
        var (align, _) = AsmParse.Alignment(q.Alignment);
        var spec = MateSpecOf(typeName, q);
        if (q.A is null || q.B is null)
            throw SwException.InvalidArgument("'a' and 'b' are required: the two entities to mate.",
                "E.g. a:{component:'base-1', name:'top'}, b:{component:'lid-1', name:'top'}; faces: {component:'lid-1', at:[x,y,z]} (part mm).");
        bool all = FeatureManagementLogic.ParseConfigs(q.Configs ?? "all") == (int)swInConfigurationOpts_e.swAllConfiguration;
        return session.RunAsync("asm_mate_add", ctx => MateAdd(ctx, q, type, typeName, align, spec, all),
            RunOptions.Write(q.Doc) with { Timeout = Long(90) }, ct);
    }

    /// <summary>The validated numbers of a mate (m, rad); Limits marks a limit distance or angle mate.</summary>
    private sealed record MateSpec(double Dist, double Ang, double MinD, double MaxD, double MinA, double MaxA, double[] Ratio, double Pitch, bool Limits);

    /// <summary>One try of asm_mate_add: the mates it made, the main one, what was checked and found, warnings held back.</summary>
    private sealed class MateTry(List<MateFeat> created, MateFeat main, int status)
    {
        public List<MateFeat> Created { get; } = created;
        public MateFeat Main { get; } = main;
        public int Status { get; } = status;
        public List<string> Checks { get; } = [];
        public List<string> Warnings { get; } = [];
        public string? Problem { get; set; }
        public string Code { get; set; } = ErrorCodes.VerifyFailed;
        public (string Line, string? Warning, bool Crossed)? Side { get; set; }
    }

    private static MateSpec MateSpecOf(string t, AsmMateRequest q)
    {
        void Only(string what, bool given, params string[] types)
        {
            if (given && !types.Contains(t))
                throw SwException.InvalidArgument($"'{what}' only applies to type {string.Join(" or ", types)} (got '{t}').");
        }
        Only("c", q.C is not null, "width", "hinge");
        Only("d", q.D is not null, "width", "hinge");
        Only("plane", q.Plane is not null, "symmetric");
        Only("distanceMm", q.DistanceMm is not null, "distance");
        Only("angleDeg", q.AngleDeg is not null, "angle");
        Only("minMm", q.MinMm is not null, "distance");
        Only("maxMm", q.MaxMm is not null, "distance");
        Only("minDeg", q.MinDeg is not null, "angle");
        Only("maxDeg", q.MaxDeg is not null, "angle");
        Only("ratio", q.Ratio is not null, "gear");
        Only("pitchMm", q.PitchMm is not null, "rack_pinion");
        double dist = 0, ang = 0, minD = 0, maxD = 0, minA = 0, maxA = 0, pitch = 0;
        double[] ratio = [];
        bool limits = false;
        switch (t)
        {
            case "distance":
            {
                // S324: SOLIDWORKS takes 0 too, and keeps the dimension that an equation can drive away from it later.
                if (q.DistanceMm is not double dm || !double.IsFinite(dm) || dm < 0)
                    throw SwException.InvalidArgument("type 'distance' needs distanceMm of 0 or more.", "For the other side of b use flip, not a negative distance.");
                dist = Units.M(dm);
                if (q.MinMm is not null || q.MaxMm is not null)
                {
                    if (q.MinMm is not double lo || q.MaxMm is not double hi || !double.IsFinite(lo) || !double.IsFinite(hi) || lo < 0 || lo >= hi)
                        throw SwException.InvalidArgument("A limit distance needs minMm and maxMm with 0 <= minMm < maxMm.");
                    if (dm < lo || dm > hi) throw SwException.InvalidArgument($"distanceMm {dm} must lie between minMm {lo} and maxMm {hi} (where the mate starts).");
                    (minD, maxD, limits) = (Units.M(lo), Units.M(hi), true);
                }
                break;
            }
            case "angle":
            {
                if (q.AngleDeg is not double ad || !double.IsFinite(ad) || ad <= 0 || ad > 180)
                    throw SwException.InvalidArgument("type 'angle' needs angleDeg greater than 0 and at most 180.", "For 0° use type 'parallel'.");
                ang = Units.Rad(ad);
                if (q.MinDeg is not null || q.MaxDeg is not null)
                {
                    if (q.MinDeg is not double lo || q.MaxDeg is not double hi || !double.IsFinite(lo) || !double.IsFinite(hi) || lo < 0 || lo >= hi || hi > 180)
                        throw SwException.InvalidArgument("A limit angle needs minDeg and maxDeg with 0 <= minDeg < maxDeg <= 180.");
                    if (ad < lo || ad > hi) throw SwException.InvalidArgument($"angleDeg {ad} must lie between minDeg {lo} and maxDeg {hi}.");
                    (minA, maxA, limits) = (Units.Rad(lo), Units.Rad(hi), true);
                }
                break;
            }
            case "width" or "hinge":
                if (q.C is null || q.D is null)
                    throw SwException.InvalidArgument(t == "width"
                        ? "type 'width' needs a, b (the two width faces) and c, d (the two tab faces between them)."
                        : "type 'hinge' needs a, b (round faces or axes to make concentric) and c, d (planar faces to make coincident).");
                break;
            case "symmetric":
                if (q.Plane is null) throw SwException.InvalidArgument("type 'symmetric' needs 'plane': the symmetry plane, e.g. {name:'right'}.");
                break;
            case "gear":
                if (q.Ratio is not { Count: 2 } r || r.Any(v => !double.IsFinite(v) || v <= 0))
                    throw SwException.InvalidArgument("type 'gear' needs ratio [a, b]: two positive numbers, e.g. the tooth counts [20, 40].");
                ratio = [q.Ratio[0], q.Ratio[1]];
                break;
            case "rack_pinion":
                if (q.PitchMm is not double p || !double.IsFinite(p) || p <= 0)
                    throw SwException.InvalidArgument("type 'rack_pinion' needs pitchMm: how far the rack travels per pinion revolution (π × pitch diameter).");
                pitch = Units.M(p);
                break;
        }
        return new MateSpec(dist, ang, minD, maxD, minA, maxA, ratio, pitch, limits);
    }

    private static AsmMateAddResult MateAdd(SwContext ctx, AsmMateRequest q, int type, string typeName, int align, MateSpec spec, bool all)
    {
        var asm = ctx.Assembly();
        var d = (IModelDoc2)asm;
        NoOpenSketch(d);
        bool isLock = typeName == "lock";
        var a = ResolveMateRef(ctx, d, asm, q.A!, "a", isLock);
        var b = ResolveMateRef(ctx, d, asm, q.B!, "b", isLock);
        MateRef? mc = q.C is null ? null : ResolveMateRef(ctx, d, asm, q.C, "c", false);
        MateRef? md = q.D is null ? null : ResolveMateRef(ctx, d, asm, q.D, "d", false);
        MateRef? mp = q.Plane is null ? null : ResolveMateRef(ctx, d, asm, q.Plane, "plane", false);
        bool byData = AsmParse.ByData(typeName, spec.Limits);
        bool axisLimits = false;
        if (byData && new[] { a, b, mc, md, mp }.Any(x => x?.R.Obj is FaceAxis))
        {
            // S243: CreateMate takes no face's axis (VERIFIED: "entities that can't take this mate"). AddMate5 makes the limit
            // mates of one; the other types run on the axis of a round face when given the face.
            if (spec.Limits) (byData, axisLimits) = (false, true);
            else (a, b, mc, md) = (ByFace(a)!, ByFace(b)!, ByFace(mc), ByFace(md));
        }
        if (SameEntity(a, b)) throw SwException.InvalidArgument($"'a' and 'b' are the same entity ({a.Label}).");
        if (typeName == "width")
        {
            // The width faces belong to one component, the tab faces to another.
            if (mc is not null && md is not null && SameEntity(mc, md)) throw SwException.InvalidArgument($"'c' and 'd' are the same entity ({mc.Label}).");
            if (a.Comp is not null && mc!.Comp is not null && Eq(a.Comp.Name2, mc.Comp.Name2))
                throw SwException.InvalidArgument($"The width faces (a, b) and the tab faces (c, d) are all in '{a.Comp.Name2}'; the tab belongs to another component.");
        }
        else
        {
            if (a.Comp is null && b.Comp is null)
                throw SwException.InvalidArgument($"Neither 'a' ({a.Label}) nor 'b' ({b.Label}) belongs to a component.",
                    "Name the component in the reference, e.g. {component:'bracket-1', name:'top'} or {component:'bracket-1', at:[x,y,z]}.");
            bool one = a.Comp is not null && b.Comp is not null && Eq(a.Comp.Name2, b.Comp.Name2);
            // S254: SOLIDWORKS takes two entities of one component in a symmetric mate, and centres it on the plane.
            if (one && typeName == "symmetric" && Eq(mp!.Comp?.Name2, a.Comp!.Name2))
                throw SwException.InvalidArgument($"'a', 'b' and 'plane' are all in '{a.Comp.Name2}': nothing would be placed.",
                    "Give a symmetry plane of the assembly, {name:'right'}, or of another component.");
            if (one && typeName != "symmetric")
                throw SwException.InvalidArgument($"'a' and 'b' are both in '{a.Comp!.Name2}'; a mate joins two different components (or a component and the assembly's planes).");
            if (mc is not null && md is not null && mc.Comp is not null && md.Comp is not null && Eq(mc.Comp.Name2, md.Comp.Name2))
                throw SwException.InvalidArgument($"'c' and 'd' are both in '{mc.Comp.Name2}'; the coincident pair joins the two components too.");
        }

        using var prefs = ctx.SystemPrefs();
        prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
        var state0 = ReadState(asm);
        var placed0 = PlacementMap(state0.Places);
        var errorsBefore = MateErrors(d);
        Frame? fa0 = a.Comp is null ? null : FrameOf(ctx, a.Comp);
        Frame? fb0 = b.Comp is null ? null : FrameOf(ctx, b.Comp);
        // S191: distance and angle mates keep the side the component is on; its place is read before the mate is made.
        bool sided = typeName is "distance" or "angle";
        AsmGeo? ga0 = sided ? Safe<AsmGeo?>(() => ToAsm(ctx, a), null) : null;
        AsmGeo? gb0 = sided ? Safe<AsmGeo?>(() => ToAsm(ctx, b), null) : null;
        var before = Mates(d).Select(m => m.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var refs = new List<(MateRef R, string Arg)> { (a, "a"), (b, "b") };
        if (mc is not null) refs.Add((mc, "c"));
        if (md is not null) refs.Add((md, "d"));
        if (mp is not null) refs.Add((mp, "plane"));
        string label = $"{(spec.Limits ? "limit " : "")}{typeName} mate between {a.Label} and {b.Label}" +
                       (mc is not null ? $" ({mc.Label}, {md!.Label})" : "") + (mp is not null ? $" about {mp.Label}" : "");

        // S196: over-defined, the hint names the mates that went into error; read after the rollback for which stay so.
        string Hint(int status, bool overDefined, List<MateFeat> broke, List<MateFeat> kept) =>
            overDefined || status == (int)swAddMateError_e.swAddMateError_OverDefinedAssembly || refs.All(x => CannotMove(x.R.Comp))
                ? OverDefinedHint(d, refs.Select(x => x.R.Comp).OfType<IComponent2>().ToList(), broke, errorsBefore, kept)
                : MateHint(typeName);
        // S254: an alignment given is kept, never swapped for the one that holds; the refusal names it.
        string alignHint = typeName == "symmetric" && align != (int)swMateAlign_e.swMateAlignCLOSEST
            ? $"alignment '{AsmParse.AlignmentName(align)}' was given: 'closest' (the default) takes the one the components stand in. " : "";

        // One try: the mate made with the given flip, then judged (nothing warned yet: a try may be undone). start: S324, the
        // value a distance mate of 0 is made at before it is set to 0.
        MateTry Make(bool flip, double start = 0)
        {
            var at = start > 0 ? spec with { Dist = start } : spec;
            d.ClearSelection2(true);
            int status;
            object? api;
            var attempts = new List<string>();
            string? alignNote = null;
            try
            {
                using var shown = FaceAxis.Show(d, [.. refs.Select(x => x.R.R)]); // once for them all (S243)
                foreach (var (r, arg) in refs) SelectForMate(ctx, d, r, refs[0].R != r, arg);
                var sm = d.Sel();
                int selected = sm.GetSelectedObjectCount2(-1);
                if (selected != refs.Count)
                    throw new SwException(ErrorCodes.FeatureFailed, $"Selecting {string.Join(", ", refs.Select(x => x.R.Label))} gave {selected} selected objects instead of {refs.Count}.");
                if (byData)
                {
                    var objs = Enumerable.Range(1, selected).Select(i => (object?)sm.GetSelectedObject6(i, -1)).ToArray();
                    api = CreateMateByData(asm, typeName, align, flip, at, objs, attempts, out status);
                    if (api is null && typeName == "symmetric") api = SymmetricThroughFaces(ctx, d, asm, a, b, mp!, objs, align, placed0, attempts, ref status, ref alignNote);
                }
                else
                {
                    var (maxD, minD, maxA, minA) = axisLimits ? (spec.MaxD, spec.MinD, spec.MaxA, spec.MinA) : (at.Dist, at.Dist, spec.Ang, spec.Ang);
                    api = asm.AddMate5(type, align, flip, at.Dist, maxD, minD, 0, 0, spec.Ang, maxA, minA, false, false, 0, out status);
                }
            }
            finally
            {
                d.ClearSelection2(true);
            }
            d.EditRebuild3();

            var created = Mates(d).Where(m => !before.Contains(m.Name)).ToList();
            if (created.Count == 0)
            {
                string back = RestoreMoved(ctx, d, asm, placed0);
                throw new SwException(ErrorCodes.FeatureFailed,
                    $"asm_mate_add: SOLIDWORKS created no {label}" +
                    (status != (int)swAddMateError_e.swAddMateError_NoError ? $" (it reported {AsmParse.MateStatus(status)})" : api is null ? " (the API returned nothing)" : "") +
                    (attempts.Count > 0 ? $" [{string.Join("; ", attempts)}]" : "") +
                    $".{back}", alignHint + Hint(status, false, NewlyBroken(d, errorsBefore, []), []));
            }

            var t = new MateTry(created, created.FirstOrDefault(m => Safe(() => m.Mate.Type, -1) == type) ?? created[0], status);
            try
            {
                int gotType = Safe(() => t.Main.Mate.Type, -1);
                if (gotType != type)
                {
                    t.Problem = $"'{t.Main.Name}' is a {AsmParse.MateTypeName(gotType)} mate, not {typeName}";
                    t.Code = ErrorCodes.FeatureFailed;
                }
                else if (status != (int)swAddMateError_e.swAddMateError_NoError)
                {
                    t.Problem = $"SOLIDWORKS reported {AsmParse.MateStatus(status)}";
                    t.Code = ErrorCodes.RebuildError;
                }
                else
                {
                    int err = t.Main.Feature.GetErrorCode2(out bool warn);
                    if (err != 0 && !warn)
                    {
                        t.Problem = $"'{t.Main.Name}' has rebuild error {err} ({FeatureVerifier.ErrorName(err, "Mate")})";
                        t.Code = ErrorCodes.RebuildError;
                    }
                    else
                    {
                        if (err != 0) t.Warnings.Add($"'{t.Main.Name}' has rebuild warning {err} ({FeatureVerifier.ErrorName(err, "Mate")}).");
                        t.Checks.Add($"{t.Main.Name} ({(spec.Limits ? "limit " : "")}{typeName}) created and solved without errors");
                        if (alignNote is not null) t.Checks.Add(alignNote);
                        AsmGeo a1 = default, b1 = default;
                        if (sided) (a1, b1) = (ToAsm(ctx, a), ToAsm(ctx, b)); // before the value goes to 0, which shows no side
                        if (start > 0) SetToZero(d, t.Main);
                        var problems = isLock
                            ? LockIntent(ctx, a, b, fa0, fb0, t.Checks)
                            : MateIntent(ctx, typeName, a, b, mc, md, mp, spec, t.Main, t.Checks);
                        if (problems.Count > 0) t.Problem = string.Join("; ", problems);
                        else if (ga0 is AsmGeo a0 && gb0 is AsmGeo b0)
                        {
                            string la = $"a ({a.Label})", lb = $"b ({b.Label})";
                            // The mate is right either side; flip given takes the side it gives (S50, S83).
                            t.Side = typeName == "angle" ? AsmMateIntent.Turn(a0, b0, a1, b1, la, lb, flip)
                                : spec.Dist > 0 ? AsmMateIntent.Side(a0, b0, a1, b1, la, lb, flip)
                                : AsmMateIntent.SideAtZero(a0, b0, a1, b1, la, lb, flip);
                            if (t.Side is { } side) t.Checks.Add(side.Line);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is SwException || (ex is COMException && !ComArgs.IsDisconnect(ex)))
            {
                // Never leave an unverified mate behind.
                t.Problem = $"it could not be verified ({(ex is SwException ? "" : ex.GetType().Name + ": ")}{ex.Message})";
                t.Code = (ex as SwException)?.Code ?? ErrorCodes.Internal;
            }
            return t;
        }

        // S324: made at 0, SOLIDWORKS drops the flip and the side above 0 is its own (VERIFIED): so a distance of 0 is made just
        // above it, its side read there, and set to 0. When other mates hold it at 0 that fails, and it is made at 0.
        MateTry MakeSided(bool flip)
        {
            if (typeName != "distance" || spec.Dist > 0) return Make(flip);
            try
            {
                var t = Make(flip, spec.Limits ? Math.Min(1e-4, spec.MaxD / 2) : 1e-4);
                if (t.Problem is null) return t;
                RollbackMate(ctx, d, asm, t.Created, placed0);
            }
            catch (SwException) { /* nothing was made, and what moved is back */ }
            return Make(flip);
        }

        var made = MakeSided(q.Flip ?? false);
        string? sideNote = null;
        if (q.Flip is null && made.Problem is null && made.Side is { Crossed: true } crossed)
        {
            // S191: flip not given, and the solve put the component on the other side: made again flipped, once.
            RollbackMate(ctx, d, asm, made.Created, placed0);
            string? failed;
            try
            {
                var again = MakeSided(true);
                failed = again.Problem ?? (again.Side is { Crossed: false } ? null : "it crossed too");
                if (failed is null)
                {
                    again.Checks.Add($"made again with flip, to keep the side it was on (without flip: {crossed.Line})");
                    made = again;
                }
                else RollbackMate(ctx, d, asm, again.Created, placed0);
            }
            catch (SwException e)
            {
                failed = e.Message;
            }
            if (failed is not null)
            {
                made = MakeSided(false);
                sideNote = $"Made again with flip to keep the side it was on, it failed ({failed}); made as SOLIDWORKS first solved it.";
            }
        }

        var checks = made.Checks;
        var main = made.Main;
        var created = made.Created;
        List<string>? active = null;
        string? problem = made.Problem;
        string code = made.Code;
        if (problem is null)
        {
            foreach (var w in made.Warnings) ctx.Warn(w);
            if (made.Side?.Warning is { } sw) ctx.Warn(sideNote is null ? sw : $"{sw} {sideNote}");
            try
            {
                (active, problem) = MateConfigs(ctx, d, created, all, checks);
            }
            catch (Exception ex) when (ex is SwException || (ex is COMException && !ComArgs.IsDisconnect(ex)))
            {
                problem = $"it could not be verified ({(ex is SwException ? "" : ex.GetType().Name + ": ")}{ex.Message})";
                code = (ex as SwException)?.Code ?? ErrorCodes.Internal;
            }
        }
        if (problem is not null)
        {
            var broke = NewlyBroken(d, errorsBefore, created);
            string tail = q.KeepOnFailure ? "The mate was kept (keepOnFailure)." : RollbackMate(ctx, d, asm, created, placed0);
            string what = code == ErrorCodes.VerifyFailed ? "doesn't match the request" : "failed";
            bool overDefined = code == ErrorCodes.RebuildError && made.Status == (int)swAddMateError_e.swAddMateError_NoError;
            throw new SwException(code, $"asm_mate_add: the {label} {what}: {problem}. {tail}",
                alignHint + Hint(made.Status, overDefined, broke, q.KeepOnFailure ? created : []));
        }

        // S196: SOLIDWORKS can take the mate, status and all, and put an existing one in error instead.
        var lost = NewlyBroken(d, errorsBefore, created);
        if (lost.Count > 0)
            ctx.Warn($"The mate holds, but {lost.Count} other mate(s) went into error with it: " +
                     $"{string.Join(", ", lost.Take(10).Select(m => $"'{m.Name}' ({string.Join(", ", MateComponents(m.Mate).Distinct(StringComparer.OrdinalIgnoreCase))})"))}" +
                     $"{(lost.Count > 10 ? $" and {lost.Count - 10} more" : "")}. They no longer hold; delete or correct what conflicts (asm_mate_list).");
        var state1 = ReadState(asm, state0);
        var moved = AsmMath.Moved(placed0, state1.Places);
        // S183: what the call names is a side of the mate, and the rigid subassembly that moves with it.
        var named = refs.Select(x => x.R.Comp).OfType<IComponent2>().SelectMany(c => new[] { c.Name2, MovingBody(c).Name2 })
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var (changes, changesMore) = TellChanges(ctx, state0, state1, "mate", named);
        var counts = MateCounts(d);
        var infos = new List<AsmComponentInfo>();
        foreach (var c in new[] { a.Comp, b.Comp, mc?.Comp, md?.Comp })
            if (c is not null && !infos.Any(i => Eq(i.Name, c.Name2))) infos.Add(Info(ctx, c, counts));
        d.GraphicsRedraw2();
        var resolved = refs.Select(x => x.R.R.Info(x.Arg)).ToList();
        return new AsmMateAddResult
        {
            Doc = ctx.Title(d),
            Mate = MateRow(ctx, d, main),
            Verified = checks,
            Components = infos,
            Moved = moved.Count > 0 ? moved : null,
            Changes = changes,
            ChangesMore = changesMore,
            Resolved = resolved,
            Configs = all ? "all" : "this",
            Configurations = active,
        };
    }

    /// <summary>
    /// S229: a new mate is active in every assembly configuration that does not suppress new mates. With configs 'this' it
    /// is suppressed in the others (IFeature.SetSuppression2 for the named configurations); each configuration's state is
    /// read back (IsSuppressed2). Returns the configurations it is active in, the active one first, or the problem.
    /// </summary>
    private static (List<string>? Active, string? Problem) MateConfigs(SwContext ctx, IModelDoc2 d, List<MateFeat> created, bool all,
        List<string> checks)
    {
        string current = d.ConfigurationManager?.ActiveConfiguration?.Name ?? "";
        var names = d.ConfigNames().OrderBy(n => string.Equals(n, current, StringComparison.Ordinal) ? 0 : 1).ToArray();
        if (names.Length < 2) return ([current], null);
        var others = names.Skip(1).ToArray();
        const int Specify = (int)swInConfigurationOpts_e.swSpecifyConfiguration;
        if (!all)
            foreach (var m in created)
                m.Feature.SetSuppression2((int)swFeatureSuppressionAction_e.swSuppressFeature, Specify, others);
        // IsSuppressed2(Specify, names) answers in the document's configuration order, not the order of names: one at a time.
        var problems = new List<string>();
        var active = names.ToList();
        foreach (var m in created)
            foreach (string n in names)
            {
                if (SwExt.Bools((object?)m.Feature.IsSuppressed2(Specify, new[] { n })) is not [bool off])
                    return (null, $"the suppression of '{m.Name}' in '{n}' could not be read");
                if (off) active.Remove(n);
                if (off && n == current) problems.Add($"'{m.Name}' is suppressed in the active configuration '{n}'");
                else if (!off && !all && n != current) problems.Add($"'{m.Name}' is still active in '{n}'");
            }
        if (problems.Count > 0) return (null, string.Join("; ", problems));
        var left = others.Where(n => !active.Contains(n)).ToList();
        if (!all) checks.Add($"active in '{current}' only, suppressed in {string.Join(", ", others.Select(n => $"'{n}'"))}");
        else if (left.Count == 0) checks.Add($"active in all {names.Length} configurations");
        else ctx.Warn($"Suppressed in {string.Join(", ", left.Select(n => $"'{n}'"))}: set to suppress new features and mates. " +
                      "feature_suppress_set {configs:'all'} unsuppresses it there.");
        return (active, null);
    }

    /// <summary>
    /// The mates IAssemblyDoc.CreateMate makes from a definition (IAssemblyDoc.CreateMateData), as SOLIDWORKS' own
    /// examples do: the selected entities go into the data, with the mate's numbers. Entity arrays are tried as VARIANT
    /// arrays first, then as IDispatch wrappers.
    /// </summary>
    private static object? CreateMateByData(IAssemblyDoc asm, string typeName, int align, bool flip, MateSpec spec, object?[] objs,
        List<string> attempts, out int status)
    {
        status = (int)swAddMateError_e.swAddMateError_NoError;
        int type = AsmParse.MateType(typeName).Type;
        foreach (var (how, wrap) in new (string, Func<IEnumerable<object?>, object>)[]
                 {
                     ("VARIANT array", xs => xs.ToArray()),
                     ("IDispatch array", xs => ComArgs.DispatchArray(xs.OfType<object>())),
                 })
        {
            try
            {
                object? data = asm.CreateMateData(type);
                switch (data)
                {
                    case IGearMateFeatureData g:
                        g.EntitiesToMate = wrap(objs[..2]);
                        g.GearRatioNumerator = spec.Ratio[0];
                        g.GearRatioDenominator = spec.Ratio[1];
                        g.Reverse = flip;
                        break;
                    case IRackPinionMateFeatureData rp:
                        // One entity per role: a is the rack (a straight edge), b the pinion (a round face).
                        rp.EntitiesToMate[(int)swRackPinionMateEntityType_e.swRackPinionMateEntityType_Rack] = objs[0];
                        rp.EntitiesToMate[(int)swRackPinionMateEntityType_e.swRackPinionMateEntityType_Pinion] = objs[1];
                        rp.DiameterType = (int)swRackPinionMateDistanceOptions_e.swRackTravelPerRevolution;
                        rp.DiameterVal = spec.Pitch;
                        rp.Reverse = flip;
                        break;
                    case ISymmetricMateFeatureData sy:
                        sy.EntitiesToMate = wrap(objs[..2]);
                        sy.SymmetryPlane = objs[2];
                        sy.MateAlignment = align;
                        break;
                    case IWidthMateFeatureData w:
                        w.WidthSelection = wrap(objs[..2]);
                        w.TabSelection = wrap(objs[2..4]);
                        w.ConstraintType = (int)swMateWidthOptions_e.swMateWidth_Centered;
                        break;
                    case IHingeMateFeatureData h:
                        h.EntitiesToMate[(int)swHingeMateEntityType_e.swHingeMateEntityType_Concentric] = wrap(objs[..2]);
                        h.EntitiesToMate[(int)swHingeMateEntityType_e.swHingeMateEntityType_Coincident] = wrap(objs[2..4]);
                        h.AngleSelection = false;
                        h.MateAlignment = align;
                        break;
                    case IDistanceMateFeatureData dm:
                        dm.EntitiesToMate = wrap(objs[..2]);
                        dm.Distance = spec.Dist;
                        dm.IsAdvancedMate = true;
                        dm.MinimumDistance = spec.MinD;
                        dm.MaximumDistance = spec.MaxD;
                        dm.FlipDimension = flip;
                        dm.MateAlignment = align;
                        break;
                    case IAngleMateFeatureData am:
                        am.EntitiesToMate = wrap(objs[..2]);
                        am.Angle = spec.Ang;
                        am.IsAdvancedMate = true;
                        am.MinimumAngle = spec.MinA;
                        am.MaximumAngle = spec.MaxA;
                        am.FlipDimension = flip;
                        am.MateAlignment = align;
                        break;
                    default:
                        attempts.Add($"CreateMateData({typeName}) returned {data?.GetType().Name ?? "nothing"}");
                        return null;
                }
                object? feat = asm.CreateMate(data);
                if ((object?)data is IMateFeatureData md && Safe(() => md.ErrorStatus, -1) is int st && st >= 0) status = st;
                if (feat is not null) return feat;
                attempts.Add($"CreateMate ({how}) returned nothing");
            }
            catch (COMException e) when (!ComArgs.IsDisconnect(e))
            {
                attempts.Add($"CreateMate ({how}): {e.Message}");
            }
        }
        return null;
    }

    /// <summary>
    /// S254: CreateMate makes no symmetric mate when a or b is a reference plane (nothing, status 0, whatever the alignment;
    /// VERIFIED), but one of planar faces takes the planes through ModifyDefinition. So: made on a face of each component,
    /// changed to what was asked, and solved again from where the components stood. 'closest' is the alignment they stand in,
    /// the other tried once when that is refused or turns one round (<paramref name="note"/> says so). Null, with no mate
    /// left, if that fails (the caller puts back what moved).
    /// </summary>
    private static IFeature? SymmetricThroughFaces(SwContext ctx, IModelDoc2 d, IAssemblyDoc asm, MateRef a, MateRef b, MateRef plane,
        object?[] objs, int align, Dictionary<string, (string? Parent, double[] Raw)> placed0, List<string> attempts, ref int status,
        ref string? note)
    {
        if (a.R.Kind != EntityKind.Plane && b.R.Kind != EntityKind.Plane) return null;
        AsmGeo ga = ToAsm(ctx, a), gb = ToAsm(ctx, b), gp = ToAsm(ctx, plane);
        if (ga.Kind != 'p' || gb.Kind != 'p' || gp.Kind != 'p') return null;
        var fa = PlanarFaces(a.Comp, a.Local.D);
        var fb = PlanarFaces(b.Comp, b.Local.D);
        object[]? seed = fa.Count > 0 && fb.Count > 0 && !Eq(a.Comp?.Name2, b.Comp?.Name2) ? [fa[0], fb[0]]
            : fa.Count > 1 ? [fa[0], fa[1]] : fb.Count > 1 ? [fb[0], fb[1]] : null;
        if (seed is null)
        {
            attempts.Add("no planar faces on its components to make it through");
            return null;
        }
        bool closest = align == (int)swMateAlign_e.swMateAlignCLOSEST;
        bool stood = AsmMateIntent.SymmetricAligned(ga, gb, gp);
        const int Aligned = (int)swMateAlign_e.swMateAlignALIGNED, Anti = (int)swMateAlign_e.swMateAlignANTI_ALIGNED;
        const int Ok = (int)swAddMateError_e.swAddMateError_NoError, This = (int)swInConfigurationOpts_e.swThisConfiguration;
        if (closest) align = stood ? Aligned : Anti;
        IFeature? feat = null;
        // Changes the mate to the two entities in this alignment. Refused, it stays as it is: unsuppressed again, SOLIDWORKS
        // turned the component and with it the alignment of a mate that held it, no error given (VERIFIED).
        int Change(int al)
        {
            if ((object?)feat!.GetDefinition() is not ISymmetricMateFeatureData def) return 0;
            def.EntitiesToMate = ComArgs.DispatchArray(objs[..2].OfType<object>());
            def.SymmetryPlane = objs[2];
            def.MateAlignment = al;
            if (!feat.ModifyDefinition(def, d, null)) return 0;
            int st = ((IMateFeatureData)def).ErrorStatus;
            if (st != Ok) return st;
            feat.SetSuppression2((int)swFeatureSuppressionAction_e.swSuppressFeature, This, null);
            RestoreMoved(ctx, d, asm, placed0);
            feat.SetSuppression2((int)swFeatureSuppressionAction_e.swUnSuppressFeature, This, null);
            d.EditRebuild3();
            return Ok;
        }
        bool Turned() => AsmMateIntent.SymmetricAligned(ToAsm(ctx, a), ToAsm(ctx, b), ToAsm(ctx, plane)) != stood;
        int got = 0;
        try
        {
            var data = (ISymmetricMateFeatureData)(object)asm.CreateMateData((int)swMateType_e.swMateSYMMETRIC);
            data.EntitiesToMate = ComArgs.DispatchArray(seed);
            data.SymmetryPlane = objs[2];
            data.MateAlignment = (int)swMateAlign_e.swMateAlignCLOSEST;
            feat = (object?)asm.CreateMate(data) as IFeature;
            if (feat is null) attempts.Add("CreateMate on faces returned nothing");
            else
            {
                got = Change(align);
                bool turned = got == Ok && closest && Turned();
                if (closest && got != 0 && (got != Ok || turned))
                {
                    // The alignment they stand in did not hold: the other, once. Met while a plane's normal was read against its own (S327).
                    int other = align == Aligned ? Anti : Aligned;
                    string first = AsmParse.AlignmentName(align), why = turned ? "turned a component round" : $"gave {AsmParse.MateStatus(got)}";
                    if (Change(other) == Ok && !Turned())
                    {
                        got = Ok;
                        note = $"alignment {AsmParse.AlignmentName(other)}, the second tried ({first} {why})";
                    }
                    else
                    {
                        got = Change(align);
                        if (turned) note = $"alignment {first}, which {why}; {AsmParse.AlignmentName(other)} did not hold";
                    }
                }
                if (got == 0) attempts.Add("a mate on faces did not take the entities");
            }
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e))
        {
            attempts.Add($"through faces: {e.Message}");
            got = 0;
        }
        if (feat is null) return null;
        if (got == 0)
        {
            d.ClearSelection2(true);
            feat.Select2(false, 0);
            d.Extension.DeleteSelection2(0);
            return null;
        }
        status = got;
        return feat;
    }

    /// <summary>
    /// At most two planar faces of a component (a subassembly's: of its children), those square to <paramref name="normal"/>
    /// in their part's coordinates first.
    /// </summary>
    private static List<object> PlanarFaces(IComponent2? comp, Vec3 normal)
    {
        var square = new List<object>();
        var other = new List<object>();
        void Walk(IComponent2 c)
        {
            foreach (var f in c.Bodies(swBodyType_e.swSolidBody).Concat(c.Bodies(swBodyType_e.swSheetBody)).SelectMany(x => x.Faces()))
            {
                if (square.Count > 1) return;
                if (f.Surface() is not { } sf || !sf.IsPlane()) continue;
                var n = f.NormalVec();
                bool isSquare = n.Length == 3 && Math.Abs(new Vec3(n[0], n[1], n[2]).Dot(normal.Normalized())) > 0.999999;
                (isSquare ? square : other).Add(f);
            }
            foreach (var k in c.AsmChildren())
                if (square.Count < 2) Walk(k);
        }
        if (comp is not null) Walk(comp);
        return [.. square.Concat(other).Take(2)];
    }

    /// <summary>S324: a distance mate's value set to 0 in every configuration, and solved; throws when it does not hold.</summary>
    private static void SetToZero(IModelDoc2 d, MateFeat main)
    {
        if ((object?)main.Feature.GetFirstDisplayDimension() is not IDisplayDimension disp || (object?)disp.GetDimension2(0) is not IDimension dim)
            throw new SwException(ErrorCodes.VerifyFailed, $"'{main.Name}' has no dimension to set to 0");
        int status = dim.SetSystemValue3(0, (int)swSetValueInConfiguration_e.swSetValue_InAllConfigurations, ComArgs.Empty);
        d.EditRebuild3();
        int err = main.Feature.GetErrorCode2(out bool warn);
        if (status != (int)swSetValueReturnStatus_e.swSetValue_Successful || Math.Abs(dim.SystemValue) > 1e-9 || (err != 0 && !warn))
            throw new SwException(ErrorCodes.VerifyFailed, $"'{main.Name}' did not take 0 (status {status}, reads {Units.Mm(dim.SystemValue)} mm, error {err})");
    }

    /// <summary>Tier B of a mate: the solved geometry (and, for mechanical mates, the numbers read back from the mate).</summary>
    private static List<string> MateIntent(SwContext ctx, string typeName, MateRef a, MateRef b, MateRef? mc, MateRef? md, MateRef? mp,
        MateSpec spec, MateFeat main, List<string> checks)
    {
        var ga = ToAsm(ctx, a);
        var gb = ToAsm(ctx, b);
        var problems = new List<string>();
        object? def = Safe<object?>(() => main.Feature.GetDefinition(), null);
        switch (typeName)
        {
            case "distance" when spec.Limits:
                problems.AddRange(AsmMateIntent.Range("distance", ga, gb, spec.MinD, spec.MaxD, checks));
                if (def is IDistanceMateFeatureData dd)
                    Expect(problems, checks, "limits", [Safe(() => dd.MinimumDistance, double.NaN), Safe(() => dd.MaximumDistance, double.NaN)], [spec.MinD, spec.MaxD], 1e-9, "mm", 1000);
                break;
            case "angle" when spec.Limits:
                problems.AddRange(AsmMateIntent.Range("angle", ga, gb, spec.MinA, spec.MaxA, checks));
                if (def is IAngleMateFeatureData ad)
                    Expect(problems, checks, "limits", [Safe(() => ad.MinimumAngle, double.NaN), Safe(() => ad.MaximumAngle, double.NaN)], [spec.MinA, spec.MaxA], 1e-9, "°", 180 / Math.PI);
                break;
            case "symmetric":
                problems.AddRange(AsmMateIntent.Symmetric(ga, gb, ToAsm(ctx, mp!), checks));
                break;
            case "width":
                problems.AddRange(AsmMateIntent.Width(ga, gb, ToAsm(ctx, mc!), ToAsm(ctx, md!), checks));
                break;
            case "hinge":
                problems.AddRange(AsmMateIntent.Check("concentric", ga, gb, 0, 0, checks));
                problems.AddRange(AsmMateIntent.Check("coincident", ToAsm(ctx, mc!), ToAsm(ctx, md!), 0, 0, checks));
                break;
            case "rack_pinion":
                if (def is IRackPinionMateFeatureData rd) Expect(problems, checks, "rack travel per revolution", [Safe(() => rd.DiameterVal, double.NaN)], [spec.Pitch], 1e-9, "mm", 1000);
                else checks.Add("rack travel not read back");
                break;
            case "gear":
                if (def is IGearMateFeatureData gd)
                {
                    // Set as numerator a, denominator b, SOLIDWORKS reads them back the other way round (VERIFIED: 20:40
                    // reads 40:20 with the entities in the order a, b). Either order is the requested pair; it is reported.
                    double n = Safe(() => gd.GearRatioNumerator, double.NaN), dn = Safe(() => gd.GearRatioDenominator, double.NaN);
                    bool same = Math.Abs(n * spec.Ratio[1] - dn * spec.Ratio[0]) <= 1e-9 * Math.Max(1, n * spec.Ratio[1]);
                    bool reversed = Math.Abs(n * spec.Ratio[0] - dn * spec.Ratio[1]) <= 1e-9 * Math.Max(1, n * spec.Ratio[0]);
                    if (!same && !reversed) problems.Add($"the gear ratio reads {n}:{dn}, not {spec.Ratio[0]}:{spec.Ratio[1]}");
                    else checks.Add($"gear ratio {spec.Ratio[0]}:{spec.Ratio[1]} read back" + (reversed && !same ? $" (SOLIDWORKS stores it as {n}:{dn})" : ""));
                }
                else checks.Add("gear ratio not read back");
                break;
            default:
                problems.AddRange(AsmMateIntent.Check(typeName, ga, gb, spec.Dist, spec.Ang, checks));
                break;
        }
        return problems;
    }

    private static void Expect(List<string> problems, List<string> checks, string what, double[] got, double[] want, double tol, string unit, double scale)
    {
        string Show(double[] v) => string.Join("..", v.Select(x => Math.Round(x * scale, 6).ToString(CultureInfo.InvariantCulture)));
        if (got.Length != want.Length || got.Zip(want).Any(p => !(Math.Abs(p.First - p.Second) <= tol)))
            problems.Add($"the {what} read {Show(got)} {unit}, not {Show(want)} {unit}");
        else checks.Add($"{what} {Show(got)} {unit} read back");
    }

    private static string MateHint(string typeName) => typeName switch
    {
        "concentric" => "Concentric needs round geometry: cylindrical or conical faces, circular edges or axes, e.g. {component:'shaft-1', at:[r,0,0]}.",
        "tangent" => "Tangent needs a curved face (cylinder, sphere, cone) against a plane or another curved face.",
        "lock" => "Lock takes two components: a:{name:'base-1'}, b:{name:'lid-1'}.",
        "symmetric" => "Symmetric takes two entities of one kind, of two components or of one: planar faces {component:'part-1', at:[x,y,z]} " +
                       "in that part's mm, planes {component:'part-1', name:'right'}; plane: the assembly's, {name:'right'}.",
        _ => "Planes: {component:'part-1', name:'top'}; faces: {component:'part-1', at:[x,y,z]} in that part's mm (type edge or vertex for others). " +
             "The two entities must be able to take this mate type.",
    };

    /// <summary>S196: the facts of <see cref="AsmMath.OverDefinedHint"/>, read after the rollback (or with the failed mate <paramref name="kept"/>).</summary>
    private static string OverDefinedHint(IModelDoc2 d, List<IComponent2> sides, List<MateFeat> broke,
        Dictionary<string, (int Error, bool Warning)> errorsBefore, List<MateFeat> kept)
    {
        var free = sides.Where(c => !CannotMove(c)).ToList();
        var bodies = free.Select(c => MovingBody(c).Name2).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var now = Mates(d).Where(m => !kept.Any(k => Eq(k.Name, m.Name))).ToList();
        List<string> BodiesOf(MateFeat m) => MateEntities(m.Mate).Select(EntityComponent).OfType<IComponent2>().Select(c => MovingBody(c).Name2).ToList();
        var on = now.Select(m => (m.Name, Bodies: BodiesOf(m))).ToList();
        return AsmMath.OverDefinedHint(free.Count > 0,
            [.. broke.Select(m => new AsmMath.BrokenMate(m.Name, [.. MateComponents(m.Mate).Distinct(StringComparer.OrdinalIgnoreCase)],
                BodiesOf(m).Any(b => bodies.Any(x => Eq(x, b))), kept.Count > 0 ? null : MateError(m).Error != 0))],
            [.. errorsBefore.Keys],
            [.. bodies.Select(b => (b, (IReadOnlyList<string>)[.. on.Where(m => m.Bodies.Any(x => Eq(x, b))).Select(m => m.Name)]))],
            [.. free.Select(MovingBody).Where(c => ParentOf(c) is not null).DistinctBy(c => c.Name2).Select(c => (c.Name2, ParentOf(c)!.Name2))]);
    }

    /// <summary>S196: the mates in error or warning that were not so in <paramref name="before"/>, without the ones just made.</summary>
    private static List<MateFeat> NewlyBroken(IModelDoc2 d, Dictionary<string, (int Error, bool Warning)> before, List<MateFeat> made) =>
        Mates(d).Where(m => !made.Any(c => Eq(c.Name, m.Name)) && MateError(m).Error != 0 && !before.ContainsKey(m.Name)).ToList();

    /// <summary>
    /// The component that moves as one with <paramref name="c"/>: the outermost subassembly solved as rigid that holds it,
    /// or itself at the top level or with only flexible subassemblies above it.
    /// </summary>
    private static IComponent2 MovingBody(IComponent2 c)
    {
        var body = c;
        for (var p = ParentOf(c); p is not null; p = ParentOf(p))
            if (!IsFlexible(p)) body = p;
        return body;
    }

    /// <summary>
    /// True for no component (an assembly-level entity) and for one that is fixed or moves with a fixed subassembly. A child
    /// of a flexible subassembly reads IsFixed whether it can move or not (VERIFIED), so it is not taken as fixed.
    /// </summary>
    private static bool CannotMove(IComponent2? c) => c is null || (MovingBody(c) is var body && ParentOf(body) is null && IsFixedComponent(body));

    /// <summary>Tier B of a lock mate: the two components keep their relative position.</summary>
    private static List<string> LockIntent(SwContext ctx, MateRef a, MateRef b, Frame? fa0, Frame? fb0, List<string> checks)
    {
        if (a.Comp is null || b.Comp is null || fa0 is null || fb0 is null)
        {
            checks.Add("relative position not checked");
            return [];
        }
        var fa1 = FrameOf(ctx, a.Comp);
        var fb1 = FrameOf(ctx, b.Comp);
        var (r0, t0) = AsmMath.Relative(fa0.R, fa0.Origin, fb0.R, fb0.Origin);
        var (r1, t1) = AsmMath.Relative(fa1.R, fa1.Origin, fb1.R, fb1.Origin);
        double dt = t0.DistanceTo(t1), dr = AsmMath.MaxDiff(r0, r1);
        if (dt > PosTol || dr > 1e-7)
            return [$"the relative position of {a.Comp.Name2} and {b.Comp.Name2} changed ({Units.Mm(dt)} mm)"];
        checks.Add($"{a.Comp.Name2} and {b.Comp.Name2} keep their relative position");
        return [];
    }

    /// <summary>
    /// Deletes the mates a failed call created and moves the components back to where they were, as far as the mates that
    /// stay let them (S196). Returns what was done, in words.
    /// </summary>
    private static string RollbackMate(SwContext ctx, IModelDoc2 d, IAssemblyDoc asm, List<MateFeat> created,
        Dictionary<string, (string? Parent, double[] Raw)> placed0)
    {
        d.ClearSelection2(true);
        foreach (var m in created) Safe(() => m.Feature.Select2(true, 0), false);
        Safe(() => d.Extension.DeleteSelection2(0), false);
        d.ClearSelection2(true);
        // Re-solve without the deleted mate (clears the error flags it caused on the others), then restore the exact placements.
        Safe(() => d.EditRebuild3(), false);
        var left = Mates(d).Where(m => created.Any(c => Eq(c.Name, m.Name))).Select(m => m.Name).ToList();
        string back = RestoreMoved(ctx, d, asm, placed0);
        d.GraphicsRedraw2();
        if (left.Count > 0) return $"Rollback incomplete: {string.Join(", ", left)} could not be deleted (asm_mate_list shows it).{back}";
        return $"Rolled back: deleted {string.Join(", ", created.Select(m => m.Name))}.{back}";
    }

    // ================================================================== asm_mate_list

    public Task<AsmMateListResult> MateListAsync(string? doc, int limit = 100, int offset = 0, CancellationToken ct = default) =>
        session.RunAsync("asm_mate_list", ctx =>
        {
            var asm = ctx.Assembly();
            var d = (IModelDoc2)asm;
            var mates = Mates(d);
            int skip = Math.Max(0, offset), take = Math.Clamp(limit, 1, 500);
            var rows = mates.Skip(skip).Take(take).Select(m => MateRow(ctx, d, m)).ToList();
            var faults = mates.Select(m => (Mate: MateError(m), Gone: ComponentGone(m.Feature))).ToList();
            int warned = faults.Count(f => f.Mate is { Error: not 0, Warning: true } && !f.Gone);
            return new AsmMateListResult
            {
                Doc = ctx.Title(d),
                Mates = rows,
                Frame = rows.Count > 0 ? PointFrame.Assembly : null,
                Total = mates.Count,
                InError = faults.Count(f => f.Mate is { Error: not 0, Warning: false } || f.Gone),
                InWarning = warned > 0 ? warned : null,
                Truncated = skip + rows.Count < mates.Count ? true : null,
            };
        }, RunOptions.Read(doc), ct);

    // ================================================================== asm_component_list

    public Task<AsmComponentListResult> ComponentListAsync(string? doc, bool allLevels = false, int limit = 100, int offset = 0,
        string? name = null, bool unconstrained = false, CancellationToken ct = default) =>
        session.RunAsync("asm_component_list", ctx =>
        {
            var asm = ctx.Assembly();
            var d = (IModelDoc2)asm;
            var comps = asm.Components(!allLevels);
            // S149 (c): a name prefix and the components not fully constrained, read before the full rows are.
            bool filtered = !string.IsNullOrEmpty(name) || unconstrained;
            var kept = filtered
                ? comps.Where(c => ListTrim.KeepsComponent(c.Name2, name, unconstrained, () => ConstrainedState(ctx, c))).ToList()
                : comps;
            var counts = MateCounts(d);
            int skip = Math.Max(0, offset), take = Math.Clamp(limit, 1, 500);
            var page = kept.Skip(skip).Take(take).Select(c => Info(ctx, c, counts)).ToList();
            WarnStaleSubassemblies(ctx, asm);
            // S219 (b): only while nothing changed it since an open that left it waiting for a rebuild: after an insert it
            // waits too, its statuses solved (S148's listing), and a warning on every such listing would say nothing.
            var pending = ctx.DocEntry.OpenedNeedingRebuild is int s0 && s0 == Safe(() => d.GetUpdateStamp(), s0 - 1)
                ? PendingRebuilds(ctx, d, asm) : [];
            if (pending.Count > 0) ctx.Warn(AsmMath.ConstrainedBeforeRebuild(ctx.Title(d), pending, ctx.DocEntry.Class != DocClass.Foreign));
            return new AsmComponentListResult
            {
                Doc = ctx.Title(d),
                Components = page,
                Total = comps.Count,
                Matched = filtered ? kept.Count : null,
                ReadBeforeRebuild = pending.Count > 0 ? true : null,
                Truncated = skip + page.Count < kept.Count ? true : null,
            };
        }, RunOptions.Read(doc), ct);

    // ================================================================== asm_component_set

    public Task<AsmComponentSetResult> ComponentSetAsync(AsmComponentSetRequest q, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(q.Component))
            throw SwException.InvalidArgument("'component' is required, e.g. \"bracket-1\" (asm_component_list shows the names).");
        if (q.Fixed is null && q.Suppressed is null && q.Resolved is null && q.Visible is null && Clean(q.Configuration) is null && q.Flexible is null &&
            q.LockExternalRefs is null && Clean(q.SaveAs) is null)
            throw SwException.InvalidArgument("Nothing to set.", "Pass fixed, suppressed, resolved, visible, configuration, flexible, lockExternalRefs and/or saveAs.");
        if (q.Suppressed == true && q.Resolved == true)
            throw SwException.InvalidArgument("suppressed=true and resolved=true contradict each other.");
        bool all = FeatureManagementLogic.ParseConfigs(q.Configs) == (int)swInConfigurationOpts_e.swAllConfiguration;
        if (all && (q.Fixed is not null || q.Resolved is not null || q.Visible is not null || q.Flexible is not null || q.LockExternalRefs is not null))
            throw SwException.InvalidArgument("configs 'all' sets configuration and suppressed only.",
                "Set fixed, resolved, visible, flexible and lockExternalRefs in another call, with configs 'this'.");
        if (Clean(q.SaveAs) is not null && (all || q.Fixed is not null || q.Suppressed is not null || q.Resolved is not null || q.Visible is not null ||
                                            Clean(q.Configuration) is not null || q.Flexible is not null || q.LockExternalRefs is not null))
            throw SwException.InvalidArgument("saveAs can't be taken back, so it is the only change of its call, with configs 'this'.",
                "Set the rest in another call.");
        return session.RunAsync("asm_component_set", ctx => ComponentSet(ctx, q, all), RunOptions.Write(q.Doc) with { Timeout = Long(all ? 300 : 90) }, ct);
    }

    private static AsmComponentSetResult ComponentSet(SwContext ctx, AsmComponentSetRequest q, bool all)
    {
        var asm = ctx.Assembly();
        var d = (IModelDoc2)asm;
        NoOpenSketch(d);
        var c = EntityResolver.Component(asm, q.Component!);
        string name = c.Name2;
        if (Clean(q.SaveAs) is { } file)
        {
            using var quiet = ctx.SystemPrefs();
            quiet.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            return SaveOut(ctx, d, asm, c, file);
        }
        if (q.Flexible is not null && !IsSubassembly(c))
            throw SwException.InvalidArgument($"'{name}' is a part: only a subassembly is solved as flexible or rigid.",
                "Pass flexible for a subassembly component (asm_component_list shows its children).");
        if (q.LockExternalRefs is not null && IsSubassembly(c))
            throw SwException.InvalidArgument($"'{name}' is a subassembly: external references are locked part by part.",
                "Name a part in it, e.g. \"sub-1/part-1\" (asm_component_list allLevels=true).");
        var previous = State(c);
        string? config = Clean(q.Configuration);
        if (config is not null) config = MatchComponentConfig(ctx, c, config);
        var errorsBefore = MateErrors(d);
        string active = d.ConfigurationManager?.ActiveConfiguration?.Name ?? "";
        var written = new List<string> { active };

        using var prefs = ctx.SystemPrefs();
        prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
        var openBefore = q.Suppressed == false || q.Resolved == true || config is not null ? ctx.App.Documents() : null; // what can load a file
        var changed = new List<string>();
        var undo = new List<(string What, Action Revert)>();
        List<ExternalReferenceInfo>? refs = null;
        try
        {
            int supp0 = c.GetSuppression2();
            if ((q.Suppressed == false || q.Resolved == true) && !IsResolved(supp0))
            {
                SetSuppression(d, c, (int)swComponentSuppressionState_e.swComponentFullyResolved);
                undo.Add(("suppression", () => SetSuppression(d, c, supp0)));
                changed.Add($"{AsmParse.SuppressionName(supp0)} → resolved");
            }
            if (config is not null)
            {
                string? cur = c.ReferencedConfiguration;
                if (!Eq(cur, config))
                {
                    c.ReferencedConfiguration = config;
                    d.EditRebuild3();
                    string? now = c.ReferencedConfiguration;
                    if (!Eq(now, config))
                        throw new SwException(ErrorCodes.VerifyFailed, $"'{name}' still uses configuration '{now}' (asked for '{config}').");
                    undo.Add(("configuration", () =>
                    {
                        c.ReferencedConfiguration = cur;
                        d.EditRebuild3();
                    }));
                    changed.Add($"configuration '{cur}' → '{now}'");
                }
            }
            if (q.Fixed is bool fix && c.IsFixed() != fix)
            {
                SetFixed(d, asm, c, fix);
                undo.Add(("fixed", () => SetFixed(d, asm, c, !fix)));
                changed.Add(fix ? "fixed" : "floating");
            }
            if (q.Visible is bool vis && IsVisible(c) != vis)
            {
                SetVisible(d, c, vis);
                undo.Add(("visible", () => SetVisible(d, c, !vis)));
                changed.Add(vis ? "shown" : "hidden");
            }
            if (q.Flexible is bool flex && IsFlexible(c) != flex)
            {
                SetFlexible(d, asm, c, flex);
                undo.Add(("flexible", () => SetFlexible(d, asm, c, !flex)));
                changed.Add(flex ? "rigid → flexible" : "flexible → rigid");
            }
            if (q.LockExternalRefs is bool on) refs = LockReferences(ctx, d, c, on, undo, changed);
            int supp1 = c.GetSuppression2();
            if (q.Resolved == false && IsResolved(supp1))
            {
                SetSuppression(d, c, (int)swComponentSuppressionState_e.swComponentLightweight);
                undo.Add(("lightweight", () => SetSuppression(d, c, supp1)));
                changed.Add("resolved → lightweight");
            }
            int supp2 = c.GetSuppression2();
            if (q.Suppressed == true && supp2 != (int)swComponentSuppressionState_e.swComponentSuppressed)
            {
                SetSuppression(d, c, (int)swComponentSuppressionState_e.swComponentSuppressed);
                undo.Add(("suppressed", () => SetSuppression(d, c, supp2)));
                changed.Add($"{AsmParse.SuppressionName(supp2)} → suppressed");
            }
            if (all && (config is not null || q.Suppressed is not null))
                written.AddRange(SetInOtherConfigs(d, asm, name, config, q.Suppressed, active, undo, changed));
        }
        catch (Exception ex) when (undo.Count > 0 && (ex is SwException || (ex is COMException && !ComArgs.IsDisconnect(ex))))
        {
            var reverted = new List<string>();
            foreach (var (what, revert) in Enumerable.Reverse(undo))
            {
                try
                {
                    revert();
                    reverted.Add(what);
                }
                catch (Exception e) when (e is SwException || (e is COMException ce && !ComArgs.IsDisconnect(ce)))
                {
                    /* reported below as not reverted */
                }
            }
            var sw = ex as SwException;
            throw new SwException(sw?.Code ?? ErrorCodes.Internal,
                (sw is null ? $"{ex.GetType().Name}: " : "") + ex.Message +
                $" The earlier changes were {(reverted.Count == undo.Count ? "reverted" : $"partly reverted ({string.Join(", ", reverted)})")}.",
                sw?.Hint, ex);
        }
        if (openBefore is not null) ctx.Documents.LoadedByCall(ctx.App.Documents(), openBefore); // S230
        d.GraphicsRedraw2();
        if (q.Suppressed == true && changed.Count > 0 && FileGone(c) is string gone && ctx.App.OpenDocNamed(gone) is null)
            ctx.Warn($"'{name}' can't be unsuppressed again: its file '{gone}' is not on disk (an import's part is in memory only until it is " +
                     $"saved), and SOLIDWORKS dropped it from memory with its last instance suppressed. asm_insert {{path, like:'{name}'}} puts another part in its place.");
        // S253: the component calls act in the active configuration only; with configs 'this' the others that differ are named.
        if (!all && (config is not null || q.Suppressed is not null))
        {
            var left = d.ConfigNames().Where(n => !string.Equals(n, active, StringComparison.Ordinal))
                .Select(n => (Config: n, Diff: ComponentInConfig(d, n, name) is { } o ? Differs(o, config, q.Suppressed) : "(not read)"))
                .Where(x => x.Diff is not null).ToList();
            if (left.Count > 0)
                ctx.Warn($"Set in '{active}' only (configs 'this'); " +
                         string.Join(", ", left.Select(x => $"'{x.Config}' {x.Diff}")) + ". configs 'all' sets each configuration.");
        }
        // S76: a change can leave a mate unsatisfied (a subassembly made rigid puts its children back where its own
        // file has them); the change stands, as asked, and the mates it put in error are named.
        if (changed.Count > 0)
        {
            var broke = MateErrors(d).Where(kv => !errorsBefore.TryGetValue(kv.Key, out var b) || b.Error != kv.Value.Error || (b.Warning && !kv.Value.Warning))
                .Select(kv => $"'{kv.Key}' ({(kv.Value.Warning ? "warning" : "error")} {kv.Value.Error}, {FeatureVerifier.ErrorName(kv.Value.Error, "Mate")})")
                .ToList();
            if (broke.Count > 0)
                ctx.Warn($"The change put {broke.Count} mate(s) in error: {string.Join(", ", broke)}. They no longer hold; " +
                         "set it back, or edit or delete them (asm_mate_list).");
        }
        return new AsmComponentSetResult
        {
            Doc = ctx.Title(d),
            Component = Info(ctx, c, MateCounts(d)),
            Previous = previous,
            Changed = changed.Count > 0 ? changed : ["nothing: it was already as requested"],
            Configs = all ? "all" : "this",
            Configurations = written,
            ExternalReferences = refs,
        };
    }

    /// <summary>
    /// S253, configs 'all': the configuration and suppression set in each other assembly configuration with that one shown
    /// (IComponent2.ReferencedConfiguration and SetSuppression2 act in the active one only), read back there and again from
    /// that configuration's own component tree once the active one is shown again. Each change goes into undo. Returns the
    /// other configurations, each of which now holds it (already so or set).
    /// </summary>
    private static List<string> SetInOtherConfigs(IModelDoc2 d, IAssemblyDoc asm, string name, string? config, bool? suppressed,
        string active, List<(string What, Action Revert)> undo, List<string> changed)
    {
        const int Supp = (int)swComponentSuppressionState_e.swComponentSuppressed;
        const int Resolved = (int)swComponentSuppressionState_e.swComponentFullyResolved;
        var others = d.ConfigNames().Where(n => !string.Equals(n, active, StringComparison.Ordinal)).ToList();
        var set = new List<string>();
        try
        {
            foreach (string cfg in others)
            {
                if (ComponentInConfig(d, cfg, name) is { } seen && Differs(seen, config, suppressed) is null) continue;
                ShowConfig(d, cfg);
                var c = EntityResolver.Component(asm, name);
                int supp0 = c.GetSuppression2();
                string? cur = Safe<string?>(() => c.ReferencedConfiguration, null);
                undo.Add(($"'{cfg}'", () =>
                {
                    ShowConfig(d, cfg);
                    var b = EntityResolver.Component(asm, name);
                    if (b.GetSuppression2() == Supp && supp0 != Supp) SetSuppression(d, b, Resolved);
                    if (cur is not null && !Eq(b.ReferencedConfiguration, cur)) b.ReferencedConfiguration = cur;
                    if (b.GetSuppression2() != supp0) SetSuppression(d, b, supp0);
                    d.EditRebuild3();
                    ShowConfig(d, active);
                }));
                if (suppressed == false && supp0 == Supp) SetSuppression(d, c, Resolved);
                if (config is not null && !Eq(cur, config))
                {
                    c.ReferencedConfiguration = config;
                    d.EditRebuild3();
                }
                if (suppressed == true && c.GetSuppression2() != Supp) SetSuppression(d, c, Supp);
                if (Differs(c, config, suppressed) is { } diff)
                    throw new SwException(ErrorCodes.VerifyFailed, $"In configuration '{cfg}', '{name}' still {diff}.");
                set.Add(cfg);
            }
        }
        finally { ShowConfig(d, active); }
        var wrong = others.Select(n => (Config: n, Diff: ComponentInConfig(d, n, name) is { } o ? Differs(o, config, suppressed) : "(not read)"))
            .Where(x => x.Diff is not null).ToList();
        if (wrong.Count > 0)
            throw new SwException(ErrorCodes.VerifyFailed,
                $"'{name}' did not take the change in {string.Join(", ", wrong.Select(x => $"'{x.Config}' ({x.Diff})"))}.");
        if (set.Count > 0) changed.Add($"the same in {string.Join(", ", set.Select(n => $"'{n}'"))}");
        return others;
    }

    /// <summary>What of the wanted state <paramref name="c"/> lacks ("keeps 'Default'", "keeps it suppressed"), null = none.</summary>
    private static string? Differs(IComponent2 c, string? config, bool? suppressed)
    {
        var diff = new List<string>();
        bool supp = Safe(() => c.GetSuppression2(), -1) == (int)swComponentSuppressionState_e.swComponentSuppressed;
        if (suppressed is bool want && supp != want) diff.Add(supp ? "keeps it suppressed" : "keeps it unsuppressed");
        if (config is not null && Safe<string?>(() => c.ReferencedConfiguration, null) is var rc && !Eq(rc, config)) diff.Add($"keeps '{rc}'");
        return diff.Count == 0 ? null : string.Join(" and ", diff);
    }

    /// <summary>A component (by its full name, "sub-1/part-1" nested) as an assembly configuration has it, read without showing it.</summary>
    private static IComponent2? ComponentInConfig(IModelDoc2 d, string cfg, string name)
    {
        try
        {
            if ((object?)d.GetConfigurationByName(cfg) is not IConfiguration conf) return null;
            if ((object?)conf.GetRootComponent3(true) is not IComponent2 root) return null;
            var level = ComArgs.Objects<IComponent2>((object?)root.GetChildren());
            while (level.Count > 0)
            {
                if (level.FirstOrDefault(x => Eq(x.Name2, name)) is { } hit) return hit;
                if (level.FirstOrDefault(x => name.StartsWith(x.Name2 + "/", StringComparison.OrdinalIgnoreCase)) is not { } down) return null;
                level = ComArgs.Objects<IComponent2>((object?)down.GetChildren());
            }
            return null;
        }
        catch (COMException) { return null; }
    }

    private static void ShowConfig(IModelDoc2 d, string cfg)
    {
        if (string.Equals(d.ConfigurationManager?.ActiveConfiguration?.Name, cfg, StringComparison.Ordinal)) return;
        bool ok = d.ShowConfiguration2(cfg);
        string now = d.ConfigurationManager?.ActiveConfiguration?.Name ?? "";
        if (!string.Equals(now, cfg, StringComparison.Ordinal))
            throw new SwException(ErrorCodes.VerifyFailed, $"Configuration '{cfg}' did not become active (ShowConfiguration2 returned {ok}; '{now}' is).",
                "A modal dialog may have interrupted it (dialog_list).");
    }

    // ================================================================== asm_component_move

    public Task<AsmMoveResult> MoveAsync(AsmMoveRequest q, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(q.Component))
            throw SwException.InvalidArgument("'component' is required, e.g. \"bracket-1\" (asm_component_list shows the names).");
        Vec3? translate = q.TranslateMm is null ? null : Units.PointM(q.TranslateMm, "translateMm");
        var rot = RotationOf(q.Rotation, "rotation",
            q.Absolute ? "With absolute=true the rotation is the new orientation about the component origin; pointMm only applies to relative moves." : null);
        if (translate is null && rot is null)
            throw SwException.InvalidArgument("Pass translateMm and/or rotation.", "E.g. translateMm:[10,0,0] moves the component 10 mm along +x.");
        return session.RunAsync("asm_component_move", ctx => Move(ctx, q, translate, rot), RunOptions.Write(q.Doc), ct);
    }

    private static AsmMoveResult Move(SwContext ctx, AsmMoveRequest q, Vec3? translate, RotSpec? rot)
    {
        var asm = ctx.Assembly();
        var d = (IModelDoc2)asm;
        NoOpenSketch(d);
        var c = EntityResolver.Component(asm, q.Component!);
        string name = c.Name2;
        if (ParentOf(c) is IComponent2 parent)
        {
            // S213: with only flexible subassemblies above it, the child moves by itself, and only a mate moves it.
            if (ReferenceEquals(MovingBody(c), c))
                throw SwException.InvalidArgument($"'{name}' is inside subassembly '{parent.Name2}', solved as flexible; no tool moves a child of it by a distance or angle.",
                    $"Place it with a mate in this assembly instead: asm_mate_add with {{component:'{name}', …}} (a child fixed in the subassembly's own file stays fixed).");
            throw SwException.InvalidArgument($"'{name}' is inside subassembly '{parent.Name2}', which moves as one.", $"Move '{parent.Name2}' instead.");
        }
        if (c.GetSuppression2() == (int)swComponentSuppressionState_e.swComponentSuppressed)
            throw SwException.InvalidArgument($"'{name}' is suppressed.", $"Unsuppress it first: asm_component_set {{component:'{name}', suppressed:false}}.");
        if (c.IsFixed())
            throw SwException.InvalidArgument($"'{name}' is fixed, so it can't be moved.",
                $"Float it first with asm_component_set {{component:'{name}', fixed:false}} (only if it should move).");

        var state0 = ReadState(asm);
        var f0 = FrameOf(ctx, c);
        var (r1, t1) = AsmMath.Move(f0.R, f0.Origin, translate, rot?.R, rot?.Point, q.Absolute);
        var (x, y, z) = AsmMath.Axes(r1);
        var checks = new List<string>();
        Frame got;
        try
        {
            got = Place(ctx, c, new Frame(t1, x, y, z, []), checks, allowSolve: false);
        }
        catch (Exception ex) when (ex is SwException || (ex is COMException && !ComArgs.IsDisconnect(ex)))
        {
            string back = f0.Raw.Length >= 13 && ctx.Math.AsmTransform(f0.Raw) is MathTransform xf0 && TrySet(c, xf0, f0.Raw)
                ? "It was put back where it was." : "It could not be put back where it was (asm_component_list shows where it is).";
            var sw = ex as SwException;
            throw new SwException(sw?.Code ?? ErrorCodes.Internal,
                $"asm_component_move: {(sw is null ? $"{ex.GetType().Name}: " : "")}{ex.Message} {back}", sw?.Hint, ex);
        }
        d.GraphicsRedraw2();
        var state1 = ReadState(asm, state0);
        var (changes, changesMore) = TellChanges(ctx, state0, state1, "move", [name], tellNamed: false);
        var mates = MateNamesOf(d, name);
        if (mates.Count > 0)
            ctx.Warn($"'{name}' has {mates.Count} mate(s) ({string.Join(", ", mates.Take(5))}{(mates.Count > 5 ? ", …" : "")}): the next rebuild " +
                     "moves it back to satisfy them. Suppress or delete those mates to keep this position.");
        var counts = MateCounts(d);
        return new AsmMoveResult
        {
            Doc = ctx.Title(d),
            Component = Info(ctx, c, counts),
            PreviousOriginMm = Units.Mm(f0.Origin),
            PreviousRotation = AsmMath.Rows(f0.R),
            TranslationMm = Units.Mm(got.Origin - f0.Origin),
            RotatedDeg = Units.Deg(AsmMath.AngleOf(AsmMath.Multiply(got.R, AsmMath.Transpose(f0.R)))),
            Changes = changes,
            ChangesMore = changesMore,
            Verified =
            [
                .. checks,
                $"origin read back at [{Pt(got.Origin)}] mm (within {Units.Mm(PosTol)} mm)",
                $"axes read back: x → [{Dir(got.X)}], y → [{Dir(got.Y)}], z → [{Dir(got.Z)}]",
            ],
        };
    }

    // ================================================================== asm_interference

    public Task<AsmInterferenceResult> InterferenceAsync(string? doc, IReadOnlyList<string>? components = null, bool includeCoincident = false,
        CancellationToken ct = default)
    {
        if (components is { Count: > 100 }) throw SwException.InvalidArgument($"At most 100 components (got {components.Count}).");
        if (components is not null && components.Any(string.IsNullOrWhiteSpace))
            throw SwException.InvalidArgument("'components' contains an empty name.");
        return session.RunAsync("asm_interference", ctx => Interference(ctx, components, includeCoincident),
            RunOptions.Read(doc) with { Timeout = Long(300) }, ct);
    }

    private static AsmInterferenceResult Interference(SwContext ctx, IReadOnlyList<string>? components, bool includeCoincident)
    {
        var asm = ctx.Assembly();
        var d = (IModelDoc2)asm;
        // S210 (c): an assembly loaded only as a component of another has no window of its own, and SOLIDWORKS gives no
        // interference detection for it (VERIFIED live, 2023 SP3: InterferenceDetectionManager null).
        if (!Safe(() => d.Visible, true))
            throw new SwException(ErrorCodes.NotSupported,
                $"'{ctx.Title(d)}' is loaded only as a component of another assembly, with no window of its own; SOLIDWORKS checks interference only in an assembly open in its own window.",
                $"doc_open '{DocumentRegistry.SafePath(d)}' to open it in its own window, then asm_interference {{doc}} on it again.");
        List<string>? among = components is { Count: > 0 }
            ? components.Select(n => EntityResolver.Component(asm, n).Name2).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
            : null;
        var checks = new List<string>();
        var (rebuilt, leftMine, leftTheirs) = RebuildPending(ctx, d, asm, checks);
        var every = asm.Components(false);
        var light = every
            .Where(c => Safe(() => c.GetSuppression2(), 2) is (int)swComponentSuppressionState_e.swComponentLightweight or
                (int)swComponentSuppressionState_e.swComponentFullyLightweight)
            .Select(c => c.Name2).ToList();
        if (light.Count > 0)
            ctx.Warn($"{light.Count} lightweight component(s) ({string.Join(", ", light.Take(5))}) may be skipped; resolve them with asm_component_set resolved=true.");
        WarnStaleSubassemblies(ctx, asm);
        // S152: SOLIDWORKS checks the parent's components against each other, not the pairs inside one subassembly; a part
        // named from inside one would read "0 touching" for a part that rests on its neighbours there.
        var inSub = AsmMath.SubassembliesOf(among);
        if (inSub.Count > 0)
            ctx.Warn($"Pairs of parts inside the same subassembly are not checked from here: {string.Join(", ", inSub)} " +
                     $"holds {(among!.Count(n => n.Contains('/')) == 1 ? "the component named" : "components named")}; run asm_interference in the subassembly's own document to check them.");
        // S210 (a): unfiltered, the same holds for every subassembly; the check line names those with pairs inside.
        static bool Unsuppressed(IComponent2 c) => Safe(() => c.GetSuppression2(), -1) != (int)swComponentSuppressionState_e.swComponentSuppressed;
        var subsWithPairs = among is not null ? [] : AsmMath.WithInnerPairs(
            asm.Components(true).Where(c => IsSubassembly(c) && Unsuppressed(c)).Select(c => c.Name2),
            [.. every.Where(Unsuppressed).Select(c => c.Name2)]);

        // S210 (c): SOLIDWORKS 2023 gives the manager of an assembly in its own window, active or not (VERIFIED live); where it
        // gives none and another document is active, the assembly is activated for the check and the active one given back.
        var idm = asm.InterferenceDetectionManager;
        IModelDoc2? giveBack = null;
        if (idm is null && ctx.ActiveDocOrNull is var active && (active is null || !DocLocator.SameDoc(active, d)))
        {
            int err = ctx.ActivateDoc(d, ctx.Title(d));
            giveBack = active;
            idm = asm.InterferenceDetectionManager;
            checks.Add($"'{ctx.Title(d)}' activated for the check, as SOLIDWORKS gave no interference detection for it while " +
                       $"'{(active is null ? "none" : ctx.Title(active))}' was active (error {err}); that document is active again after it");
        }
        var rows = new List<AsmInterference>();
        var withOthers = new List<AsmInterference>();
        var othersHit = new List<IReadOnlyList<string>>();
        int listed = 0, overlapping = 0, hiddenPairs = 0;
        try
        {
            if (idm is null)
                throw new SwException(ErrorCodes.NotSupported, "SOLIDWORKS returned no interference detection manager for this assembly.",
                    "doc_activate it and call again; an assembly loaded only as a component of another needs doc_open first.");
            bool oldCoincident = idm.TreatCoincidenceAsInterference;
            bool oldSub = idm.TreatSubAssembliesAsComponents;
            bool oldIgnore = Safe(() => idm.IgnoreHiddenBodies, false);
            try
            {
                // VERIFIED recipe: TreatCoincidenceAsInterference, TreatSubAssembliesAsComponents, GetInterferences, Done.
                idm.TreatCoincidenceAsInterference = includeCoincident;
                idm.TreatSubAssembliesAsComponents = true;
                // S194: hidden bodies are listed and marked, not left out: SOLIDWORKS keeps the user's own setting here.
                idm.IgnoreHiddenBodies = false;
                if (oldIgnore)
                    checks.Add("SOLIDWORKS' option to ignore hidden bodies was on in this session; it is off for this check, so a hidden body's overlaps are listed and marked hidden");
                // VERIFIED live: GetInterferences still answers with the options the manager had when it was obtained;
                // GetInterferenceCount recomputes with the new ones (touching cubes: 0 interferences, then count 1).
                int expected = idm.GetInterferenceCount();
                var found = idm.AsmInterferences();
                listed = found.Count;
                int recount = found.Count == expected ? expected : idm.GetInterferenceCount();
                if (found.Count != recount)
                    ctx.Warn($"SOLIDWORKS counted {expected} interference(s) (GetInterferenceCount, {recount} asked again) but listed {found.Count} " +
                             "(GetInterferences); the result is built from the pairs listed.");
                int bodiesChecked = 0;
                var pending = new List<(List<AsmInterference> Into, List<string> Names, List<IComponent2> Comps, double V, double[]? Center, BoxMm? Box)>();
                foreach (var i in found)
                {
                    double v = i.Volume;
                    if (Units.Mm3(v) > 0) overlapping++; // as the row reads it: a sliver that rounds to 0 mm³ touches
                    var comps = i.AsmInterferingComponents();
                    var names = comps.Select(c => c.Name2).ToList();
                    // S208: with several names, a pair with one of them and a component not named is given apart.
                    List<AsmInterference> into = rows;
                    if (among is not null && !AsmMath.Involves(names, among))
                    {
                        var hit = AsmMath.NamesHit(names, among);
                        if (among.Count == 1 || hit.Count == 0) continue;
                        othersHit.Add(hit);
                        into = withOthers;
                    }
                    double[]? center = null;
                    BoxMm? overlapBox = null;
                    try
                    {
                        if (i.AsmInterferenceBody() is IBody2 body)
                        {
                            // The body is in the assembly's frame; its extremes, as every box here (S52), not GetBodyBox's loose bound.
                            var (box, approx) = TightBox.Of([body]);
                            if (box is not null && Units.Mm3(v) > 0) overlapBox = BoxMm.FromMeters(box, approx);
                            if (box is not null) center = Units.Mm(new Vec3((box[0] + box[3]) / 2, (box[1] + box[4]) / 2, (box[2] + box[5]) / 2));
                            var mp = body.MassOfBody();
                            if (mp.Length >= 4 && v > 0)
                            {
                                bodiesChecked++;
                                if (Math.Abs(mp[3] - v) > 1e-6 * v + 1e-15)
                                    ctx.Warn($"The overlap body of {string.Join(" / ", names)} measures {Units.Mm3(mp[3])} mm³, SOLIDWORKS reports {Units.Mm3(v)} mm³.");
                            }
                        }
                    }
                    catch (COMException e) when (!ComArgs.IsDisconnect(e))
                    {
                        /* the center is optional */
                    }
                    pending.Add((into, names, comps, v, center, overlapBox));
                }
                if (bodiesChecked > 0) checks.Add($"{bodiesChecked} overlap volume(s) cross-checked against the overlap bodies");

                // S194: a pair says `hidden` when a component of it, or a subassembly above it, is hidden in the assembly, or
                // when a body of it is hidden in its part. SOLIDWORKS does not say which: the check is run again ignoring hidden
                // bodies, and a pair of a part that has hidden bodies which that run does not list at the same volume holds one.
                var bodiesHidden = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
                bool HasHiddenBodies(IComponent2 c) =>
                    bodiesHidden.TryGetValue(CompPath(c), out bool known) ? known : bodiesHidden[CompPath(c)] = PartHasHiddenBodies(c);
                List<(string Key, double V)>? visible = null;
                if (pending.Any(p => p.Comps.Any(HasHiddenBodies)))
                {
                    idm.IgnoreHiddenBodies = true;
                    int again = idm.GetInterferenceCount();
                    visible = [.. idm.AsmInterferences().Select(i2 => (AsmMath.PairKey(i2.AsmInterferingComponents().Select(c => c.Name2)), i2.Volume))];
                    if (visible.Count != again)
                        ctx.Warn($"SOLIDWORKS counted {again} interference(s) ignoring hidden bodies but listed {visible.Count}; which pairs hold a hidden body is read from the pairs listed.");
                }
                foreach (var (into, names, comps, v, center, box) in pending)
                {
                    bool hidden = comps.Any(HiddenInAssembly);
                    if (!hidden && visible is not null && comps.Any(HasHiddenBodies))
                    {
                        string key = AsmMath.PairKey(names);
                        int at = visible.FindIndex(x => x.Key == key && AsmMath.SameVolume(x.V, v));
                        if (at < 0) hidden = true;
                        else visible.RemoveAt(at);
                    }
                    if (hidden) hiddenPairs++;
                    into.Add(new AsmInterference { Components = names, VolumeMm3 = Units.Mm3(v), CenterMm = center, Box = box, Hidden = hidden ? true : null });
                }
            }
            finally
            {
                try
                {
                    idm.TreatCoincidenceAsInterference = oldCoincident;
                    idm.TreatSubAssembliesAsComponents = oldSub;
                    idm.IgnoreHiddenBodies = oldIgnore;
                }
                catch (COMException e) when (!ComArgs.IsDisconnect(e))
                {
                    ctx.Warn("The interference detection options could not be restored.");
                }
                idm.Done();
            }
        }
        finally
        {
            if (giveBack is not null)
            {
                int e = 0;
                try { ctx.App.ActivateDoc3(ctx.Title(giveBack), false, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref e); }
                catch (COMException ex) when (!ComArgs.IsDisconnect(ex)) { ctx.Warn($"'{ctx.Title(giveBack)}' could not be activated again: {ex.Message}"); }
            }
        }
        rows = [.. rows.OrderByDescending(r => r.VolumeMm3)];
        // S62 (e), S208: say how the numbers come about. With includeCoincident SOLIDWORKS lists touching faces as
        // interferences of volume 0; listed / overlapping / touching are then those of the pairs the filter kept.
        checks.Insert(0, AsmMath.InterferenceLine(listed, overlapping, includeCoincident, among, rows.Count, othersHit, subsWithPairs, hiddenPairs));
        int keptOverlapping = rows.Count(r => r.VolumeMm3 > 0);
        return new AsmInterferenceResult
        {
            Doc = ctx.Title(d),
            Count = rows.Count,
            Listed = among is null ? listed : rows.Count,
            Overlapping = among is null ? overlapping : keptOverlapping,
            Touching = !includeCoincident ? null : among is null ? listed - overlapping : rows.Count - keptOverlapping,
            Whole = among is null ? null : new AsmInterferenceTotals
            {
                Listed = listed, Overlapping = overlapping, Touching = includeCoincident ? listed - overlapping : null,
            },
            TotalVolumeMm3 = Math.Round(rows.Sum(r => r.VolumeMm3), 3),
            Frame = rows.Count + withOthers.Count > 0 ? PointFrame.Assembly : null,
            Interferences = rows,
            WithOthers = among is { Count: > 1 } ? [.. withOthers.OrderByDescending(r => r.VolumeMm3)] : null,
            Among = among,
            IncludeCoincident = includeCoincident,
            Rebuilt = rebuilt,
            LeftDirtyOwned = leftMine.Count > 0 ? leftMine : null,
            LeftDirtyForeign = ListTrim.First(leftTheirs),
            LeftDirtyForeignCount = leftTheirs.Count > 0 ? leftTheirs.Count : null,
            Checks = checks,
        };
    }

    /// <summary>
    /// S209: the documents waiting for a rebuild (IModelDocExtension.NeedsRebuild2), the assembly first, then the
    /// components' own documents at every level, each once: a part changed through its own document leaves the assembly's
    /// mates unsolved, and SOLIDWORKS then checks the components where they were. S180: a subassembly solved as flexible is
    /// left out: its own document reads waiting after every rebuild of its parent, and after a save.
    /// </summary>
    internal static List<string> PendingRebuilds(SwContext ctx, IModelDoc2 d, IAssemblyDoc asm)
    {
        var pending = new List<string>();
        if (Pending(d)) pending.Add(ctx.Title(d));
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var c in asm.Components(false))
        {
            if (Safe(() => (object?)c.GetModelDoc2() as IModelDoc2, null) is not IModelDoc2 m) continue; // lightweight or suppressed
            string title = ctx.Title(m);
            if (seen.Add(title) && Pending(m) && !(IsSubassembly(c) && IsFlexible(c))) pending.Add(title);
        }
        return pending;
    }

    /// <summary>SOLIDWORKS' own flag on a document: a rebuild waits.</summary>
    internal static bool Pending(IModelDoc2 m) =>
        Safe(() => m.Extension.NeedsRebuild2, 0) != (int)swModelRebuildStatus_e.swModelRebuildStatus_FullyRebuilt;

    /// <summary>
    /// S180: what a document reading NeedsRebuild2 waits for: the components' documents that wait too, and the open documents
    /// it references that wait and are no component of it (the base of a derived part), which its own rebuild may not reach.
    /// </summary>
    internal static (List<string> Components, List<string> Outside) WaitingFor(SwContext ctx, IModelDoc2 d)
    {
        List<string> inside = [], comps = [];
        if (d.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY && d is IAssemblyDoc asm)
        {
            inside = [.. PendingRebuilds(ctx, d, asm).Where(t => !Eq(t, ctx.Title(d)))];
            comps = [.. asm.Components(false).Select(CompPath)];
        }
        var refs = Safe(() => d.DependencyPairs(traverse: true), []);
        var outside = ctx.App.Documents()
            .Where(o => !ReferenceEquals(o, d) && Pending(o))
            .Where(o => Safe(() => o.GetPathName(), "") is { Length: > 0 } p && refs.Any(r => Eq(r, p)) && !comps.Any(c => Eq(c, p)))
            .Select(ctx.Title).ToList();
        return (inside, outside);
    }

    /// <summary>
    /// S209: rebuilds what waits for a rebuild before the check, as doc_rebuild does (EditRebuild3, then ForceRebuild3 when
    /// something still waits), recorded as doc_rebuild records it, and names what it left unsaved (S148 b). A document the
    /// server may not change (the user's, or one with a sketch open) is not rebuilt: the result warns instead. Returns true
    /// when rebuilt, false when it waited and was not, null when nothing waited.
    /// </summary>
    private static (bool? Rebuilt, List<string> Mine, List<string> Theirs) RebuildPending(SwContext ctx, IModelDoc2 d, IAssemblyDoc asm,
        List<string> checks)
    {
        var pending = PendingRebuilds(ctx, d, asm);
        if (pending.Count == 0) return (null, [], []);
        string? notMine = ctx.DocEntry.Class == DocClass.Foreign ? "it is not this server's document"
            : d.SketchInEdit() is ISketch open ? $"its sketch '{((IFeature)open).Name}' is open"
            : null;
        if (notMine is not null)
        {
            ctx.Warn(AsmMath.NotRebuilt(ctx.Title(d), pending, notMine, ctx.DocEntry.Class != DocClass.Foreign));
            return (false, [], []);
        }
        using var prefs = ctx.SystemPrefs();
        prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false); // the What's Wrong box is modal
        var dirtyBefore = FeatureManagementService.OtherDocsUnsaved(ctx, d);
        bool asmDirty = Safe(() => d.GetSaveFlag(), false);
        var record = ctx.ServerRebuild(d);
        d.EditRebuild3();
        bool forced = false;
        if (PendingRebuilds(ctx, d, asm).Count > 0)
        {
            forced = true;
            d.ForceRebuild3(false);
        }
        record();
        var still = PendingRebuilds(ctx, d, asm);
        var (mine, theirs) = FeatureManagementService.NewlyUnsaved(ctx, d, dirtyBefore);
        checks.Add(AsmMath.Rebuilt(pending, forced, !asmDirty && Safe(() => d.GetSaveFlag(), false)));
        if (still.Count > 0)
            ctx.Warn($"Still waiting for a rebuild after it: {string.Join(", ", still.Take(5))}{(still.Count > 5 ? $" and {still.Count - 5} more" : "")}; " +
                     "doc_rebuild lists the errors.");
        return (true, mine, theirs);
    }

    // ================================================================== asm_replace

    public Task<AsmReplaceResult> ReplaceAsync(AsmReplaceRequest q, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(q.Component))
            throw SwException.InvalidArgument("'component' is required, e.g. \"bracket-1\" (asm_component_list shows the names).");
        if (string.IsNullOrWhiteSpace(q.Path))
            throw SwException.InvalidArgument("'path' is required: the saved .sldprt/.sldasm that replaces the component.");
        return session.RunAsync("asm_replace", ctx => Replace(ctx, q, Clean(q.Configuration)), RunOptions.Write(q.Doc) with { Timeout = Long(180) }, ct);
    }

    private static AsmReplaceResult Replace(SwContext ctx, AsmReplaceRequest q, string? config)
    {
        var asm = ctx.Assembly();
        var d = (IModelDoc2)asm;
        NoOpenSketch(d);
        var c = EntityResolver.Component(asm, q.Component!);
        string oldName = c.Name2;
        if (ParentOf(c) is IComponent2 parent)
            throw SwException.InvalidArgument($"'{oldName}' is inside subassembly '{parent.Name2}'.",
                $"Replace it inside that subassembly, or suppress it (asm_component_set) and asm_insert {{path, like:'{oldName}'}}: the new one stands in its place, at the top level.");
        string oldPath = CompPath(c);
        if (oldPath.Length == 0) throw SwException.InvalidArgument($"'{oldName}' has no file (a virtual component?), so it can't be replaced.");
        var file = ResolveFile(ctx, q.Path!, "path");
        if (SamePath(file.Full, oldPath)) throw SwException.InvalidArgument($"'{oldName}' already uses '{file.Full}'.");
        if (SamePath(file.Full, DocumentRegistry.SafePath(d))) throw SwException.InvalidArgument("An assembly can't contain itself.");
        config = MatchConfig(ctx, file, config);

        var beforeRows = asm.Components(true).Select(x => (Name: x.Name2, Path: CompPath(x))).ToList();
        int oldCount = beforeRows.Count(x => SamePath(x.Path, oldPath));
        var matesBefore = Mates(d).Select(m => m.Name).ToList();
        var held = q.ReattachMates
            ? HeldMates(d, q.AllInstances ? [.. beforeRows.Where(x => SamePath(x.Path, oldPath)).Select(x => x.Name)] : [oldName]) : [];
        var places = Placements(asm);
        using var prefs = ctx.SystemPrefs();
        prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
        bool ok;
        var openBefore = ctx.App.Documents();
        var opened = EnsureLoaded(ctx, d, file, prefs);
        try
        {
            d.ClearSelection2(true);
            if (!SelectComponent(d, c, false, 0))
                throw new SwException(ErrorCodes.FeatureFailed, $"Could not select '{oldName}' to replace it.");
            int choice = config is null
                ? (int)swReplaceComponentsConfiguration_e.swReplaceComponentsConfiguration_MatchName
                : (int)swReplaceComponentsConfiguration_e.swReplaceComponentsConfiguration_ManuallySelect;
            ok = asm.ReplaceComponents2(file.Full, config ?? "", q.AllInstances, choice, q.ReattachMates);
        }
        finally
        {
            d.ClearSelection2(true);
            CloseLoaded(ctx, d, opened);
        }
        ctx.Documents.LoadedByCall(ctx.App.Documents(), openBefore); // S230
        d.EditRebuild3();

        var after = asm.Components(true);
        var afterRows = after.Select(x => (Name: x.Name2, Path: CompPath(x), Comp: x)).ToList();
        int oldLeft = afterRows.Count(x => SamePath(x.Path, oldPath));
        int expected = q.AllInstances ? oldCount : 1;
        var fresh = afterRows.Where(x => SamePath(x.Path, file.Full) && !beforeRows.Any(b => Eq(b.Name, x.Name) && SamePath(b.Path, x.Path))).ToList();
        if (oldLeft != oldCount - expected || fresh.Count < expected)
            throw new SwException(ok ? ErrorCodes.VerifyFailed : ErrorCodes.FeatureFailed,
                $"asm_replace: '{oldName}' was not replaced (ReplaceComponents2 returned {ok}): {oldLeft} component(s) still use " +
                $"'{System.IO.Path.GetFileName(oldPath)}' and {fresh.Count} new one(s) use '{System.IO.Path.GetFileName(file.Full)}'.",
                "Check that the new file opens (doc_open) and, with 'configuration', that the configuration exists.");

        var oldNames = beforeRows.Where(x => SamePath(x.Path, oldPath)).Select(x => x.Name).ToList();
        var replaced = new List<AsmReplaced>();
        if (q.AllInstances && oldNames.Count == fresh.Count)
            for (int i = 0; i < fresh.Count; i++) replaced.Add(new AsmReplaced { From = oldNames[i], To = fresh[i].Name });
        else
            replaced.Add(new AsmReplaced { From = oldName, To = fresh[0].Name });

        var checks = new List<string>
        {
            $"{expected} component(s) now reference {System.IO.Path.GetFileName(file.Full)}; {oldLeft} still reference {System.IO.Path.GetFileName(oldPath)}",
        };
        string NowNamed(string n) => replaced.FirstOrDefault(r => Eq(r.From, n))?.To ?? n;
        // S259: only the names left in the assembly; a replaced component stands under its new one.
        var stood = PlacementMap([.. places.Select(p => (NowNamed(p.Name), p.Parent, p.Raw)).DistinctBy(p => p.Item1, StringComparer.OrdinalIgnoreCase)]);
        var (repointed, notRepointed, swapped) = Repoint(ctx, d, asm, held, stood);
        var stands = Placements(asm);
        var shifted = AsmMath.Moved(stood, stands, PosTol).Where(n => stood[n].Raw.Length >= 13).ToList();
        if (shifted.Count > 0)
            ctx.Warn($"The replacement moved {shifted.Count} component(s): " +
                     string.Join("; ", shifted.Take(5).Select(n => $"'{n}' stands with {AsmMath.StandsAt(stood[n].Raw, stands.First(x => Eq(x.Name, n)).Raw)}")) +
                     $"{(shifted.Count > 5 ? $"; and {shifted.Count - 5} more" : "")}. asm_mate_list shows what holds them.");
        if (repointed.Count > 0)
            checks.Add($"{repointed.Count} mate(s) SOLIDWORKS lost taken to the face at the same place: no error, type, alignment and value kept, none moved a component" +
                       (swapped.Count > 0 ? $" (the axis of the new face runs the other way, so the alignment was swapped: {string.Join(", ", swapped)})" : ""));
        if (notRepointed.Count > 0)
            ctx.Warn($"{notRepointed.Count} mate(s) were lost: {string.Join("; ", notRepointed.Take(10))}" +
                     $"{(notRepointed.Count > 10 ? $"; and {notRepointed.Count - 10} more (matesInError)" : "")}. SOLIDWORKS re-attaches a mate by the old " +
                     "part's own faces, so only a copy of the old part under a new name, changed there, keeps them all. " +
                     "Make each again (asm_mate_add) and delete the old one (feature_delete).");
        var mates = Mates(d);
        var lost = matesBefore.Where(n => !mates.Any(m => Eq(m.Name, n))).ToList();
        if (lost.Count > 0) ctx.Warn($"The replacement removed {lost.Count} mate(s): {string.Join(", ", lost.Take(10))}.");
        var inError = mates.Where(m => MateError(m).Error != 0 || ComponentGone(m.Feature)).Select(m => MateRow(ctx, d, m)).ToList();
        checks.Add(inError.Count == 0 ? $"{mates.Count} mate(s), none in error" : $"{inError.Count} of {mates.Count} mate(s) in error or warning");
        ctx.App.GetRunningCommandInfo(out _, out string pm, out _);
        if (!string.IsNullOrWhiteSpace(pm))
            ctx.Warn($"SOLIDWORKS left the '{pm}' PropertyManager open after the replacement; ask the user to close it (the next change is refused until then).");
        var counts = MateCounts(d);
        return new AsmReplaceResult
        {
            Doc = ctx.Title(d),
            Replaced = replaced,
            OldPath = oldPath,
            NewPath = file.Full,
            Components = fresh.Take(20).Select(x => Info(ctx, x.Comp, counts)).ToList(),
            MatesRepointed = repointed.Count > 0 ? repointed : null,
            MatesInError = inError,
            Frame = inError.Count > 0 ? PointFrame.Assembly : null,
            Verified = checks,
        };
    }

    // ================================================================== components: frames and info

    /// <summary>
    /// A component's placement read the way SOLIDWORKS applies it: the origin (ArrayData 9..11, VERIFIED) and the images of
    /// the part's x, y and z axes (MathVector.MultiplyTransform). <see cref="Raw"/> is the ArrayData (for exact restore).
    /// </summary>
    internal sealed record Frame(Vec3 Origin, Vec3 X, Vec3 Y, Vec3 Z, double[] Raw)
    {
        public double[] R => AsmMath.FromAxes(X, Y, Z);
    }

    private static Frame FrameOf(SwContext ctx, IComponent2 c)
    {
        MathTransform? xf = c.Transform2;
        if (xf is null) return new Frame(Vec3.Zero, Vec3.UnitX, Vec3.UnitY, Vec3.UnitZ, []);
        var raw = ComArgs.Doubles((object?)xf.ArrayData);
        var mu = ctx.Math;
        var origin = raw.Length >= 12 ? new Vec3(raw[9], raw[10], raw[11]) : mu.AsmMapPoint(xf, Vec3.Zero);
        return new Frame(origin, mu.AsmMapVector(xf, Vec3.UnitX).Normalized(), mu.AsmMapVector(xf, Vec3.UnitY).Normalized(),
            mu.AsmMapVector(xf, Vec3.UnitZ).Normalized(), raw);
    }

    private static bool Matches(Frame got, Frame want) =>
        got.Origin.DistanceTo(want.Origin) <= PosTol && got.X.DistanceTo(want.X) <= AxisTol && got.Y.DistanceTo(want.Y) <= AxisTol &&
        got.Z.DistanceTo(want.Z) <= AxisTol;

    /// <summary>
    /// Places a component at <paramref name="want"/> through IComponent2.Transform2 and reads it back with
    /// MathPoint/MathVector.MultiplyTransform, so the check doesn't depend on the ArrayData layout. Candidates, in order:
    /// CreateTransform with the row layout (VERIFIED without rotation; the convention Geometry/Xform assumes),
    /// ComposeTransform from the axes, and (rotations only) CreateTransform with the column layout. The first that reads
    /// back wins and is named in <paramref name="checks"/>: with a rotation that names the convention SOLIDWORKS uses.
    /// <paramref name="allowSolve"/> (a new component without mates) adds SetTransformAndSolve2 as the last resort; moves
    /// never solve, so no other component moves.
    /// </summary>
    private static Frame Place(SwContext ctx, IComponent2 c, Frame want, List<string> checks, bool allowSolve)
    {
        var mu = ctx.Math;
        bool rotated = !AsmMath.IsIdentity(want.R, 1e-12);
        var candidates = new List<(string How, MathTransform Xf)>();
        var attempts = new List<string>();
        if (mu.AsmTransform(AsmMath.RowLayout(want.X, want.Y, want.Z, want.Origin)) is MathTransform rows)
            candidates.Add(("CreateTransform (row layout)", rows));
        else attempts.Add("CreateTransform (row layout): refused");
        if (mu.ComposeTransform(mu.AsmVector(want.X), mu.AsmVector(want.Y), mu.AsmVector(want.Z), mu.AsmVector(want.Origin), 1.0) is MathTransform composed)
            candidates.Add(("ComposeTransform", composed));
        else attempts.Add("ComposeTransform: refused");
        if (rotated)
        {
            if (mu.AsmTransform(AsmMath.ColumnLayout(want.X, want.Y, want.Z, want.Origin)) is MathTransform cols)
                candidates.Add(("CreateTransform (column layout)", cols));
            else attempts.Add("CreateTransform (column layout): refused");
        }
        if (candidates.Count == 0) throw new SwException(ErrorCodes.Internal, "SOLIDWORKS could not build the placement transform.");

        var passes = allowSolve ? new[] { false, true } : [false];
        foreach (bool solve in passes)
        {
            foreach (var (how, xf) in candidates)
            {
                string via = solve ? "SetTransformAndSolve2" : "Transform2";
                if (solve)
                {
                    if (!c.SetTransformAndSolve2(xf))
                    {
                        attempts.Add($"{how} via {via}: refused");
                        continue;
                    }
                }
                else
                {
                    c.Transform2 = xf;
                }
                var got = FrameOf(ctx, c);
                if (Matches(got, want))
                {
                    checks.Add($"placed with {how} via {via}{(rotated ? " (rotated: this layout is the one SOLIDWORKS applies)" : "")}");
                    if (attempts.Count > 0)
                        ctx.Warn($"'{c.Name2}' was placed with {how} via {via} after: {string.Join("; ", attempts)}.");
                    return got;
                }
                attempts.Add($"{how} via {via} gave origin [{Pt(got.Origin)}], x [{Dir(got.X)}], y [{Dir(got.Y)}]");
            }
        }
        throw new SwException(ErrorCodes.VerifyFailed,
            $"'{c.Name2}' could not be placed with its origin at [{Pt(want.Origin)}] mm, x axis [{Dir(want.X)}], y axis [{Dir(want.Y)}]: " +
            string.Join("; ", attempts.Take(6)) + ".",
            "Mates or a fixed state may hold it (asm_mate_list, asm_component_list).");
    }

    private static bool TrySet(IComponent2 c, MathTransform xf, double[] raw)
    {
        c.Transform2 = xf;
        return !AsmMath.Changed(raw, Safe(() => c.AsmXformData(), Array.Empty<double>()));
    }

    /// <summary>ArrayData of every component at every level, by full name, with its parent's full name (S78 a).</summary>
    private static List<(string Name, string? Parent, double[] Raw)> Placements(IAssemblyDoc asm) => Placements(asm.Components(false));

    /// <summary>The parent is read from the full name ("sub-1/part-1"), not asked for: each COM call here is made once per component (S183).</summary>
    private static List<(string Name, string? Parent, double[] Raw)> Placements(List<IComponent2> components) =>
        components.Select(c =>
        {
            string name = c.Name2;
            int slash = name.LastIndexOf('/');
            return (name, slash > 0 ? name[..slash] : null, Safe(() => c.AsmXformQuick(), Array.Empty<double>()));
        }).ToList();

    /// <summary>
    /// <see cref="Placements"/> by full name, the reading before a change that <see cref="AsmMath.Moved"/> compares a later one
    /// with to name every component that moved (S78, S196).
    /// </summary>
    private static Dictionary<string, (string? Parent, double[] Raw)> PlacementMap(List<(string Name, string? Parent, double[] Raw)> places) =>
        places.ToDictionary(x => x.Name, x => (x.Parent, x.Raw), StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Puts every component, at every level, that moved since <paramref name="placed0"/> back (exact ArrayData round trip),
    /// parents before their children, then rebuilds: a component the mates that stay hold elsewhere goes where they place it,
    /// here and not at the next rebuild, and is named with that place (S196). A fixed component is not touched. Returns
    /// sentences that start with a space, or "" when nothing had moved.
    /// </summary>
    private static string RestoreMoved(SwContext ctx, IModelDoc2 d, IAssemblyDoc asm, Dictionary<string, (string? Parent, double[] Raw)> placed0)
    {
        var moved = AsmMath.Moved(placed0, Placements(asm));
        if (moved.Count == 0) return "";
        var comps = asm.Components(false).GroupBy(c => c.Name2, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        var taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string name in moved.OrderBy(n => n.Count(ch => ch == '/')))
        {
            var r0 = placed0[name].Raw;
            if (r0.Length < 13 || !comps.TryGetValue(name, out var c) || (ParentOf(c) is null && IsFixedComponent(c))) continue;
            if (ctx.Math.AsmTransform(r0) is MathTransform xf && Safe(() => TrySet(c, xf, r0), false)) taken.Add(name);
        }
        Safe(() => d.EditRebuild3(), false);
        var now = Placements(asm);
        var left = AsmMath.Moved(placed0, now, PosTol);
        var back = moved.Where(n => !left.Any(l => Eq(l, n))).ToList();
        string text = back.Count > 0 ? $" Moved {string.Join(", ", back)} back." : "";
        if (left.Count == 0) return text;
        return text + " Not back where it was: " +
               string.Join("; ", left.Take(5).Select(n => $"'{n}' stands with {AsmMath.StandsAt(placed0[n].Raw, now.First(x => Eq(x.Name, n)).Raw)}, " +
                   (taken.Contains(n) || !moved.Any(m => Eq(m, n)) ? "where the rebuild with the other mates puts it" : "SOLIDWORKS did not take its old place"))) +
               (left.Count > 5 ? $"; and {left.Count - 5} more (asm_component_list)" : "") + ".";
    }

    /// <summary>
    /// A component's box in the assembly: its bodies' extreme points mapped through its transform (S52); a subassembly's,
    /// the union of its unsuppressed children's boxes as they are placed (S52 c: a flexible one's child moves out of its
    /// file's placement, which IComponent2.GetBox keeps); with neither (lightweight, an empty subassembly) SOLIDWORKS'
    /// own box, which is the part's box turned and re-boxed: approximate.
    /// </summary>
    private static (double[]? Box, bool Approximate) CompBox(IComponent2 c)
    {
        var bodies = c.Bodies(swBodyType_e.swSolidBody).Concat(c.Bodies(swBodyType_e.swSheetBody)).ToList();
        if (bodies.Count > 0 && c.Transform2 is IMathTransform t)
            return TightBox.Of(bodies, new Xform(ComArgs.Doubles((object?)t.ArrayData)));
        double[]? box = null;
        bool approx = false;
        foreach (var k in c.AsmChildren())
        {
            if (k.GetSuppression2() == (int)swComponentSuppressionState_e.swComponentSuppressed) continue;
            var (kb, ka) = CompBox(k);
            if (kb is null) continue;
            approx |= ka;
            box = box is null ? kb : [Math.Min(box[0], kb[0]), Math.Min(box[1], kb[1]), Math.Min(box[2], kb[2]),
                Math.Max(box[3], kb[3]), Math.Max(box[4], kb[4]), Math.Max(box[5], kb[5])];
        }
        if (box is not null) return (box, approx);
        var loose = c.AsmCompBox();
        return loose.Length == 6 ? (loose, true) : (null, false);
    }

    /// <summary>Fixed and constrained as <see cref="Info"/> reads them (a child of flexible subassemblies by its tree mark, S77).</summary>
    private static (bool Fixed, string? Constrained) ConstrainedState(SwContext ctx, IComponent2 c)
    {
        var flex = Safe(() => FlexibleChildState(ctx, c), null);
        if (flex is { } f) return (f.Fixed, f.Constrained);
        int? cs = Safe<int?>(() => c.GetConstrainedStatus(), null);
        return (Safe(() => c.IsFixed(), false), cs is int s ? AsmParse.ConstrainedName(s) : null);
    }

    private static AsmComponentInfo Info(SwContext ctx, IComponent2 c, AsmMateCounts? mates)
    {
        string name = c.Name2;
        int supp = Safe(() => c.GetSuppression2(), -1);
        Frame? f = Safe<Frame?>(() => FrameOf(ctx, c), null);
        var (box, approx) = supp == (int)swComponentSuppressionState_e.swComponentSuppressed ? (null, false) : Safe(() => CompBox(c), (null, false));
        int kids = Safe(() => c.AsmChildren().Count, 0);
        string? parent = ParentOf(c)?.Name2;
        string path = CompPath(c);
        string? cfg = Safe<string?>(() => c.ReferencedConfiguration, null);
        var (isFixed, constrained) = ConstrainedState(ctx, c);
        return new AsmComponentInfo
        {
            Name = name,
            Path = path.Length == 0 ? null : path,
            Configuration = string.IsNullOrEmpty(cfg) ? null : cfg,
            Fixed = isFixed,
            Suppression = AsmParse.SuppressionName(supp),
            Visible = IsVisible(c),
            OriginMm = f is null ? null : Units.Mm(f.Origin),
            Rotation = f is null ? null : AsmMath.Rows(f.R),
            Box = BoxMm.FromMeters(box, approx),
            Constrained = constrained,
            Mates = mates?.Direct.GetValueOrDefault(name),
            MatesToChildren = mates is not null && mates.ToChildren.TryGetValue(name, out int below) ? below : null,
            Children = kids > 0 ? kids : null,
            Parent = parent,
            Flexible = IsSubassembly(c) ? IsFlexible(c) : null,
        };
    }

    /// <summary>
    /// A child of flexible subassemblies, as the mark on its node in the top assembly's FeatureManager reads it (S77):
    /// IComponent2.IsFixed and GetConstrainedStatus read every nested component fixed and fully defined, though a
    /// flexible subassembly lets a child that floats in its own file move (VERIFIED 2026-11-16, 2023 SP3). Null for a
    /// top-level component, under a rigid subassembly (it moves only with that) or when the node is not found.
    /// </summary>
    private static (bool Fixed, string Constrained)? FlexibleChildState(SwContext ctx, IComponent2 c)
    {
        var chain = new List<IComponent2> { c };
        for (var p = ParentOf(c); p is not null; p = ParentOf(p))
        {
            if (!IsFlexible(p)) return null;
            chain.Insert(0, p);
        }
        if (chain.Count < 2) return null;
        var root = (object?)ctx.Doc.FeatureManager.GetFeatureTreeRootItem2((int)swFeatMgrPane_e.swFeatMgrPaneBottom) as ITreeControlItem;
        ITreeControlItem? item = root?.GetFirstChild(), hit = null;
        foreach (var link in chain)
        {
            for (hit = null; item is not null && hit is null; item = item.GetNext())
                if (item.ObjectType == (int)swTreeControlItemType_e.swFeatureManagerItem_Component &&
                    (object?)item.Object is IComponent2 k && Eq(k.Name2, link.Name2)) hit = item;
            if (hit is null) return null;
            item = hit.GetFirstChild();
        }
        return AsmMath.TreeMark(hit?.Text);
    }

    private static AsmComponentState State(IComponent2 c) => new()
    {
        Fixed = c.IsFixed(),
        Suppression = AsmParse.SuppressionName(c.GetSuppression2()),
        Visible = IsVisible(c),
        Configuration = Safe<string?>(() => c.ReferencedConfiguration, null),
        Flexible = IsSubassembly(c) ? IsFlexible(c) : null,
    };

    private static bool IsVisible(IComponent2 c) => Safe(() => c.Visible, 1) == (int)swComponentVisibilityState_e.swComponentVisible;

    /// <summary>S194: the component, or a subassembly above it, is hidden in the assembly.</summary>
    private static bool HiddenInAssembly(IComponent2 c)
    {
        for (var k = c; k is not null; k = ParentOf(k))
            if (!IsVisible(k)) return true;
        return false;
    }

    /// <summary>S194: the part behind a component holds a solid body hidden in it (IPartDoc.GetBodies2, all against visible only).</summary>
    private static bool PartHasHiddenBodies(IComponent2 c) =>
        Safe(() => c.AsmModelDoc() is IPartDoc part &&
                   part.Bodies(swBodyType_e.swSolidBody, false).Count > part.Bodies(swBodyType_e.swSolidBody, true).Count, false);

    /// <summary>
    /// S148 (a): components added to (or removed from) a subassembly in its own open document read stale from its
    /// parent until it is saved and the parent rebuilt with force (a move there reads at once); a subassembly whose
    /// open document holds other top-level components than the parent reads is warned of, with the way.
    /// </summary>
    private static void WarnStaleSubassemblies(SwContext ctx, IAssemblyDoc asm)
    {
        var subs = asm.Components(false)
            .Where(c => IsSubassembly(c) && Safe(() => c.GetSuppression2(), -1) != (int)swComponentSuppressionState_e.swComponentSuppressed)
            .GroupBy(CompPath, StringComparer.OrdinalIgnoreCase);
        foreach (var g in subs)
        {
            if (g.Key.Length == 0 || ctx.App.OpenDocNamed(g.Key) is not IModelDoc2 open || open is not IAssemblyDoc openAsm) continue;
            var inDoc = Safe<List<string>?>(() => [.. openAsm.Components(true).Select(c => c.Name2)], null);
            var here = g.Select(c => Safe<IReadOnlyList<string>?>(() => [.. c.AsmChildren().Select(k => k.Name2)], null)).OfType<IReadOnlyList<string>>().ToList();
            if (inDoc is null || here.Count == 0) continue;
            if (AsmMath.StaleSubassembly([.. g.Select(c => c.Name2)], ctx.Title(open), Safe(() => open.GetSaveFlag(), false), inDoc, here) is string note)
                ctx.Warn(note);
        }
    }

    /// <summary>A component whose file is an assembly (by its path, which a lightweight or suppressed one keeps).</summary>
    private static bool IsSubassembly(IComponent2 c) => CompPath(c).EndsWith(".sldasm", StringComparison.OrdinalIgnoreCase);

    private static bool IsFlexible(IComponent2 c) =>
        Safe(() => c.Solving, (int)swComponentSolvingOption_e.swComponentRigidSolving) == (int)swComponentSolvingOption_e.swComponentFlexibleSolving;

    private static bool IsRootComponent(IComponent2 c) => Safe(() => c.IsRoot(), false);

    /// <summary>The subassembly a component sits in, or null for a top-level component.</summary>
    private static IComponent2? ParentOf(IComponent2 c) =>
        Safe<IComponent2?>(() => c.GetParent(), null) is IComponent2 p && !IsRootComponent(p) ? p : null;

    private static bool IsFixedComponent(IComponent2 c) => Safe(() => c.IsFixed(), false);

    private static bool IsResolved(int suppression) =>
        suppression is (int)swComponentSuppressionState_e.swComponentFullyResolved or (int)swComponentSuppressionState_e.swComponentResolved;

    private static string CompPath(IComponent2 c)
    {
        string p = Safe(() => c.GetPathName(), "") ?? "";
        return p.Length == 0 ? "" : FullPath(p);
    }

    // ------------------------------------------------------------------ setting state

    /// <summary>Selects a component (Select4 with a mark; the VERIFIED SelectByID2 "COMPONENT" form as the fallback) and reads it back.</summary>
    private static bool SelectComponent(IModelDoc2 d, IComponent2 c, bool append, int mark)
    {
        var sm = d.Sel();
        int before = append ? sm.GetSelectedObjectCount2(-1) : 0;
        var data = sm.CreateSelectData();
        data.Mark = mark;
        if (c.Select4(append, data, false) && sm.GetSelectedObjectCount2(-1) == before + 1) return true;
        if (!append) d.ClearSelection2(true);
        string id = Safe(() => c.GetSelectByIDString(), "") ?? "";
        return id.Length > 0 && d.Extension.SelectByID2(id, "COMPONENT", 0, 0, 0, append, mark, null, 0) &&
               sm.GetSelectedObjectCount2(-1) == before + 1;
    }

    /// <summary>Fix or float: select, then IAssemblyDoc.FixComponent / UnfixComponent (VERIFIED), read back with IsFixed.</summary>
    private static void SetFixed(IModelDoc2 d, IAssemblyDoc asm, IComponent2 c, bool fix)
    {
        d.ClearSelection2(true);
        try
        {
            if (!SelectComponent(d, c, false, 0))
                throw new SwException(ErrorCodes.FeatureFailed, $"Could not select '{c.Name2}' to {(fix ? "fix" : "float")} it.");
            if (fix) asm.FixComponent();
            else asm.UnfixComponent();
        }
        finally
        {
            d.ClearSelection2(true);
        }
        if (c.IsFixed() != fix)
            throw new SwException(ErrorCodes.VerifyFailed, $"'{c.Name2}' is still {(fix ? "floating" : "fixed")} after {(fix ? "FixComponent" : "UnfixComponent")}.");
    }

    /// <summary>
    /// Rigid or flexible: <c>IComponent2.Solving</c> is read-only in the interop, so select the component and set it with
    /// IAssemblyDoc.CompConfigProperties4, passing its suppression, visibility, configuration and BOM exclusion as they are;
    /// read back with Solving.
    /// </summary>
    private static void SetFlexible(IModelDoc2 d, IAssemblyDoc asm, IComponent2 c, bool flexible)
    {
        int want = (int)(flexible ? swComponentSolvingOption_e.swComponentFlexibleSolving : swComponentSolvingOption_e.swComponentRigidSolving);
        bool ok;
        d.ClearSelection2(true);
        try
        {
            if (!SelectComponent(d, c, false, 0))
                throw new SwException(ErrorCodes.FeatureFailed, $"Could not select '{c.Name2}' to make it {(flexible ? "flexible" : "rigid")}.");
            string cfg = Safe<string?>(() => c.ReferencedConfiguration, null) ?? "";
            ok = asm.CompConfigProperties4(c.GetSuppression2(), want, IsVisible(c), cfg.Length > 0, cfg, Safe(() => c.ExcludeFromBOM, false));
        }
        finally
        {
            d.ClearSelection2(true);
        }
        d.EditRebuild3();
        if (IsFlexible(c) != flexible)
            throw new SwException(ErrorCodes.VerifyFailed,
                $"'{c.Name2}' is still {(flexible ? "rigid" : "flexible")} after CompConfigProperties4 (it returned {ok}).");
    }

    /// <summary>IComponent2.SetSuppression2, read back; select + EditSuppress2/EditUnsuppress2 as the fallback.</summary>
    private static void SetSuppression(IModelDoc2 d, IComponent2 c, int state)
    {
        int rc = c.SetSuppression2(state);
        if (SuppressionIs(c.GetSuppression2(), state)) return;
        if (state is (int)swComponentSuppressionState_e.swComponentSuppressed or (int)swComponentSuppressionState_e.swComponentFullyResolved)
        {
            d.ClearSelection2(true);
            try
            {
                if (SelectComponent(d, c, false, 0))
                {
                    if (state == (int)swComponentSuppressionState_e.swComponentSuppressed) d.EditSuppress2();
                    else d.EditUnsuppress2();
                }
            }
            finally
            {
                d.ClearSelection2(true);
            }
            if (SuppressionIs(c.GetSuppression2(), state)) return;
        }
        // S186 (b): SetSuppression2 returns swSuppressionChangeOk (2) and changes nothing when there is no file to load.
        if (state != (int)swComponentSuppressionState_e.swComponentSuppressed && FileGone(c) is string gone)
            throw new SwException(ErrorCodes.IoError,
                $"'{c.Name2}' stays {AsmParse.SuppressionName(c.GetSuppression2())}: its file '{gone}' is not on disk and no open document holds it, so SOLIDWORKS has nothing to load.",
                "SOLIDWORKS drops an imported part never saved when its last instance is suppressed: open the import again for it, or put another part " +
                $"in its place with asm_insert {{path, like:'{c.Name2}'}}.");
        throw new SwException(ErrorCodes.VerifyFailed,
            $"'{c.Name2}' is {AsmParse.SuppressionName(c.GetSuppression2())} after asking for {AsmParse.SuppressionName(state)} (SetSuppression2 returned {rc}).",
            "A component referenced by in-context features or patterns may refuse; check asm_component_list.");
    }

    /// <summary>The path of a component with no document loaded and no file on disk (S186); null when it has either.</summary>
    private static string? FileGone(IComponent2 c) =>
        Safe(() => c.GetModelDoc2() is null, false) && CompPath(c) is { Length: > 0 } p && !System.IO.File.Exists(p) ? p : null;

    private static bool SuppressionIs(int now, int want) => want switch
    {
        (int)swComponentSuppressionState_e.swComponentFullyResolved or (int)swComponentSuppressionState_e.swComponentResolved => IsResolved(now),
        (int)swComponentSuppressionState_e.swComponentLightweight or (int)swComponentSuppressionState_e.swComponentFullyLightweight =>
            now is (int)swComponentSuppressionState_e.swComponentLightweight or (int)swComponentSuppressionState_e.swComponentFullyLightweight,
        _ => now == want,
    };

    /// <summary>IComponent2.Visible (1 visible, 0 hidden), read back; select + ShowComponent2/HideComponent2 as the fallback.</summary>
    private static void SetVisible(IModelDoc2 d, IComponent2 c, bool visible)
    {
        c.Visible = visible ? (int)swComponentVisibilityState_e.swComponentVisible : (int)swComponentVisibilityState_e.swComponentHidden;
        if (IsVisible(c) == visible) return;
        d.ClearSelection2(true);
        try
        {
            if (SelectComponent(d, c, false, 0))
            {
                if (visible) d.ShowComponent2();
                else d.HideComponent2();
            }
        }
        finally
        {
            d.ClearSelection2(true);
        }
        if (IsVisible(c) != visible)
            throw new SwException(ErrorCodes.VerifyFailed, $"'{c.Name2}' is still {(visible ? "hidden" : "visible")}.");
    }

    /// <summary>Removes a component this call inserted (rollback of asm_insert).</summary>
    internal static string RemoveComponent(IModelDoc2 d, IAssemblyDoc asm, IComponent2 c, int countBefore)
    {
        string name = Safe(() => c.Name2, "the component") ?? "the component";
        d.ClearSelection2(true);
        try
        {
            if (SelectComponent(d, c, false, 0) && !d.Extension.DeleteSelection2(0)) d.EditDelete();
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e))
        {
            /* reported below */
        }
        finally
        {
            d.ClearSelection2(true);
        }
        return asm.GetComponentCount(true) == countBefore
            ? $"Rolled back: removed '{name}'."
            : $"Rollback incomplete: '{name}' is still in the assembly (asm_component_list shows it).";
    }

    // ------------------------------------------------------------------ files

    /// <summary>A component file; Step: a STEP for asm_insert, inserted through 3D Interconnect (S61 a).</summary>
    private sealed record FileRef(string Full, IModelDoc2? Open, swDocumentTypes_e Type, bool Step = false);

    /// <summary>
    /// A component file: an open, saved document (handle, title or path) or a .sldprt/.sldasm on disk; with
    /// <paramref name="step"/>, a .step/.stp on disk too.
    /// </summary>
    private static FileRef ResolveFile(SwContext ctx, string spec, string arg, bool step = false)
    {
        string s = spec.Trim().Trim('"');
        var open = ctx.App.Documents();
        IModelDoc2? doc;
        if (Regex.IsMatch(s, @"^[Dd]\d+$"))
        {
            doc = DocLocator.Find(ctx.Documents, open, s);
        }
        else
        {
            var hits = open.Where(o =>
            {
                string p = DocumentRegistry.SafePath(o);
                return Eq(DocumentRegistry.SafeTitle(o), s) || Eq(p, s) || (p.Length > 0 && Eq(System.IO.Path.GetFileName(p), s));
            }).ToList();
            if (hits.Count > 1)
                throw new SwException(ErrorCodes.EntityAmbiguous, $"'{s}' matches {hits.Count} open documents.", "Pass the handle (doc_list) or the full path.");
            doc = hits.FirstOrDefault();
        }
        if (doc is not null)
        {
            string title = ctx.Title(doc);
            int t = doc.GetType();
            if (t != (int)swDocumentTypes_e.swDocPART && t != (int)swDocumentTypes_e.swDocASSEMBLY)
                throw SwException.InvalidArgument($"'{title}' is a {SwContext.TypeName(t)}; only parts and assemblies can be components.");
            string p = DocumentRegistry.SafePath(doc);
            if (p.Length == 0)
                throw SwException.InvalidArgument($"'{title}' has not been saved yet, so it has no file to insert.",
                    $"Save it first: doc_save {{mode:'as', path:'{SafeFileName(title)}{(t == (int)swDocumentTypes_e.swDocPART ? ".sldprt" : ".sldasm")}', doc:'{ctx.Documents.Track(doc).Handle}'}}.");
            return new FileRef(FullPath(p), doc, (swDocumentTypes_e)t);
        }
        string ext = System.IO.Path.GetExtension(s).ToLowerInvariant();
        if (step && ext is ".step" or ".stp")
            return new FileRef(ctx.Paths.ForRead(s, arg), null, swDocumentTypes_e.swDocPART, Step: true);
        var type = ext switch
        {
            ".sldprt" => swDocumentTypes_e.swDocPART,
            ".sldasm" => swDocumentTypes_e.swDocASSEMBLY,
            _ => throw SwException.InvalidArgument($"'{arg}' must be a .sldprt{(step ? ", .sldasm or .step" : " or .sldasm")} file{(ext.Length == 0 ? "" : $", not '{ext}'")} (got '{s}').",
                "Pass a saved part or assembly, or the handle (D…) of an open, saved document (doc_list)" +
                (step ? "; another format: doc_open it, doc_save it as a .sldprt, and insert that." : ".")),
        };
        string full = ctx.Paths.ForRead(s, arg);
        var already = open.FirstOrDefault(o => SamePath(DocumentRegistry.SafePath(o), full));
        return new FileRef(full, already, type);
    }

    private static string? MatchConfig(SwContext ctx, FileRef file, string? want)
    {
        if (want is null) return null;
        var names = file.Open is not null ? file.Open.ConfigNames() : ctx.App.ConfigNamesOf(file.Full);
        if (names.Length == 0)
        {
            ctx.Warn($"The configurations of '{System.IO.Path.GetFileName(file.Full)}' could not be read; '{want}' was passed as given.");
            return want;
        }
        return names.FirstOrDefault(n => Eq(n, want))
               ?? throw SwException.InvalidArgument($"'{System.IO.Path.GetFileName(file.Full)}' has no configuration '{want}'.",
                   $"Its configurations: {string.Join(", ", names.Take(20))}.");
    }

    private static string MatchComponentConfig(SwContext ctx, IComponent2 c, string want)
    {
        var names = c.AsmModelDoc() is IModelDoc2 md ? md.ConfigNames() : ctx.App.ConfigNamesOf(CompPath(c));
        if (names.Length == 0) return want;
        return names.FirstOrDefault(n => Eq(n, want))
               ?? throw SwException.InvalidArgument($"'{c.Name2}' ({System.IO.Path.GetFileName(CompPath(c))}) has no configuration '{want}'.",
                   $"Its configurations: {string.Join(", ", names.Take(20))}.");
    }

    /// <summary>
    /// The component file must be loaded before AddComponent5 / ReplaceComponents2 (API documentation; the VERIFIED insert
    /// had it open). A file that isn't loaded is opened silently and the assembly brought back to the front; the caller
    /// closes it again with <see cref="CloseLoaded"/> (the assembly keeps it loaded).
    /// </summary>
    private static IModelDoc2? EnsureLoaded(SwContext ctx, IModelDoc2 asmDoc, FileRef file, PreferenceScope prefs)
    {
        if (file.Open is not null) return null;
        if (ctx.App.OpenDocNamed(file.Full) is IModelDoc2 named && SamePath(DocumentRegistry.SafePath(named), file.Full)) return null;
        prefs.Integer(SystemPrefIds.RebuildOnActivation, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc);
        int errors = 0, warnings = 0;
        var doc = (object?)ctx.App.OpenDoc6(file.Full, (int)file.Type, (int)swOpenDocOptions_e.swOpenDocOptions_Silent, "", ref errors, ref warnings) as IModelDoc2;
        if (doc is null)
            throw new SwException(ErrorCodes.IoError, $"SOLIDWORKS could not load '{file.Full}': {LoadFlags.Describe(errors, warnings)}.",
                LoadFlags.Hint(errors, ctx.Session.Revision));
        Reactivate(ctx, asmDoc);
        return doc;
    }

    /// <summary>
    /// S218: AddComponent5 gives null for a part with a reference made in the context of an assembly of this unsaved one's title, from
    /// any folder (VERIFIED 2026-12-24 on 2023 SP3; a saved one of that name takes it). The part goes in with another title set for the
    /// call. <paramref name="title"/>: the assembly's, when that took it; null when the title was not the reason.
    /// </summary>
    private static IComponent2? AddRetitled(SwContext ctx, IModelDoc2 d, Func<IComponent2?> add, out string? title)
    {
        title = null;
        string own = d.GetTitle();
        if (!d.SetTitle2($"{own} {Guid.NewGuid():N}")) return null;
        IComponent2? added;
        try { added = add(); }
        finally
        {
            if (!d.SetTitle2(own)) ctx.Warn($"The assembly's title was changed to '{d.GetTitle()}' to insert the part, and SOLIDWORKS did not take '{own}' back.");
        }
        if (added is not null) title = own;
        return added;
    }

    private static void CloseLoaded(SwContext ctx, IModelDoc2 asmDoc, IModelDoc2? opened)
    {
        if (opened is null) return;
        string title = ctx.Title(opened);
        if (title.Length > 0 && ctx.App.Documents().Count(o => Eq(ctx.Title(o), title)) == 1)
            ctx.App.CloseDoc(title);
        else
            ctx.Warn($"'{title}' was opened to load it and is still open.");
        try
        {
            Reactivate(ctx, asmDoc);
        }
        catch (SwException ex)
        {
            ctx.Warn(ex.Message);
        }
    }

    private static void Reactivate(SwContext ctx, IModelDoc2 d)
    {
        var active = ctx.ActiveDocOrNull;
        if (active is not null && DocLocator.SameDoc(active, d)) return;
        int err = ctx.ActivateDoc(d, ctx.Title(d));
        var now = ctx.ActiveDocOrNull;
        if (now is null || !DocLocator.SameDoc(now, d))
            throw new SwException(ErrorCodes.VerifyFailed, $"Could not bring '{ctx.Title(d)}' back to the front (error {err}).");
    }

    // ------------------------------------------------------------------ mates

    private sealed record MateFeat(IFeature Feature, IMate2 Mate, string Name);

    /// <summary>The mates of the assembly: IMate2 sub-features of the MateGroup folder (VERIFIED type name), folders included.</summary>
    private static List<MateFeat> Mates(IModelDoc2 d)
    {
        var list = new List<MateFeat>();
        var group = Tree.Walk(d).FirstOrDefault(f => f.GetTypeName2() == "MateGroup");
        if (group is not null) CollectMates(group, list, 0);
        return list;
    }

    private static void CollectMates(IFeature parent, List<MateFeat> list, int depth)
    {
        foreach (var f in Tree.Children(parent))
        {
            if (f.Specific() is IMate2 m) list.Add(new MateFeat(f, m, f.Name));
            else if (depth < 3) CollectMates(f, list, depth + 1);
        }
    }

    private static (int Error, bool Warning) MateError(MateFeat m) => Safe(() =>
    {
        int e = m.Feature.GetErrorCode2(out bool w);
        return (e, w);
    }, (0, false));

    /// <summary>The mates in error or warning, by name.</summary>
    private static Dictionary<string, (int Error, bool Warning)> MateErrors(IModelDoc2 d)
    {
        var map = new Dictionary<string, (int Error, bool Warning)>(StringComparer.OrdinalIgnoreCase);
        foreach (var m in Mates(d))
            if (MateError(m) is { Error: not 0 } e) map.TryAdd(m.Name, e);
        return map;
    }

    /// <summary>The components a mate references (assembly-level planes and the origin have none).</summary>
    private static List<string> MateComponents(IMate2 m)
    {
        var names = new List<string>();
        foreach (var e in MateEntities(m))
            if (EntityComponent(e) is IComponent2 c) names.Add(c.Name2);
        return names;
    }

    private static List<IMateEntity2> MateEntities(IMate2 m)
    {
        var list = new List<IMateEntity2>();
        int n = Safe(() => m.GetMateEntityCount(), 0);
        for (int i = 0; i < n; i++)
        {
            int k = i;
            if (Safe<IMateEntity2?>(() => m.MateEntity(k), null) is IMateEntity2 e) list.Add(e);
        }
        return list;
    }

    /// <summary>S324: a distance mate of points, lines or round faces only: at 0 no plane keeps the side it was on.</summary>
    internal static bool DistanceWithoutPlane(IFeature f) =>
        f.Specific() is IMate2 m && Safe(() => m.Type, -1) == (int)swMateType_e.swMateDISTANCE && MateEntities(m) is { Count: > 0 } es
        && es.All(e => Safe(() => e.ReferenceType, -1) is >= 0 and not (int)swMateEntity2ReferenceType_e.swMateEntity2ReferenceType_Plane);

    /// <summary>The component a mate entity belongs to (null for the assembly's own planes, axes and origin).</summary>
    private static IComponent2? EntityComponent(IMateEntity2 e) =>
        Safe<IComponent2?>(() => e.ReferenceComponent, null) is IComponent2 c && !IsRootComponent(c) ? c : null;

    /// <summary>
    /// S219: a mate entity whose component is gone from the assembly (a subassembly swapped on disk for a copy without the
    /// child it took): SOLIDWORKS gives the root component and no Reference, and keeps the mate free of errors, before and
    /// after a rebuild (VERIFIED 2026-12-18, 2023 SP3). The assembly's own plane, axis or origin has its feature or sketch
    /// point as Reference; a Reference that cannot be read is not taken as gone.
    /// </summary>
    private static bool EntityGone(IMateEntity2 e)
    {
        if (EntityComponent(e) is not null) return false;
        try { return (object?)e.Reference is null; }
        catch (COMException ex) when (!ComArgs.IsDisconnect(ex)) { return false; }
    }

    /// <summary>
    /// S219: true when an entity of the mate has lost its component (<see cref="EntityGone"/>); a suppressed mate is not
    /// looked at (it holds nothing).
    /// </summary>
    internal static bool ComponentGone(IFeature f) =>
        !Safe(() => f.IsSuppressed(), false) && f.Specific() is IMate2 m && MateEntities(m).Any(EntityGone);

    /// <summary>S219: what a mate whose component is gone reads as, in asm_mate_list, asm_replace and model_review.</summary>
    internal const string GoneError = "its component is gone";

    private static AsmMateCounts MateCounts(IModelDoc2 d) => AsmMateCounts.Of(Mates(d).Select(m => MateComponents(m.Mate)));

    private static List<string> MateNamesOf(IModelDoc2 d, string component) =>
        Mates(d).Where(m => MateComponents(m.Mate).Any(n => Eq(n, component))).Select(m => m.Name).ToList();

    private static AsmMateInfo MateRow(SwContext ctx, IModelDoc2 d, MateFeat mf)
    {
        var m = mf.Mate;
        var (err, warn) = MateError(mf);
        bool suppressed = Safe(() => mf.Feature.IsSuppressed(), false);
        var entities = MateEntities(m).Select(e => MateEntityRow(ctx, d, e, !suppressed)).ToList();
        bool gone = entities.Any(e => e.Gone == true);
        var dims = Safe(() => FeatureVerifier.Dimensions(mf.Feature), new List<DimensionInfo>());
        var dim = dims.FirstOrDefault(x => x.Unit is "mm" or "deg");
        int type = Safe(() => m.Type, -1);
        var (minMm, maxMm, minDeg, maxDeg) = MateLimits(mf.Feature);
        return new AsmMateInfo
        {
            Name = mf.Name,
            Type = type >= 0 ? AsmParse.MateTypeName(type) : mf.Feature.GetTypeName2(),
            Alignment = Safe<int?>(() => m.Alignment, null) is int al ? AsmParse.AlignmentName(al) : null,
            Flipped = Safe(() => m.Flipped, false) ? true : null,
            Entities = entities,
            DistanceMm = dim is { Unit: "mm" } ? dim.Value : null,
            AngleDeg = dim is { Unit: "deg" } ? dim.Value : null,
            Dimension = dim?.Name,
            MinMm = minMm,
            MaxMm = maxMm,
            MinDeg = minDeg,
            MaxDeg = maxDeg,
            Error = err == 0 ? null : err,
            ErrorName = err == 0 ? (gone ? GoneError : null) : FeatureVerifier.ErrorName(err, "Mate") + (gone ? $"; {GoneError}" : ""),
            Warning = err != 0 && warn && !gone ? true : null,
            Suppressed = suppressed ? true : null,
        };
    }

    /// <summary>
    /// S111: the limits of a limit distance mate (mm) or limit angle mate (degrees), read from the mate's definition; all null
    /// for any other mate, and when the minimum and maximum are not a range (a plain distance mate reads both at its value).
    /// </summary>
    private static (double? MinMm, double? MaxMm, double? MinDeg, double? MaxDeg) MateLimits(IFeature f)
    {
        object? def = Safe<object?>(() => f.GetDefinition(), null);
        try
        {
            if (def is IDistanceMateFeatureData dd && Range(dd.MinimumDistance, dd.MaximumDistance))
                return (Units.Mm(dd.MinimumDistance), Units.Mm(dd.MaximumDistance), null, null);
            if (def is IAngleMateFeatureData ad && Range(ad.MinimumAngle, ad.MaximumAngle))
                return (null, null, Units.Deg(ad.MinimumAngle), Units.Deg(ad.MaximumAngle));
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { }
        return (null, null, null, null);

        static bool Range(double lo, double hi) => double.IsFinite(lo) && double.IsFinite(hi) && lo < hi;
    }

    /// <summary>
    /// One mate entity, named as the other tools name it (S62 a): IMateEntity2.Reference is the feature of a plane, axis or
    /// point (VERIFIED live: IFeature, "Front Plane" of the component or the assembly), or the face, edge or vertex
    /// (IFace2 / IEdge / IVertex in the assembly's context, whose ids match face_list's on the assembly).
    /// </summary>
    private static AsmMateEntity MateEntityRow(SwContext ctx, IModelDoc2 d, IMateEntity2 e, bool active)
    {
        // ReferenceType is the geometric kind (swMateEntity2ReferenceType_e); ReferenceType2 is a swSelectType_e
        // (live: 4 = swSelDATUMPLANES for a plane mate, which read as "cylinder" when taken for the other enum).
        string kind = Safe(() => e.ReferenceType, -1) is int rt and >= 0 ? AsmParse.RefTypeName(rt) : AsmParse.SelTypeName(Safe(() => e.ReferenceType2, -1));
        object? r = Safe<object?>(() => e.Reference, null);
        string? name = r is IFeature f ? Safe<string?>(() => f.Name, null) : null;
        // S78 (c): an origin is taken as the point of the origin's sketch, which read as any sketch point would.
        if ((r is ISketchPoint sp ? Safe<object?>(() => sp.GetSketch(), null) as IFeature : r as IFeature) is IFeature of &&
            Safe(() => of.GetTypeName2(), "") == "OriginProfileFeature")
        {
            kind = "origin";
            name = Safe<string?>(() => of.Name, null);
        }
        var comp = EntityComponent(e);
        // The point the listings give it, in its component's space: what the id is registered with, too.
        Vec3? local = name is null ? Safe<Vec3?>(() => r switch
        {
            IFace2 face => Topology.InteriorPoint(face),
            IEdge edge => Topology.Describe(edge).Mid,
            IVertex v => Vec3.From(v.Point()),
            _ => null,
        }, null) : null;
        string? id = local is Vec3 at ? Safe<string?>(() => r switch
        {
            IFace2 face => ctx.Entities.IdFor(d, face, EntityResolver.Prefix(EntityKind.Face), EntityResolver.KindName(EntityKind.Face),
                Topology.SurfaceKind(face.Surface()), at),
            IEdge edge => ctx.Entities.IdFor(d, edge, EntityResolver.Prefix(EntityKind.Edge), EntityResolver.KindName(EntityKind.Edge),
                Topology.CurveKind(edge.Curve()), at),
            IVertex v => ctx.Entities.IdFor(d, v, EntityResolver.Prefix(EntityKind.Vertex), EntityResolver.KindName(EntityKind.Vertex),
                null, at),
            _ => null,
        }, null) : null;
        Vec3? point = null;
        if (id is not null)
            point = Safe<Vec3?>(() => comp is null ? local!.Value : TopoQuery.ToAssembly(comp).ApplyPoint(local!.Value), null);
        else if (kind != "set") // S300: a whole component (a lock mate's) has no point: its parameters read zeros
        {
            var p = Safe(() => ComArgs.Doubles((object?)e.EntityParams), []);
            if (p.Length >= 3)
            {
                var given = new Vec3(p[0], p[1], p[2]);
                // S255: a plane's or an axis' is given only where it lies on it; a point, an origin and an entity with neither
                // name nor id as before.
                if (kind is "point" or "origin" || name is null ||
                    (r is IFeature of2 && Safe(() => ToAsm(ctx, FeatureGeo(of2, comp), comp)?.Holds(given) == true, false)))
                    point = given;
            }
        }
        bool gone = active && r is null && EntityGone(e);
        return new AsmMateEntity
        {
            Component = comp?.Name2, Kind = kind, Name = name, Id = id,
            PickMm = point is Vec3 pt ? Units.Mm(pt) : null, Gone = gone ? true : null,
        };
    }

    /// <summary>A resolved mate entity: what to select, its component (null at the assembly level) and its geometry in its own space.</summary>
    private sealed record MateRef(Resolved R, IComponent2? Comp, AsmGeo Local, string Label);

    private static MateRef ResolveMateRef(SwContext ctx, IModelDoc2 d, IAssemblyDoc asm, EntityRef r, string arg, bool lockMate)
    {
        if (lockMate)
        {
            // Lock joins two components: {name:'bracket-1'} or {component:'bracket-1'} (which wins over a plane name).
            var cr = r.Component is not null
                ? new EntityRef { Type = "component", Name = r.Component }
                : Copy(r, type: "component");
            var res = EntityResolver.Resolve(ctx, d, cr, arg, EntityKind.Component);
            var comp = (IComponent2)res.Obj;
            return new MateRef(res, comp, AsmGeo.Other("component"), res.Label);
        }
        // 'at' alone means a face (the usual mate entity); type edge or vertex picks those.
        var rr = r.At is not null && r.Type is null && r.Id is null && r.Where is null ? Copy(r, type: "face") : r;
        var resolved = EntityResolver.ResolveOrFaceAxis(ctx, d, rr, arg, MateKinds);
        // What was found says its component first: a query's 'component' may be the subassembly that holds it (S220).
        IComponent2? owner = resolved.Component
            ?? (r.Component is not null ? EntityResolver.Component(asm, r.Component)
                : resolved.Obj is IFace2 or IEdge or IVertex ? Safe(() => ((IEntity)resolved.Obj).AsmComponentOf(), null) : null);
        if (owner is not null && IsRootComponent(owner)) owner = null;
        string label = owner is null || resolved.Label.Contains(" of ", StringComparison.Ordinal) ? resolved.Label : $"{resolved.Label} of {owner.Name2}";
        return new MateRef(resolved, owner, LocalGeo(resolved, owner), label);
    }

    /// <summary>A mate entity given as a face's axis, as that face (S243); any other as it is.</summary>
    private static MateRef? ByFace(MateRef? m)
    {
        if (m?.R.Obj is not FaceAxis x) return m;
        var face = new Resolved { Obj = x.Face, Kind = m.R.Kind, Label = m.R.Label, Pick = m.R.Pick, Component = m.R.Component };
        return m with { R = face, Local = LocalGeo(face, m.Comp) };
    }

    private static bool SameEntity(MateRef a, MateRef b)
    {
        if (ReferenceEquals(a.R.Obj, b.R.Obj)) return true;
        if (a.R.Id is not null && a.R.Id == b.R.Id) return true;
        return a.R.Kind == b.R.Kind && a.Label == b.Label && Eq(a.Comp?.Name2, b.Comp?.Name2);
    }

    private static EntityRef Copy(EntityRef r, string? type = null) => new()
    {
        Id = r.Id, Type = type ?? r.Type, At = r.At, Name = r.Name, Where = r.Where, Expect = r.Expect, Component = r.Component, Sketch = r.Sketch,
        TolMm = r.TolMm, Strict = r.Strict,
    };

    /// <summary>The entity's geometry in its own document's coordinates (part space for component entities).</summary>
    private static AsmGeo LocalGeo(Resolved r, IComponent2? comp)
    {
        try
        {
            switch (r.Obj)
            {
                case FaceAxis x:
                    return new AsmGeo('l', x.Mid, x.Dir, 0, "axis");
                case IFace2 f:
                {
                    var g = Topology.Describe(f);
                    return g.Surface switch
                    {
                        "plane" when g.Normal is Vec3 n => new AsmGeo('p', Topology.InteriorPoint(f), n, 0, "plane"),
                        "cylinder" or "cone" when g.Axis is Vec3 ax && g.AxisOrigin is Vec3 o => new AsmGeo('a', o, ax, g.Radius ?? 0, g.Surface),
                        "sphere" when g.AxisOrigin is Vec3 c => new AsmGeo('s', c, Vec3.Zero, g.Radius ?? 0, "sphere"),
                        _ => AsmGeo.Other(g.Surface),
                    };
                }
                case IEdge e:
                {
                    var g = Topology.Describe(e);
                    return g.Curve switch
                    {
                        "line" when g.Direction is Vec3 u => new AsmGeo('l', g.Start, u, 0, "line"),
                        "circle" when g.Center is Vec3 c && g.Axis is Vec3 ax => new AsmGeo('a', c, ax, g.Radius ?? 0, "circle"),
                        _ => AsmGeo.Other(g.Curve),
                    };
                }
                case IVertex v:
                    return new AsmGeo('v', Vec3.From(v.Point()), Vec3.Zero, 0, "point");
                case IFeature feat:
                    if (r.Kind == EntityKind.Origin) return new AsmGeo('v', Vec3.Zero, Vec3.Zero, 0, "origin");
                    if (FeatureGeo(feat, comp) is AsmGeo fg) return fg;
                    return AsmGeo.Other(EntityResolver.KindName(r.Kind));
            }
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e))
        {
            /* geometry unknown: the intent check reports it as not checked */
        }
        return AsmGeo.Other(EntityResolver.KindName(r.Kind));
    }

    /// <summary>A plane's, axis' or point feature's geometry in its own document's coordinates; null for another feature.</summary>
    private static AsmGeo? FeatureGeo(IFeature feat, IComponent2? comp)
    {
        // A component's plane/axis/point is read in the component's own document (part space, like its bodies).
        IFeature src = feat;
        if (comp is not null && comp.AsmModelDoc() is IModelDoc2 md && EntityResolver.FeatureByName(md, feat.Name) is IFeature own) src = own;
        switch (src.Specific())
        {
            case IRefPlane rp:
            {
                var t = rp.RefPlaneXform();
                Vec3? sense = t.Length >= 12 ? new Vec3(t[6], t[7], t[8]) : null;
                var cs = rp.RefPlaneCorners();
                if (AsmMath.PlaneNormal(cs, sense) is Vec3 n) return new AsmGeo('p', cs[0], n, 0, "plane");
                if (sense is Vec3 z) return new AsmGeo('p', new Vec3(t[9], t[10], t[11]), z.Normalized(), 0, "plane");
                break;
            }
            case IRefAxis ra:
            {
                var p = ra.RefAxisEnds();
                if (p.Length >= 6 && Vec3.From(p, 3) - Vec3.From(p) is var u && u.Length > 1e-12)
                    return new AsmGeo('l', Vec3.From(p), u.Normalized(), 0, "axis");
                break;
            }
            case IRefPoint rpt:
            {
                var xyz = rpt.RefPointXyz();
                if (xyz.Length >= 3) return new AsmGeo('v', Vec3.From(xyz), Vec3.Zero, 0, "point");
                break;
            }
        }
        return null;
    }

    /// <summary>The entity's geometry in assembly space now (the component transform applied with SOLIDWORKS' own math).</summary>
    private static AsmGeo ToAsm(SwContext ctx, MateRef m) => ToAsm(ctx, m.Local, m.Comp)!.Value;

    private static AsmGeo? ToAsm(SwContext ctx, AsmGeo? local, IComponent2? comp)
    {
        if (local is not AsmGeo g || comp is null || g.Kind == 'o') return local;
        MathTransform? xf = comp.Transform2;
        if (xf is null) return g;
        var mu = ctx.Math;
        return g with
        {
            P = mu.AsmMapPoint(xf, g.P),
            D = g.D.Length > 0 ? mu.AsmMapVector(xf, g.D).Normalized() : g.D,
        };
    }

    /// <summary>
    /// Selects one mate entity (on mark 1 unless told otherwise). Component planes, axes and points use the VERIFIED SelectByID2 form
    /// ("Front Plane@part-1@Assem1"), an origin its point ("Point1@Origin@part-1@Assem1", EXTSKETCHPOINT); everything else
    /// (and the fallback for planes, axes and points) the resolved entity's own Select (Select2/Select4).
    /// </summary>
    private static void SelectForMate(SwContext ctx, IModelDoc2 d, MateRef m, bool append, string arg, int mark = MateMark)
    {
        var sm = d.Sel();
        int before = sm.GetSelectedObjectCount2(-1);
        bool Added() => sm.GetSelectedObjectCount2(-1) == before + 1;
        // A try that failed may still have selected something (S69): dropped, so the next try is counted from 'before' again.
        void Undo() { while (sm.GetSelectedObjectCount2(-1) > before) sm.DeSelect2(sm.GetSelectedObjectCount2(-1), -1); }
        if (m.R.Obj is IFeature f && m.Comp is not null && m.R.Kind is EntityKind.Plane or EntityKind.Axis or EntityKind.Point)
        {
            string type = m.R.Kind switch { EntityKind.Plane => "PLANE", EntityKind.Axis => "AXIS", _ => "DATUMPOINT" };
            foreach (var id in SelectIds(ctx, d, f.Name, m.Comp))
            {
                if (d.Extension.SelectByID2(id, type, 0, 0, 0, append, mark, null, 0) && Added()) return;
                Undo();
            }
        }
        if (m.R.Obj is IFeature o && m.R.Kind == EntityKind.Origin)
        {
            // S68: the origin feature itself selected gives no mate (status 0); its point does (VERIFIED, selection type 25).
            string point = $"Point1@{o.Name}";
            var ids = m.Comp is null ? [point] : SelectIds(ctx, d, point, m.Comp).ToList();
            foreach (var id in ids)
            {
                if (d.Extension.SelectByID2(id, "EXTSKETCHPOINT", 0, 0, 0, append, mark, null, 0) && Added()) return;
                Undo();
            }
            throw new SwException(ErrorCodes.FeatureFailed, $"Could not select '{arg}' ({m.Label}) for the mate: SelectByID2 " +
                $"{string.Join(", ", ids.Select(x => $"'{x}'"))} (EXTSKETCHPOINT) selected nothing.");
        }
        if (m.R.Select(d, append, mark) && Added()) return;
        if (m.R.Obj is FaceAxis)
        {
            Undo();
            throw new SwException(ErrorCodes.FeatureFailed, $"Could not select '{arg}' ({m.Label}) for the mate.", FaceAxisHint);
        }
        throw new SwException(ErrorCodes.FeatureFailed, $"Could not select '{arg}' ({m.Label}) for the mate.",
            "Use a plane ({component:'part-1', name:'top'}) or a face picked in that part's coordinates ({component:'part-1', at:[x,y,z]}).");
    }

    /// <summary>S243: what to do when the axis of a face could not be picked.</summary>
    internal const string FaceAxisHint = "Add a reference axis on that face to the part (ref_axis kind 'cylinder') and give its name.";

    /// <summary>
    /// SelectByID2 names of a component's feature: "Front Plane@part-1@Assem1" (VERIFIED form), then GetSelectByIDString's form,
    /// the only one for a nested component ("Top Plane@sub-1@Assem1/part-1@sub", VERIFIED; S69).
    /// </summary>
    internal static IEnumerable<string> SelectIds(SwContext ctx, IModelDoc2 d, string feature, IComponent2 comp)
    {
        string asmPath = DocumentRegistry.SafePath(d);
        string asmName = asmPath.Length > 0 ? System.IO.Path.GetFileNameWithoutExtension(asmPath) : StripExtension(ctx.Title(d));
        // "Top Plane@sub-1/part-1@Assem1" is no name: SelectByID2 returns false and yet selects the plane (S69).
        var ids = comp.Name2.Contains('/') ? [] : new List<string> { $"{feature}@{comp.Name2}@{asmName}" };
        string byId = Safe(() => comp.GetSelectByIDString(), "") ?? "";
        if (byId.Length > 0) ids.Add($"{feature}@{byId}");
        return ids.Distinct(StringComparer.Ordinal);
    }

    // ------------------------------------------------------------------ small helpers

    private sealed record RotSpec(double[] R, Vec3? Point);

    private static RotSpec? RotationOf(AsmRotation? r, string arg, string? pointRefusal)
    {
        if (r is null) return null;
        if (r.Axis is not { Length: 3 } a || a.Any(v => !double.IsFinite(v)))
            throw SwException.InvalidArgument($"'{arg}.axis' must be a direction [x, y, z].", "E.g. rotation:{axis:[0,0,1], angleDeg:90}.");
        var axis = new Vec3(a[0], a[1], a[2]);
        if (axis.Length < 1e-12) throw SwException.InvalidArgument($"'{arg}.axis' must not be [0, 0, 0].");
        if (!double.IsFinite(r.AngleDeg)) throw SwException.InvalidArgument($"'{arg}.angleDeg' must be a finite number of degrees.");
        Vec3? point = null;
        if (r.PointMm is not null)
        {
            if (pointRefusal is not null) throw SwException.InvalidArgument($"'{arg}.pointMm' does not apply here.", pointRefusal);
            point = Units.PointM(r.PointMm, arg + ".pointMm");
        }
        return new RotSpec(AsmMath.Rotation(axis, Units.Rad(r.AngleDeg)), point);
    }

    private static void NoOpenSketch(IModelDoc2 d)
    {
        if (d.SketchManager.ActiveSketch is ISketch open)
            throw new SwException(ErrorCodes.SketchState, $"Sketch '{((IFeature)open).Name}' is open in the assembly.", "Finish it with sketch_finish first.");
    }

    /// <summary>Reads a value; a COM failure (other than a disconnect) or a failed read gives <paramref name="fallback"/>.</summary>
    private static T Safe<T>(Func<T> read, T fallback)
    {
        try
        {
            return read();
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e))
        {
            return fallback;
        }
        catch (Exception e) when (e is SwException or InvalidCastException or ArgumentException)
        {
            return fallback;
        }
    }

    private static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private static bool Eq(string? a, string? b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    private static string FullPath(string p)
    {
        try { return System.IO.Path.GetFullPath(p); }
        catch (Exception e) when (e is ArgumentException or NotSupportedException or PathTooLongException) { return p; }
    }

    private static bool SamePath(string? a, string? b) =>
        !string.IsNullOrEmpty(a) && !string.IsNullOrEmpty(b) && string.Equals(FullPath(a), FullPath(b), StringComparison.OrdinalIgnoreCase);

    private static string StripExtension(string title) =>
        title.EndsWith(".sldasm", StringComparison.OrdinalIgnoreCase) || title.EndsWith(".sldprt", StringComparison.OrdinalIgnoreCase)
            ? title[..^7] : title;

    private static string SafeFileName(string title)
    {
        var bad = System.IO.Path.GetInvalidFileNameChars();
        var s = new string(StripExtension(title).Select(ch => bad.Contains(ch) ? '_' : ch).ToArray()).Trim();
        return s.Length == 0 ? "component" : s;
    }

    private static string Pt(Vec3 p) => TopoQuery.Fmt(Units.Mm(p));

    private static string Dir(Vec3 v) => TopoQuery.Fmt(Units.Unit(v.Normalized()));
}

// ====================================================================== pure parts (offline-tested)

/// <summary>Names and values of the assembly enums the tools take and report (snake_case).</summary>
internal static class AsmParse
{
    internal static string? Norm(string? s) =>
        string.IsNullOrWhiteSpace(s) ? null : s.Trim().ToLowerInvariant().Replace('-', '_').Replace(' ', '_');

    public static (int Type, string Name) MateType(string? s) => Norm(s) switch
    {
        null => throw SwException.InvalidArgument($"'type' is required: {Types}."),
        "coincident" or "coincidence" => ((int)swMateType_e.swMateCOINCIDENT, "coincident"),
        "concentric" or "coaxial" => ((int)swMateType_e.swMateCONCENTRIC, "concentric"),
        "parallel" => ((int)swMateType_e.swMatePARALLEL, "parallel"),
        "perpendicular" => ((int)swMateType_e.swMatePERPENDICULAR, "perpendicular"),
        "tangent" => ((int)swMateType_e.swMateTANGENT, "tangent"),
        "distance" => ((int)swMateType_e.swMateDISTANCE, "distance"),
        "angle" => ((int)swMateType_e.swMateANGLE, "angle"),
        "lock" => ((int)swMateType_e.swMateLOCK, "lock"),
        "symmetric" or "symmetry" => ((int)swMateType_e.swMateSYMMETRIC, "symmetric"),
        "width" => ((int)swMateType_e.swMateWIDTH, "width"),
        "hinge" => ((int)swMateType_e.swMateHINGE, "hinge"),
        "gear" => ((int)swMateType_e.swMateGEAR, "gear"),
        "screw" => throw new SwException(ErrorCodes.NotSupported,
            "Screw mates are not offered: SOLIDWORKS 2025 ignores the travel per revolution set through the API (it stays at 1 mm, VERIFIED).",
            "Use concentric for the alignment; set the pitch in SOLIDWORKS by hand."),
        "rack_pinion" or "rack_and_pinion" or "rack" => ((int)swMateType_e.swMateRACKPINION, "rack_pinion"),
        "slot" or "cam" or "path" or "linear_coupler" or "universal_joint" or "slider" or "profile_center" or "magnetic" =>
            throw new SwException(ErrorCodes.NotSupported, $"'{s}' mates are not available yet.", $"Use {Types}."),
        _ => throw SwException.InvalidArgument($"Unknown mate type '{s}'.", $"Use {Types}."),
    };

    public const string Types = "coincident, concentric, parallel, perpendicular, tangent, distance, angle, lock, symmetric, width, hinge, gear or rack_pinion";

    /// <summary>Mates made through IAssemblyDoc.CreateMateData / CreateMate (the others through AddMate5).</summary>
    public static bool ByData(string typeName, bool limits) =>
        limits || typeName is "symmetric" or "width" or "hinge" or "gear" or "rack_pinion";

    public static (int Value, string Name) Alignment(string? s) => Norm(s) switch
    {
        null or "closest" => ((int)swMateAlign_e.swMateAlignCLOSEST, "closest"),
        "aligned" or "same" => ((int)swMateAlign_e.swMateAlignALIGNED, "aligned"),
        "anti_aligned" or "antialigned" or "opposed" or "opposite" => ((int)swMateAlign_e.swMateAlignANTI_ALIGNED, "anti_aligned"),
        _ => throw SwException.InvalidArgument($"Unknown alignment '{s}'.", "Use closest (default), aligned or anti_aligned."),
    };

    public static string MateTypeName(int t) => t switch
    {
        (int)swMateType_e.swMateCOINCIDENT => "coincident",
        (int)swMateType_e.swMateCONCENTRIC => "concentric",
        (int)swMateType_e.swMatePERPENDICULAR => "perpendicular",
        (int)swMateType_e.swMatePARALLEL => "parallel",
        (int)swMateType_e.swMateTANGENT => "tangent",
        (int)swMateType_e.swMateDISTANCE => "distance",
        (int)swMateType_e.swMateANGLE => "angle",
        (int)swMateType_e.swMateSYMMETRIC => "symmetric",
        (int)swMateType_e.swMateCAMFOLLOWER => "cam",
        (int)swMateType_e.swMateGEAR => "gear",
        (int)swMateType_e.swMateWIDTH => "width",
        (int)swMateType_e.swMateLOCKTOSKETCH => "lock_to_sketch",
        (int)swMateType_e.swMateRACKPINION => "rack_pinion",
        (int)swMateType_e.swMatePATH => "path",
        (int)swMateType_e.swMateLOCK => "lock",
        (int)swMateType_e.swMateSCREW => "screw",
        (int)swMateType_e.swMateLINEARCOUPLER => "linear_coupler",
        (int)swMateType_e.swMateUNIVERSALJOINT => "universal_joint",
        (int)swMateType_e.swMateCOORDINATE => "coordinate",
        (int)swMateType_e.swMateSLOT => "slot",
        (int)swMateType_e.swMateHINGE => "hinge",
        (int)swMateType_e.swMateSLIDER => "slider",
        (int)swMateType_e.swMatePROFILECENTER => "profile_center",
        (int)swMateType_e.swMateMAGNETIC => "magnetic",
        _ => $"type {t}",
    };

    public static string AlignmentName(int a) => a switch
    {
        (int)swMateAlign_e.swMateAlignALIGNED => "aligned",
        (int)swMateAlign_e.swMateAlignANTI_ALIGNED => "anti_aligned",
        (int)swMateAlign_e.swMateAlignCLOSEST => "closest",
        _ => $"alignment {a}",
    };

    /// <summary>swAddMateError_e in words (1 = no error, VERIFIED).</summary>
    public static string MateStatus(int status) => status switch
    {
        (int)swAddMateError_e.swAddMateError_NoError => "no error",
        (int)swAddMateError_e.swAddMateError_IncorrectMateType => "a mate type these entities can't take",
        (int)swAddMateError_e.swAddMateError_IncorrectAlignment => "an alignment these entities can't take",
        (int)swAddMateError_e.swAddMateError_IncorrectSelections => "entities that can't take this mate",
        (int)swAddMateError_e.swAddMateError_OverDefinedAssembly => "an over-defined assembly",
        (int)swAddMateError_e.swAddMateError_IncorrectGearRatios => "invalid gear ratios",
        _ => $"an unknown error (status {status})",
    };

    /// <summary>IComponent2.GetSuppression2 (swComponentSuppressionState_e): 2 = resolved, 0 = suppressed (VERIFIED).</summary>
    public static string SuppressionName(int s) => s switch
    {
        (int)swComponentSuppressionState_e.swComponentSuppressed => "suppressed",
        (int)swComponentSuppressionState_e.swComponentLightweight or (int)swComponentSuppressionState_e.swComponentFullyLightweight => "lightweight",
        (int)swComponentSuppressionState_e.swComponentResolved or (int)swComponentSuppressionState_e.swComponentFullyResolved => "resolved",
        (int)swComponentSuppressionState_e.swComponentInternalIdMismatch => "id_mismatch",
        _ => "unknown",
    };

    /// <summary>swConstrainedStatus_e, named like sketch_finish's 'constrained'.</summary>
    public static string ConstrainedName(int s) => s switch
    {
        (int)swConstrainedStatus_e.swUnderConstrained => "under",
        (int)swConstrainedStatus_e.swFullyConstrained => "fully",
        (int)swConstrainedStatus_e.swOverConstrained => "over",
        (int)swConstrainedStatus_e.swNoSolution => "no_solution",
        (int)swConstrainedStatus_e.swInvalidSolution => "invalid",
        (int)swConstrainedStatus_e.swAutosolveOff => "autosolve_off",
        _ => "unknown",
    };

    /// <summary>swSelectType_e of a mate entity (fallback when the geometric kind can't be read).</summary>
    public static string SelTypeName(int t) => t switch
    {
        (int)swSelectType_e.swSelFACES => "face",
        (int)swSelectType_e.swSelEDGES => "edge",
        (int)swSelectType_e.swSelVERTICES => "point",
        (int)swSelectType_e.swSelDATUMPLANES => "plane",
        (int)swSelectType_e.swSelDATUMAXES => "line",
        (int)swSelectType_e.swSelDATUMPOINTS => "point",
        _ => "unknown",
    };

    /// <summary>swMateEntity2ReferenceType_e.</summary>
    public static string RefTypeName(int t) => t switch
    {
        (int)swMateEntity2ReferenceType_e.swMateEntity2ReferenceType_Point => "point",
        (int)swMateEntity2ReferenceType_e.swMateEntity2ReferenceType_Line => "line",
        (int)swMateEntity2ReferenceType_e.swMateEntity2ReferenceType_Circle => "circle",
        (int)swMateEntity2ReferenceType_e.swMateEntity2ReferenceType_Plane => "plane",
        (int)swMateEntity2ReferenceType_e.swMateEntity2ReferenceType_Cylinder => "cylinder",
        (int)swMateEntity2ReferenceType_e.swMateEntity2ReferenceType_Sphere => "sphere",
        (int)swMateEntity2ReferenceType_e.swMateEntity2ReferenceType_Set => "set",
        (int)swMateEntity2ReferenceType_e.swMateEntity2ReferenceType_Cone => "cone",
        (int)swMateEntity2ReferenceType_e.swMateEntity2ReferenceType_SweptSurface => "swept_surface",
        (int)swMateEntity2ReferenceType_e.swMateEntity2ReferenceType_MultipleSurface => "multiple_surfaces",
        (int)swMateEntity2ReferenceType_e.swMateEntity2ReferenceType_GenSurface => "surface",
        (int)swMateEntity2ReferenceType_e.swMateEntity2ReferenceType_Ellipse => "ellipse",
        (int)swMateEntity2ReferenceType_e.swMateEntity2ReferenceType_GeneralCurve => "curve",
        _ => "unknown",
    };
}
