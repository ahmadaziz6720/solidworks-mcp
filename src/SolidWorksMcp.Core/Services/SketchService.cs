using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Win32;

namespace SolidWorksMcp.Core.Services;

/// <summary>The sketch plane in model space (mm / unit vectors).</summary>
public sealed class SketchFrame
{
    public required double[] OriginMm { get; init; }
    public required double[] XAxis { get; init; }
    public required double[] YAxis { get; init; }
    public required double[] Normal { get; init; }
}

public sealed class ContourStatus
{
    /// <summary>closed | open | mixed | empty | invalid.</summary>
    public required string Status { get; init; }
    public int ClosedContours { get; init; }
    public int OpenContours { get; init; }
    /// <summary>
    /// The closed contours SOLIDWORKS' feature check counted, none for a sketch it rejects: what a feature that needs a profile
    /// goes by. <see cref="ClosedContours"/> counts the sketch's contours beside an open one (S328).
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public int ProfileContours { get; init; }
    public int Regions { get; init; }
    public int Segments { get; init; }
    public string? Problem { get; init; }
}

public sealed class SketchStartResult : ToolResult
{
    public required string Sketch { get; init; }
    public required string On { get; init; }
    public SketchFrame? Frame { get; init; }
    /// <summary>For a face: its extents in sketch coordinates [xMin, yMin, xMax, yMax] mm.</summary>
    public double[]? FaceBoundsMm { get; init; }
    public bool? ThreeD { get; init; }
}

public sealed class SketchEntityResult
{
    public required string Kind { get; init; }
    public string? Label { get; init; }
    public required IReadOnlyList<string> Segments { get; init; }
    /// <summary>rectangle: {bottom, right, top, left} → segment name.</summary>
    public IReadOnlyDictionary<string, string>? Sides { get; init; }
    /// <summary>Centre rectangle: its two construction diagonals, whose midpoint is the centre.</summary>
    public IReadOnlyList<string>? Diagonals { get; init; }
    /// <summary>
    /// Centre rectangle: its centre point (sketch mm; model mm in a 3D sketch) where the solved sketch has it, the point
    /// coincident with both diagonals, which {at: …} there takes (S144).
    /// </summary>
    public double[]? CenterMm { get; set; }
    public string? ConstructionCircle { get; init; }
    /// <summary>Relations SOLIDWORKS made on what this entity drew ("equal: Line1, Line2"), the call's own included.</summary>
    public IReadOnlyList<string>? Relations { get; init; }
    /// <summary>
    /// Ends merged onto points already in the sketch: by SOLIDWORKS as it drew ("Line5 start merged onto [50, 50] (Line2
    /// end, Line3 start)"), or by the server, to <see cref="SketchService.MergeTol"/> (S65 e: "…, 0.000027 mm apart").
    /// </summary>
    public IReadOnlyList<string>? Merged { get; set; }
    public IReadOnlyList<string>? Checks { get; init; }
}

public sealed class SketchAddResult : ToolResult
{
    public required string Sketch { get; init; }
    public required IReadOnlyList<SketchEntityResult> Entities { get; init; }
    /// <summary>Ends this call merged onto another end at the same point, SOLIDWORKS' and the server's (each in its entity's Merged).</summary>
    public int? EndsMerged { get; init; }
    public required ContourStatus Contours { get; init; }
}

public sealed class SketchFinishResult : ToolResult
{
    public required string Sketch { get; init; }
    public int Segments { get; init; }
    public int Relations { get; init; }
    /// <summary>under | fully | over | dangling (S154: fully but for relations whose model reference is lost) | unknown | no_solution | invalid | autosolve_off.</summary>
    public required string Constrained { get; init; }
    public required ContourStatus Contours { get; init; }
    public IReadOnlyList<DimensionInfo>? Dimensions { get; init; }
    /// <summary>S199: a part whose rebuild on closing changed the volume or the bodies (an edited sketch features use).</summary>
    public double? VolumeDeltaMm3 { get; init; }
    /// <summary>S65 (t): the changes since sketch_start or sketch_edit were discarded (a new sketch is then gone).</summary>
    public bool? Discarded { get; init; }
    public ModelState? Model { get; init; }
}

/// <summary>Opening, drawing in and closing sketches (inference off while the server draws, though SOLIDWORKS still snaps some: S80).</summary>
public sealed class SketchService(SwSession session)
{
    private const double Tol = 1e-6; // m

    /// <summary>
    /// Ends this close are one point (S65 e): the tolerance the sketch tools check geometry to (1e-4 mm), and
    /// sketch_import's. SOLIDWORKS merges an end drawn on another only within ~1e-5 mm (probed, 2023 SP3).
    /// </summary>
    internal const double MergeTol = 1e-7; // m

    // ------------------------------------------------------------------ start

    public Task<SketchStartResult> StartAsync(string? doc, EntityRef? on, bool threeD, CancellationToken ct = default) =>
        session.RunAsync("sketch_start", ctx =>
        {
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            var entry = ctx.DocEntry;
            var sm = d.SketchManager;
            if (sm.ActiveSketch is ISketch open)
                throw new SwException(ErrorCodes.SketchState, $"Sketch '{((IFeature)open).Name}' is already open.",
                    entry.ServerSketch == ((IFeature)open).Name ? "Finish it with sketch_finish first." : "The user is editing it; ask them to exit the sketch.");
            d.ClearSelection2(true);
            string label;
            double[]? faceBounds = null;
            IFace2? face = null;
            if (threeD)
            {
                sm.Insert3DSketch(true);
                label = "3D sketch";
            }
            else
            {
                if (on is null) throw SwException.InvalidArgument("'on' is required: a plane ({name:'top'}) or a planar face ({id:'F3'} or {at:[x,y,z]}).");
                var r = EntityResolver.Resolve(ctx, d, on, "on", EntityKind.Plane, EntityKind.Face);
                if (r.Obj is IFace2 f)
                {
                    if (Topology.SurfaceKind(f.Surface()) != "plane")
                        throw SwException.InvalidArgument($"{r.Label} is not planar; sketches need a plane or a planar face.");
                    face = f;
                }
                if (!r.Select(d, false, 0))
                    throw new SwException(ErrorCodes.FeatureFailed, $"Could not select {r.Label}.");
                sm.InsertSketch(true);
                label = r.Label;
            }
            var sketch = sm.ActiveSketch
                         ?? throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS did not open a sketch on {label}.");
            string name = ((IFeature)sketch).Name;
            entry.ServerSketch = name;
            entry.SketchEditedOver = null; // a new sketch: no feature uses it yet
            entry.SketchOpened = (name, true, 0);
            d.ClearSelection2(true);

            SketchFrame? frame = null;
            if (!threeD)
            {
                var s2m = SketchToModel(sketch);
                frame = Frame(s2m);
                if (face is not null)
                {
                    var m2s = s2m.Inverse();
                    var b = face.Box();
                    if (b.Length == 6)
                    {
                        double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
                        foreach (var c in Corners(b))
                        {
                            var p = m2s.ApplyPoint(c);
                            x0 = Math.Min(x0, p.X); y0 = Math.Min(y0, p.Y); x1 = Math.Max(x1, p.X); y1 = Math.Max(y1, p.Y);
                        }
                        faceBounds = [Units.Mm(x0), Units.Mm(y0), Units.Mm(x1), Units.Mm(y1)];
                    }
                }
            }
            return new SketchStartResult
            {
                Doc = ctx.Title(d), Sketch = name, On = label, Frame = frame, FaceBoundsMm = faceBounds,
                ThreeD = threeD ? true : null,
            };
        }, RunOptions.Write(doc), ct);

    // ------------------------------------------------------------------ add

    public Task<SketchAddResult> AddAsync(string? doc, IReadOnlyList<SketchEntity> entities, CancellationToken ct = default) =>
        session.RunAsync("sketch_add", ctx =>
        {
            if (entities is null || entities.Count == 0) throw SwException.InvalidArgument("'entities' must contain at least one entity.");
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            var sketch = ServerSketch(ctx, d);
            var sm = d.SketchManager;
            bool is3D = sketch.Is3D();
            var m2s = is3D ? Xform.Identity : SketchToModel(sketch).Inverse();

            // Validate everything before drawing anything (all-or-nothing).
            for (int i = 0; i < entities.Count; i++) Validate(entities[i], i);

            bool oldAddToDb = sm.AddToDB;
            sm.AddToDB = true; // no inference snapping or automatic relations while the server draws
            var created = new List<ISketchSegment>();
            var entityOf = new Dictionary<string, int>(StringComparer.Ordinal); // a drawn segment → its entity
            var results = new List<SketchEntityResult>();
            // S56: the points already in the sketch, to tell which ends SOLIDWORKS merged onto one of them.
            var known = SketchRelations.PointKeys(sketch);
            // S101: the sketch's segment names, its point count and who has each point, read once and kept up as each entity
            // draws (read again per entity, 100 lines took 165 s, 150 of them in those reads).
            var names = SegmentNames(sketch);
            int points = sketch.GetSketchPointsCount2();
            var owners = new SketchRelations.PointOwners(sketch);
            // S80 (a): each entity's points as asked, its segments and free points, compared with the solved sketch at the end.
            var asked = new List<(List<DrawnPoint> Drawn, List<ISketchSegment> Segs, List<ISketchPoint> Free)>();
            try
            {
                for (int i = 0; i < entities.Count; i++)
                {
                    var e = entities[i];
                    bool text = e.Kind.Trim().Equals("text", StringComparison.OrdinalIgnoreCase);
                    int textsBefore = text ? Texts(sketch) : 0, relationsBefore = SketchRelations.Count(sketch);
                    var conv = new PointConverter(m2s, is3D, $"entities[{i}]", ctx);
                    var checks = new List<string>();
                    var drawn = new List<DrawnPoint>();
                    var free = new List<ISketchPoint>();
                    Draw(d, sm, e, conv, checks, drawn, free, is3D);
                    var fresh = NewSegments(sketch, names);
                    var segs = fresh.Select(x => x.Seg).ToList();
                    asked.Add((drawn, segs, free));
                    created.AddRange(segs);
                    foreach (var (_, name) in fresh) entityOf[name] = i;
                    int newPoints = sketch.GetSketchPointsCount2() - points;
                    points += newPoints;
                    var made = SketchRelations.Made(sketch, segs, newPoints, relationsBefore, known, owners);
                    results.Add(Check(e, i, segs, fresh.Select(x => x.Name).ToList(), newPoints,
                        text ? Texts(sketch) - textsBefore : 0, checks, conv, made, is3D));
                    if (SketchDrift.SquareEqual($"entities[{i}] ({results[^1].Kind})", results[^1].Kind, made.Relations) is { } sq) ctx.Warn(sq);
                }
                MergeEnds(ctx, d, sketch, created, entityOf, results);
            }
            catch
            {
                DeleteSegments(d, created);
                throw;
            }
            finally
            {
                sm.AddToDB = oldAddToDb;
                d.ClearSelection2(true);
            }
            var contours = Contours(sketch, editing: true); // solves the sketch (RefreshRegions): read the points after it
            for (int i = 0; i < asked.Count; i++)
            {
                var (drawn, segs, free) = asked[i];
                var solved = Solved(segs, results[i].Segments, free);
                if (SketchDrift.Moved($"entities[{i}] ({results[i].Kind})", drawn, solved, results[i].Relations,
                        results[i].Segments, is3D, MergeTol) is { } moved)
                    ctx.Warn(moved);
                if (results[i].Diagonals is [var diag, ..] && segs.FirstOrDefault(s => s.GetName() == diag) is ISketchLine dl &&
                    dl.SkStart() is { } ds && dl.SkEnd() is { } de)
                {
                    var ctr = new Vec3((ds.X + de.X) / 2, (ds.Y + de.Y) / 2, (ds.Z + de.Z) / 2);
                    results[i].CenterMm = is3D ? Units.Mm(ctr) : [Units.Mm(ctr.X), Units.Mm(ctr.Y)];
                }
            }
            return new SketchAddResult
            {
                Doc = ctx.Title(d),
                Sketch = ((IFeature)sketch).Name,
                Entities = results,
                EndsMerged = results.Sum(r => r.Merged?.Count ?? 0) is > 0 and var n ? n : null,
                Contours = contours,
            };
        }, RunOptions.Write(doc) with { Timeout = AddLimit(entities) }, ct);

    /// <summary>
    /// S101: sketch_add's limit, the default or 0.5 s a segment, the longer: what the server reads of each one stays (100
    /// lines took 17 s once it read the sketch once a call, 165 s before). A rectangle or a slot is 4 segments, a polygon
    /// its sides and its circle, a polyline a segment a point.
    /// </summary>
    private TimeSpan AddLimit(IReadOnlyList<SketchEntity>? entities) =>
        TimeSpan.FromSeconds(Math.Max(session.Options.DefaultTimeout.TotalSeconds,
            0.5 * (entities?.Sum(e => e?.Kind?.Trim().ToLowerInvariant() switch
            {
                "polyline" => e.Points?.Length ?? 1,
                "rectangle" or "slot" => 4,
                "polygon" => (e.Sides ?? 6) + 1,
                _ => 1,
            }) ?? 0)));

    // ------------------------------------------------------------------ finish

    public Task<SketchFinishResult> FinishAsync(string? doc, bool discard = false, CancellationToken ct = default) =>
        session.RunAsync("sketch_finish", ctx =>
        {
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            var entry = ctx.DocEntry;
            var sketch = ServerSketch(ctx, d);
            string name = ((IFeature)sketch).Name;
            bool is3D = sketch.Is3D();
            // S93: closing a redrawn sketch rebuilds the features after it; one far from the change may lose an edge.
            var errorsBefore = FeatureManagementService.ErrorMap(d);
            // S199: that rebuild may also change the volume or the bodies (a weldment member taking a new line), which no
            // later call's delta covers. Against the model sketch_edit read before it opened the sketch: inside it, the
            // features that use the sketch read as rolled back.
            var over = entry.SketchEditedOver is { } o && string.Equals(o.Sketch, name, StringComparison.OrdinalIgnoreCase)
                ? entry.SketchEditedOver : null;
            var opened = entry.SketchOpened is { } op && string.Equals(op.Sketch, name, StringComparison.OrdinalIgnoreCase)
                ? entry.SketchOpened : null;
            if (discard) return Discard(ctx, d, entry, name, opened, over, errorsBefore);
            using (var prefs = ctx.SystemPrefs())
            {
                prefs.Toggle(Prefs.SystemPrefIds.ShowErrorsEveryRebuild, false); // the What's Wrong box is modal
                if (is3D) d.SketchManager.Insert3DSketch(true);
                else d.SketchManager.InsertSketch(true);
                if (d.SketchManager.ActiveSketch is not null) throw NotClosed(ctx, sketch, name);
                FeatureManagementService.RebuildIfNeeded(d);
            }
            FeatureManagementService.WarnNewErrors(ctx, d, errorsBefore);
            var after = over is null ? null : Verify.Snapshot.Take(d);
            bool changed = over is { } b && after is not null && (after.Bodies != b.Bodies || ModelChanged(b.Volume, after.Volume));
            if (changed && after!.Bodies != over!.Value.Bodies)
                ctx.Warn(FormattableString.Invariant(
                    $"Closing '{name}' rebuilt the features that use it: the part went from {over.Value.Bodies} to {after.Bodies} bodies (volumeDeltaMm3, model)."));
            Closed(entry);
            entry.LastSketch = name;
            var feat = EntityResolver.FeatureByName(d, name);
            // S195: SOLIDWORKS drops a sketch left with nothing drawn when it closes; the name then names no feature.
            if (feat is null)
                ctx.Warn($"SOLIDWORKS dropped '{name}' on closing it: it is no longer in the feature tree (SOLIDWORKS drops a sketch with nothing drawn). Draw something before sketch_finish.");
            var closed = feat?.Specific() as ISketch ?? sketch;
            int relations = 0;
            try { relations = closed.RelationManager?.GetRelationsCount((int)swSketchRelationFilterType_e.swAll) ?? 0; }
            catch { /* older API */ }
            return new SketchFinishResult
            {
                Doc = ctx.Title(d),
                Sketch = name,
                Segments = closed.Segments().Count(s => !s.ConstructionGeometry),
                Relations = relations,
                Constrained = SketchRelations.Constrained(ConstrainedName(closed.GetConstrainedStatus()), SketchRelations.Dangling(closed).Count),
                Contours = Contours(closed),
                Dimensions = feat is null ? null : Verify.FeatureVerifier.Dimensions(feat) is { Count: > 0 } dims ? dims : null,
                VolumeDeltaMm3 = changed ? Units.Mm3(after!.Volume - over!.Value.Volume) : null,
                Model = changed ? after!.ToState() : null,
            };
        }, RunOptions.Write(doc) with { DialogRules = discard ? [DialogRules.DiscardSketchYes] : null }, ct);

    /// <summary>
    /// The open sketch has closed: what was kept of its opening goes with it. Not before (S314): a refused sketch_finish leaves
    /// it open, and the next one still checks against what sketch_edit found.
    /// </summary>
    private static void Closed(DocumentRegistry.Entry entry)
    {
        entry.ServerSketch = null;
        entry.SketchEditedOver = null;
        entry.SketchOpened = null;
    }

    /// <summary>
    /// S314: why SOLIDWORKS kept the sketch open. It does so when the profile no longer suits a feature that uses it (a boss's
    /// or a revolve's open, a boss's mixed, crossed or empty, a cut's or a sweep's in two open contours), and puts up its Repair
    /// Sketch window (modeless, no captions; none for an empty sketch), which is closed here. A cut and a sweep close on one
    /// open contour, a thin wall on two, so SOLIDWORKS is asked first and the reason read after (VERIFIED on 2023 SP3).
    /// </summary>
    private static SwException NotClosed(SwContext ctx, ISketch sketch, string name)
    {
        bool left = !CloseRepairWindow(ctx);
        string? why = null;
        try
        {
            var users = ((IFeature)sketch).ChildFeatures();
            // A cut last: it takes one open contour, so beside a boss it is not what keeps the sketch open.
            var user = users.Where(SketchContourState.NeedsClosed).OrderBy(u => u.GetTypeName2() == "ICE").FirstOrDefault();
            var state = SketchContourState.Read(sketch);
            string? contour = state is null ? null : SketchLoops.Describe(state.Closed, state.Open, state.Problem);
            string ends = state is { Open: > 0 } ? SketchLoops.LooseEnds(SketchContourState.ProfileSegments(sketch)) : "";
            if (user is not null)
                why = $"'{user.Name}' uses it and needs a closed profile, and " +
                      (contour is null ? "nothing drawn in it makes one" : $"its profile {contour}{ends}");
            else if (users.Count > 0 && contour is not null)
                why = $"'{users[0].Name}' uses it, and its profile {contour}{ends}";
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* that it did not close is told */ }
        const string dialog = "Check dialog_list; a dialog may be open.";
        return why is null
            ? new SwException(ErrorCodes.SketchState, $"Sketch '{name}' did not close.", dialog)
            : new SwException(ErrorCodes.SketchState, $"Sketch '{name}' did not close: {why}.",
                "Close the profile (draw what is missing; delete, or make construction, what is left over or crosses) and call sketch_finish " +
                "again, or drop the changes since the sketch was opened with sketch_finish {discard:true}." + (left ? " " + dialog : ""));
    }

    /// <summary>
    /// Closes the Repair Sketch window this call brought up, waiting up to 1 s for it to go (measured: 22 to 35 ms); one that
    /// was open before is the user's. False while a dialog this call brought up is left.
    /// </summary>
    private static bool CloseRepairWindow(SwContext ctx)
    {
        if (ctx.Session.ProcessId is not int pid) return true;
        var mine = Dialogs.Named(Dialogs.List(pid).Where(w => !ctx.Op.IsPreExisting(w.Handle)));
        foreach (var w in mine.Where(DialogRules.RepairSketch.Matches))
        {
            try { Dialogs.Press(w, DialogRules.RepairSketch.Button); }
            catch (SwException) { continue; /* left open, and told */ }
            for (int i = 0; i < 50 && Dialogs.IsOpen(w.Handle); i++) Thread.Sleep(20);
        }
        return !mine.Any(w => Dialogs.IsOpen(w.Handle));
    }

    /// <summary>swCommands_e.swCommands_Skg_Cancel (the swcommands interop is not referenced).</summary>
    private const int SkgCancel = 2027;

    /// <summary>S267: how doc_undo names the discard its undo stack ends at.</summary>
    private const string DiscardChange = "sketch_finish {discard}";

    /// <summary>
    /// S65 (t): SOLIDWORKS' exit sketch with its changes discarded, swCommands_Skg_Cancel, whose prompt ("Do you want to
    /// discard all changes to the block?", Yes/No/Cancel, asked even with nothing changed) the watchdog answers Yes. Probed
    /// on 2023 SP3: an edited sketch is back as sketch_edit opened it (segments, dimensions, the features after it, held
    /// through a forced rebuild and a re-open), a new one is removed, a 3D sketch alike. InsertSketch(false) and
    /// swCommands_Edit_Exit_No_Save (1787) keep the changes (1787 unrebuilt, the save flag cleared), and EditUndo2 in the
    /// sketch closes it with them. EditUndo2 after the discard took back nothing, the extrude before it included.
    /// </summary>
    private static SketchFinishResult Discard(SwContext ctx, IModelDoc2 d, DocumentRegistry.Entry entry, string name,
        (string Sketch, bool New, int Segments)? opened, (string Sketch, double Volume, int Bodies)? over,
        Dictionary<int, FeatureManagementService.ErrorState> errorsBefore)
    {
        using (var prefs = ctx.SystemPrefs())
        {
            prefs.Toggle(Prefs.SystemPrefIds.ShowErrorsEveryRebuild, false); // the What's Wrong box is modal
            ctx.App.RunCommand(SkgCancel, "");
        }
        if (d.SketchManager.ActiveSketch is not null)
            throw new SwException(ErrorCodes.SketchState, $"Sketch '{name}' did not close: its changes were not discarded.",
                "Check dialog_list; SOLIDWORKS' discard prompt may be open.");
        Closed(entry);
        // No undo step is left, and none before it: nothing is the server's to undo, and doc_undo says the stack ends at the
        // discard (S267), the stamp it leaves the server's (a write's, AfterWrite).
        entry.ServerWrites = 0;
        entry.Undo.EndAt(DiscardChange);
        ctx.NoUndoStep(change: false);
        ctx.UndoEndsAt(DiscardChange);
        FeatureManagementService.WarnNewErrors(ctx, d, errorsBefore);
        var feat = EntityResolver.FeatureByName(d, name);
        if (feat is null)
        {
            if (opened is { New: false })
                throw new SwException(ErrorCodes.VerifyFailed, $"Discarding the changes to '{name}' removed the sketch from the feature tree.",
                    "feature_list shows the tree; doc_undo can't take the discard back.");
            if (string.Equals(entry.LastSketch, name, StringComparison.OrdinalIgnoreCase)) entry.LastSketch = null;
            ctx.Warn(opened is null ? $"'{name}' is no longer in the feature tree after the discard." : $"'{name}' was new: the discard removed it.");
            return new SketchFinishResult
            {
                Doc = ctx.Title(d), Sketch = name, Constrained = "unknown", Contours = new ContourStatus { Status = "empty" }, Discarded = true,
            };
        }
        var closed = (ISketch)feat.Specific();
        int all = closed.Segments().Count();
        var after = over is null ? null : Verify.Snapshot.Take(d);
        var wrong = new List<string>();
        if (opened is { New: true }) wrong.Add("it was new, and SOLIDWORKS kept it");
        else if (opened is { } o && all != o.Segments) wrong.Add($"it has {all} segments, {o.Segments} when sketch_edit opened it");
        if (over is { } b && after is not null && (after.Bodies != b.Bodies || ModelChanged(b.Volume, after.Volume)))
            wrong.Add(FormattableString.Invariant(
                $"the part has {after.Bodies} bodies and {Units.Mm3(after.Volume)} mm³, {b.Bodies} and {Units.Mm3(b.Volume)} before sketch_edit"));
        if (wrong.Count > 0)
            throw new SwException(ErrorCodes.VerifyFailed, $"'{name}' closed, but not as it was opened: {string.Join("; ", wrong)}.",
                "sketch_info and body_list show it now; doc_undo can't take the discard back.");
        if (opened is null)
            ctx.Warn($"'{name}' was re-opened by doc_undo, so what it held before is not known and the discard was not checked against it (sketch_info shows it now).");
        int relations = 0;
        try { relations = closed.RelationManager?.GetRelationsCount((int)swSketchRelationFilterType_e.swAll) ?? 0; }
        catch { /* older API */ }
        return new SketchFinishResult
        {
            Doc = ctx.Title(d),
            Sketch = name,
            Segments = closed.Segments().Count(s => !s.ConstructionGeometry),
            Relations = relations,
            Constrained = SketchRelations.Constrained(ConstrainedName(closed.GetConstrainedStatus()), SketchRelations.Dangling(closed).Count),
            Contours = Contours(closed),
            Dimensions = Verify.FeatureVerifier.Dimensions(feat) is { Count: > 0 } dims ? dims : null,
            Discarded = true,
        };
    }

    /// <summary>A volume change past rounding: 1e-9 of the volume, or 1e-12 m³ (0.001 mm³) on an empty part.</summary>
    private static bool ModelChanged(double before, double after) =>
        Math.Abs(after - before) > 1e-12 + 1e-9 * Math.Max(Math.Abs(before), Math.Abs(after));

    // ------------------------------------------------------------------ helpers

    /// <summary>The open sketch, which must be the one this server opened.</summary>
    private static ISketch ServerSketch(SwContext ctx, IModelDoc2 d)
    {
        var entry = ctx.DocEntry;
        var sketch = d.SketchManager.ActiveSketch
                     ?? throw new SwException(ErrorCodes.SketchState, "No sketch is open.", "Open one with sketch_start.");
        string name = ((IFeature)sketch).Name;
        if (entry.ServerSketch != name)
            throw new SwException(ErrorCodes.SketchState, $"Sketch '{name}' is open, but this server didn't open it (the user is editing it).",
                "Ask the user to exit the sketch, then use sketch_start (or sketch_edit).");
        return sketch;
    }

    /// <summary>Sketch → model transform (the inverse of ISketch.ModelToSketchTransform).</summary>
    internal static Xform SketchToModel(ISketch sketch)
    {
        var t = sketch.ModelToSketchTransform;
        return new Xform(ComArgs.Doubles((object?)t.ArrayData)).Inverse();
    }

    internal static SketchFrame Frame(Xform s2m)
    {
        var o = s2m.ApplyPoint(Vec3.Zero);
        var x = s2m.ApplyVector(Vec3.UnitX).Normalized();
        var y = s2m.ApplyVector(Vec3.UnitY).Normalized();
        return new SketchFrame { OriginMm = Units.Mm(o), XAxis = Units.Unit(x), YAxis = Units.Unit(y), Normal = Units.Unit(x.Cross(y).Normalized()) };
    }

    private static IEnumerable<Vec3> Corners(double[] b)
    {
        foreach (var x in new[] { b[0], b[3] })
            foreach (var y in new[] { b[1], b[4] })
                foreach (var z in new[] { b[2], b[5] })
                    yield return new Vec3(x, y, z);
    }

    /// <summary>A segment's end: its point's key and position (sketch m; model m in a 3D sketch).</summary>
    private sealed record EndAt(string Seg, string Which, int Order, string Key, Vec3 At, ISketchPoint P);

    /// <summary>The ends of the sketch's open segments (a circle, a closed ellipse or spline has none); Order is the place
    /// among <paramref name="drawn"/>, -1 for a segment drawn before.</summary>
    private static List<EndAt> Ends(ISketch sketch, Dictionary<string, int> drawn)
    {
        var list = new List<EndAt>();
        foreach (var seg in sketch.Segments())
        {
            var ends = SketchRelations.Ends(seg).Where(x => x.Which != "centre").ToList();
            if (ends.Count != 2) continue;
            var keys = ends.Select(x => SketchRelations.PointKey(x.P)).ToList();
            if (keys[0] == keys[1]) continue;
            string name = seg.GetName();
            int order = drawn.GetValueOrDefault(name, -1);
            for (int k = 0; k < 2; k++)
                list.Add(new EndAt(name, ends[k].Which, order, keys[k], new Vec3(ends[k].P.X, ends[k].P.Y, ends[k].P.Z), ends[k].P));
        }
        return list;
    }

    /// <summary>
    /// S65 (e): an end this call drew is merged onto an end of another segment that meets it, to <see cref="MergeTol"/>,
    /// drawn before it (in this call or earlier), which SOLIDWORKS left apart: an arc from its centre and angles on a
    /// polyline typed to 4 decimals stayed open ("ManyOpen"). Merged with sgMERGEPOINTS, as sketch_relation_add 'merge':
    /// one point, no relation; checked by the two ends reading one point where they were. Ends of two older segments, an
    /// end on a segment's middle and a free point are left as they are. Each merge is listed under its entity's Merged,
    /// with the gap as drawn (S87); the new end is set onto the other first, so the merge moves no other end.
    /// </summary>
    private static void MergeEnds(SwContext ctx, IModelDoc2 d, ISketch sketch, List<ISketchSegment> created,
        Dictionary<string, int> entityOf, List<SketchEntityResult> results)
    {
        if (created.Count == 0) return;
        var order = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var s in created) order.TryAdd(s.GetName(), order.Count);
        var ends = Ends(sketch, order);
        // S87: each end where it was drawn. A merge moved the arc, so the next one read the gap it left (twice the drawn
        // one) and moved a polyline's end that far: the gap is the one as drawn, and the new end is put onto the other first.
        var drawn = ends.ToDictionary(x => (x.Seg, x.Which), x => x.At);
        Vec3 Drawn(EndAt x) => drawn.GetValueOrDefault((x.Seg, x.Which), x.At);
        var mine = ends.Where(x => x.Order >= 0).OrderBy(x => x.Order).Select(x => (x.Seg, x.Which)).ToList();
        bool is3D = sketch.Is3D();
        foreach (var (seg, which) in mine)
        {
            for (int guard = 0; guard < 8; guard++)
            {
                var e = ends.FirstOrDefault(x => x.Seg == seg && x.Which == which);
                if (e is null) break;
                var onto = ends.Where(o => o.Seg != seg && o.Key != e.Key && (o.Order < 0 || o.Order < e.Order))
                    .Select(o => (O: o, Gap: Drawn(o).DistanceTo(Drawn(e)))).Where(x => x.Gap <= MergeTol).OrderBy(x => x.Gap).FirstOrDefault();
                if (onto.O is null) break;
                var o = onto.O;
                if (e.At.DistanceTo(o.At) > 0 && e.P.SetCoords(o.At.X, o.At.Y, o.At.Z))
                {
                    ends = Ends(sketch, order);
                    var (oSeg, oWhich) = (o.Seg, o.Which);
                    e = ends.FirstOrDefault(x => x.Seg == seg && x.Which == which);
                    o = ends.FirstOrDefault(x => x.Seg == oSeg && x.Which == oWhich);
                    if (e is null || o is null) break;
                }
                d.ClearSelection2(true);
                bool selected = e.P.Select4(false, null) && o.P.Select4(true, null);
                if (selected) d.SketchAddConstraints("sgMERGEPOINTS");
                d.ClearSelection2(true);
                ends = Ends(sketch, order);
                var e2 = ends.FirstOrDefault(x => x.Seg == seg && x.Which == which);
                var o2 = ends.FirstOrDefault(x => x.Seg == o.Seg && x.Which == o.Which);
                string where = TopoQuery.Fmt(is3D ? Units.Mm(o.At) : [Units.Mm(o.At.X), Units.Mm(o.At.Y)]);
                if (e2 is null || o2 is null || e2.Key != o2.Key ||
                    e2.At.DistanceTo(o.At) > MergeTol || e2.At.DistanceTo(e.At) > MergeTol)
                {
                    ctx.Warn($"{seg} {which} and {o.Seg} {o.Which} meet at [{where}] but SOLIDWORKS did not merge them; " +
                             "the contour status reads them as apart.");
                    break;
                }
                var r = results[entityOf[seg]];
                r.Merged = [.. r.Merged ?? [], $"{seg} {which} merged onto [{where}] ({o.Seg} {o.Which}), " +
                    $"{Mm6(onto.Gap)} mm apart"];
                if (e2.At.DistanceTo(Drawn(o)) > onto.Gap + 1e-9)
                    ctx.Warn($"Merging {seg} {which} moved {o.Seg} {o.Which} {Mm6(e2.At.DistanceTo(Drawn(o)))} mm from where it was " +
                             $"drawn, more than the {Mm6(onto.Gap)} mm between them.");
            }
        }
        NearMisses(ctx, ends, is3D);
    }

    /// <summary>S155: ends closer than this that stay apart are named (an angle typed to 2 decimals moves a 500 mm arc's end
    /// up to 0.044 mm); a gap drawn on purpose, to be joined by a relation, is wider.</summary>
    private const double NearTol = 5e-5; // m

    /// <summary>
    /// S155: an end this call drew that stays apart from another segment's end within <see cref="NearTol"/>, past
    /// <see cref="MergeTol"/>, is named with its gap: centre-form arcs end to end whose shared end came from an angle typed
    /// to 2 decimals (36.87 for atan(3/4)) were 0.000107 mm apart, read "ManyOpen", and nothing said why. Not merged: the
    /// coordinates are the caller's.
    /// </summary>
    private static void NearMisses(SwContext ctx, List<EndAt> ends, bool is3D)
    {
        var near = new List<string>();
        foreach (var e in ends.Where(x => x.Order >= 0))
        {
            var o = ends.Where(x => x.Seg != e.Seg && x.Key != e.Key && (x.Order < 0 || x.Order < e.Order))
                .Select(x => (O: x, Gap: x.At.DistanceTo(e.At))).Where(x => x.Gap > MergeTol && x.Gap <= NearTol)
                .OrderBy(x => x.Gap).FirstOrDefault();
            if (o.O is null) continue;
            string where = TopoQuery.Fmt(is3D ? Units.Mm(o.O.At) : [Units.Mm(o.O.At.X), Units.Mm(o.O.At.Y)]);
            near.Add($"{e.Seg} {e.Which} {Mm6(o.Gap)} mm from {o.O.Seg} {o.O.Which} at [{where}]");
        }
        if (near.Count > 0)
            ctx.Warn($"{near.Count} end(s) nearly meet another but stay apart, past the {Mm6(MergeTol)} mm sketch_add merges " +
                     $"(the contour reads them open): {string.Join("; ", near.Take(6))}{(near.Count > 6 ? "; …" : "")}. To join " +
                     "them, type the coordinates, or an arc's angles to more decimals (its end moves radius × the rounding), " +
                     "or draw the arc start/mid/end.");
    }

    /// <summary>S80 (a): the points of what one entity drew, where the solved sketch has them, each with who has it.</summary>
    /// <param name="names">The segments' names, in their order.</param>
    private static List<SolvedPoint> Solved(List<ISketchSegment> segs, IReadOnlyList<string> names, List<ISketchPoint> free)
    {
        var at = new Dictionary<string, (List<string> Owners, Vec3 At)>(StringComparer.Ordinal);
        for (int i = 0; i < segs.Count; i++)
            foreach (var (w, p) in SketchRelations.Ends(segs[i]))
            {
                string k = SketchRelations.PointKey(p);
                if (!at.TryGetValue(k, out var v)) at[k] = v = ([], new Vec3(p.X, p.Y, p.Z));
                v.Owners.Add($"{names[i]} {w}");
            }
        var list = at.Values.Select(v => new SolvedPoint(v.Owners, v.At)).ToList();
        list.AddRange(free.Select(p => new SolvedPoint(["a point"], new Vec3(p.X, p.Y, p.Z))));
        return list;
    }

    private static string Mm6(double m) => (Units.Mm(m) + 0.0).ToString("0.######", System.Globalization.CultureInfo.InvariantCulture);

    private static HashSet<string> SegmentNames(ISketch s) => s.Segments().Select(x => x.GetName()).ToHashSet(StringComparer.Ordinal);

    /// <summary>
    /// S101: the segments an entity just drew, <paramref name="names"/> (the sketch's before it) brought up to the sketch.
    /// SOLIDWORKS lists new segments after the old ones, so only the last old one and those past it are named, each
    /// checked; a list in another order (an old name past the old count, a new one at its end, or fewer than before: a
    /// segment gone) has every name read and <paramref name="names"/> read again.
    /// </summary>
    private static List<(ISketchSegment Seg, string Name)> NewSegments(ISketch sketch, HashSet<string> names)
    {
        var all = sketch.Segments();
        var fresh = new List<(ISketchSegment Seg, string Name)>();
        bool inOrder = all.Count >= names.Count && (names.Count == 0 || names.Contains(all[names.Count - 1].GetName()));
        for (int k = names.Count; inOrder && k < all.Count; k++)
        {
            string n = all[k].GetName();
            if (names.Contains(n)) inOrder = false;
            else fresh.Add((all[k], n));
        }
        if (inOrder)
        {
            foreach (var (_, n) in fresh) names.Add(n);
            return fresh;
        }
        var now = all.Select(s => (Seg: s, Name: s.GetName())).ToList();
        fresh = now.Where(x => !names.Contains(x.Name)).ToList();
        names.Clear();
        names.UnionWith(now.Select(x => x.Name));
        return fresh;
    }

    private static void DeleteSegments(IModelDoc2 d, List<ISketchSegment> segs)
    {
        if (segs.Count == 0) return;
        try
        {
            d.ClearSelection2(true);
            foreach (var s in segs) s.Select4(true, null);
            d.EditDelete();
        }
        catch { /* best effort */ }
        finally { d.ClearSelection2(true); }
    }

    /// <summary>Converts [x,y] sketch or [x,y,z] model points (mm) to sketch coordinates (m).</summary>
    private sealed class PointConverter(Xform modelToSketch, bool is3D, string arg, SwContext ctx)
    {
        public bool UsedModelSpace { get; private set; }

        public Vec3 P(double[]? p, string field)
        {
            if (p is null) throw SwException.InvalidArgument($"{arg}.{field} is required.");
            if (p.Any(v => !double.IsFinite(v))) throw SwException.InvalidArgument($"{arg}.{field} must contain finite numbers.");
            if (p.Length == 2)
            {
                if (is3D) throw SwException.InvalidArgument($"{arg}.{field}: a 3D sketch needs [x, y, z] model points.");
                return new Vec3(Units.M(p[0]), Units.M(p[1]), 0);
            }
            if (p.Length == 3)
            {
                var m = new Vec3(Units.M(p[0]), Units.M(p[1]), Units.M(p[2]));
                if (is3D) return m;
                UsedModelSpace = true;
                var s = modelToSketch.ApplyPoint(m);
                if (Math.Abs(s.Z) > Tol)
                    ctx.Warn($"{arg}.{field} [{string.Join(", ", p)}] lies {Units.Mm(s.Z)} mm off the sketch plane; projected onto it.");
                return new Vec3(s.X, s.Y, 0);
            }
            throw SwException.InvalidArgument($"{arg}.{field} must be [x, y] (sketch mm) or [x, y, z] (model mm).");
        }
    }

    private static void Validate(SketchEntity e, int i)
    {
        string a = $"entities[{i}]";
        double Pos(double? v, string f) => v is double x && double.IsFinite(x) && x > 0 ? x
            : throw SwException.InvalidArgument($"{a}.{f} must be a positive number (mm).");
        switch (e.Kind?.Trim().ToLowerInvariant())
        {
            case "line" or "centerline":
                if (e.From is null || e.To is null) throw SwException.InvalidArgument($"{a} ({e.Kind}) needs 'from' and 'to'.");
                break;
            case "polyline":
                if (e.Points is null || e.Points.Length < 2) throw SwException.InvalidArgument($"{a} (polyline) needs at least 2 'points'.");
                break;
            case "rectangle":
                if (e.Corners is { Length: 2 }) break;
                if (e.Center is null) throw SwException.InvalidArgument($"{a} (rectangle) needs 'corners' [[x1,y1],[x2,y2]] or 'center' + widthMm + heightMm.");
                Pos(e.WidthMm, "widthMm"); Pos(e.HeightMm, "heightMm");
                break;
            case "circle":
                if (e.Center is null) throw SwException.InvalidArgument($"{a} (circle) needs 'center'.");
                if (e.RadiusMm is null && e.DiameterMm is null) throw SwException.InvalidArgument($"{a} (circle) needs radiusMm or diameterMm.");
                if (e.RadiusMm is not null) Pos(e.RadiusMm, "radiusMm"); else Pos(e.DiameterMm, "diameterMm");
                break;
            case "arc":
                if (e.Start is not null && e.Mid is not null && e.End is not null) break;
                if (e.Center is null || e.StartDeg is null || e.EndDeg is null)
                    throw SwException.InvalidArgument($"{a} (arc) needs start+mid+end, or center+radiusMm+startDeg+endDeg.");
                Pos(e.RadiusMm, "radiusMm");
                break;
            case "slot":
                if (e.From is null || e.To is null) throw SwException.InvalidArgument($"{a} (slot) needs 'from' and 'to' (centers of its ends).");
                Pos(e.WidthMm, "widthMm");
                break;
            case "polygon":
                if (e.Center is null) throw SwException.InvalidArgument($"{a} (polygon) needs 'center'.");
                if (e.Sides is not (>= 3 and <= 40)) throw SwException.InvalidArgument($"{a} (polygon) needs 'sides' between 3 and 40.");
                if (e.CircumradiusMm is null && e.InradiusMm is null) throw SwException.InvalidArgument($"{a} (polygon) needs circumradiusMm or inradiusMm.");
                break;
            case "ellipse":
                if (e.Center is null) throw SwException.InvalidArgument($"{a} (ellipse) needs 'center'.");
                Pos(e.MajorRadiusMm, "majorRadiusMm"); Pos(e.MinorRadiusMm, "minorRadiusMm");
                if (e.MinorRadiusMm > e.MajorRadiusMm) throw SwException.InvalidArgument($"{a}: minorRadiusMm must not exceed majorRadiusMm.");
                break;
            case "spline":
                if (e.Points is null || e.Points.Length < 2) throw SwException.InvalidArgument($"{a} (spline) needs at least 2 'points'.");
                break;
            case "point":
                if (e.At is null) throw SwException.InvalidArgument($"{a} (point) needs 'at'.");
                break;
            case "text":
                if (string.IsNullOrWhiteSpace(e.Text)) throw SwException.InvalidArgument($"{a} (text) needs 'text'.");
                if (e.At is null) throw SwException.InvalidArgument($"{a} (text) needs 'at' (where it starts).");
                Pos(e.HeightMm, "heightMm");
                break;
            default:
                throw SwException.InvalidArgument($"{a}: unknown kind '{e.Kind}'.",
                    "Use line, centerline, polyline, rectangle, circle, arc, slot, polygon, ellipse, spline, point or text.");
        }
    }

    /// <param name="drawn">S80 (a): the points as asked (sketch m), to compare with the solved sketch.</param>
    /// <param name="free">A point entity's point, which no segment holds.</param>
    private static void Draw(IModelDoc2 d, ISketchManager sm, SketchEntity e, PointConverter c, List<string> notes,
        List<DrawnPoint> drawn, List<ISketchPoint> free, bool is3D)
    {
        string kind = e.Kind.Trim().ToLowerInvariant();
        void At(string label, Vec3 p) => drawn.Add(new DrawnPoint(label, p));
        bool construction = e.Construction == true;
        object? made;
        switch (kind)
        {
            case "line":
            case "centerline":
            {
                var a = c.P(e.From, "from");
                var b = c.P(e.To, "to");
                if (a.DistanceTo(b) < Tol) throw SwException.InvalidArgument("A line needs two distinct points.");
                At("from", a); At("to", b);
                made = kind == "line" ? sm.CreateLine(a.X, a.Y, a.Z, b.X, b.Y, b.Z) : sm.CreateCenterLine(a.X, a.Y, a.Z, b.X, b.Y, b.Z);
                break;
            }
            case "polyline":
            {
                var pts = e.Points!.Select((p, k) => c.P(p, $"points[{k}]")).ToList();
                for (int k = 0; k < pts.Count; k++) At($"points[{k}]", pts[k]);
                if (e.Closed == true && pts[0].DistanceTo(pts[^1]) > Tol) pts.Add(pts[0]);
                made = null;
                for (int k = 0; k + 1 < pts.Count; k++)
                {
                    var seg = sm.CreateLine(pts[k].X, pts[k].Y, pts[k].Z, pts[k + 1].X, pts[k + 1].Y, pts[k + 1].Z)
                              ?? throw new SwException(ErrorCodes.FeatureFailed, $"Polyline segment {k} could not be created.");
                    if (construction) seg.ConstructionGeometry = true;
                    made = seg;
                }
                construction = false; // already applied
                break;
            }
            case "rectangle":
            {
                Vec3 p1, p2;
                if (e.Corners is { Length: 2 })
                {
                    p1 = c.P(e.Corners[0], "corners[0]");
                    p2 = c.P(e.Corners[1], "corners[1]");
                    At("corners[0]", p1); At("corners[1]", p2);
                    if (!is3D) { At("a corner", new Vec3(p1.X, p2.Y, 0)); At("a corner", new Vec3(p2.X, p1.Y, 0)); }
                    made = (object?)sm.CreateCornerRectangle(p1.X, p1.Y, p1.Z, p2.X, p2.Y, p2.Z);
                    if (made is null && !is3D && Math.Abs(p1.X - p2.X) >= Tol && Math.Abs(p1.Y - p2.Y) >= Tol)
                        made = CornerLines(d, sm, p1, p2, notes);
                }
                else
                {
                    var ctr = c.P(e.Center, "center");
                    double w = Units.M(e.WidthMm!.Value) / 2, h = Units.M(e.HeightMm!.Value) / 2;
                    if (!is3D)
                        foreach (var (sx, sy) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) })
                            At("a corner", new Vec3(ctr.X + sx * w, ctr.Y + sy * h, 0));
                    made = (object?)sm.CreateCenterRectangle(ctr.X, ctr.Y, ctr.Z, ctr.X + w, ctr.Y + h, ctr.Z);
                }
                break;
            }
            case "circle":
            {
                var ctr = c.P(e.Center, "center");
                double r = e.RadiusMm is double rm ? Units.M(rm) : Units.M(e.DiameterMm!.Value) / 2;
                At("center", ctr);
                made = sm.CreateCircleByRadius(ctr.X, ctr.Y, ctr.Z, r);
                break;
            }
            case "arc":
            {
                if (e.Start is not null && e.Mid is not null && e.End is not null)
                {
                    var s = c.P(e.Start, "start");
                    var m = c.P(e.Mid, "mid");
                    var en = c.P(e.End, "end");
                    At("start", s); At("end", en);
                    made = sm.Create3PointArc(s.X, s.Y, s.Z, en.X, en.Y, en.Z, m.X, m.Y, m.Z);
                }
                else
                {
                    var ctr = c.P(e.Center, "center");
                    double r = Units.M(e.RadiusMm!.Value);
                    double a0 = Units.Rad(e.StartDeg!.Value), a1 = Units.Rad(e.EndDeg!.Value);
                    var s = new Vec3(ctr.X + r * Math.Cos(a0), ctr.Y + r * Math.Sin(a0), ctr.Z);
                    var en = new Vec3(ctr.X + r * Math.Cos(a1), ctr.Y + r * Math.Sin(a1), ctr.Z);
                    At("center", ctr); At("its start", s); At("its end", en);
                    made = is3D ? Arc3D(sm, ctr, r, s, en, e.StartDeg.Value, Sweep(e))
                        : sm.CreateArc(ctr.X, ctr.Y, ctr.Z, s.X, s.Y, s.Z, en.X, en.Y, en.Z, 1); // +1 = counter-clockwise
                }
                break;
            }
            case "slot":
            {
                // Built from two lines and two tangent semicircles (deterministic; no dependence on slot options).
                var a = c.P(e.From, "from");
                var b = c.P(e.To, "to");
                double r = Units.M(e.WidthMm!.Value) / 2;
                var dir = (b - a);
                if (dir.Length < Tol) throw SwException.InvalidArgument("A slot needs two distinct end centers.");
                dir = dir.Normalized();
                At("from", a); At("to", b);
                var n = new Vec3(-dir.Y, dir.X, 0) * r;
                var a1 = a + n; var a2 = a - n; var b1 = b + n; var b2 = b - n;
                var l1 = sm.CreateLine(a1.X, a1.Y, 0, b1.X, b1.Y, 0);
                var l2 = sm.CreateLine(b2.X, b2.Y, 0, a2.X, a2.Y, 0);
                var arcB = sm.CreateArc(b.X, b.Y, 0, b1.X, b1.Y, 0, b2.X, b2.Y, 0, -1);
                var arcA = sm.CreateArc(a.X, a.Y, 0, a2.X, a2.Y, 0, a1.X, a1.Y, 0, -1);
                if (l1 is null || l2 is null || arcB is null || arcA is null)
                    throw new SwException(ErrorCodes.FeatureFailed, "The slot could not be drawn.");
                if (construction) foreach (var s in new[] { l1, l2, arcA, arcB }) s.ConstructionGeometry = true;
                construction = false;
                made = l1;
                break;
            }
            case "polygon":
            {
                var ctr = c.P(e.Center, "center");
                int sides = e.Sides!.Value;
                double rCirc = e.CircumradiusMm is double cr ? Units.M(cr) : Units.M(e.InradiusMm!.Value) / Math.Cos(Math.PI / sides);
                double rot = Units.Rad(e.RotationDeg ?? 90);
                var v = new Vec3(ctr.X + rCirc * Math.Cos(rot), ctr.Y + rCirc * Math.Sin(rot), ctr.Z);
                At("center", ctr); At("its first vertex", v);
                // Inscribed = true: the construction circle passes through the vertices.
                made = (object?)sm.CreatePolygon(ctr.X, ctr.Y, ctr.Z, v.X, v.Y, v.Z, sides, true);
                break;
            }
            case "ellipse":
            {
                var ctr = c.P(e.Center, "center");
                double a = Units.M(e.MajorRadiusMm!.Value), b = Units.M(e.MinorRadiusMm!.Value);
                double rot = Units.Rad(e.RotationDeg ?? 0);
                At("center", ctr);
                var major = new Vec3(ctr.X + a * Math.Cos(rot), ctr.Y + a * Math.Sin(rot), ctr.Z);
                // The minor point exactly perpendicular to the major axis (a skewed one distorts the ellipse).
                var minor = new Vec3(ctr.X - b * Math.Sin(rot), ctr.Y + b * Math.Cos(rot), ctr.Z);
                made = sm.CreateEllipse(ctr.X, ctr.Y, ctr.Z, major.X, major.Y, major.Z, minor.X, minor.Y, minor.Z);
                break;
            }
            case "spline":
            {
                var fit = e.Points!.Select((p, k) => c.P(p, $"points[{k}]")).ToList();
                At("points[0]", fit[0]); At($"points[{fit.Count - 1}]", fit[^1]); // its ends: the fit points between are no segment's ends
                var pts = fit.SelectMany(p => new[] { p.X, p.Y, p.Z }).ToArray();
                made = sm.CreateSpline2(pts, true);
                break;
            }
            case "point":
            {
                var p = c.P(e.At, "at");
                var pt = sm.CreatePoint(p.X, p.Y, p.Z);
                if (pt is not null) { At("at", p); free.Add(pt); }
                made = pt;
                construction = false;
                break;
            }
            case "text":
            {
                var p = c.P(e.At, "at");
                var text = (object?)d.InsertSketchText(p.X, p.Y, p.Z, e.Text, 0, 0, 0, 100, 100) as ISketchText;
                if (text is not null)
                {
                    // Its own format: the height (and font) asked for, read back.
                    double h = Units.M(e.HeightMm!.Value);
                    var tf = (object?)text.GetTextFormat() as ITextFormat
                             ?? throw new SwException(ErrorCodes.FeatureFailed, "The text has no format to set its height.");
                    tf.CharHeight = h;
                    if (!string.IsNullOrWhiteSpace(e.Font)) tf.TypeFaceName = e.Font.Trim();
                    text.SetTextFormat(false, tf);
                    var back = (object?)text.GetTextFormat() as ITextFormat;
                    if (back is null || Math.Abs(back.CharHeight - h) > 1e-9)
                        throw new SwException(ErrorCodes.VerifyFailed, $"The text height reads {(back is null ? "nothing" : Units.Mm(back.CharHeight) + " mm")}, not {e.HeightMm} mm.");
                    notes.Add($"text '{text.Text}', {e.HeightMm} mm high{(string.IsNullOrWhiteSpace(e.Font) ? "" : ", " + back.TypeFaceName)}");
                }
                made = text;
                construction = false;
                break;
            }
            default:
                throw SwException.InvalidArgument($"Unknown kind '{e.Kind}'.");
        }
        if (made is null)
            throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS could not create the {kind}.",
                "Check the coordinates (degenerate geometry such as zero size or coincident points fails).");
        if (construction)
        {
            foreach (var s in made switch
                     {
                         ISketchSegment one => [one],
                         Array arr => arr.OfType<ISketchSegment>().ToArray(),
                         _ => Array.Empty<ISketchSegment>(),
                     })
                s.ConstructionGeometry = true;
        }
    }

    /// <summary>
    /// S80 (d): a corner rectangle SOLIDWORKS refuses (CreateCornerRectangle returns nothing when its first corner lies
    /// where two model edges meet in projection, the same corners in the other order drawn), drawn as a closed polyline
    /// is: four lines, each made horizontal or vertical, as a corner rectangle's are.
    /// </summary>
    private static ISketchSegment CornerLines(IModelDoc2 d, ISketchManager sm, Vec3 p1, Vec3 p2, List<string> notes)
    {
        Vec3[] c = [p1, new(p2.X, p1.Y, 0), p2, new(p1.X, p2.Y, 0)];
        var lines = new List<ISketchSegment>();
        for (int k = 0; k < 4; k++)
        {
            var (a, b) = (c[k], c[(k + 1) % 4]);
            if (sm.CreateLine(a.X, a.Y, 0, b.X, b.Y, 0) is { } l) { lines.Add(l); continue; }
            DeleteSegments(d, lines);
            throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS could not create the rectangle, nor its side {k} as a line.",
                "Check the coordinates (degenerate geometry such as zero size or coincident points fails).");
        }
        for (int k = 0; k < 4; k++)
        {
            d.ClearSelection2(true);
            if (lines[k].Select4(false, null)) d.SketchAddConstraints(k % 2 == 0 ? "sgHORIZONTAL" : "sgVERTICAL");
        }
        d.ClearSelection2(true);
        notes.Add("drawn as 4 lines, made horizontal and vertical: SOLIDWORKS refused it as a corner rectangle, as it does a first corner where model edges meet");
        return lines[0];
    }

    /// <summary>A centre-form arc's sweep as asked, counter-clockwise from startDeg: 0 up to 360°, 0 for a full circle.</summary>
    private static double Sweep(SketchEntity e)
    {
        double s = (e.EndDeg!.Value - e.StartDeg!.Value) % 360;
        return s < 0 ? s + 360 : s;
    }

    /// <summary>
    /// S319: a centre-form arc in a 3D sketch, counter-clockwise as seen from model +z. CreateArc's direction there is about
    /// the normal start × end, which gives the arc under 180° for +1 and the one over it for -1 (verified, 2023: +1 drew 270°
    /// as 90°). Within about 0.01° of 180° it takes +z as that normal, so -1 draws the wrong half: up to 270° the arc is drawn
    /// through its mid point.
    /// </summary>
    private static ISketchSegment? Arc3D(ISketchManager sm, Vec3 c, double r, Vec3 s, Vec3 e, double startDeg, double sweepDeg)
    {
        if (sweepDeg is <= 180 or > 270)
            return sm.CreateArc(c.X, c.Y, c.Z, s.X, s.Y, s.Z, e.X, e.Y, e.Z, (short)(sweepDeg <= 180 ? 1 : -1)) as ISketchSegment;
        double a = Units.Rad(startDeg + sweepDeg / 2);
        return sm.Create3PointArc(s.X, s.Y, s.Z, e.X, e.Y, e.Z, c.X + r * Math.Cos(a), c.Y + r * Math.Sin(a), c.Z) as ISketchSegment;
    }

    /// <summary>Tier-B check of one entity: expected segment signature and key geometry read back.</summary>
    private static SketchEntityResult Check(SketchEntity e, int i, List<ISketchSegment> segs, List<string> names, int newPoints, int newTexts,
        List<string> checks, PointConverter c, (List<string>? Relations, List<string>? Merged) made, bool is3D)
    {
        string kind = e.Kind.Trim().ToLowerInvariant();
        string a = $"entities[{i}] ({kind})";
        var lines = segs.Where(s => s.GetType() == (int)swSketchSegments_e.swSketchLINE).ToList();
        var arcs = segs.Where(s => s.GetType() == (int)swSketchSegments_e.swSketchARC).ToList();
        void Expect(bool ok, string what)
        {
            if (!ok) throw new SwException(ErrorCodes.VerifyFailed, $"{a}: {what}. Nothing from this call was kept.",
                "Check for degenerate input (zero size, duplicate points) and retry.");
            checks.Add(what);
        }
        IReadOnlyDictionary<string, string>? sides = null;
        List<string>? diagonals = null;
        string? constructionCircle = null;
        switch (kind)
        {
            case "line" or "centerline":
                Expect(lines.Count == 1, "1 line created");
                break;
            case "polyline":
                Expect(lines.Count == e.Points!.Length - 1 + (e.Closed == true ? 1 : 0) || lines.Count == e.Points.Length - 1, $"{lines.Count} lines created");
                break;
            case "rectangle":
            {
                var solid = lines.Where(l => !l.ConstructionGeometry).ToList();
                Expect(solid.Count == 4, "4 lines created");
                var mids = solid.Select(l => (Name: l.GetName(), Mid: Mid((ISketchLine)l))).ToList();
                sides = new Dictionary<string, string>
                {
                    ["bottom"] = mids.MinBy(m => m.Mid.Y).Name,
                    ["top"] = mids.MaxBy(m => m.Mid.Y).Name,
                    ["left"] = mids.MinBy(m => m.Mid.X).Name,
                    ["right"] = mids.MaxBy(m => m.Mid.X).Name,
                };
                // A centre rectangle also draws its two diagonals as construction lines (S39): named so a midpoint
                // relation to the origin needs no guess.
                diagonals = lines.Where(l => l.ConstructionGeometry).Select(l => l.GetName()).ToList();
                if (diagonals.Count == 0) diagonals = null;
                break;
            }
            case "circle":
            {
                Expect(arcs.Count == 1, "1 circle created");
                var arc = (ISketchArc)arcs[0];
                double want = e.RadiusMm is double rm ? Units.M(rm) : Units.M(e.DiameterMm!.Value) / 2;
                Expect(Math.Abs(arc.GetRadius() - want) < Tol, $"radius {Units.Mm(arc.GetRadius())} mm");
                var ctr = c.P(e.Center, "center");
                var cp = (object?)arc.GetCenterPoint2() as ISketchPoint;
                Expect(cp is not null && Math.Abs(cp.X - ctr.X) < Tol && Math.Abs(cp.Y - ctr.Y) < Tol, "center at the requested point");
                break;
            }
            case "arc":
                Expect(arcs.Count == 1, "1 arc created");
                if (e.RadiusMm is double ar) Expect(Math.Abs(((ISketchArc)arcs[0]).GetRadius() - Units.M(ar)) < Tol, $"radius {ar} mm");
                // S319: the arc's own ends leave two ways round, whose mid points are opposite each other.
                if (e.Center is not null && !(e.Start is not null && e.Mid is not null && e.End is not null) &&
                    SketchEditService.ArcMid(arcs[0], is3D) is Vec3 mid)
                {
                    double r = Units.M(e.RadiusMm!.Value), half = Units.Rad(e.StartDeg!.Value + Sweep(e) / 2);
                    string drawn = FormattableString.Invariant($"sweep {Math.Round(arcs[0].GetLength() / r * 180 / Math.PI, 4)}°");
                    if (mid.DistanceTo(c.P(e.Center, "center") + new Vec3(Math.Cos(half), Math.Sin(half), 0) * r) > r)
                        throw new SwException(ErrorCodes.VerifyFailed,
                            FormattableString.Invariant($"{a}: SOLIDWORKS drew it the other way round, {drawn} for the {Math.Round(Sweep(e), 4)}° asked. Nothing from this call was kept."),
                            "Draw it start/mid/end, or as two arcs.");
                    checks.Add(drawn);
                }
                break;
            case "slot":
                Expect(lines.Count == 2 && arcs.Count == 2, "2 lines + 2 arcs created");
                break;
            case "polygon":
            {
                var solid = lines.Where(l => !l.ConstructionGeometry).ToList();
                Expect(solid.Count == e.Sides, $"{e.Sides} sides created");
                constructionCircle = segs.FirstOrDefault(s => s.ConstructionGeometry && s.GetType() == (int)swSketchSegments_e.swSketchARC)?.GetName();
                break;
            }
            case "ellipse":
                Expect(segs.Count(s => s.GetType() == (int)swSketchSegments_e.swSketchELLIPSE) == 1, "1 ellipse created");
                break;
            case "spline":
                Expect(segs.Count(s => s.GetType() == (int)swSketchSegments_e.swSketchSPLINE) == 1, "1 spline created");
                break;
            case "point":
                Expect(newPoints >= 1, "1 point created");
                break;
            case "text":
                Expect(newTexts == 1, "1 text created");
                break;
        }
        return new SketchEntityResult
        {
            Kind = kind,
            Label = e.Label,
            Segments = names,
            Sides = sides,
            Diagonals = diagonals,
            ConstructionCircle = constructionCircle,
            Relations = made.Relations,
            Merged = made.Merged,
            Checks = checks.Count == 0 ? null : checks,
        };
    }

    private static Vec3 Mid(ISketchLine l)
    {
        var s = (object?)l.GetStartPoint2() as ISketchPoint;
        var e = (object?)l.GetEndPoint2() as ISketchPoint;
        if (s is null || e is null) return Vec3.Zero;
        return new Vec3((s.X + e.X) / 2, (s.Y + e.Y) / 2, 0);
    }

    /// <summary>The sketch's texts (each a set of closed character outlines, not segments).</summary>
    internal static int Texts(ISketch s)
    {
        try { return ComArgs.Objects<ISketchText>((object?)s.GetSketchTextSegments()).Count; }
        catch (System.Runtime.InteropServices.COMException e) when (!ComArgs.IsDisconnect(e)) { return 0; } // 3D sketches
    }

    /// <param name="editing">The sketch is open for editing: its regions are refreshed first (<see cref="RefreshRegions"/>).</param>
    internal static ContourStatus Contours(ISketch s, bool editing = false)
    {
        int segs = s.Segments().Count(x => !x.ConstructionGeometry);
        int texts = Texts(s);
        if (segs == 0)
            return texts == 0
                ? new ContourStatus { Status = "empty", Segments = 0 }
                : new ContourStatus { Status = "closed", ClosedContours = texts, ProfileContours = texts, Segments = 0, Problem = $"{texts} text(s): their outlines are the profiles" };
        if (editing) RefreshRegions(s);
        int open = 0, closed = 0;
        int status = s.CheckFeatureUse((int)swSketchCheckFeatureProfileUsage_e.swSketchCheckFeature_BASEEXTRUDE, ref open, ref closed);
        int profile = closed;
        // S328: an open chain reads 0 closed and 0 open from a check that failed; counted as sketch_finish's refusal counts it.
        // A sketch with no open contour (one that crosses itself) keeps the check's figures and reads "invalid".
        if (status != 0 && !s.Is3D() && SketchContourState.Count(s) is { Open: > 0 } counted) (closed, open) = counted;
        int regions = 0;
        try { regions = s.GetSketchRegionCount(); } catch { /* 3D sketch */ }
        if (regions > profile) regions = OwnRegions(s, regions);
        string st = open == 0 && closed > 0 ? "closed" : closed == 0 && open > 0 ? "open" : open > 0 && closed > 0 ? "mixed" : "invalid";
        string? problem = status == 0 ? null : Enum.IsDefined(typeof(swSketchCheckFeatureStatus_e), status)
            ? ((swSketchCheckFeatureStatus_e)status).ToString().Replace("swSketchCheckFeatureStatus_", "") : $"status {status}";
        return new ContourStatus { Status = st, ClosedContours = closed, OpenContours = open, ProfileContours = profile, Regions = regions, Segments = segs, Problem = problem };
    }

    /// <summary>
    /// The sketch's own regions (S64 f, l). SOLIDWORKS also counts a region closed by model edges in the sketch plane: one
    /// hexagon on a face gives 2, the face around it being the second; a circle around a hole of the face gives the
    /// hole's disc too. A region counts when its outer loop lies on the sketch's own contours and each inner loop does
    /// too or lies on an inner loop of the face (<see cref="SketchRegions.IsOwn"/>). Read only when the count exceeds the
    /// closed contours, where such a region can be.
    /// </summary>
    private static int OwnRegions(ISketch s, int regions)
    {
        try
        {
            var own = Described(ComArgs.Objects<ISketchContour>((object?)s.GetSketchContours())
                .SelectMany(c => ComArgs.Objects<IEdge>((object?)c.GetEdges())));
            List<(IEdge Edge, EdgeGeom G)>? faceInner = null; // read at the first loop of model edges
            bool On(List<(IEdge Edge, EdgeGeom G)> on, IEdge e) { var m = Topology.Describe(e).Mid; return on.Any(o => OnEdge(o.Edge, o.G, m)); }
            int n = 0;
            foreach (var reg in ComArgs.Objects<ISketchRegion>((object?)s.GetSketchRegions()))
            {
                var loops = new List<RegionLoop>();
                for (ILoop2? loop = reg.GetFirstLoop(); loop is not null; loop = (ILoop2?)(object?)loop.GetNext())
                {
                    var edges = ComArgs.Objects<IEdge>((object?)loop.GetEdges());
                    bool outer = loop.IsOuter(), mine = edges.All(e => On(own, e));
                    bool inner = !mine && !outer && edges.Count > 0 && edges.All(e => On(faceInner ??= FaceInnerEdges(s), e));
                    loops.Add(new RegionLoop(outer, mine, inner));
                }
                if (loops.Count == 0) // no loops read: (f)'s rule, every edge on the sketch's contours
                    loops.Add(new RegionLoop(true, ComArgs.Objects<IEdge>((object?)reg.GetEdges()).All(e => On(own, e))));
                if (SketchRegions.IsOwn(loops)) n++;
            }
            return n;
        }
        catch (System.Runtime.InteropServices.COMException e) when (!ComArgs.IsDisconnect(e)) { return regions; }
    }

    /// <summary>
    /// S64 (l): in a sketch open for editing, SOLIDWORKS' regions lag the entities a later <c>sketch_add</c> drew (added
    /// with AddToDB, unsolved): a second circle on a plane read 1 region with 2 closed contours. Turning automatic solve
    /// off and on again solves the sketch and brings them up to date (VERIFIED on 2023; a redraw or a rebuild does not).
    /// Left alone when the user turned automatic solve off.
    /// </summary>
    private static void RefreshRegions(ISketch s)
    {
        try
        {
            if (!s.GetAutomaticSolve()) return;
            s.SetAutomaticSolve(false);
            s.SetAutomaticSolve(true);
        }
        catch (System.Runtime.InteropServices.COMException e) when (!ComArgs.IsDisconnect(e)) { }
    }

    private static List<(IEdge Edge, EdgeGeom G)> Described(IEnumerable<IEdge> edges) =>
        edges.Select(e => (Edge: e, G: Topology.Describe(e))).ToList();

    /// <summary>The edges of the inner loops of the face the sketch is on (none on a plane).</summary>
    private static List<(IEdge Edge, EdgeGeom G)> FaceInnerEdges(ISketch s)
    {
        int type = 0;
        if ((object?)s.GetReferenceEntity(ref type) is not IFace2 face) return [];
        return Described(ComArgs.Objects<ILoop2>((object?)face.GetLoops()).Where(l => !l.IsOuter())
            .SelectMany(l => ComArgs.Objects<IEdge>((object?)l.GetEdges())));
    }

    /// <summary>Whether a model point lies on the edge: lines and circles from their geometry, other curves through SOLIDWORKS.</summary>
    private static bool OnEdge(IEdge edge, EdgeGeom g, Vec3 p)
    {
        const double tol = 1e-7; // m
        switch (g.Curve)
        {
            case "line":
            {
                var d = g.End - g.Start;
                double t = d.Length < 1e-12 ? 0 : Math.Clamp((p - g.Start).Dot(d) / d.Dot(d), 0, 1);
                return (g.Start + d * t).DistanceTo(p) < tol;
            }
            case "circle" when g is { Center: Vec3 c, Axis: Vec3 ax, Radius: double r }:
            {
                var v = p - c;
                double along = v.Dot(ax);
                return Math.Abs(along) < tol && Math.Abs((v - ax * along).Length - r) < tol;
            }
            default:
                var q = edge.ClosestPoint(p);
                return q.Length >= 3 && new Vec3(q[0], q[1], q[2]).DistanceTo(p) < tol;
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
