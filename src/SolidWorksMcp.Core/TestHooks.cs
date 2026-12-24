using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Prefs;
using SolidWorksMcp.Core.Win32;

namespace SolidWorksMcp.Core;

/// <summary>
/// Raw-API helpers for the live tests (which can't use COM types: they are embedded in this assembly only).
/// Internal; visible to SolidWorksMcp.LiveTests.
/// </summary>
internal static class TestHooks
{
    /// <summary>
    /// S214: ends a macro stopped in the VBA editor (break mode) by closing the editor's window, and answers Cancel to the
    /// question about unsaved documents SOLIDWORKS then puts up (have one open, so that it asks before it could close).
    /// Win32 only: the macro's own call still runs. False when no macro was stopped.
    /// </summary>
    public static async Task<bool> EndBreakModeAsync(SwSession s)
    {
        if (s.ProcessId is not int pid) return false;
        var editor = IntPtr.Zero;
        NativeMethods.EnumWindows((h, _) =>
        {
            NativeMethods.GetWindowThreadProcessId(h, out uint p);
            if (p == (uint)pid && Services.MacroEngine.IsBreakTitle(NativeMethods.GetClass(h), NativeMethods.GetText(h))) editor = h;
            return true;
        }, IntPtr.Zero);
        if (editor == IntPtr.Zero) return false;
        NativeMethods.PostMessage(editor, NativeMethods.WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
        for (int i = 0; i < 50; i++)
        {
            await Task.Delay(100);
            if (Dialogs.List(pid).FirstOrDefault(d => d.Buttons.Any(b => b.Caption == "Don't Save")) is not { } ask) continue;
            Dialogs.Press(ask, "Cancel");
            for (int k = 0; k < 50 && Dialogs.IsOpen(ask.Handle); k++) await Task.Delay(100);
            break;
        }
        return true;
    }

    /// <summary>
    /// S309: closes a document's own window by its close button's message, as the user would, so that SOLIDWORKS puts up its
    /// question about unsaved work ("Save all / Don't Save / Cancel", a task dialog). No COM call waits on it.
    /// </summary>
    public static async Task<DialogInfo> AskToSaveAsync(SwSession s, string doc)
    {
        var window = await s.RunAsync("test_document_window", ctx =>
        {
            var h = (IntPtr)((SolidWorks.Interop.sldworks.IModelView)(object)ctx.Doc.ActiveView).GetViewHWnd();
            while (h != IntPtr.Zero && NativeMethods.GetClass(NativeMethods.GetParent(h)) != "swMdiClient") h = NativeMethods.GetParent(h);
            return h != IntPtr.Zero ? h : throw new SwException(ErrorCodes.EntityNotFound, "The document has no window of its own.");
        }, RunOptions.Read(doc));
        NativeMethods.PostMessage(window, NativeMethods.WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
        for (int i = 0; i < 100; i++)
        {
            if (s.ListDialogs().FirstOrDefault(d => d.Buttons.Any(b => b.Caption == "Don't Save")) is { } ask) return ask;
            await Task.Delay(100);
        }
        throw new SwException(ErrorCodes.Timeout, "SOLIDWORKS did not ask about the unsaved document.");
    }

    /// <summary>
    /// S309: adds a dimension to the open sketch's Line1 with SOLIDWORKS' option on that asks for its value, so its Modify box
    /// (which names no button) comes up and the call's rule answers it.
    /// </summary>
    public static Task<Services.DialogListResult> DimensionWithModifyBoxAsync(SwSession s, string doc) =>
        s.RunAsync("test_modify_box", ctx =>
        {
            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.InputDimValOnCreate, true);
            ctx.Doc.ClearSelection2(true);
            if (!ctx.Doc.Extension.SelectByID2("Line1", "SKETCHSEGMENT", 0, 0, 0, false, 0, null, 0) || (object?)ctx.Doc.AddDimension2(0.02, 0.02, 0) is null)
                throw new SwException(ErrorCodes.FeatureFailed, "No dimension was added.");
            ctx.Doc.SetPickMode(); // ends the Dimension command the box leaves running
            return new Services.DialogListResult { Dialogs = [] }; // carries what the watchdog answered
        }, RunOptions.Write(doc) with { DialogRules = [DialogRules.ModifyDimension], Timeout = TimeSpan.FromSeconds(30) });

    /// <summary>S309: cancels every open dialog by the id of Cancel, which the save question and Save As both take (seen live).</summary>
    public static async Task CancelDialogsAsync(SwSession s)
    {
        for (int i = 0; i < 30 && s.ListDialogs() is { Count: > 0 } open; i++)
        {
            foreach (var d in open) NativeMethods.PostMessage(d.Handle, NativeMethods.WM_COMMAND, NativeMethods.IDCANCEL, IntPtr.Zero);
            await Task.Delay(1000);
        }
    }

    /// <summary>The allow-listed system preferences, read directly.</summary>
    public static Task<Dictionary<string, string>> PreferencesAsync(SwSession s) =>
        s.RunAsync("test_prefs", ctx =>
            SystemPrefIds.All.ToDictionary(p => $"{p.Kind}{p.Pref}", p => PreferenceScope.Read(ctx.App, p.Kind, p.Pref)));

    /// <summary>Turns a document's view to a standard one (swStandardViews_e), fitted; a pick by a point goes through it.</summary>
    public static Task ShowViewAsync(SwSession s, string doc, int view) =>
        s.RunAsync("test_show_view", ctx =>
        {
            ctx.Doc.ShowNamedView2("", view);
            ctx.Doc.ViewZoomtofit2();
            return true;
        }, RunOptions.Write(doc));

    /// <summary>The paths GetDocumentDependencies2 gives for a file, open or not, as doc_pack asks for a copy's.</summary>
    public static Task<List<string>> DependenciesAsync(SwSession s, string file) =>
        s.RunAsync("test_dependencies", ctx =>
            ComArgs.Strings((object?)ctx.App.GetDocumentDependencies2(file, false, false, false)).Where((_, i) => i % 2 == 1).ToList());

    /// <summary>Makes a component, and every other instance of its file, virtual (IComponent2.MakeVirtual2).</summary>
    public static Task MakeVirtualAsync(SwSession s, string doc, string component) =>
        s.RunAsync("test_make_virtual", ctx =>
            Geometry.EntityResolver.Component(ctx.Assembly(), component).MakeVirtual2(false)
                ? true
                : throw new SwException(ErrorCodes.FeatureFailed, $"'{component}' was not made virtual."), RunOptions.Write(doc));

    /// <summary>Creates a part through the raw API, bypassing the registry, so the session treats it as the user's.</summary>
    public static Task<string> NewForeignPartAsync(SwSession s) =>
        s.RunAsync("test_foreign_part", ctx =>
        {
            string tpl = ctx.App.GetUserPreferenceStringValue((int)swUserPreferenceStringValue_e.swDefaultTemplatePart);
            var d = (object?)ctx.App.NewDocument(tpl, 0, 0, 0) as SolidWorks.Interop.sldworks.IModelDoc2
                    ?? throw new SwException(ErrorCodes.FeatureFailed, "NewDocument failed.");
            return ctx.Title(d);
        });

    /// <summary>
    /// Saves a copy of a part as a library feature part (.sldlfp) with <paramref name="sketch"/> selected, which makes
    /// that sketch the library feature, as a weldment profile is made by hand.
    /// </summary>
    public static Task SaveSketchAsProfileAsync(SwSession s, string doc, string sketch, string path) =>
        s.RunAsync("test_save_profile", ctx =>
        {
            var d = ctx.Doc;
            d.ClearSelection2(true);
            if (!d.Extension.SelectByID2(sketch, "SKETCH", 0, 0, 0, false, 0, null, 0))
                throw new SwException(ErrorCodes.EntityNotFound, $"Could not select '{sketch}'.");
            int e = 0, w = 0;
            bool ok = d.Extension.SaveAs3(path, (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
                (int)(swSaveAsOptions_e.swSaveAsOptions_Silent | swSaveAsOptions_e.swSaveAsOptions_Copy), null, null, ref e, ref w);
            d.ClearSelection2(true);
            if (!ok || !File.Exists(path)) throw new SwException(ErrorCodes.IoError, $"SaveAs3 to '{path}' failed (error {e}, warning {w}).");
            return 0;
        }, RunOptions.Write(doc));

    /// <summary>The Weldment Profiles file location (folders separated by ';'): read, and set first when <paramref name="set"/> is given.</summary>
    public static Task<string> WeldmentProfileFoldersAsync(SwSession s, string? set = null) =>
        s.RunAsync("test_weldment_profiles", ctx =>
        {
            const int pref = (int)swUserPreferenceStringValue_e.swFileLocationsWeldmentProfiles;
            if (set is not null) ctx.App.SetUserPreferenceStringValue(pref, set);
            return ctx.App.GetUserPreferenceStringValue(pref) ?? "";
        });

    /// <summary>
    /// SOLIDWORKS' default drawing template (Tools &gt; Options &gt; Default Templates): read, and set first when
    /// <paramref name="set"/> is given. Returns the value read after.
    /// </summary>
    public static Task<string> DefaultDrawingTemplateAsync(SwSession s, string? set = null) =>
        s.RunAsync("test_default_drawing_template", ctx =>
        {
            const int pref = (int)swUserPreferenceStringValue_e.swDefaultTemplateDrawing;
            if (set is not null) ctx.App.SetUserPreferenceStringValue(pref, set);
            return ctx.App.GetUserPreferenceStringValue(pref) ?? "";
        });

    /// <summary>Saves a copy of a document to <paramref name="path"/> through the raw API (any extension, e.g. a .drwdot template).</summary>
    public static Task SaveCopyRawAsync(SwSession s, string doc, string path) =>
        s.RunAsync("test_save_copy_raw", ctx =>
        {
            int e = 0, w = 0;
            bool ok = ctx.Doc.Extension.SaveAs3(path, (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
                (int)(swSaveAsOptions_e.swSaveAsOptions_Silent | swSaveAsOptions_e.swSaveAsOptions_Copy), null, null, ref e, ref w);
            if (!ok || !File.Exists(path)) throw new SwException(ErrorCodes.IoError, $"SaveAs3 to '{path}' failed (error {e}, warning {w}).");
            return 0;
        }, RunOptions.Read(doc));

    /// <summary>Marks an open document changed (IModelDoc2.SetSaveFlag) through the raw API, as a user's unsaved edit; returns GetSaveFlag after.</summary>
    public static Task<bool> SetSaveFlagRawAsync(SwSession s, string title) =>
        s.RunAsync("test_set_save_flag_raw", ctx =>
        {
            var d = ctx.App.Documents().FirstOrDefault(x => ctx.Title(x) == title)
                    ?? throw new SwException(ErrorCodes.EntityNotFound, $"'{title}' is not open.");
            d.SetSaveFlag();
            return d.GetSaveFlag();
        });

    /// <summary>Closes a document by title through the raw API (test cleanup only).</summary>
    public static Task CloseRawAsync(SwSession s, string title) =>
        s.RunAsync("test_close_raw", ctx =>
        {
            ctx.App.CloseDoc(title);
            return 0;
        });

    /// <summary>
    /// Sets a length dimension (mm) and rebuilds, without dimension_set's checks: a broken model on purpose. Returns
    /// SetSystemValue3's status (swSetValueReturnStatus_e) and the value read back (mm). With <paramref name="asUser"/>
    /// the call is bound as an unrecorded read (S81), so the server keeps no record of it: a change by the user, as the
    /// next write's "modified outside this server" check sees it (S57). <paramref name="rebuild"/> false leaves the part
    /// waiting for its rebuild (S180).
    /// </summary>
    public static Task<(int Status, double Mm)> SetDimensionRawAsync(SwSession s, string doc, string name, double mm, bool asUser = false, bool rebuild = true) =>
        s.RunAsync("test_set_dimension_raw", ctx =>
        {
            var dim = (object?)ctx.Doc.Parameter(name) as SolidWorks.Interop.sldworks.IDimension
                      ?? throw new SwException(ErrorCodes.EntityNotFound, $"No dimension '{name}'.");
            int status = dim.SetSystemValue3(mm / 1000, (int)swSetValueInConfiguration_e.swSetValue_InThisConfiguration, ComArgs.Empty);
            using (var prefs = ctx.SystemPrefs())
            {
                prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
                if (rebuild) ctx.Doc.EditRebuild3();
            }
            return (status, dim.SystemValue * 1000);
        }, asUser ? RunOptions.Read(doc) with { Unrecorded = true } : RunOptions.Write(doc));

    /// <summary>
    /// S183: a feature of <paramref name="component"/> in context of another component: with the part edited in the assembly,
    /// the outline of its flat face <paramref name="from"/> extruded up to the other's face <paramref name="upTo"/>.
    /// Returns the component's volume, mm³.
    /// </summary>
    public static Task<double> ExtrudeUpToInContextAsync(SwSession s, string asm, string component, Model.EntityRef from, Model.EntityRef upTo) =>
        s.RunAsync("test_extrude_in_context", ctx =>
        {
            var a = ctx.Assembly();
            var d = (SolidWorks.Interop.sldworks.IModelDoc2)a;
            var comp = Geometry.EntityResolver.Component(a, component);
            var target = (SolidWorks.Interop.sldworks.IEntity)Geometry.EntityResolver.Resolve(ctx, d, upTo, "upTo", Geometry.EntityKind.Face).Obj;
            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            d.ClearSelection2(true);
            comp.Select4(false, null, false);
            int info = 0;
            int edit = a.EditPart2(true, false, ref info);
            object? feat = null;
            try
            {
                if (a.GetEditTargetComponent() is not { } now || now.Name2 != comp.Name2)
                    throw new SwException(ErrorCodes.FeatureFailed, $"'{component}' is not edited in the assembly (EditPart2 {edit}, {info}).");
                var face = (SolidWorks.Interop.sldworks.IFace2)Geometry.EntityResolver.Resolve(ctx, d, from, "from", Geometry.EntityKind.Face).Obj;
                var sm = d.SketchManager;
                d.ClearSelection2(true);
                ((SolidWorks.Interop.sldworks.IEntity)face).Select4(false, null);
                sm.InsertSketch(true);
                var sketch = sm.ActiveSketch as SolidWorks.Interop.sldworks.IFeature ?? throw new SwException(ErrorCodes.SketchState, "No sketch opened on the face.");
                d.ClearSelection2(true);
                foreach (var edge in face.Edges()) ((SolidWorks.Interop.sldworks.IEntity)edge).Select4(true, null);
                sm.SketchUseEdge3(false, false);
                sm.InsertSketch(true);
                d.ClearSelection2(true);
                sketch.Select2(false, 0);
                var mark = d.Sel().CreateSelectData();
                mark.Mark = 1;
                target.Select4(true, mark);
                feat = (object?)d.FeatureManager.FeatureExtrusion3(true, false, false, (int)swEndConditions_e.swEndCondUpToSurface, 0, 0, 0,
                    false, false, false, false, 0, 0, false, false, false, false, true, true, true, (int)swStartConditions_e.swStartSketchPlane, 0, false);
            }
            finally
            {
                if (d.SketchManager.ActiveSketch is not null) d.SketchManager.InsertSketch(true);
                a.EditAssembly();
                d.ClearSelection2(true);
            }
            d.EditRebuild3();
            if (feat is null) throw new SwException(ErrorCodes.FeatureFailed, "SOLIDWORKS made no extrusion up to the other component's face.");
            return comp.Bodies(swBodyType_e.swSolidBody).Sum(b => b.MassOfBody()[3]) * 1e9;
        }, RunOptions.Write(asm));

    /// <summary>
    /// S185: a sketch of <paramref name="component"/> in context of another component: with the part edited in the assembly, a
    /// circle on its top plane, its centre on the first sketch point of the other's (null: the assembly's) <paramref name="sketch"/> and its diameter
    /// given, so fully defined. Returns the new sketch's name.
    /// </summary>
    public static Task<string> SketchOnPointInContextAsync(SwSession s, string asm, string component, string? other, string sketch) =>
        s.RunAsync("test_sketch_in_context", ctx =>
        {
            var a = ctx.Assembly();
            var d = (SolidWorks.Interop.sldworks.IModelDoc2)a;
            var comp = Geometry.EntityResolver.Component(a, component);
            var to = other is null ? null : Geometry.EntityResolver.Component(a, other);
            var from = (SolidWorks.Interop.sldworks.ISketch)Geometry.EntityResolver.FeatureByName(to?.AsmModelDoc() ?? d, sketch)!.Specific()!;
            var point = (to is null ? from.Points()[0] : (object?)to.GetCorresponding(from.Points()[0])) as SolidWorks.Interop.sldworks.ISketchPoint
                        ?? throw new SwException(ErrorCodes.EntityNotFound, $"No point of '{sketch}' in the assembly.");
            string top = Geometry.EntityResolver.StandardPlane(comp.AsmModelDoc()!, "top")!.Name;
            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
            prefs.Toggle(SystemPrefIds.InputDimValOnCreate, false);
            d.ClearSelection2(true);
            comp.Select4(false, null, false);
            int info = 0;
            int edit = a.EditPart2(true, false, ref info);
            string? name = null;
            try
            {
                if (a.GetEditTargetComponent() is not { } now || now.Name2 != comp.Name2)
                    throw new SwException(ErrorCodes.FeatureFailed, $"'{component}' is not edited in the assembly (EditPart2 {edit}, {info}).");
                d.ClearSelection2(true);
                comp.FeatureByName(top).Select2(false, 0);
                var sm = d.SketchManager;
                sm.InsertSketch(true);
                name = (sm.ActiveSketch as SolidWorks.Interop.sldworks.IFeature)?.Name;
                sm.AddToDB = true; // no snapping: zoomed out, the centre goes to the origin
                try { sm.CreateCircleByRadius(0.003, 0.004, 0, 0.002); }
                finally { sm.AddToDB = false; }
                // By name: the segment and the point as created select nothing in a sketch edited in the assembly.
                string id = $"@{name}@{comp.GetSelectByIDString()}";
                bool centre = false;
                for (int i = 1; i <= 3 && !centre; i++)
                    centre = d.Extension.SelectByID2($"Point{i}{id}", "SKETCHPOINT", 0, 0, 0, false, 0, null, 0) &&
                             (object?)d.Sel().GetSelectedObject6(1, -1) is SolidWorks.Interop.sldworks.ISketchPoint p && Math.Abs(p.X - 0.003) < 1e-9 && Math.Abs(p.Y - 0.004) < 1e-9;
                if (!centre || !point.Select4(true, null)) throw new SwException(ErrorCodes.FeatureFailed, "The circle's centre and the other's point were not selected.");
                d.SketchAddConstraints("sgCOINCIDENT");
                d.ClearSelection2(true);
                d.Extension.SelectByID2($"Arc1{id}", "SKETCHSEGMENT", 0, 0, 0, false, 0, null, 0);
                d.AddDimension2(0.02, 0, 0.02);
                sm.InsertSketch(true);
            }
            finally
            {
                if (d.SketchManager.ActiveSketch is not null) d.SketchManager.InsertSketch(true);
                a.EditAssembly();
                d.ClearSelection2(true);
            }
            d.EditRebuild3();
            return name ?? throw new SwException(ErrorCodes.FeatureFailed, "No sketch opened.");
        }, RunOptions.Write(asm));

    /// <summary>S185: UpdateExternalFileReferences (swExternalFileReferencesUpdate_e) of a document or, given one, a feature of it.</summary>
    public static Task<int> UpdateExternalReferencesAsync(SwSession s, string doc, int update, string? feature = null) =>
        s.RunAsync("test_update_external_references", ctx =>
        {
            const int all = (int)swExternalFileReferencesConfig_e.swExternalFileReferencesConfigNone;
            if (feature is null) ctx.Doc.Extension.UpdateExternalFileReferences(all, "", update);
            else Geometry.EntityResolver.FeatureByName(ctx.Doc, feature)!.UpdateExternalFileReferences(all, "", update);
            return update;
        }, RunOptions.Write(doc));

    /// <summary>
    /// A document toggle (swUserPreferenceToggle_e, e.g. 4 swDisplayAxes): read, and set first when <paramref name="set"/>
    /// is given. Returns the value read after.
    /// </summary>
    public static Task<bool> DocToggleAsync(SwSession s, string doc, int toggle, bool? set = null) =>
        s.RunAsync("test_doc_toggle", ctx =>
        {
            if (set is bool v) ctx.Doc.Extension.SetUserPreferenceToggle(toggle, 0, v);
            return ctx.Doc.Extension.GetUserPreferenceToggle(toggle, 0);
        }, RunOptions.Read(doc));

    /// <summary>
    /// The box (mm, assembly space) of the tessellation of a top-level component's faces, solid and surface bodies:
    /// an oracle for its row's box that does not use IBody2.GetExtremePoint (within the chord tolerance).
    /// </summary>
    public static Task<double[]> TessBoxAsync(SwSession s, string doc, string component) =>
        s.RunAsync("test_tess_box", ctx =>
        {
            var comps = (object?)((SolidWorks.Interop.sldworks.IAssemblyDoc)ctx.Doc).GetComponents(true) as object[] ?? [];
            var c = comps.OfType<SolidWorks.Interop.sldworks.IComponent2>().Single(k => k.Name2 == component);
            var xf = new Geometry.Xform(ComArgs.Doubles((object?)c.Transform2.ArrayData));
            double[] r = [double.MaxValue, double.MaxValue, double.MaxValue, double.MinValue, double.MinValue, double.MinValue];
            foreach (var b in c.Bodies(swBodyType_e.swSolidBody).Concat(c.Bodies(swBodyType_e.swSheetBody)))
                foreach (var f in b.Faces())
                {
                    var t = ComArgs.Doubles((object?)f.GetTessTriangles(true));
                    for (int i = 0; i + 2 < t.Length; i += 3)
                    {
                        var p = xf.ApplyPoint(new Geometry.Vec3(t[i], t[i + 1], t[i + 2]));
                        r[0] = Math.Min(r[0], p.X); r[1] = Math.Min(r[1], p.Y); r[2] = Math.Min(r[2], p.Z);
                        r[3] = Math.Max(r[3], p.X); r[4] = Math.Max(r[4], p.Y); r[5] = Math.Max(r[5], p.Z);
                    }
                }
            return r.Select(v => v * 1000).ToArray();
        }, RunOptions.Read(doc));

    /// <summary>ISldWorks.CommandInProgress as it stands between calls: read on the dispatcher, outside RunAsync, which sets it (S238).</summary>
    public static Task<bool> CommandInProgressAsync(SwSession s) =>
        s.Dispatcher.InvokeAsync("test_cip", _ => s.Attach(launch: false).CommandInProgress, TimeSpan.FromSeconds(30));

    /// <summary>
    /// ISldWorks.CommandInProgress as a call's own work sees it: at its start, inside a call nested in it, and after that one
    /// returned. With <paramref name="fail"/> the call then throws INVALID_ARGUMENT.
    /// </summary>
    public static Task<bool[]> CommandInProgressInCallAsync(SwSession s, bool fail = false) =>
        s.RunAsync("test_cip_call", ctx =>
        {
            bool start = ctx.App.CommandInProgress;
            bool nested = s.RunAsync("test_cip_nested", inner => inner.App.CommandInProgress).GetAwaiter().GetResult();
            if (fail) throw SwException.InvalidArgument("The test's own failure.", "None.");
            return new[] { start, nested, ctx.App.CommandInProgress };
        });

    /// <summary>The document titles and paths an empty read call reads over COM: what every call pays before its own work.</summary>
    public static async Task<long> EmptyCallReadsAsync(SwSession s, string doc)
    {
        long before = Documents.DocumentRegistry.DocReads;
        await s.RunAsync("test_empty", _ => 0, RunOptions.Read(doc));
        return Documents.DocumentRegistry.DocReads - before;
    }

    /// <summary>Registers every open document as this session's own, so that its registry file holds them all.</summary>
    public static Task<int> OwnAllAsync(SwSession s) =>
        s.RunAsync("test_own_all", ctx =>
        {
            var open = ctx.App.Documents();
            foreach (var d in open) ctx.Documents.SetClass(d, Documents.DocClass.Owned, "test");
            return open.Count;
        });

    /// <summary>The document titles and paths a session's first connection reads over COM, the saved registry's re-claim included.</summary>
    public static async Task<long> ConnectReadsAsync(SwSession s)
    {
        long before = Documents.DocumentRegistry.DocReads;
        await s.ConnectAsync(launch: false);
        return Documents.DocumentRegistry.DocReads - before;
    }

    /// <summary>Sets ISldWorks.CommandInProgress outside any call, as a server process that ended inside one leaves it.</summary>
    public static Task LeaveCommandInProgressAsync(SwSession s) =>
        s.Dispatcher.InvokeAsync("test_cip_left", _ => s.Attach(launch: false).CommandInProgress = true, TimeSpan.FromSeconds(30));

    /// <summary>Runs a SOLIDWORKS menu command (swCommands_e) as the user would, and returns the running command's page title.</summary>
    public static Task<string> RunCommandAsync(SwSession s, int command) =>
        s.Dispatcher.InvokeAsync("test_command", _ =>
        {
            var app = s.Attach(launch: false);
            app.RunCommand(command, "");
            Thread.Sleep(500); // the page opens after the command returns
            app.GetRunningCommandInfo(out int _, out string title, out bool _);
            return title ?? "";
        }, TimeSpan.FromSeconds(30));

    /// <summary>Walks every open document's features, which leaves as many COM objects to release after the call; returns how many.</summary>
    public static Task<int> WalkFeaturesAsync(SwSession s) =>
        s.RunAsync("test_walk", ctx =>
        {
            int n = 0;
            foreach (var d in ctx.App.Documents())
                for (var f = (object?)d.FirstFeature() as SolidWorks.Interop.sldworks.IFeature; f is not null;
                     f = (object?)f.GetNextFeature() as SolidWorks.Interop.sldworks.IFeature) n++;
            Thread.Sleep(100); // past the dispatcher's threshold for releasing them now
            return n;
        });

    /// <summary>Adds part files to an assembly in one raw call, 20 mm apart along x: many loaded documents, quickly.</summary>
    public static Task<int> AddComponentsRawAsync(SwSession s, string doc, IReadOnlyList<string> files) =>
        s.RunAsync("test_add_components", ctx =>
        {
            var xf = new double[16 * files.Count];
            for (int i = 0; i < files.Count; i++)
            {
                xf[16 * i] = xf[16 * i + 4] = xf[16 * i + 8] = xf[16 * i + 12] = 1;
                xf[16 * i + 9] = 0.02 * i;
            }
            var added = (object?)((SolidWorks.Interop.sldworks.IAssemblyDoc)ctx.Doc).AddComponents3(files.ToArray(), xf, files.Select(_ => "").ToArray());
            return (added as Array)?.Length ?? 0;
        }, RunOptions.Write(doc));

    /// <summary>
    /// Hides the solid body with the largest x of its box in a part (IBody2.HideBody), as Hide Body in the FeatureManager
    /// does, through the raw API: no tool hides a body (S194). Returns the bodies left visible.
    /// </summary>
    public static Task<int> HideLastBodyRawAsync(SwSession s, string doc) =>
        s.RunAsync("test_hide_body", ctx =>
        {
            var part = (SolidWorks.Interop.sldworks.IPartDoc)ctx.Doc;
            var body = part.Bodies(swBodyType_e.swSolidBody, false).OrderByDescending(b => b.Box()[3]).First();
            body.HideBody(true);
            ctx.Doc.GraphicsRedraw2();
            return part.Bodies(swBodyType_e.swSolidBody, true).Count;
        }, RunOptions.Write(doc));

    /// <summary>
    /// Sets IInterferenceDetectionMgr.IgnoreHiddenBodies of an assembly as the user's Interference Detection page leaves it,
    /// and returns the value the next manager reads (S194).
    /// </summary>
    public static Task<bool> SetIgnoreHiddenBodiesRawAsync(SwSession s, string doc, bool value) =>
        s.RunAsync("test_ignore_hidden", ctx =>
        {
            var mgr = ((SolidWorks.Interop.sldworks.IAssemblyDoc)ctx.Doc).InterferenceDetectionManager;
            mgr.IgnoreHiddenBodies = value;
            mgr.Done();
            var next = ((SolidWorks.Interop.sldworks.IAssemblyDoc)ctx.Doc).InterferenceDetectionManager;
            bool read = next.IgnoreHiddenBodies;
            next.Done();
            return read;
        }, RunOptions.Write(doc));

    /// <summary>The titles of all open documents.</summary>
    public static Task<List<string>> OpenTitlesAsync(SwSession s) =>
        s.RunAsync("test_titles", ctx => ctx.App.Documents().Select(ctx.Title).ToList());

    /// <summary>S344: every open document as "title, shown|hidden, dirty|clean", the active one marked, in title order.</summary>
    public static Task<List<string>> WindowsAsync(SwSession s) =>
        s.RunAsync("test_windows", ctx =>
        {
            string? active = ctx.ActiveDocOrNull is { } a ? ctx.Title(a) : null;
            return ctx.App.Documents().Select(d => $"{ctx.Title(d)}, {(d.Visible ? "shown" : "hidden")}, {(d.GetSaveFlag() ? "dirty" : "clean")}" +
                (ctx.Title(d) == active ? ", active" : "")).Order(StringComparer.OrdinalIgnoreCase).ToList();
        });

    /// <summary>Opens a part or an assembly through the raw API, bypassing the registry, as the user would from File &gt; Open.</summary>
    public static Task<string> OpenRawAsync(SwSession s, string path, bool readOnly = false) =>
        s.RunAsync("test_open_raw", ctx =>
        {
            int e = 0, w = 0;
            var type = path.EndsWith(".sldasm", StringComparison.OrdinalIgnoreCase) ? swDocumentTypes_e.swDocASSEMBLY : swDocumentTypes_e.swDocPART;
            var d = (object?)ctx.App.OpenDoc6(path, (int)type, (int)(swOpenDocOptions_e.swOpenDocOptions_Silent |
                            (readOnly ? swOpenDocOptions_e.swOpenDocOptions_ReadOnly : 0)), "", ref e, ref w)
                        as SolidWorks.Interop.sldworks.IModelDoc2
                    ?? throw new SwException(ErrorCodes.IoError, $"OpenDoc6 failed ({e}).");
            return ctx.Title(d);
        });

    /// <summary>Imports a STEP through the raw API with 3D Interconnect off, bypassing the registry, as the user would; its title.</summary>
    public static Task<string> ImportRawAsync(SwSession s, string step) =>
        s.RunAsync("test_import_raw", ctx =>
        {
            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ImportAutoRunDiagnostics, false).Toggle(SystemPrefIds.ImportNeutralRunDiagnostics, false)
                 .Toggle(SystemPrefIds.Enable3DInterconnect, false);
            int e = 0;
            var d = (object?)ctx.App.LoadFile4(step, "r", (object?)ctx.App.ImportDataFor(step), ref e) as SolidWorks.Interop.sldworks.IModelDoc2
                    ?? throw new SwException(ErrorCodes.IoError, $"LoadFile4 failed ({e}).");
            return ctx.Title(d);
        });

    /// <summary>S187: each component's document as the registry classes it, read by the document itself, not its path: "name Owned".</summary>
    public static Task<List<string>> ComponentAccessAsync(SwSession s, string doc) =>
        s.RunAsync("test_component_access", ctx => ((SolidWorks.Interop.sldworks.IAssemblyDoc)ctx.Doc).Components(false)
            .Select(c => $"{c.Name2} {((object?)c.GetModelDoc2() is SolidWorks.Interop.sldworks.IModelDoc2 m ? ctx.Documents.ClassOf(m) : null)}").ToList(), RunOptions.Read(doc));

    /// <summary>A document's update stamp now, and the one the server's registry holds as seen (S81 probe).</summary>
    public static Task<(int Now, int? Seen)> UpdateStampAsync(SwSession s, string doc) =>
        s.RunAsync("test_update_stamp", ctx => (ctx.Doc.GetUpdateStamp(), ctx.Documents.Find(ctx.Doc)?.StampSeen), RunOptions.Read(doc));

    /// <summary>S209 probe: IModelDocExtension.NeedsRebuild2 of a document and of each top-level component's own document, by title.</summary>
    public static Task<Dictionary<string, int>> NeedsRebuildAsync(SwSession s, string doc) =>
        s.RunAsync("test_needs_rebuild", ctx =>
        {
            var r = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { [ctx.Title(ctx.Doc)] = ctx.Doc.Extension.NeedsRebuild2 };
            if (ctx.Doc is SolidWorks.Interop.sldworks.IAssemblyDoc asm)
                foreach (var c in ((object?)asm.GetComponents(true) as object[] ?? []).OfType<SolidWorks.Interop.sldworks.IComponent2>())
                    if ((object?)c.GetModelDoc2() is SolidWorks.Interop.sldworks.IModelDoc2 m) r[ctx.Title(m)] = m.Extension.NeedsRebuild2;
            return r;
        }, RunOptions.Read(doc));

    /// <summary>S219 probe: each mate's entities as SOLIDWORKS gives them (reference component, reference's type), one line each.</summary>
    public static Task<List<string>> MateEntitiesRawAsync(SwSession s, string doc) =>
        s.RunAsync("test_mate_entities", ctx =>
        {
            var lines = new List<string>();
            foreach (var f in Geometry.Tree.WalkAll(ctx.Doc))
            {
                if ((object?)f.GetSpecificFeature2() is not SolidWorks.Interop.sldworks.IMate2 m) continue;
                for (int i = 0; i < m.GetMateEntityCount(); i++)
                {
                    var e = m.MateEntity(i);
                    object? rc = null, r = null;
                    try { rc = e.ReferenceComponent; } catch (System.Runtime.InteropServices.COMException) { rc = "throws"; }
                    try { r = e.Reference; } catch (System.Runtime.InteropServices.COMException) { r = "throws"; }
                    string comp = rc switch
                    {
                        null => "null",
                        SolidWorks.Interop.sldworks.IComponent2 c => $"'{c.Name2}' root={c.IsRoot()} supp={c.GetSuppression2()}",
                        _ => rc.ToString()!,
                    };
                    string kind = r switch
                    {
                        null => "null",
                        SolidWorks.Interop.sldworks.IFeature x => $"feature '{x.Name}'",
                        SolidWorks.Interop.sldworks.IFace2 => "face",
                        SolidWorks.Interop.sldworks.IEdge => "edge",
                        SolidWorks.Interop.sldworks.IVertex => "vertex",
                        SolidWorks.Interop.sldworks.ISketchPoint => "sketch point",
                        _ => r.GetType().Name,
                    };
                    lines.Add($"{f.Name}[{i}]: comp {comp}, ref {kind}, type {e.ReferenceType}, type2 {e.ReferenceType2}, err {f.GetErrorCode2(out bool w)} w={w}");
                }
            }
            return lines;
        }, RunOptions.Read(doc));

    /// <summary>
    /// SOLIDWORKS' own <c>IComponent2.Solving</c> of each top-level component, by component name
    /// (swComponentSolvingOption_e: 0 rigid, 1 flexible).
    /// </summary>
    public static Task<Dictionary<string, int>> ComponentSolvingAsync(SwSession s, string doc) =>
        s.RunAsync("test_solving", ctx =>
        {
            var solving = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var comps = (object?)((SolidWorks.Interop.sldworks.IAssemblyDoc)ctx.Doc).GetComponents(true) as object[] ?? [];
            foreach (var c in comps.OfType<SolidWorks.Interop.sldworks.IComponent2>())
                solving[c.Name2] = c.Solving;
            return solving;
        }, RunOptions.Read(doc));

    /// <summary>
    /// The FeatureManager tree's text of each top-level component (e.g. "(-) part&lt;1&gt; (Default)"), by component name:
    /// SOLIDWORKS' own constrained mark, "(-)" under-defined, "(f)" fixed, none fully defined.
    /// </summary>
    public static Task<Dictionary<string, string>> ComponentTreeTextAsync(SwSession s, string doc) =>
        s.RunAsync("test_tree_text", ctx =>
        {
            var texts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var root = (object?)ctx.Doc.FeatureManager.GetFeatureTreeRootItem2((int)swFeatMgrPane_e.swFeatMgrPaneBottom)
                as SolidWorks.Interop.sldworks.ITreeControlItem;
            for (var it = root?.GetFirstChild(); it is not null; it = it.GetNext())
                if (it.ObjectType == (int)swTreeControlItemType_e.swFeatureManagerItem_Component &&
                    (object?)it.Object is SolidWorks.Interop.sldworks.IComponent2 c)
                    texts[c.Name2] = it.Text;
            return texts;
        }, RunOptions.Read(doc));

    /// <summary>
    /// Activates <paramref name="cfg"/> and sets the global variable <paramref name="name"/> (mm) in that configuration only
    /// (IEquationMgr.SetEquationAndConfigurationOption, swThisConfiguration), then rebuilds; no tool sets a global per
    /// configuration yet (S252). Returns what the call returns: the row's index when done, -1 when refused.
    /// </summary>
    public static Task<int> SetGlobalInConfigAsync(SwSession s, string doc, string cfg, string name, double mm) =>
        s.RunAsync("test_global_in_config", ctx =>
        {
            var d = ctx.Doc;
            d.ShowConfiguration2(cfg);
            var eq = d.GetEquationMgr();
            int idx = Enumerable.Range(0, eq.GetCount())
                .Last(i => eq.Equation[i].Replace(" ", "").StartsWith($"\"{name}\"=", StringComparison.OrdinalIgnoreCase));
            int r = eq.SetEquationAndConfigurationOption(idx, $"\"{name}\" = {mm.ToString(System.Globalization.CultureInfo.InvariantCulture)}mm",
                (int)swInConfigurationOpts_e.swThisConfiguration, null);
            d.EditRebuild3();
            return r;
        }, RunOptions.Write(doc));

    /// <summary>
    /// S303: an extrude no tool makes, from a named sketch, <paramref name="kind"/>: "thin" (a 2 mm wall, 5 mm high, along an
    /// open line), "open_cut" (through all both ways, on one side of an open line) or "region" (5 mm, from the sketch's
    /// first region picked as the feature's selected contour).
    /// </summary>
    public static Task<string> RawExtrudeAsync(SwSession s, string doc, string sketch, string kind) =>
        s.RunAsync("test_raw_extrude", ctx =>
        {
            var d = ctx.Doc;
            d.ClearSelection2(true);
            var f = Geometry.EntityResolver.FeatureByName(d, sketch) ?? throw new SwException(ErrorCodes.EntityNotFound, $"No sketch '{sketch}'.");
            bool sel = kind == "region"
                ? ComArgs.Objects<SolidWorks.Interop.sldworks.ISketchRegion>((object?)((SolidWorks.Interop.sldworks.ISketch)f.Specific()!).GetSketchRegions())[0].Select(false, 0)
                : f.Select2(false, 0);
            var fm = d.FeatureManager;
            object? made = !sel ? null : kind switch
            {
                "thin" => (object?)fm.FeatureExtrusionThin2(true, false, false, 0, 0, 0.005, 0, false, false, false, false, 0, 0, false, false, false,
                    false, true, 0.002, 0, 0, 0, 0, false, 0.001, true, true, 0, 0, false),
                "open_cut" => (object?)fm.FeatureCut4(false, false, false, 1, 1, 0, 0, false, false, false, false, 0, 0, false, false, false, false,
                    false, true, true, true, true, false, 0, 0, false, false),
                _ => (object?)fm.FeatureExtrusion3(true, false, false, 0, 0, 0.005, 0, false, false, false, false, 0, 0, false, false, false, false,
                    true, true, true, 0, 0, false),
            };
            d.ClearSelection2(true);
            return (made as SolidWorks.Interop.sldworks.IFeature)?.Name ?? throw new SwException(ErrorCodes.FeatureFailed, $"No {kind} extrude (selected: {sel}).");
        }, RunOptions.Write(doc));

    /// <summary>S303: draws a line (sketch mm) in a finished sketch and closes it without a rebuild (InsertSketch(false)).</summary>
    public static Task DrawUnrebuiltAsync(SwSession s, string doc, string sketch, double[] from, double[] to) =>
        s.RunAsync("test_draw_unrebuilt", ctx =>
        {
            var d = ctx.Doc;
            d.ClearSelection2(true);
            Geometry.EntityResolver.FeatureByName(d, sketch)!.Select2(false, 0);
            d.EditSketch();
            var line = (object?)d.SketchManager.CreateLine(from[0] / 1000, from[1] / 1000, 0, to[0] / 1000, to[1] / 1000, 0);
            d.ClearSelection2(true);
            d.SketchManager.InsertSketch(false);
            return line is null ? throw new SwException(ErrorCodes.FeatureFailed, "No line drawn.") : true;
        }, RunOptions.Write(doc));

    /// <summary>S330: what is selected in the document (swSelectType_e names), a body (in an assembly, a component) selected first, as the user would, when one is named; "" clears it.</summary>
    public static Task<string> SelectionAsync(SwSession s, string doc, string? body = null) =>
        s.RunAsync("test_selection", ctx =>
        {
            var d = ctx.Doc;
            if (body is not null)
            {
                d.ClearSelection2(true);
                if (body.Length == 0) return "";
                bool selected = d is SolidWorks.Interop.sldworks.IAssemblyDoc asm
                    ? ComArgs.Objects<SolidWorks.Interop.sldworks.IComponent2>((object?)asm.GetComponents(true)).Single(x => x.Name2 == body).Select4(false, null, false)
                    : ctx.Part().Bodies(swBodyType_e.swSolidBody, visibleOnly: false).Single(x => x.Name == body).Select2(false, null);
                if (!selected) throw new SwException(ErrorCodes.EntityNotFound, $"Could not select '{body}'.");
            }
            var sel = d.Sel();
            return string.Join(",", Enumerable.Range(1, sel.GetSelectedObjectCount2(-1)).Select(i => ((swSelectType_e)sel.GetSelectedObjectType3(i, -1)).ToString()));
        }, RunOptions.Read(doc));

    /// <summary>S330: the material names of the part and of each solid body, '' for none ("part|body|body"), a raw set of the part's first when one is named.</summary>
    public static Task<string> MaterialNamesAsync(SwSession s, string doc, string? set = null) =>
        s.RunAsync("test_material_names", ctx =>
        {
            var part = ctx.Part();
            if (set is not null) Services.PropertiesService.SetMaterialName(part, "", "SOLIDWORKS Materials", set);
            return string.Join("|", part.Bodies(swBodyType_e.swSolidBody, visibleOnly: false)
                .Select(b => b.GetMaterialPropertyName("", out _) ?? "").Prepend(part.GetMaterialPropertyName2("", out _) ?? ""));
        }, RunOptions.Write(doc));

    /// <summary>
    /// S335: a color set as the user does in the window, where no tool does: on the last feature ("feature"), on the first body
    /// in the display state shown only ("body in this state"), on a component of an assembly (its name).
    /// </summary>
    public static Task ColorRawAsync(SwSession s, string doc, string on, int[] rgb) =>
        s.RunAsync("test_color", ctx =>
        {
            var d = ctx.Doc;
            double[] values = [rgb[0] / 255.0, rgb[1] / 255.0, rgb[2] / 255.0, 1, 1, 0.5, 0.4, 0, 0];
            const int all = (int)swInConfigurationOpts_e.swAllConfiguration;
            if (d is SolidWorks.Interop.sldworks.IAssemblyDoc asm) asm.Components(false).Single(c => c.Name2 == on).SetMaterialPropertyValues2(values, all, null);
            else if (on == "feature") d.LastFeat()!.SetMaterialPropertyValues2(values, all, null);
            else
            {
                string file = Path.Combine(Path.GetDirectoryName(ctx.App.GetExecutablePath() + "\\x")!, "data", "graphics", "materials", "color.p2m");
                var m = d.Extension.CreateRenderMaterial(file);
                m.PrimaryColor = m.SecondaryColor = rgb[0] | rgb[1] << 8 | rgb[2] << 16;
                m.AddEntity(ctx.Part().AllBodies(false)[0]);
                if (!d.Extension.AddDisplayStateSpecificRenderMaterial(m, (int)swDisplayStateOpts_e.swThisDisplayState, null, out _, out _))
                    throw new SwException(ErrorCodes.FeatureFailed, "The color was not applied.");
            }
            return true;
        }, RunOptions.Write(doc));

    /// <summary>S340: whether SOLIDWORKS reads the document changed (GetSaveFlag).</summary>
    public static Task<bool> SaveFlagAsync(SwSession s, string doc) => s.RunAsync("test_save_flag", ctx => ctx.Doc.GetSaveFlag(), RunOptions.Read(doc));

    /// <summary>S335: takes the part's own appearance away, its material's with it, as a macro did (RemoveMaterialProperty).</summary>
    public static Task<bool> RemovePartAppearanceRawAsync(SwSession s, string doc) =>
        s.RunAsync("test_remove_appearance", ctx =>
            ctx.Doc.Extension.RemoveMaterialProperty((int)swInConfigurationOpts_e.swAllConfiguration, null), RunOptions.Write(doc));

    /// <summary>
    /// S336: a STEP export as the user or a macro makes it, past model_export: where the system's decimal separator is a comma
    /// it leaves SOLIDWORKS reading numbers only up to the decimal point. The test puts that back (<see cref="NumbersCutAsync"/>).
    /// </summary>
    public static Task<bool> StepExportRawAsync(SwSession s, string doc, string file) =>
        s.RunAsync("test_step_export", ctx =>
        {
            int errors = 0, warnings = 0;
            return ctx.Doc.Extension.SaveAs3(file, (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
                (int)(swSaveAsOptions_e.swSaveAsOptions_Silent | swSaveAsOptions_e.swSaveAsOptions_Copy), null, null, ref errors, ref warnings);
        }, RunOptions.Read(doc));

    /// <summary>S336: whether SOLIDWORKS reads numbers cut at the decimal point (null: not readable), put back first when asked.</summary>
    public static Task<bool?> NumbersCutAsync(SwSession s, string doc, bool putBack = false) =>
        s.RunAsync("test_numbers_cut", ctx =>
        {
            if (putBack) Services.NumberReading.PutBack(ctx, ctx.Doc);
            return Services.NumberReading.IsCut(ctx, ctx.Doc);
        }, RunOptions.Read(doc));

    /// <summary>S343: titles an unsaved document past the server, as a macro does.</summary>
    public static Task<bool> SetTitleAsync(SwSession s, string doc, string title) =>
        s.RunAsync("test_set_title", ctx => ctx.Doc.SetTitle2(title), RunOptions.Write(doc));

    /// <summary>S337: with true, no add-in is loaded to put the number reading back, as where SOLIDWORKS has none of them.</summary>
    public static void NoNumberCure(bool off) => Services.NumberReading.NoAddins = off;

    /// <summary>S336: loads or unloads the Toolbox Library add-in as the user does under Tools > Add-Ins; SOLIDWORKS' own answer.</summary>
    public static Task<int> ToolboxAddinAsync(SwSession s, bool load) =>
        s.RunAsync("test_toolbox", ctx =>
        {
            string file = Path.Combine(Path.GetDirectoryName(ctx.App.GetExecutablePath() + "\\x")!, "Toolbox", "SwBrowser.dll");
            return load ? ctx.App.LoadAddIn(file) : ctx.App.UnloadAddIn(file);
        }, new RunOptions { Access = DocAccess.None });

    /// <summary>S335: gives one body a material of its own, as the user does with the body selected.</summary>
    public static Task<string> BodyMaterialRawAsync(SwSession s, string doc, string body, string material) =>
        s.RunAsync("test_body_material", ctx =>
        {
            var part = ctx.Part();
            var b = part.AllBodies(false).Single(x => x.Name == body);
            ctx.Doc.ClearSelection2(true);
            b.Select2(false, null);
            part.SetMaterialPropertyName2("", "SOLIDWORKS Materials", material);
            ctx.Doc.ClearSelection2(true);
            return b.GetMaterialPropertyName("", out _) ?? "";
        }, RunOptions.Write(doc));
}
