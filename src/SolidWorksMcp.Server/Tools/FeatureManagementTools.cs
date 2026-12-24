using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using SolidWorksMcp.Server.Hosting;

namespace SolidWorksMcp.Server.Tools;

/// <summary>Feature management and dimensions (toolset "features").</summary>
[McpServerToolType, Toolset("features")]
public sealed class FeatureManagementTools(SwSession session)
{
    internal const string DocArg = "Document (handle, title or path); default: the target.";
    private readonly FeatureManagementService _svc = new(session);

    [McpServerTool(Name = "feature_info", Title = "Feature details", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Feature details: type, rebuild error, suppressed/rolled back, parents, children, absorbed sketches, external references, dimensions, the " +
                 "definition of extrudes (end condition, depth, draft), revolves, fillets (radius, edges), chamfers, shells, Hole Wizard " +
                 "holes (standard, size, diameter, depth), linear/circular patterns (counts, spacing), helices (startMm).")]
    public async Task<string> FeatureInfo(
        [Description("Feature name, e.g. Boss-Extrude1 (feature_list shows them).")] string feature,
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.InfoAsync(doc, feature, cancellationToken));

    [McpServerTool(Name = "feature_delete", Title = "Delete features", ReadOnly = false, Destructive = true, Idempotent = false, OpenWorld = false)]
    [Description("Deletes features by name (in an assembly also components, their mates being dependents). By default absorbed sketches stay, and the call refuses " +
                 "(listing them) when other features depend on them. dryRun lists what would go, and other parts' references into it. Verified: they are gone; " +
                 "returns everything removed, the equations on their dimensions and the volume change.")]
    public Task<string> FeatureDelete(
        IProgress<ProgressNotificationValue> progress,
        [Description("Feature names to delete.")] string[] features,
        [Description("Their dependents too.")] bool deleteChildren = false,
        [Description("Their absorbed sketches too.")] bool deleteAbsorbed = false,
        [Description("Only report what would be deleted.")] bool dryRun = false,
        [Description("Also delete the equations on their dimensions. Kept by default, they bind to a later feature of the same name.")] bool deleteEquations = false,
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        Output.Json(_svc.DeleteAsync(doc, features, deleteChildren, deleteAbsorbed, dryRun, deleteEquations, cancellationToken), progress, "feature_delete");

    [McpServerTool(Name = "feature_suppress_set", Title = "Suppress or unsuppress", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Suppresses or unsuppresses features (dependents follow a suppressed parent). Verified by reading the state back; " +
                 "returns the previous states, the other features that changed with them and the new volume.")]
    public Task<string> FeatureSuppressSet(
        IProgress<ProgressNotificationValue> progress,
        [Description("Feature names.")] string[] features,
        [Description("true = suppress, false = unsuppress.")] bool suppressed,
        [Description("this (the active configuration) | all")] string configs = "this",
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        Output.Json(_svc.SuppressAsync(doc, features, suppressed, configs, cancellationToken), progress, "feature_suppress_set");

    [McpServerTool(Name = "feature_recognize", Title = "Recognize features (FeatureWorks)", ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false)]
    [Description("Turns an imported body (STEP, IGES, Parasolid from doc_open) into editable features with FeatureWorks: extrudes, revolves, " +
                 "holes, fillets and chamfers, volume features, ribs, sheet metal. Verified: new features, the same volume, no rebuild " +
                 "errors; else undone. Then dimension_set and the feature tools work on them.")]
    public Task<string> FeatureRecognize(
        IProgress<ProgressNotificationValue> progress,
        [Description("Kinds: extrude, revolve, holes, fillets, volume, ribs, sheetmetal (default: the first five).")] string[]? kinds = null,
        [Description("Fix the new sketches (fully defined).")] bool constrainSketches = false,
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        Output.Json(new RecognitionService(session).RecognizeAsync(doc, kinds, constrainSketches, cancellationToken), progress, "feature_recognize");

    [McpServerTool(Name = "feature_rename", Title = "Rename feature", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Renames features (unique names), verified; returns old names and dimensions (D1@NewName).")]
    public async Task<string> FeatureRename(
        [Description("Current name.")] string? feature = null,
        [Description("No '@'.")] string? newName = null,
        [Description("Instead of those two; all or none, names may swap.")] FeatureRenameInput[]? renames = null,
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default)
    {
        if (renames is not null && (feature is not null || newName is not null))
            throw SwException.InvalidArgument("Pass feature and newName, or renames, not both.");
        return ResultJson.Serialize(renames is null
            ? await _svc.RenameAsync(doc, feature!, newName!, cancellationToken)
            : await _svc.RenameManyAsync(doc, renames, cancellationToken));
    }

    [McpServerTool(Name = "feature_reorder", Title = "Move feature in the tree", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Moves a part's feature, with its sketch, before or after another in the tree (reorder), e.g. a cut before a body mirror so the mirror " +
                 "takes it (a mirror or pattern of features takes only its seeds). Verified: the order read back; a move that breaks a feature is " +
                 "moved back, a refused one names the parent or child in the way. Returns its place and the volume change.")]
    public Task<string> FeatureReorder(
        IProgress<ProgressNotificationValue> progress,
        [Description("Feature to move.")] string feature,
        [Description("The feature it goes just before; or pass after.")] string? before = null,
        [Description("The feature it goes just after.")] string? after = null,
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        Output.Json(_svc.ReorderAsync(doc, feature, before, after, cancellationToken), progress, "feature_reorder");

    [McpServerTool(Name = "feature_rollback", Title = "Move rollback bar", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Moves the rollback bar after a feature (before it with before=true), or back to the end. Verified. Rolled-back " +
                 "features are inactive and new features are inserted at the bar: roll to 'end' when done.")]
    public Task<string> FeatureRollback(
        IProgress<ProgressNotificationValue> progress,
        [Description("Feature name, or 'end'.")] string to,
        [Description("Before it, not after.")] bool before = false,
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        Output.Json(_svc.RollbackAsync(doc, to, before, cancellationToken), progress, "feature_rollback");

    [McpServerTool(Name = "dimension_list", Title = "List dimensions", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Dimensions of a feature (with its absorbed sketch), of a sketch, or of the whole model: name for dimension_set " +
                 "(D1@Boss-Extrude1), value in mm, deg or count, and a driven flag for reference dimensions.")]
    public async Task<string> DimensionList(
        [Description("Feature name (default: all features).")] string? feature = null,
        [Description("Sketch name.")] string? sketch = null,
        [Description("Maximum rows (1-1000).")] int limit = 100,
        [Description("Rows to skip (paging).")] int offset = 0,
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.DimensionListAsync(doc, feature, sketch, limit, offset, cancellationToken));

    [McpServerTool(Name = "dimension_set", Title = "Set dimensions", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Sets dimension values in one batch with one rebuild, or solves the open sketch for its own: mm for lengths, degrees " +
                 "for angles, whole numbers for counts. Refuses driven or equation-driven dimensions. Verified: every value reads back " +
                 "and no feature fails, else all are restored. Returns previous and new values and the volume change.")]
    public Task<string> DimensionSet(
        IProgress<ProgressNotificationValue> progress,
        [Description("E.g. [{name:'D1@Boss-Extrude1', value:30}].")] DimensionValue[] values,
        [Description("this (the active configuration) | all")] string configs = "this",
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        Output.Json(_svc.DimensionSetAsync(doc, values, configs, cancellationToken), progress, "dimension_set");

    [McpServerTool(Name = "dimension_tolerance_set", Title = "Set dimension tolerances", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Tolerances and fits on dimensions (part, assembly, or a drawing's own dimensions): bilateral +upper/lower, limit, " +
                 "symmetric ±, basic, min/max, or ISO fits (H7, g6; fit_with_tolerance shows SOLIDWORKS' deviations). Model dimensions " +
                 "carry them into drawings. Verified: type, deviations and fit classes read back, else all restored; returns the limits.")]
    public Task<string> DimensionToleranceSet(
        IProgress<ProgressNotificationValue> progress,
        [Description("E.g. [{name:'D1@Sketch1', type:'bilateral', upper:0.1, lower:-0.05}, {name:'D2@Sketch1', type:'fit', hole:'H7'}].")] ToleranceRequest[] tolerances,
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        Output.Json(_svc.DimensionToleranceSetAsync(doc, tolerances, cancellationToken), progress, "dimension_tolerance_set");
}

/// <summary>Rebuild, undo and units of a document (toolset "documents").</summary>
[McpServerToolType, Toolset("documents")]
public sealed class DocumentStateTools(SwSession session)
{
    private readonly FeatureManagementService _svc = new(session);

    [McpServerTool(Name = "doc_rebuild", Title = "Rebuild document", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Rebuilds the document (force=true: every feature). Returns What's Wrong as errors and featureWarnings (a " +
                 "component's by its path), the duration and model state.")]
    public Task<string> DocRebuild(
        IProgress<ProgressNotificationValue> progress,
        [Description("Every feature.")] bool force = false,
        [Description(FeatureManagementTools.DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        Output.Json(_svc.RebuildAsync(doc, force, cancellationToken), progress, "doc_rebuild");

    [McpServerTool(Name = "doc_undo", Title = "Undo", ReadOnly = false, Destructive = true, Idempotent = false, OpenWorld = false)]
    [Description("Undoes the server's last SOLIDWORKS undo steps (a feature is one step) in documents it may edit, while nobody " +
                 "else changed them since its last change. Refused (NOT_SUPPORTED) in drawings and after a change that leaves no " +
                 "undo step (equation, property, rename, reorder, appearance, units, rollback, a component's dimension). Returns what it " +
                 "removed, restored, (un)suppressed or reset, and the volume change.")]
    public Task<string> DocUndo(
        IProgress<ProgressNotificationValue> progress,
        [Description("1-50.")] int steps = 1,
        [Description(FeatureManagementTools.DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        Output.Json(_svc.UndoAsync(doc, steps, cancellationToken), progress, "doc_undo");

    [McpServerTool(Name = "doc_units_set", Title = "Set document units", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Sets the unit system of a document this server created. Tool inputs and outputs stay mm and degrees. Refused, and " +
                 "set back, when equations with unitless numbers would change the geometry. Returns the previous units.")]
    public Task<string> DocUnitsSet(
        IProgress<ProgressNotificationValue> progress,
        [Description("mmgs | cgs | mks | ips")] string units,
        [Description(FeatureManagementTools.DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        Output.Json(_svc.UnitsSetAsync(doc, units, cancellationToken), progress, "doc_units_set");
}
