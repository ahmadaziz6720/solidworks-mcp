using System.Text;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Verify;
using SolidWorksMcp.Core.Win32;

namespace SolidWorksMcp.Core.Services;

public sealed class VbaResult : ToolResult
{
    /// <summary>False when the macro never started: a syntax/compile error (SOLIDWORKS reports nothing for those).</summary>
    public bool Compiled { get; init; }
    public bool Completed { get; init; }
    public IReadOnlyList<string>? Output { get; init; }
    public string? Error { get; init; }
    public IReadOnlyList<string>? FeaturesAdded { get; init; }
    public bool? DocDirty { get; init; }
    /// <summary>S230: true when the document the run was bound to is no longer open; the warnings say what else closed.</summary>
    public bool? DocClosed { get; init; }
}

/// <summary>
/// vba_run: SolidWorks BASIC (.swb) with error trapping and output capture. Off unless SWMCP_VBA=on. The prelude gives
/// <c>swApp</c>, <c>swDoc</c> (the target document), <c>Echo(text)</c>, <c>MM(mm)</c> → m and <c>DEG(deg)</c> → rad.
/// </summary>
public sealed class AutomationService(SwSession session)
{
    public Task<VbaResult> VbaRunAsync(string? doc, string code, int timeoutS, CancellationToken ct = default)
    {
        if (!session.Options.EnableVba)
            throw new SwException(ErrorCodes.Disabled, "vba_run is turned off (it runs arbitrary code with the user's rights).",
                "Prefer the dedicated tools. The user can enable it by setting SWMCP_VBA=on for this server.");
        if (string.IsNullOrWhiteSpace(code)) throw SwException.InvalidArgument("'code' is empty.");
        var timeout = TimeSpan.FromSeconds(Math.Clamp(timeoutS, 5, 600));
        return session.RunAsync("vba_run", ctx =>
        {
            string dir = Path.Combine(session.Options.DataDir, "tmp");
            Directory.CreateDirectory(dir);
            string id = Guid.NewGuid().ToString("N")[..12];
            string module = "swmcp_" + id;
            string macro = Path.Combine(dir, module + ".swb");
            string outFile = Path.Combine(dir, module + ".out");
            IModelDoc2? target = ctx.DocOrNull;
            string? targetTitle = target is null ? null : ctx.Title(target);
            Snapshot? before = target is not null && target.GetType() == 1 ? Snapshot.Take(target) : null;
            var barBefore = target is null ? [] : BelowBar(target);
            int componentsBefore = Components(target);
            var names = VbaCode.UnsetNames(code); // S214 (d): the run says which of them the macro reads as empty
            // S230: every open document on record, so that one the run closes can be named after it.
            foreach (var d in ctx.App.Documents()) ctx.Documents.Track(d);
            try
            {
                string docName = target is null ? "" : (DocumentRegistry.SafePath(target) is { Length: > 0 } p ? p : ctx.Title(target));
                File.WriteAllText(macro, VbaText.Wrap(code, outFile, docName, names), Encoding.ASCII);
                int err = 0;
                bool ok = ctx.App.RunMacro2(macro, module, "main", 0, out err);
                var lines = ReadShared(outFile);
                // The file is made by the run's first line; a run suspended in the engine holds it with nothing written yet (S214).
                bool compiled = File.Exists(outFile);
                var output = lines.Skip(1).Where(l => l.StartsWith("O|")).Select(l => VbaText.Unescape(l[2..])).ToList();
                string? trapped = lines.LastOrDefault(l => l.StartsWith("ERR "));
                bool completed = lines.Contains("OK");
                var dlg = ctx.Op.FirstErrorDialog;
                bool refused = !completed && trapped is null && dlg is null && !EngineAlive(ctx, dir);
                NoteEngine(refused);
                string? error = trapped?[4..]
                                ?? (dlg is not null ? $"Runtime error (dialog answered with End): {dlg.Dialog.Text}" : null)
                                ?? (!compiled ? $"The macro did not run: probably a syntax error (RunMacro2 returned {ok}, error {err})." : null)
                                ?? (!completed ? "The macro stopped before the end (End statement or an unhandled error)." : null);
                var (live, notes) = DocsAfterRun(ctx, target);
                bool closed = target is not null && live is null;
                target = live;
                List<string>? added = null;
                bool? features = null;
                if (before is not null && target is not null)
                {
                    try
                    {
                        var after = Snapshot.Take(target);
                        added = after.Features.Where(kv => !before.Features.ContainsKey(kv.Key)).Select(kv => kv.Value.Name).ToList();
                        features = true;
                    }
                    catch (Exception e) when (!ComArgs.IsDisconnect(e)) { features = false; }
                }
                if (target is not null) notes.AddRange(StateAfterRun(ctx, target, features, barBefore, code));
                string did = RunReadback.Did(added ?? [], target is null ? 0 : Components(target) - componentsBefore);
                if (refused)
                {
                    var no = MacroEngine.Refused(compiled, session.ProcessId is int pid && MacroEngine.InBreakMode(pid), did);
                    throw new SwException(no.Code, no.Message + string.Concat(notes.Select(n => " " + n)), no.Hint);
                }
                var emptyNames = lines.Where(l => l.StartsWith("N|")).Select(l => l[2..]).ToList();
                if (emptyNames.Count > 0) notes.AddRange(VbaCode.EmptyNotes(emptyNames, Constants(ctx)));
                if (error is not null && VbaCode.EnumTypes(code).Count > 0) notes.AddRange(VbaCode.TypeNotes(code, Constants(ctx)));
                var result = new VbaResult
                {
                    Doc = target is null ? targetTitle : ctx.Title(target),
                    Compiled = compiled,
                    Completed = completed && error is null,
                    Output = output.Count == 0 ? null : output,
                    Error = error,
                    FeaturesAdded = added is { Count: > 0 } ? added : null,
                    DocDirty = target?.GetSaveFlag(),
                    DocClosed = closed ? true : null,
                };
                if (error is not null)
                    throw new SwException(ErrorCodes.VbaError, error + (output.Count > 0 ? $" Output so far: {string.Join(" | ", output.Take(20))}" : "") +
                                                               (did.Length > 0 ? $" What the run did before it stopped stays: {did}." : "") +
                                                               string.Concat(notes.Select(n => " " + n)),
                        compiled ? "Fix the code; remember the API inside VBA uses meters and radians (MM(), DEG())." :
                                   "Check the syntax: SolidWorks BASIC needs Dim x As <type>, no reserved names (Log, Imp, Eqv, Mod).");
                foreach (string n in notes) ctx.Warn(n);
                return result;
            }
            finally
            {
                try { File.Delete(macro); } catch { /* temp */ }
                try { File.Delete(outFile); } catch { /* temp */ }
            }
        }, RunOptions.Read(doc) with { Timeout = timeout, DialogRules = [DialogRules.VbaRuntimeError], OptionalDoc = true, MayEdit = true }, ct);
    }

    /// <summary>S214 (b): the engine's answer to the last run, kept for sw_status of every server of this SOLIDWORKS.</summary>
    private void NoteEngine(bool refused)
    {
        if (session.ProcessId is int pid && SessionNotes.StartTime(pid) is { } started)
            MacroEngine.Record(session.Options.DataDir, pid, started, refused ? DateTime.Now : null);
    }

    private static SwConstants? _constants;

    /// <summary>The API's constants, read once from the folder SOLIDWORKS is installed in (S214 d).</summary>
    private static SwConstants Constants(SwContext ctx)
    {
        if (_constants is not null) return _constants;
        string exe = ctx.App.GetExecutablePath() ?? "";
        return _constants = SwConstants.FromInstall(exe.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? Path.GetDirectoryName(exe) : exe);
    }

    private static bool IsModel(IModelDoc2 d) => d.GetType() is (int)swDocumentTypes_e.swDocPART or (int)swDocumentTypes_e.swDocASSEMBLY;

    private static int Components(IModelDoc2? d)
    {
        try { return d is IAssemblyDoc a ? a.GetComponentCount(true) : 0; }
        catch (Exception e) when (!ComArgs.IsDisconnect(e)) { return 0; }
    }

    private static List<string> BelowBar(IModelDoc2 d)
    {
        try { return IsModel(d) ? FeatureManagementService.BelowBar(d) : []; }
        catch (Exception e) when (!ComArgs.IsDisconnect(e)) { return []; }
    }

    /// <summary>
    /// S214 (c), (e): the document read back after the run: one that gives no units, equation manager or features is broken
    /// (<paramref name="features"/>: whether they were read), else a rollback bar not at the end is named.
    /// </summary>
    private static List<string> StateAfterRun(SwContext ctx, IModelDoc2 d, bool? features, List<string> barBefore, string code)
    {
        bool model = IsModel(d);
        int? units = null;
        bool? equations = null;
        try { units = d.Extension.GetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitSystem, 0); }
        catch (Exception e) when (!ComArgs.IsDisconnect(e)) { /* told as no units */ }
        if (model)
        {
            try { equations = d.GetEquationMgr() is not null; }
            catch (Exception e) when (!ComArgs.IsDisconnect(e)) { equations = false; }
        }
        if (RunReadback.Fault(units, equations, features) is { } fault)
        {
            var unsaved = ctx.App.Documents().Where(o => !DocLocator.SameDoc(o, d) && Unsaved(o)).Select(o => $"'{ctx.Title(o)}'").ToList();
            bool heldManager = VbaCode.Uses(code, "GetEquationMgr") &&
                               (VbaCode.Uses(code, "AddConfiguration3") || VbaCode.Uses(code, "AddConfiguration2") || VbaCode.Uses(code, "AddConfiguration"));
            return [RunReadback.Broken($"'{ctx.Title(d)}'", Unsaved(d), fault, unsaved, heldManager)];
        }
        bool access = VbaCode.Uses(code, "AccessSelections");
        return RunReadback.Bar(BelowBar(d), barBefore, access, d.GetType() == (int)swDocumentTypes_e.swDocPART) is { } bar ? [bar] : [];
    }

    private static bool Unsaved(IModelDoc2 d)
    {
        try { return d.GetSaveFlag(); }
        catch (Exception e) when (!ComArgs.IsDisconnect(e)) { return true; }
    }

    /// <summary>
    /// S230: what the run did to the open documents: the one it was bound to as it is now (another object when the run closed
    /// and opened it again, null when it is closed), and the sentences that say what closed or was opened again.
    /// </summary>
    private static (IModelDoc2? Bound, List<string> Notes) DocsAfterRun(SwContext ctx, IModelDoc2? bound)
    {
        var notes = new List<string>();
        var was = bound is null ? null : ctx.Documents.Find(bound);
        bool hadTarget = ctx.Documents.Target is not null;
        var (closed, reopened) = ctx.Documents.AfterOwnRun(ctx.App.Documents());
        string Name(DocumentRegistry.Entry e) =>
            $"{(e.Class == DocClass.Foreign && !e.LoadedByServer ? "the user's " : "")}'{e.Title}' ({e.Handle})";
        foreach (var e in closed) ctx.Entities.Forget(e.Doc);
        if (OwnerWording.ClosedInRun(was is not null && closed.Contains(was) ? $"'{was.Title}' ({was.Handle})" : null,
                closed.Where(e => !ReferenceEquals(e, was)).Select(Name).ToList()) is { } line) notes.Add(line);
        if (hadTarget && ctx.Documents.Target is null) notes.Add(OwnerWording.NoTargetNow);
        notes.AddRange(reopened.Select(e => OwnerWording.ReopenedInRun(Name(e), e.Access)));
        if (was is null) return (bound, notes);
        if (closed.Contains(was)) return (null, notes);
        return (reopened.FirstOrDefault(e => e.Handle == was.Handle)?.Doc ?? bound, notes);
    }

    /// <summary>
    /// Runs a trivial macro to tell "the user's code doesn't compile" (silent in SOLIDWORKS) from "the engine accepts no
    /// macros at all" (a previous macro left suspended in the VBA engine).
    /// </summary>
    private static bool EngineAlive(SwContext ctx, string dir)
    {
        string module = "swmcp_canary_" + Guid.NewGuid().ToString("N")[..8];
        string macro = Path.Combine(dir, module + ".swb"), outFile = Path.Combine(dir, module + ".out");
        try
        {
            File.WriteAllText(macro,
                "Sub main()\r\n    Dim fn As Integer\r\n    fn = FreeFile\r\n    Open " + "\"" + outFile.Replace("\"", "\"\"") + "\"" +
                " For Output As #fn\r\n    Print #fn, \"alive\"\r\n    Close #fn\r\nEnd Sub\r\n", Encoding.ASCII);
            ctx.App.RunMacro2(macro, module, "main", 0, out int _);
            return ReadShared(outFile).Contains("alive");
        }
        catch { return false; }
        finally
        {
            try { File.Delete(macro); } catch { /* temp */ }
            try { File.Delete(outFile); } catch { /* temp */ }
        }
    }

    /// <summary>
    /// Reads the macro's output file even while SOLIDWORKS still holds it open (a macro stopped by the error dialog's
    /// End button never reaches its Close statement).
    /// </summary>
    private static string[] ReadShared(string path)
    {
        if (!File.Exists(path)) return [];
        for (int attempt = 0; ; attempt++)
        {
            try
            {
                using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var r = new StreamReader(fs, Encoding.Latin1);
                return r.ReadToEnd().Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Length > 0).ToArray();
            }
            catch (IOException) when (attempt < 10)
            {
                Thread.Sleep(100);
            }
        }
    }
}
