using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Verify;

namespace SolidWorksMcp.Core.Services;

/// <summary>One finding of model_review.</summary>
public sealed class ReviewIssue
{
    /// <summary>error | warning | info.</summary>
    public required string Severity { get; init; }
    /// <summary>rebuild_error | rebuild_warning | sketch_over_defined | sketch_under_defined | sketch_contour | sketch_gained_segments |
    /// suppressed | rolled_back | flat_pattern | no_material | geometry | needs_rebuild | component_missing | component_other_file | reference_missing | component_lightweight | component_suppressed | component_floating | mate_error | bodies |
    /// external_reference (S185: lost, a warning, or broken on purpose, an info; by the feature that holds it).</summary>
    public required string Kind { get; init; }
    public required string Where { get; init; }
    public required string Message { get; init; }
}

public sealed class ReviewResult : ToolResult
{
    /// <summary>part | assembly.</summary>
    public required string Type { get; init; }
    public int ErrorCount { get; init; }
    public int WarningCount { get; init; }
    public required IReadOnlyList<ReviewIssue> Issues { get; init; }
    /// <summary>What was looked at (features, sketches, bodies, components, mates), with counts.</summary>
    public required IReadOnlyList<string> Checked { get; init; }
    public bool? Truncated { get; init; }
}

/// <summary>
/// model_review: a health report in one call, read-only. Parts: features with rebuild errors or warnings
/// (IFeature.GetErrorCode2), sketches that are over- or under-defined (ISketch.GetConstrainedStatus) or whose contour
/// broke under the feature that uses it (SketchContourState), suppressed features, a rollback bar not at the end, the flat pattern, a missing material,
/// faulty geometry (IBody2.Check3) and a pending rebuild (IModelDocExtension.NeedsRebuild2).
/// Assemblies: those of the top document, plus missing, unloaded and suppressed components, floating (under-defined)
/// components and mates with errors.
/// </summary>
public sealed class ReviewService(SwSession session)
{
    private const int MaxIssues = 200;

    public Task<ReviewResult> ReviewAsync(string? doc, CancellationToken ct = default) =>
        session.RunAsync("model_review", ctx =>
        {
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            bool assembly = d.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY;
            var issues = new List<ReviewIssue>();
            var reported = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var checkedList = new List<string>();
            void Add(string sev, string kind, string where, string msg) => issues.Add(new ReviewIssue { Severity = sev, Kind = kind, Where = where, Message = msg });

            // Features: rebuild errors and warnings; suppressed; sketches and their definition.
            // WalkAll meets an absorbed sketch twice (in the tree and under its feature): each name is looked at once.
            int features = 0, sketches = 0;
            var componentFaults = new List<FeatureError>();
            var flats = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var f in Tree.WalkAll(d))
            {
                string type = Safe(() => f.GetTypeName2(), "") ?? "";
                if (Tree.SystemTypes.Contains(type) && type != "MateGroup") continue;
                string name = Safe(() => f.Name, "?") ?? "?";
                if (!seen.Add(type + "|" + name)) continue;
                features++;
                int code = 0;
                bool warn = false;
                try { code = f.GetErrorCode2(out warn); }
                catch (COMException e) when (!ComArgs.IsDisconnect(e)) { /* unreadable: skipped */ }
                bool mate = type.StartsWith("Mate", StringComparison.Ordinal) && type != "MateGroup";
                // S219: a mate whose component is gone reads free of errors in SOLIDWORKS, before and after a rebuild.
                bool gone = mate && Safe(() => AssemblyService.ComponentGone(f), false);
                if (gone)
                    Add("error", "mate_error", name, $"mate error: {AssemblyService.GoneError} (delete the mate, or mate again to what is there)" +
                                                     (code != 0 ? $"; also {FeatureVerifier.ErrorName(code, type)}" : ""));
                else if (code != 0)
                {
                    string error = FeatureVerifier.ErrorName(code, type);
                    if (mate) Add(warn ? "warning" : "error", "mate_error", name, $"mate {(warn ? "warning" : "error")} {error}");
                    else if (assembly && type == "Reference")
                        componentFaults.Add(new FeatureError { Feature = name, Type = type, Code = code, Error = error, Warning = warn ? true : null });
                    else if (type != "FlatPattern")
                        Add(warn ? "warning" : "error", warn ? "rebuild_warning" : "rebuild_error", name,
                            $"{type}: {error}{(SketchContourState.OfFault(f) is { } contour ? $" ({contour})" : "")}");
                }
                bool suppressed = Safe(() => f.IsSuppressed(), false);
                if (type == "FlatPattern")
                {
                    // S179 (f): folded, SOLIDWORKS builds no flat pattern, so none of its errors is read; one a failed
                    // flattening left stays until the next rebuild. Unfolding it here would change the part.
                    if (code != 0)
                        Add(warn ? "warning" : "error", "flat_pattern", name, $"the flat pattern does not build: {FeatureVerifier.ErrorName(code, type)}" +
                            (suppressed ? " (read when the part was last flattened)" : ""));
                    else if (suppressed)
                        Add("info", "flat_pattern", name, "not checked: the part is folded, and a flat pattern that does not build shows only when it is " +
                                                          "flattened (sheetmetal_flatten, then back)");
                    else flats.Add(name);
                }
                else if (suppressed && !mate) Add("info", "suppressed", name, $"{type} is suppressed");
                if (type is "ProfileFeature" or "3DProfileFeature" && (object?)Safe<object?>(() => f.GetSpecificFeature2(), null) is ISketch sk)
                {
                    sketches++;
                    int status = Safe(() => sk.GetConstrainedStatus(), 0);
                    if (status == (int)swConstrainedStatus_e.swOverConstrained)
                        Add("error", "sketch_over_defined", name, "the sketch is over defined (conflicting relations or dimensions)");
                    else if (status is (int)swConstrainedStatus_e.swNoSolution or (int)swConstrainedStatus_e.swInvalidSolution)
                        Add("error", "sketch_over_defined", name, "the sketch has no valid solution");
                    else if (status == (int)swConstrainedStatus_e.swUnderConstrained)
                        Add("info", "sketch_under_defined", name, "the sketch is under defined (it can move or change size)");
                    if (type == "ProfileFeature" && code == 0 && Safe(() => SketchContourState.Broken(sk), false)) ReviewContour(f, sk, Add);
                }
            }
            // S179 (d): a component's fault is named by its path, with the features at fault in its document.
            foreach (var e in FeatureManagementService.Located(d, componentFaults))
                Add(e.Warning == true ? "warning" : "error", e.Warning == true ? "rebuild_warning" : "rebuild_error",
                    e.Component ?? e.Feature, e.Type == "Reference" ? $"{e.Type}: {e.Error}" : $"'{e.Feature}' ({e.Type}): {e.Error}{(e.Contour is null ? "" : $" ({e.Contour})")}");
            checkedList.Add($"{features} feature(s), {sketches} sketch(es)");
            foreach (var flat in flats) checkedList.Add($"flat pattern '{flat}' builds (the part is flattened)");

            if (ExternalReferences.Of(d) is { Count: > 0 } rows) // S185
            {
                var refs = ExternalReferences.Describe(ctx, rows, assembly);
                foreach (var r in refs)
                {
                    string where = r.HeldBy ?? r.Feature, what = ExternalReferenceText.Describe(r);
                    if (r.Status == "dangling")
                        Add("warning", "external_reference", where, $"its reference to {what} is lost{(r.Note is null ? "" : $": {r.Note}")}; tie it to its own part, " +
                            "or bring back what it refers to");
                    else if (r.Status == "broken")
                        Add("info", "external_reference", where, $"its reference to {what} was broken on purpose: it follows it no longer");
                }
                checkedList.Add(ExternalReferenceText.Counted(refs));
            }

            if (FeatureManagementService.BelowBar(d) is { Count: > 0 } below) // S214 (c)
                Add("warning", "rolled_back", below[0], RunReadback.BarIssue(below, !assembly));

            if (AssemblyService.Pending(d))
            {
                var (waiting, outside) = AssemblyService.WaitingFor(ctx, d); // S180
                Add("warning", "needs_rebuild", ctx.Title(d), AsmMath.WaitsForRebuild("the model", waiting, outside));
            }

            if (!assembly)
            {
                var part = (IPartDoc)d;
                if ((Safe(() => part.GetMaterialPropertyName2("", out _), "") ?? "").Length == 0 &&
                    !Safe(() => part.Bodies(swBodyType_e.swSolidBody, visibleOnly: false) is { Count: > 0 } all && // each its own (S341)
                                all.All(b => (b.GetMaterialPropertyName("", out _) ?? "").Length > 0), false))
                    Add("warning", "no_material", ctx.Title(d), "no material: mass, cost and simulation need one (material_set)");
                var solids = part.Bodies(swBodyType_e.swSolidBody, visibleOnly: false);
                var surfaces = part.Bodies(swBodyType_e.swSheetBody, visibleOnly: false);
                if (solids.Count > 1) Add("info", "bodies", ctx.Title(d), $"{solids.Count} solid bodies (a multibody part)");
                if (surfaces.Count > 0) Add("info", "bodies", ctx.Title(d), $"{surfaces.Count} surface bod(ies)");
                int faults = 0;
                foreach (var b in solids)
                    try { faults += b.FaultList().Count; }
                    catch (COMException e) when (!ComArgs.IsDisconnect(e)) { /* not checkable */ }
                if (faults > 0) Add("error", "geometry", ctx.Title(d), $"{faults} geometry fault(s) (model_check lists them)");
                checkedList.Add($"{solids.Count} solid and {surfaces.Count} surface bod(ies), geometry checked");
            }
            else
            {
                var comps = ((IAssemblyDoc)d).Components(false);
                int floating = 0;
                foreach (var c in comps)
                {
                    string cn = Safe(() => c.Name2, "?") ?? "?";
                    int supp = Safe(() => c.GetSuppression2(), -1);
                    string path = Safe(() => c.GetPathName(), "") ?? "";
                    // S257: a component whose file is gone reads suppressed one level down; its file is looked at before that.
                    bool fileGone = path.Length > 0 && !File.Exists(path);
                    if (fileGone) { Add("error", "component_missing", cn, $"its file '{path}' is missing"); reported.Add(path); }
                    if (supp == (int)swComponentSuppressionState_e.swComponentSuppressed) { if (!fileGone) Add("info", "component_suppressed", cn, "suppressed"); continue; }
                    if (!fileGone && (object?)c.GetModelDoc2() is null)
                        Add(supp == (int)swComponentSuppressionState_e.swComponentLightweight ? "info" : "warning",
                            supp == (int)swComponentSuppressionState_e.swComponentLightweight ? "component_lightweight" : "component_missing", cn,
                            supp == (int)swComponentSuppressionState_e.swComponentLightweight ? "lightweight (resolve it to check it)" : "not loaded");
                    if (Safe(() => c.IsFixed(), false)) continue;
                    if (Safe(() => c.GetConstrainedStatus(), 0) == (int)swConstrainedStatus_e.swUnderConstrained) floating++;
                }
                if (floating > 0) Add("info", "component_floating", ctx.Title(d), $"{floating} component(s) not fully positioned by mates (they can move)");
                checkedList.Add($"{comps.Count} component(s) and the mates");
                var unread = new List<string>();
                foreach (var o in ComponentFiles.OfAssembly(ctx, d, unread)) Add("warning", "component_other_file", o.Where, Files.StoredReferences.Issue(o)); // S211
                if (unread.Count > 0)
                    checkedList.Add($"not checked: whether the components of {Documents.SavePlan.Names(unread.Select(p => $"'{Path.GetFileName(p)}'").ToList())} show the files " +
                                    "it stores (its file gives no paths: last saved before SOLIDWORKS 2015?)");
            }
            // S257: the references missing on disk at any level, as doc_open lists them (a part's, a subassembly's parts).
            foreach (var p in OpenService.MissingReferences(d).Where(p => !reported.Contains(p)))
                Add("error", "reference_missing", ctx.Title(d), $"the referenced file '{p}' is missing");
            var ordered = issues.OrderBy(i => i.Severity switch { "error" => 0, "warning" => 1, _ => 2 }).ToList();
            return new ReviewResult
            {
                Doc = ctx.Title(d),
                Type = assembly ? "assembly" : "part",
                ErrorCount = issues.Count(i => i.Severity == "error"),
                WarningCount = issues.Count(i => i.Severity == "warning"),
                Issues = ordered.Take(MaxIssues).ToList(),
                Checked = checkedList,
                Truncated = ordered.Count > MaxIssues ? true : null,
            };
        }, RunOptions.Read(doc), ct);

    /// <summary>
    /// S179 (a): a sketch whose contour is broken, as far as the features that use it show it is not meant so: a converted
    /// loop that gained segments, or a profile an extrude or revolve needs closed (it fails at its next rebuild; one that
    /// already did tells it in its error). Open and mixed contours a feature takes as they are give nothing.
    /// </summary>
    private static void ReviewContour(IFeature f, ISketch sk, Action<string, string, string, string> add)
    {
        var users = Safe(() => f.ChildFeatures(), []).Where(u => !Safe(() => u.IsSuppressed(), true)).ToList();
        if (users.Count == 0 || Safe(() => SketchContourState.Read(sk), null) is not { } state) return;
        if (state.Gained.Count > 0)
            add("warning", "sketch_gained_segments", f.Name,
                $"a loop converted or offset from the model gained {SketchLoops.Count(state.Gained)}, regular lines where the rest is construction: the " +
                $"model's outline changed under the sketch of {string.Join(", ", users.Take(3).Select(u => $"'{u.Name}'"))}. They are part of its contour " +
                "and can fail the feature; make them construction too (sketch_construction_set), or delete the loop");
        else if (state.Closed > 0 && users.FirstOrDefault(u => Safe(() => u.GetErrorCode2(out _), -1) == 0 && Safe(() => SketchContourState.NeedsClosed(u), false)) is { } user)
            add("warning", "sketch_contour", f.Name,
                $"the profile of '{user.Name}' {SketchLoops.Describe(state.Closed, state.Open, state.Problem)}: the feature fails at its next rebuild");
    }

    private static T Safe<T>(Func<T> read, T fallback)
    {
        try { return read(); }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return fallback; }
    }
}
