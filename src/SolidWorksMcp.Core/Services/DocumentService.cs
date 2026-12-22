using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Win32;

namespace SolidWorksMcp.Core.Services;

public sealed class DocInfo
{
    /// <summary>Server handle for this document ("D2"); usable wherever a tool takes 'doc'.</summary>
    public required string Handle { get; init; }
    public required string Title { get; init; }
    public string? Path { get; init; }
    public required string Type { get; init; }
    public bool Dirty { get; init; }
    /// <summary>
    /// S251: dirty with no change on record: what set the save flag, a call of this server's that changes nothing it saves
    /// (asm_interference, whose check SOLIDWORKS ends by marking the assembly changed) or doc_open's opening. Null otherwise.
    /// </summary>
    public string? DirtyOnlyFrom { get; init; }
    /// <summary>owned | adopted | foreign (the user's) | readOnly (doc_open readOnly); foreign and readOnly are not changed by the server.</summary>
    public required string Access { get; init; }
    public bool Active { get; init; }
    public bool Target { get; init; }
    public string? Units { get; init; }
    public string? Configuration { get; init; }
    /// <summary>A reference loaded with another document by doc_open: that document's handle. Closing it may close this one.</summary>
    public string? LoadedBy { get; init; }
}

public sealed class DocResult : ToolResult
{
    public required DocInfo Document { get; init; }
    public string? Message { get; init; }
    public string? NowActive { get; init; }
    public bool? DiscardedChanges { get; init; }
    public string? SavedTo { get; init; }
    public long? FileSizeBytes { get; init; }
    public string? BackupPath { get; init; }
}

/// <summary>doc_save {all} or {references} (S187): counts, and the first names of each list.</summary>
public sealed class SaveManyResult : ToolResult
{
    public required int Saved { get; init; }
    public IReadOnlyList<string>? SavedDocuments { get; init; }
    /// <summary>Unsaved documents left as they are, by reason.</summary>
    public IReadOnlyList<SkippedDocs>? Skipped { get; init; }
    /// <summary>Documents whose save failed or was refused, with the reason; the others were saved all the same.</summary>
    public int? Failed { get; init; }
    public IReadOnlyList<string>? FailedDocuments { get; init; }
    /// <summary>Read back at the end: saved here and unsaved again, or made unsaved by these saves.</summary>
    public int? StillDirty { get; init; }
    public IReadOnlyList<string>? StillDirtyDocuments { get; init; }
    public string? Message { get; init; }
}

public sealed class DocListResult : ToolResult
{
    public required IReadOnlyList<DocInfo> Documents { get; init; }
    /// <summary>With a filter: every open document, the ones listed and the rest (S149 b).</summary>
    public int? Total { get; init; }
    public string? Active { get; init; }
    public string? Target { get; init; }
}

/// <summary>Creating, listing, activating, saving and closing documents (with the ownership rules of design §3.6).</summary>
public sealed class DocumentService(SwSession session)
{
    // ------------------------------------------------------------------ new

    /// <summary>
    /// doc_new. <paramref name="units"/> null = MMGS, except for a drawing whose default template (no
    /// <paramref name="template"/>) is not one SOLIDWORKS ships: that template is kept as it is, its sheet and its units (S108).
    /// </summary>
    public Task<DocResult> NewAsync(string type, string? units = null, string? template = null, string? name = null,
        CancellationToken ct = default) =>
        session.RunAsync("doc_new", ctx =>
        {
            var docType = ParseType(type);
            bool drawing = docType == swDocumentTypes_e.swDocDRAWING;
            int unitSystem = ParseUnits(units);
            string tpl = template is null
                ? ctx.App.GetUserPreferenceStringValue(docType switch
                {
                    swDocumentTypes_e.swDocPART => (int)swUserPreferenceStringValue_e.swDefaultTemplatePart,
                    swDocumentTypes_e.swDocASSEMBLY => (int)swUserPreferenceStringValue_e.swDefaultTemplateAssembly,
                    _ => (int)swUserPreferenceStringValue_e.swDefaultTemplateDrawing,
                })
                : ctx.Paths.ForRead(template, "template");
            if (string.IsNullOrWhiteSpace(tpl) || !File.Exists(tpl))
                throw new SwException(ErrorCodes.IoError, $"Template not found: '{tpl}'.",
                    "Pass 'template' with the full path of a .prtdot/.asmdot/.drwdot file (Tools > Options > Default Templates).");
            // S108: the user's own default drawing template is kept as it is (its sheet, and its units unless named).
            bool userDefault = drawing && template is null &&
                !DrawingLayout.ShippedTemplate(tpl, InstallDir(ctx), Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData));
            if (userDefault && units is null) unitSystem = 0;

            // Drawings: A3 paper, and the sheet-format dialog kept off while the drawing is made (DrawingService).
            using var drawingPrefs = drawing ? DrawingService.NewDrawingPrefs(ctx) : null;
            object? made = drawing
                ? (object?)ctx.App.NewDocument(tpl, DrawingService.NewPaper, DrawingService.NewWidthM, DrawingService.NewHeightM)
                : (object?)ctx.App.NewDocument(tpl, 0, 0, 0);
            var doc = made as IModelDoc2
                      ?? throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS could not create a {type} from '{tpl}'.");
            if (doc.GetType() != (int)docType)
            {
                // The wrong kind of template: the new, empty document goes again before it is registered.
                string made2 = doc.GetTitle() ?? "", madeType = SwContext.TypeName(doc.GetType());
                try { ctx.App.CloseDoc(made2); }
                catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { ctx.Warn($"'{made2}' could not be closed again ({ex.Message})."); }
                throw new SwException(ErrorCodes.InvalidArgument, $"The template '{tpl}' makes a {madeType}, not a {type}.",
                    "Pass a .prtdot for parts, .asmdot for assemblies, .drwdot for drawings.");
            }
            ctx.Documents.SetClass(doc, DocClass.Owned, "created");
            ctx.Documents.Target = doc;

            if (unitSystem > 0)
            {
                doc.Extension.SetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitSystem, 0, unitSystem);
                int got = doc.Extension.GetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitSystem, 0);
                if (got != unitSystem) ctx.Warn($"Unit system could not be set (reads {UnitName(got)}).");
            }
            string sheet = drawing ? DrawingService.SetupNewDrawing(ctx, doc, keepTemplateSheet: template is not null || userDefault) : "";
            if (!string.IsNullOrWhiteSpace(name) && !doc.SetTitle2(name)) ctx.Warn($"Could not set the title to '{name}'.");
            ctx.Documents.Track(doc).StampAfterLastOp = doc.GetUpdateStamp();
            string kept = userDefault
                ? $", the default template, kept as it is ({(units is null ? "its sheet and units" : "its sheet")}) since it is not one SOLIDWORKS ships"
                : "";
            return new DocResult { Doc = ctx.Title(doc), Document = Info(ctx, doc), Message = $"Created {type} from {Path.GetFileName(tpl)}{kept}{sheet}; it is now the target document." };
        }, null, ct);

    /// <summary>The SOLIDWORKS install folder (ISldWorks.GetExecutablePath, the folder of SLDWORKS.exe); null when not available.</summary>
    private static string? InstallDir(SwContext ctx)
    {
        try
        {
            string? exe = ctx.App.GetExecutablePath();
            if (string.IsNullOrWhiteSpace(exe)) return null;
            return exe.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? Path.GetDirectoryName(exe) : exe;
        }
        catch (System.Runtime.InteropServices.COMException ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    // ------------------------------------------------------------------ list

    /// <summary>doc_list; <paramref name="filter"/> owned | dirty | owned,dirty keeps those and counts all (S149 b).</summary>
    public Task<DocListResult> ListAsync(string? filter = null, CancellationToken ct = default)
    {
        var keep = ListTrim.DocFilter(filter);
        return session.RunAsync("doc_list", ctx =>
        {
            var docs = ctx.App.Documents();
            ctx.Documents.Prune(docs);
            var active = ctx.ActiveDocOrNull;
            var target = ctx.Documents.Target;
            return new DocListResult
            {
                Documents = Infos(ctx, docs, active, keep),
                Total = keep is null ? null : docs.Count,
                Active = active is null ? null : ctx.Title(active),
                Target = target is null ? null : ctx.Title(target),
            };
        }, null, ct);
    }

    /// <summary>
    /// The open documents <paramref name="keep"/> keeps (all when null), each in full; the others are read only for their
    /// access and save flag (S149 b: with 190 loaded, every one in full was 60 000 characters a call).
    /// </summary>
    internal static List<DocInfo> Infos(SwContext ctx, List<IModelDoc2> docs, IModelDoc2? active, (bool Owned, bool Dirty)? keep)
    {
        ctx.Documents.TrackNew(docs);
        if (keep is null) return docs.Select(d => Info(ctx, d, active)).ToList();
        var list = new List<DocInfo>();
        foreach (var d in docs)
            if (ListTrim.Keeps(keep, ctx.Documents.Track(d).Class == DocClass.Foreign, d.GetSaveFlag())) list.Add(Info(ctx, d, active));
        return list;
    }

    // ------------------------------------------------------------------ activate

    /// <summary>Makes a document active and the session's target; <paramref name="allowEdit"/> adopts a user document.</summary>
    public Task<DocResult> ActivateAsync(string doc, bool allowEdit, CancellationToken ct = default) =>
        session.RunAsync("doc_activate", ctx =>
        {
            var open = ctx.App.Documents();
            var target = DocLocator.Find(ctx.Documents, open, doc);
            var entry = ctx.Documents.Track(target);
            string? backup = null;
            if (allowEdit && entry.Class == DocClass.Foreign)
            {
                backup = Backup(ctx, target);
                ctx.Documents.SetClass(target, DocClass.Adopted, "adopted (allowEdit)");
                entry.BackupPath = backup;
            }
            // S138: a read-only open is the server's own already, so there is nothing to adopt and it stays read-only.
            if (allowEdit && entry.ReadOnly)
                ctx.Warn($"allowEdit does not apply: '{entry.Title}' ({entry.Handle}) was opened with readOnly. {SwContext.ReadOnlyWayBack}");
            if (entry.TakeReopenedNote() is string reopened) ctx.Warn(reopened);
            int errors = ctx.ActivateDoc(target, entry.Title);
            var now = ctx.ActiveDocOrNull;
            if (now is null || !DocLocator.SameDoc(now, target))
                throw new SwException(ErrorCodes.VerifyFailed, $"'{entry.Title}' did not become active (error {errors}).");
            ctx.Documents.Target = target;
            entry.StampAfterLastOp = target.GetUpdateStamp();
            var info = Info(ctx, now, now);
            return new DocResult
            {
                Doc = ctx.Title(now),
                Document = info,
                BackupPath = backup,
                Message = info.Access == "foreign" ? OwnerWording.ActivatedForeign(entry.ReopenedOutsideFrom) : "Active and targeted.",
            };
        }, null, ct);

    /// <summary>
    /// Saves a copy of a user document before the server is allowed to edit it. A library feature part's copy is a
    /// .sldlfp: SaveAs3 of one to a .sldprt, even as a copy, dissolves the library feature of the open document, and its
    /// next save writes the profile without its sketch (S100 d, VERIFIED 2026-11-24 on 2023 SP3).
    /// </summary>
    private static string? Backup(SwContext ctx, IModelDoc2 doc, string suffix = "", string what = "a backup copy before adopting")
    {
        string ext = doc.GetType() switch
        {
            (int)swDocumentTypes_e.swDocPART => IsLibFeatPath(DocumentRegistry.SafePath(doc)) ? LibFeatExt : ".sldprt",
            (int)swDocumentTypes_e.swDocASSEMBLY => ".sldasm",
            _ => ".slddrw",
        };
        string dir = Path.Combine(ctx.Paths.BackupDir, DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(dir);
        string name = Path.GetFileNameWithoutExtension(DocumentRegistry.SafePath(doc) is { Length: > 0 } p ? p : ctx.Title(doc));
        string file = Path.Combine(dir, name + suffix + ext);
        int e = 0, w = 0;
        bool ok = doc.Extension.SaveAs3(file, (int)swSaveAsVersion_e.swSaveAsCurrentVersion,
            (int)(swSaveAsOptions_e.swSaveAsOptions_Silent | swSaveAsOptions_e.swSaveAsOptions_Copy), null, null, ref e, ref w);
        if (!ok || !File.Exists(file))
        {
            ctx.Warn($"Could not save {what} '{ctx.Title(doc)}' (error {e}).");
            return null;
        }
        return file;
    }

    // ------------------------------------------------------------------ save

    /// <summary>
    /// mode "inPlace" (default; file must exist), "as" (Save As: the document is renamed — owned documents only), or
    /// "copy" (writes a copy; the document is unchanged).
    /// </summary>
    public Task<DocResult> SaveAsync(string? doc, string mode, string? path, bool overwrite, CancellationToken ct = default) =>
        session.RunAsync("doc_save", ctx =>
        {
            var target = ctx.Doc;
            var entry = ctx.DocEntry;
            int errors = 0, warnings = 0;
            string saved;
            string? backup = null;
            List<string> parts;
            var libBefore = LibraryFeatureContents(target);
            using var saving = ctx.Paths.Saving(); // S307: a save can write again files written earlier
            switch (mode.Trim().ToLowerInvariant())
            {
                case "inplace" or "in_place" or "":
                    if (!string.IsNullOrWhiteSpace(path))
                        throw SwException.InvalidArgument("mode 'inPlace' takes no path.", "Use mode 'as' or 'copy' to write another file.");
                    saved = DocumentRegistry.SafePath(target);
                    if (saved.Length == 0)
                        throw NoFile(ctx, target);
                    if (OlderVersion(ctx, saved) is { } version)
                        ctx.Warn($"'{Path.GetFileName(saved)}' was last saved by an older SOLIDWORKS (file version {version}); saving upgraded it to this release's format.");
                    parts = WriteInPlace(ctx, target, saved, libBefore, out warnings);
                    break;
                case "as" or "copy":
                    bool copy = mode.Trim().Equals("copy", StringComparison.OrdinalIgnoreCase);
                    if (string.IsNullOrWhiteSpace(path)) throw SwException.InvalidArgument($"mode '{mode}' needs a path.");
                    if (!copy && entry.Class != DocClass.Owned)
                        throw new SwException(ErrorCodes.NotOwned, $"Save As would rename the user's document '{entry.Title}'.",
                            "Use mode 'copy' instead (the user's document stays as it is).");
                    saved = ctx.Paths.ForWrite(WithNativeExtension(path!, target.GetType()), overwrite, out backup);
                    int options = (int)swSaveAsOptions_e.swSaveAsOptions_Silent | (copy ? (int)swSaveAsOptions_e.swSaveAsOptions_Copy : 0);
                    var before = File.Exists(saved) ? File.GetLastWriteTimeUtc(saved) : DateTime.MinValue;
                    parts = WriteUnwrittenComponents(ctx, target);
                    bool ok = target.Extension.SaveAs3(saved, (int)swSaveAsVersion_e.swSaveAsCurrentVersion, options, null, null, ref errors, ref warnings);
                    if (!ok || errors != 0)
                        throw new SwException(ErrorCodes.IoError, $"Save As '{saved}' failed ({SaveErrors(errors)}).");
                    if (File.GetLastWriteTimeUtc(saved) <= before)
                        throw new SwException(ErrorCodes.VerifyFailed, $"SOLIDWORKS reported success but did not rewrite '{saved}'.");
                    ctx.Paths.RecordWritten(saved);
                    // Read back that the document is now the library feature part it was saved as (S100 b).
                    if (!copy && saved.EndsWith(LibFeatExt, StringComparison.OrdinalIgnoreCase) &&
                        DocumentRegistry.SafePath(target) is var now && !SamePath(now, saved))
                        throw new SwException(ErrorCodes.VerifyFailed,
                            $"SOLIDWORKS wrote '{saved}', but the document reads as '{now}', not as that library feature part.",
                            "Open the written file with doc_open to work on it.");
                    if (!copy) entry.Path = saved;
                    break;
                default:
                    throw SwException.InvalidArgument($"Unknown save mode '{mode}'.", "Use inPlace, as or copy.");
            }
            long size = CheckWritten(target, saved, libBefore);
            if (warnings != 0) ctx.Warn($"Save warnings: {SaveWarnings(warnings)}.");
            parts = CheckComponentFiles(ctx, target, saved, parts);
            ctx.Documents.RememberFiles(); // S306
            return new DocResult
            {
                Doc = ctx.Title(target),
                Document = Info(ctx, target),
                SavedTo = saved,
                FileSizeBytes = size,
                BackupPath = backup,
                Message = AlsoWrote(parts),
            };
        }, RunOptions.Write(doc) with { ReadOnlyOk = mode.Trim().Equals("copy", StringComparison.OrdinalIgnoreCase) }, ct);

    /// <summary>
    /// Saves a document to the file it has; returns the component files the save wrote first
    /// (<see cref="WriteUnwrittenComponents"/>).
    /// </summary>
    private static List<string> WriteInPlace(SwContext ctx, IModelDoc2 d, string saved, List<string>? libBefore, out int warnings)
    {
        int errors = 0;
        warnings = 0;
        RefuseEmptyLibraryFeatureSave(saved, libBefore);
        var parts = WriteUnwrittenComponents(ctx, d);
        if (ctx.Documents.GivenByImport(saved) && !File.Exists(saved))
        {
            // S305: an import's own part or subassembly, given a path and no file yet.
            if (TryWrite(ctx, d, saved) is { } why) throw new SwException(ErrorCodes.IoError, $"Save failed: {why}");
        }
        else if (!d.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref errors, ref warnings) || errors != 0)
            throw new SwException(ErrorCodes.IoError, $"Save failed ({SaveErrors(errors)}).", "Check that the file isn't read-only or open elsewhere.");
        ctx.Documents.SavedInPlace(d, saved);
        return parts;
    }

    /// <summary>The size of the file a save wrote, once it is there and its library feature holds what it held.</summary>
    private static long CheckWritten(IModelDoc2 d, string saved, List<string>? libBefore)
    {
        var fi = new FileInfo(saved);
        if (!fi.Exists || fi.Length == 0)
            throw new SwException(ErrorCodes.VerifyFailed, $"SOLIDWORKS reported success but '{saved}' is missing or empty.");
        CheckLibraryFeature(d, saved, libBefore);
        return fi.Length;
    }

    /// <summary>
    /// doc_save {all} (every open document with unsaved changes) or {references} (<paramref name="doc"/>, else the target, and
    /// what it references), S187 (c) to (e): parts, then assemblies from the innermost, then drawings, and one read of the save
    /// flags at the end. What <see cref="SavePlan.Skip"/> gives a reason for is not written: a forced rebuild marks the user's and
    /// the read-only parts too. A save that fails is named and the rest go on. SOLIDWORKS' own save of an assembly leaves its
    /// parts' files as they are (VERIFIED 2026-12-23 on 2023 SP3), so none is written unasked.
    /// </summary>
    public Task<SaveManyResult> SaveManyAsync(string? doc, bool all, CancellationToken ct = default) =>
        session.RunAsync("doc_save", ctx =>
        {
            using var saving = ctx.Paths.Saving(); // S307
            var target = all ? null : ctx.Doc;
            if (target is null)
            {
                ctx.Documents.Prune(ctx.App.Documents());
                ctx.CheckUserCommand();
            }
            else if (DocumentRegistry.SafePath(target).Length == 0) throw NoFile(ctx, target);
            string Name(IModelDoc2 d) => $"{ctx.Title(d)} ({ctx.Documents.Track(d).Handle})";
            List<IModelDoc2> Unsaved() => ctx.App.Documents().Where(d => d.GetSaveFlag() && !SavePlan.IsVirtual(DocumentRegistry.SafePath(d))).ToList();

            var scope = target is null ? null : new HashSet<object>(WithReferences(ctx, target), ReferenceEqualityComparer.Instance);
            var unsaved = Unsaved();
            var before = new HashSet<object>(unsaved, ReferenceEqualityComparer.Instance);
            var skipped = new List<(string Name, string Why)>();
            var work = new List<IModelDoc2>();
            foreach (var d in unsaved.Where(d => scope is null || scope.Contains(d)))
            {
                var e = ctx.Documents.Track(d);
                if (SavePlan.Skip(e.Access, OpenService.SafeReadOnly(d), e.Path.Length > 0, e.OnlyOpened, ReferenceEquals(d, target)) is { } why)
                    skipped.Add((Name(d), why));
                else work.Add(d);
            }
            var index = work.Select((d, i) => (d, i)).ToDictionary(x => (object)x.d, x => x.i, ReferenceEqualityComparer.Instance);
            var byPath = ByPath(ctx);
            var order = SavePlan.Order(work.Select(d => Rank(d.GetType())).ToList(),
                work.Select(d => (IReadOnlyCollection<int>)References(d, byPath).Where(index.ContainsKey).Select(r => index[r]).ToList()).ToList());

            List<string> saved = [], failed = [], older = [], outside = [];
            var notes = new List<(string Name, string Why)>();
            var written = new HashSet<object>(ReferenceEqualityComparer.Instance);
            foreach (var d in order.Select(i => work[i]))
            {
                string name = Name(d);
                var e = ctx.Documents.Track(d);
                // The target's own record is kept by the call itself (SwContext.AfterWrite), which also warns of such a change.
                if (!ReferenceEquals(d, target) && e.StampSeen is int seen && seen != d.GetUpdateStamp()) outside.Add(name);
                var record = ReferenceEquals(d, target) ? null : ctx.ServerRebuild(d);
                try
                {
                    var was = Files.FileMark.Of(e.Path);
                    var lib = LibraryFeatureContents(d);
                    bool old = OlderVersion(ctx, e.Path) is not null;
                    var parts = WriteInPlace(ctx, d, e.Path, lib, out int warnings);
                    CheckWritten(d, e.Path, lib);
                    if (was is not null && Files.FileMark.Of(e.Path) == was)
                        throw new SwException(ErrorCodes.VerifyFailed, $"SOLIDWORKS reported success but did not rewrite '{e.Path}'.");
                    CheckComponentFiles(ctx, d, e.Path, parts);
                    if (old) older.Add(name);
                    if (warnings != 0) notes.Add((name, SaveWarnings(warnings)));
                    e.FlagOnlyFrom = null;
                    written.Add(d);
                    saved.Add(name);
                }
                catch (SwException ex) { failed.Add($"{name}: {ex.Message}"); }
                record?.Invoke();
            }
            ctx.Documents.RememberFiles(); // S306
            if (saved.Count == 0 && failed.Count > 0)
                throw new SwException(ErrorCodes.IoError, $"Nothing was saved. {string.Join(" ", failed.Take(ListTrim.FirstNames))}",
                    "Check that the files aren't read-only or open elsewhere.");
            if (failed.Count > 0) ctx.Warn($"{failed.Count} not saved: see failedDocuments.");
            if (outside.Count > 0) ctx.Warn($"Saved with changes made outside this server since its last one (by the user?): {SavePlan.Names(outside)}.");
            if (older.Count > 0) ctx.Warn($"Last saved by an older SOLIDWORKS; saving upgraded them to this release's format: {SavePlan.Names(older)}.");
            foreach (var g in notes.GroupBy(n => n.Why)) ctx.Warn($"Save warnings ({g.Key}): {SavePlan.Names(g.Select(n => n.Name).ToList())}.");

            var again = Unsaved().Where(d => written.Contains(d) || !before.Contains(d)).Select(Name).ToList();
            return new SaveManyResult
            {
                Doc = target is null ? null : ctx.Title(target),
                Saved = saved.Count,
                SavedDocuments = ListTrim.First(saved),
                Skipped = SavePlan.Group(skipped),
                Failed = failed.Count > 0 ? failed.Count : null,
                FailedDocuments = ListTrim.First(failed),
                StillDirty = again.Count > 0 ? again.Count : null,
                StillDirtyDocuments = ListTrim.First(again),
                Message = saved.Count > 0 ? null
                    : skipped.Count > 0 ? "Nothing was saved: every document with unsaved changes was skipped."
                    : $"Nothing to save: {(all ? "no open document" : "neither it nor what it references")} has unsaved changes.",
            };
        }, (all ? new RunOptions() : RunOptions.Write(doc)) with
        {
            Timeout = TimeSpan.FromSeconds(Math.Max(300, session.Options.DefaultTimeout.TotalSeconds)),
        }, ct);

    private static int Rank(int docType) => docType switch
    {
        (int)swDocumentTypes_e.swDocPART => 0,
        (int)swDocumentTypes_e.swDocASSEMBLY => 1,
        _ => 2,
    };

    private static SwException NoFile(SwContext ctx, IModelDoc2 d) =>
        SwException.InvalidArgument($"'{ctx.Title(d)}' has never been saved, so it has no file yet.",
            "Use mode 'as' with a path (e.g. bracket.sldprt, saved under the output folder).");

    private static ILookup<string, IModelDoc2> ByPath(SwContext ctx) =>
        ctx.App.Documents().ToLookup(DocumentRegistry.SafePath, StringComparer.OrdinalIgnoreCase);

    /// <summary><paramref name="doc"/> and the open documents it references at any level.</summary>
    private static List<IModelDoc2> WithReferences(SwContext ctx, IModelDoc2 doc)
    {
        var byPath = ByPath(ctx);
        var found = new List<IModelDoc2> { doc };
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance) { doc };
        for (int i = 0; i < found.Count; i++)
            foreach (var r in References(found[i], byPath))
                if (seen.Add(r)) found.Add(r);
        return found;
    }

    /// <summary>
    /// The open documents <paramref name="d"/> references: an assembly's components, all levels, by their own document (S305: the
    /// user's import of the same STEP has the same paths), the rest (a drawing's model, a base part) by path.
    /// </summary>
    private static List<IModelDoc2> References(IModelDoc2 d, ILookup<string, IModelDoc2> byPath)
    {
        var refs = new List<IModelDoc2>();
        var known = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "" };
        if (d.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY)
            foreach (var c in ((IAssemblyDoc)d).Components(false))
            {
                string p = Try(() => DocumentRegistry.ComponentPath(c)) ?? "";
                if (!known.Add(p)) continue;
                if (Try(() => (object?)c.GetModelDoc2() as IModelDoc2) is { } m) refs.Add(m);
                else refs.AddRange(byPath[p]);
            }
        foreach (string p in Try(() => d.DependencyPairs(traverse: true)) ?? [])
            if (known.Add(p)) refs.AddRange(byPath[p]);
        return refs;
    }

    internal static string? AlsoWrote(List<string> parts) =>
        parts.Count > 0
            ? $"Also wrote {string.Join(", ", parts.Take(10).Select(p => $"'{p}'"))}{(parts.Count > 10 ? $" and {parts.Count - 10} more" : "")}: component files that were not on disk."
            : null;

    /// <summary>
    /// S61 (a), VERIFIED 2026-11-21 on 2023 SP3: the save of an assembly can leave a component's part unwritten (a STEP
    /// inserted through 3D Interconnect after another component: its part stays dirty and its own Save3 refuses with
    /// swReadOnlySaveError, while SaveAs3 to its own path writes it), and the reopened assembly then misses the component.
    /// asm_insert now writes that part and repoints the component at once (AssemblyService.WriteAndRepoint), as a part
    /// written before or after the save alone is still stored in the assembly's folder; what the insert could not write is
    /// written here <b>before</b> the assembly is saved, each component file not on disk whose document the server owns,
    /// and read back after it (CheckComponentFiles). Returns the files written.
    /// </summary>
    internal static List<string> WriteUnwrittenComponents(SwContext ctx, IModelDoc2 doc)
    {
        RefuseOverOthersFiles(ctx, doc);
        var absent = Unwritten(doc).ToList();
        foreach (var (_, p, m) in absent)
            if (m is not null && ctx.Documents.IsOwned(m) && !File.Exists(p)) TryWrite(ctx, m, p);
        // Writing a subassembly writes its parts too, so what is there now is read, not what was written one by one.
        var written = absent.Select(x => x.Path).Where(File.Exists).ToList();
        foreach (string p in written) RecordWritten(ctx, p);
        return written;
    }

    /// <summary>
    /// S305: SOLIDWORKS' save of an assembly writes an import's documents that have no file yet to the paths the import gave
    /// them, over any file put there since; a part's own save does too. Refused before anything is written.
    /// </summary>
    internal static void RefuseOverOthersFiles(SwContext ctx, IModelDoc2 doc)
    {
        var over = new List<string>();
        void Check(string path, Func<IModelDoc2?> model)
        {
            if (ctx.Documents.GivenByImport(path) && File.Exists(path) && !over.Contains(path, StringComparer.OrdinalIgnoreCase) &&
                Try(model) is IModelDoc2 m && ctx.Documents.NeverSaved(m, path)) over.Add(path);
        }
        Check(DocumentRegistry.SafePath(doc), () => doc);
        if (doc.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY)
            foreach (var c in ((IAssemblyDoc)doc).Components(false))
                Check(Try(() => DocumentRegistry.ComponentPath(c)) ?? "", () => (object?)c.GetModelDoc2() as IModelDoc2);
        if (over.Count == 0) return;
        throw new SwException(ErrorCodes.IoError,
            $"Not saved: it would write the import's own part over {string.Join(", ", over.Take(5).Select(p => $"'{p}'"))}{(over.Count > 5 ? $" and {over.Count - 5} more" : "")}, " +
            "which came there after the import and which this server did not write.",
            "Move or rename that file and save again, or open the STEP again: SOLIDWORKS then gives the part another name.");
    }

    private static void RecordWritten(SwContext ctx, string path)
    {
        ctx.Paths.RecordWritten(path);
        ctx.Documents.Written(path);
    }

    /// <summary>
    /// After an assembly's save: a component file still not on disk is written when the server owns it, else named in a
    /// warning; then the saved file's references are read back (ISldWorks.GetDocumentDependencies2, as last saved), and a
    /// part written here that the assembly references under another path is a warning naming both. Returns the files
    /// written whose reference names them.
    /// </summary>
    internal static List<string> CheckComponentFiles(SwContext ctx, IModelDoc2 doc, string saved, List<string> written)
    {
        if (doc.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY) return written;
        foreach (var (c, p, m) in Unwritten(doc))
        {
            string? why = m is null ? "its document is not loaded"
                : !ctx.Documents.IsOwned(m) ? "its document is not the server's to save"
                : TryWrite(ctx, m, p);
            if (why is null) { written.Add(p); continue; }
            ctx.Warn($"The assembly references '{p}', which is not on disk ({why}): '{c.Name2}' will be missing when the assembly is reopened.");
        }
        if (written.Count == 0) return written;
        // The saved file's references; the open assembly's own too, as the file's list leaves out a 3D Interconnect component
        // that does resolve (the first component's, VERIFIED 2026-11-21).
        var deps = ComArgs.Strings((object?)ctx.App.GetDocumentDependencies2(saved, false, false, false))
            .Concat(Try(() => ComArgs.Strings((object?)doc.GetDependencies2(true, false, false))) ?? []).ToArray();
        var refs = Enumerable.Range(0, deps.Length / 2).Select(i => deps[2 * i + 1]).Where(f => f.Length > 0).ToList();
        var held = new List<string>();
        foreach (var p in written)
        {
            if (refs.Any(r => SamePath(r, p))) { held.Add(p); continue; }
            string? stored = refs.FirstOrDefault(r => string.Equals(Path.GetFileName(r), Path.GetFileName(p), StringComparison.OrdinalIgnoreCase));
            ctx.Warn($"Wrote '{p}', but the saved assembly references it as '{stored ?? "(not at all)"}': the component will be missing when the assembly is reopened.");
        }
        return held;
    }

    /// <summary>The components (all levels, each file once, virtual ones skipped) whose file is not on disk.</summary>
    private static IEnumerable<(IComponent2 Comp, string Path, IModelDoc2? Doc)> Unwritten(IModelDoc2 doc)
    {
        if (doc.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY) yield break;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var c in ((IAssemblyDoc)doc).Components(false))
        {
            string p = Try(() => DocumentRegistry.ComponentPath(c)) ?? "";
            if (p.Length == 0 || Try(() => c.IsVirtual) || !seen.Add(p) || File.Exists(p)) continue;
            yield return (c, p, Try(() => c.GetModelDoc2() as IModelDoc2));
        }
    }

    /// <summary>Writes a component's document to its own path (SaveAs3: its Save3 refuses, S61 a); null, or why not.</summary>
    internal static string? TryWrite(SwContext ctx, IModelDoc2 m, string p)
    {
        int e = 0, w = 0;
        try
        {
            ctx.Paths.ForWrite(p, overwrite: false, out _);
            bool ok = m.Extension.SaveAs3(p, (int)swSaveAsVersion_e.swSaveAsCurrentVersion, (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
                null, null, ref e, ref w);
            if (ok && File.Exists(p)) { RecordWritten(ctx, p); return null; }
            return $"writing it failed ({SaveErrors(e)})";
        }
        catch (SwException ex) { return ex.Message; }
    }

    private static bool SamePath(string a, string b)
    {
        try { return string.Equals(Path.GetFullPath(a), Path.GetFullPath(b), StringComparison.OrdinalIgnoreCase); }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException) { return false; }
    }

    private static T? Try<T>(Func<T> f)
    {
        try { return f(); }
        catch (System.Runtime.InteropServices.COMException) { return default; }
    }

    /// <summary>The version of a file an older SOLIDWORKS saved last, which a save in place upgrades; else null.</summary>
    private static int? OlderVersion(SwContext ctx, string path)
    {
        try
        {
            var history = ComArgs.Strings((object?)ctx.App.VersionHistory(path));
            if (history.Length == 0) return null;
            string last = history[^1]; // e.g. "sldprt 4000" — the number after the type is the file version
            var digits = new string(last.SkipWhile(c => !char.IsDigit(c)).TakeWhile(char.IsDigit).ToArray());
            return int.TryParse(digits, out int version) && version < ctx.App.GetLatestSupportedFileVersion() ? version : null;
        }
        catch { return null; /* informational only */ }
    }

    // ------------------------------------------------------------------ close

    /// <summary>
    /// Closes the target (or given) document. Dirty documents need save=true or discard=true; the user's documents are not
    /// discarded, but for an adopted one the user has no window of and whose unsaved changes are all the server's (S306): a
    /// copy of it as it is goes to the backup folder first. One a call of the server's loaded closes under the same rule (S230). A document this server opened read-only is closed without asking: it
    /// cannot be saved in place, and read-only calls (interference, rebuild) leave it dirty with nothing edited.
    /// </summary>
    public Task<DocResult> CloseAsync(string? doc, bool save, bool discard, CancellationToken ct = default) =>
        session.RunAsync("doc_close", ctx =>
        {
            var target = ctx.Doc;
            var entry = ctx.DocEntry;
            var info = Info(ctx, target);
            bool dirty = target.GetSaveFlag();
            // S187 (c): each open document as it is now, to say of those that close along what became of their changes.
            var atStart = ctx.App.Documents().Where(d => !ReferenceEquals(d, target)).ToDictionary(d => (object)d,
                d => (Dirty: d.GetSaveFlag(), File: Files.FileMark.Of(DocumentRegistry.SafePath(d))), ReferenceEqualityComparer.Instance);
            if (entry.Class == DocClass.Foreign)
            {
                // S230: what a call of this server's loaded is its own to close, not a document the user opened, shows or changed.
                if (!entry.LoadedByServer)
                    throw new SwException(ErrorCodes.NotOwned, OwnerWording.CloseRefused(info.Title, entry.ReopenedOutsideFrom),
                        OwnerWording.CloseHint(entry.ReopenedOutsideFrom));
                bool shown = entry.InUsersWindow();
                if (shown || !entry.OnlyServersChanges())
                    throw new SwException(ErrorCodes.NotOwned, OwnerWording.LoadedCloseRefused(info.Title, shown), OwnerWording.LoadedCloseHint);
                if (dirty && save)
                    throw new SwException(ErrorCodes.NotOwned, OwnerWording.LoadedNotSaved(info.Title),
                        "discard=true closes it and leaves its file as it is (a copy with the changes is kept).");
            }
            // S137: CloseDoc of a document another one uses discards nothing, but takes its window and its save flag (its
            // changes stay in memory, unflagged), so it is refused before anything is saved, discarded or closed.
            if (Users(ctx, target) is { Count: > 0 } users) throw HeldOpen(ctx, target, users);
            // S251: a flag set only by a read of the server's or by the opening is named.
            string only = dirty && info.DirtyOnlyFrom is { } by ? $"Its save flag was set only by {by}, with no change on record since." : "";
            bool readOnlyDiscard = dirty && !save && !discard && entry.Class == DocClass.Owned && OpenService.SafeReadOnly(target);
            if (dirty && !save && !discard && !readOnlyDiscard)
                throw new SwException(ErrorCodes.Dirty, $"'{info.Title}' has unsaved changes.{(only.Length > 0 ? " " + only : "")}",
                    entry.Class == DocClass.Foreign
                        ? "discard=true throws them away (this server's own: it only loaded the document) and leaves its file as it is."
                        : "Pass save=true to save first, or discard=true to throw the changes away.");
            string? dropped = null;
            if (dirty && discard && !save && entry.Class != DocClass.Owned)
            {
                bool usersWindow = entry.InUsersWindow();
                if (usersWindow || !entry.OnlyServersChanges())
                    throw new SwException(ErrorCodes.NotOwned, OwnerWording.DiscardRefused(info.Title, usersWindow), OwnerWording.DiscardHint);
                // Some edits by hand leave the update stamp as it was, so what is dropped is kept as a copy.
                dropped = Backup(ctx, target, "_discarded", "a copy before discarding the changes of")
                          ?? throw new SwException(ErrorCodes.IoError, $"'{info.Title}' was not closed: no copy of it with its unsaved changes could be written to the backup folder.",
                              OwnerWording.DiscardHint);
            }
            if (save && dirty)
            {
                if (string.IsNullOrEmpty(info.Path))
                    throw SwException.InvalidArgument($"'{info.Title}' has no file yet.", "Save it first with doc_save mode 'as'.");
                int e = 0, w = 0;
                using var saving = ctx.Paths.Saving(); // S307
                var parts = WriteUnwrittenComponents(ctx, target);
                if (!target.Save3((int)swSaveAsOptions_e.swSaveAsOptions_Silent, ref e, ref w) || e != 0)
                    throw new SwException(ErrorCodes.IoError, $"Saving before close failed ({SaveErrors(e)}).");
                if (AlsoWrote(CheckComponentFiles(ctx, target, info.Path!, parts)) is { } also) ctx.Warn(also);
                ctx.Documents.SavedInPlace(target, info.Path!);
                ctx.Documents.RememberFiles(); // S306: the close below can close them too
                info = Info(ctx, target); // S187 (c): as it closes, not as it was before the save
            }

            // Close by identity: CloseDoc takes a title, so make sure that title names exactly this document.
            var open = ctx.App.Documents();
            string title = ctx.Title(target);
            if (open.Count(d => string.Equals(ctx.Title(d), title, StringComparison.OrdinalIgnoreCase)) != 1)
                throw new SwException(ErrorCodes.EntityAmbiguous, $"Several open documents are titled '{title}', so closing by title is unsafe.",
                    "Ask the user to close it.");
            // Read now: a document SOLIDWORKS closes along with this one has no title or flag to read afterwards.
            var others = open.Where(d => !ReferenceEquals(d, target)).Select(d =>
            {
                var was = atStart.TryGetValue(d, out var w) ? w : (Dirty: false, File: null);
                bool written = Files.FileMark.Of(DocumentRegistry.SafePath(d)) is { } mark && mark != was.File;
                string t = ctx.Title(d);
                // S250: a flag a switch on a read-only document set is no change anyone made.
                bool real = ctx.Documents.Find(d)?.OnlyFlaggedBy() is null;
                return (Doc: d, Title: t.Length > 0 ? t : "(untitled)", Fate: SavePlan.FateOf(was.Dirty && real, d.GetSaveFlag() && real, written));
            }).ToList();
            var used = ctx.Documents.Entries.Any(e => e.LoadedByServer && e.Class == DocClass.Foreign) ? References(target, ByPath(ctx)) : [];
            ctx.App.CloseDoc(title);
            var after = ctx.App.Documents();
            if (after.Any(d => ReferenceEquals(d, target)))
                throw StillOpen(ctx, target, title, save && dirty);
            var along = others.Where(o => !after.Any(a => ReferenceEquals(a, o.Doc))).Select(o => (o.Title, o.Fate)).ToList();
            if (SavePlan.AlsoClosed(along) is { } line) ctx.Warn(line);
            ctx.Documents.Remove(target);
            ctx.Entities.Forget(target);
            if (LeftLoaded(ctx, used, after) is { Count: > 0 } left)
                ctx.Warn($"{left.Count} document(s) this server loaded are still open and used by none: {SavePlan.Names(left)}. doc_close closes each.");
            var now = ctx.ActiveDocOrNull;
            return new DocResult
            {
                Doc = title,
                Document = info,
                Message = (readOnlyDiscard && only.Length > 0 ? $"Closed '{title}'."
                    : readOnlyDiscard
                    ? $"Closed '{title}'. It was opened read-only, so its unsaved changes were discarded (they could not be saved in place)."
                    : !save ? $"Closed '{title}'."
                    : dirty ? $"Saved and closed '{title}'." : $"Closed '{title}': it had no unsaved changes to save.") + (only.Length > 0 && !save ? " " + only : "") +
                    (dropped is null ? "" : " This server's unsaved changes in it were discarded, its file left as it was; backupPath is a copy with them."),
                BackupPath = dropped,
                DiscardedChanges = dirty && !save && !(readOnlyDiscard && only.Length > 0) ? true : null,
                NowActive = now is null ? null : ctx.Title(now),
            };
        }, RunOptions.Read(doc) with { DialogRules = [save ? DialogRules.SimulationSaveYes : DialogRules.SimulationSaveNo] }, ct);

    /// <summary>
    /// S137: the open documents that keep <paramref name="target"/> loaded: an assembly with it as a component at any level, a
    /// drawing with a view of it or of such an assembly. Of these, the ones with a window of their own (not every subassembly
    /// on the way); all of them when none has one. A suppressed component does not hold it.
    /// </summary>
    private static List<IModelDoc2> Users(SwContext ctx, IModelDoc2 target)
    {
        var users = new List<IModelDoc2>();
        if (target.GetType() == (int)swDocumentTypes_e.swDocDRAWING) return users;
        var others = ctx.App.Documents().Where(d => !ReferenceEquals(d, target)).ToList();
        foreach (var d in others.Where(d => d.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY))
            if (((IAssemblyDoc)d).Components(false).Any(c => ReferenceEquals(Try(() => (object?)c.GetModelDoc2()), target)))
                users.Add(d);
        var used = new HashSet<object>(users, ReferenceEqualityComparer.Instance) { target };
        foreach (var d in others.Where(d => d.GetType() == (int)swDocumentTypes_e.swDocDRAWING))
            if (((IDrawingDoc)d).DrwViewsBySheet().SelectMany(s => s).Any(v => Try(() => (object?)v.ReferencedDocument) is { } m && used.Contains(m)))
                users.Add(d);
        var shown = users.Where(d => d.Visible).ToList();
        return shown.Count > 0 ? shown : users;
    }

    /// <summary>
    /// S230: of the documents <paramref name="used"/> by one just closed, those a call of this server's loaded that are its to
    /// close and that no open document uses any more: a subassembly opened by name while its parent had it loaded, the source
    /// of a derived part. SOLIDWORKS leaves them open.
    /// </summary>
    private static List<string> LeftLoaded(SwContext ctx, List<IModelDoc2> used, IReadOnlyList<IModelDoc2> open)
    {
        var left = used.Where(u => open.Any(d => ReferenceEquals(d, u))).Distinct(ReferenceEqualityComparer.Instance).Cast<IModelDoc2>()
            .Where(d => ctx.Documents.Find(d) is { } e && e.LoadedNotShown() && e.OnlyServersChanges()).ToList();
        if (left.Count == 0) return [];
        var byPath = ByPath(ctx);
        var held = new HashSet<object>(open.SelectMany(d => References(d, byPath).Where(r => !ReferenceEquals(r, d))), ReferenceEqualityComparer.Instance);
        return left.Where(d => !held.Contains(d)).Select(d => $"'{ctx.Title(d)}' ({ctx.Documents.Track(d).Handle})").ToList();
    }

    /// <summary>S137 (and S187 f's adopted part): one wording for a close another open document prevents.</summary>
    private static SwException HeldOpen(SwContext ctx, IModelDoc2 target, List<IModelDoc2> users)
    {
        string title = ctx.Title(target);
        string it = users.Count == 1 ? "it" : "them";
        bool theirs = users.Any(d => Theirs(ctx.Documents.Track(d)));
        string hint = target.Visible
            ? $"Close {it} first, then doc_close this one."
            : $"Close {it}: this one, with no window of its own, closes with {it}.";
        if (theirs) hint += " The user's documents are theirs to close.";
        return new SwException(ErrorCodes.InvalidArgument,
            $"'{title}' was not closed: {UsedBy(ctx, users)}. Nothing was saved or discarded.", hint);
    }

    private static bool Theirs(DocumentRegistry.Entry e) => e.Class == DocClass.Foreign && !e.LoadedNotShown();

    private static string UsedBy(SwContext ctx, List<IModelDoc2> users) =>
        SavePlan.Names(users.Select(d =>
        {
            var e = ctx.Documents.Track(d);
            return $"the {(Theirs(e) ? "user's " : "")}{SwContext.TypeName(d.GetType())} '{ctx.Title(d)}' ({e.Handle})";
        }).ToList()) + (users.Count == 1 ? " uses it" : " use it");

    /// <summary>A document CloseDoc left open: a dialog that is up, else what references it (S137).</summary>
    private static SwException StillOpen(SwContext ctx, IModelDoc2 target, string title, bool saved)
    {
        string message = $"'{title}' is still open after CloseDoc.";
        if (ctx.Session.ListDialogs().Count > 0)
            return new SwException(ErrorCodes.VerifyFailed, message, "A dialog may have interrupted the close; check dialog_list.");
        var byPath = ByPath(ctx);
        var users = ctx.App.Documents()
            .Where(d => !ReferenceEquals(d, target) && References(d, byPath).Any(r => ReferenceEquals(r, target))).ToList();
        if (users.Count > 0) message += $" {char.ToUpperInvariant(UsedBy(ctx, users)[0])}{UsedBy(ctx, users)[1..]}.";
        message += saved ? " It was saved first." : " Unsaved changes in it may still be in memory though it reads as saved.";
        return new SwException(ErrorCodes.VerifyFailed, message,
            users.Count > 0 ? "Close what uses it first." : "doc_list shows what is open; no dialog is up.");
    }

    // ------------------------------------------------------------------ helpers

    internal static DocInfo Info(SwContext ctx, IModelDoc2 d, IModelDoc2? active = null)
    {
        active ??= ctx.ActiveDocOrNull;
        var entry = ctx.Documents.Track(d);
        string? cfg = null;
        try { cfg = d.ConfigurationManager?.ActiveConfiguration?.Name; } catch { /* drawings */ }
        string path = DocumentRegistry.SafePath(d);
        bool dirty = d.GetSaveFlag();
        return new DocInfo
        {
            Handle = entry.Handle,
            Title = ctx.Title(d),
            Path = path.Length == 0 ? null : path,
            Type = SwContext.TypeName(d.GetType()),
            Dirty = dirty,
            DirtyOnlyFrom = dirty ? entry.OnlyFlaggedBy() : null,
            Access = entry.Access,
            Active = active is not null && DocLocator.SameDoc(active, d),
            Target = ctx.Documents.Target is not null && DocLocator.SameDoc(ctx.Documents.Target, d),
            Units = UnitName(d.Extension.GetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitSystem, 0)),
            Configuration = cfg,
            LoadedBy = entry.Class == DocClass.Foreign ? entry.LoadedBy : null,
        };
    }

    internal static swDocumentTypes_e ParseType(string type) => type.Trim().ToLowerInvariant() switch
    {
        "part" or "sldprt" => swDocumentTypes_e.swDocPART,
        "assembly" or "asm" or "sldasm" => swDocumentTypes_e.swDocASSEMBLY,
        "drawing" or "drw" or "slddrw" => swDocumentTypes_e.swDocDRAWING,
        _ => throw SwException.InvalidArgument($"Unknown document type '{type}'.", "Use part, assembly or drawing."),
    };

    /// <summary>"mmgs" (default), "cgs", "mks", "ips", or "template" (keep the template's units). Returns 0 for "keep".</summary>
    internal static int ParseUnits(string? units) => (units ?? "mmgs").Trim().ToLowerInvariant() switch
    {
        "mmgs" or "mm" => (int)swUnitSystem_e.swUnitSystem_MMGS,
        "cgs" or "cm" => (int)swUnitSystem_e.swUnitSystem_CGS,
        "mks" or "m" => (int)swUnitSystem_e.swUnitSystem_MKS,
        "ips" or "in" or "inch" => (int)swUnitSystem_e.swUnitSystem_IPS,
        "template" or "keep" => 0,
        _ => throw SwException.InvalidArgument($"Unknown unit system '{units}'.", "Use mmgs, cgs, mks, ips or template."),
    };

    internal static string UnitName(int unitSystem) => unitSystem switch
    {
        1 => "CGS", 2 => "MKS", 3 => "IPS", 4 => "custom", 5 => "MMGS", _ => unitSystem.ToString(),
    };

    private const string LibFeatExt = ".sldlfp";

    private static bool IsLibFeatPath(string? path) => path?.EndsWith(LibFeatExt, StringComparison.OrdinalIgnoreCase) == true;

    /// <summary>The names under a part's library feature (LibFeat1: a weldment profile's sketch); null when it has none.</summary>
    internal static List<string>? LibraryFeatureContents(IModelDoc2 d)
    {
        if (d.GetType() != (int)swDocumentTypes_e.swDocPART) return null;
        var lib = Tree.Walk(d).FirstOrDefault(f => f.GetTypeName2() == "LibraryFeature");
        return lib is null ? null : Tree.Children(lib).Select(c => c.Name).ToList();
    }

    /// <summary>
    /// S100 (d): after a save, a part whose library feature held something, or that is now a .sldlfp document, must still
    /// hold something in its library feature; else the file is VERIFY_FAILED, named as written. A copy of a plain part to
    /// a .sldlfp is not checked: the open document stays the part it was.
    /// </summary>
    internal static void CheckLibraryFeature(IModelDoc2 d, string saved, List<string>? before)
    {
        bool held = before is { Count: > 0 };
        if (!held && !IsLibFeatPath(DocumentRegistry.SafePath(d))) return;
        var after = LibraryFeatureContents(d);
        if (after is { Count: > 0 }) return;
        if (held && !IsLibFeatPath(saved))
            throw new SwException(ErrorCodes.VerifyFailed,
                $"Wrote '{saved}', but SOLIDWORKS dissolved the open part's library feature (it held {string.Join(", ", before!)}): " +
                "a save of it as the .sldlfp would be written without its profile sketch.",
                "Close it without saving (doc_close discard:true) and open the .sldlfp again; a profile's copy is written as a .sldlfp.");
        throw new SwException(ErrorCodes.VerifyFailed,
            $"SOLIDWORKS wrote '{saved}', but it was written without a sketch in its library feature " +
            $"({(after is null ? "the part has none" : "LibFeat holds nothing")}): as a weldment profile it has no profile.",
            "Close it without saving and open the last good copy (the file before, or doc_activate's backup).");
    }

    /// <summary>
    /// S134: a save in place of a .sldlfp whose library feature already holds nothing (SOLIDWORKS dissolved it, e.g. on a
    /// copy to a .sldprt) would overwrite the file, often the only good one, with a profile that has no sketch; refused
    /// before writing, the file left as it was. The check after the save (<see cref="CheckLibraryFeature"/>) would fail it.
    /// </summary>
    internal static void RefuseEmptyLibraryFeatureSave(string saved, List<string>? contents)
    {
        if (!IsLibFeatPath(saved) || contents is { Count: > 0 }) return;
        throw new SwException(ErrorCodes.IoError,
            $"Refused to save '{saved}' in place: the open part's library feature " +
            $"{(contents is null ? "is gone" : "holds nothing")} (SOLIDWORKS dissolved it, as a copy to a .sldprt does), " +
            "so the profile would be written without its sketch. Nothing was written.",
            "Close it without saving (doc_close discard:true) and open the .sldlfp again; it is unchanged on disk.");
    }

    private static string WithNativeExtension(string path, int docType)
    {
        string want = docType switch
        {
            (int)swDocumentTypes_e.swDocPART => ".sldprt",
            (int)swDocumentTypes_e.swDocASSEMBLY => ".sldasm",
            _ => ".slddrw",
        };
        string ext = Path.GetExtension(path).ToLowerInvariant();
        if (ext.Length == 0) return path + want;
        // A part may also be written as a library feature part, the file a weldment profile is (S100 b).
        if (ext == LibFeatExt && docType == (int)swDocumentTypes_e.swDocPART) return path;
        if (ext != want)
            throw SwException.InvalidArgument($"doc_save writes native {want}{(docType == (int)swDocumentTypes_e.swDocPART ? " or " + LibFeatExt : "")} files; '{ext}' is not one.",
                "Use the export tool for STEP/STL/PDF/DXF and other formats.");
        return path;
    }

    internal static string SaveErrors(int e) => e == 0 ? "no error code" : string.Join(", ",
        Enum.GetValues<swFileSaveError_e>().Where(v => (int)v != 0 && (e & (int)v) == (int)v).Select(v => v.ToString())
            .DefaultIfEmpty($"code {e}"));

    internal static string SaveWarnings(int w) => string.Join(", ",
        Enum.GetValues<swFileSaveWarning_e>().Where(v => (int)v != 0 && (w & (int)v) == (int)v).Select(v => v.ToString())
            .DefaultIfEmpty($"code {w}"));
}
