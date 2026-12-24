using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Files;
using SolidWorksMcp.Core.Model;

namespace SolidWorksMcp.Core.Services;

/// <summary>Input of doc_pack: Pack and Go of a saved document and everything it references.</summary>
public sealed record DocPackRequest
{
    public string? Doc { get; init; }
    /// <summary>The folder to copy into (relative paths go under the output folder); default &lt;name&gt;_pack.</summary>
    public string? Folder { get; init; }
    public string? Prefix { get; init; }
    public string? Suffix { get; init; }
    /// <summary>Also copy the drawings of the models (saved next to them under the same name).</summary>
    public bool IncludeDrawings { get; init; } = true;
    /// <summary>All copies in one folder (default) instead of the original folder structure.</summary>
    public bool Flatten { get; init; } = true;
    public bool Overwrite { get; init; }
}

public sealed class PackedFile
{
    public required string From { get; init; }
    public required string To { get; init; }
    public long SizeBytes { get; init; }
    public string? BackupPath { get; init; }
}

public sealed class DocPackResult : ToolResult
{
    public required string Folder { get; init; }
    public required IReadOnlyList<PackedFile> Files { get; init; }
    /// <summary>True when drawings were asked for and Pack and Go found none: it looks only next to the models, under their names.</summary>
    public bool? NoDrawingsFound { get; init; }
    /// <summary>The referenced files that were missing on disk before the copy, at any level (S212): not in the pack, the copies reference them as before.</summary>
    public IReadOnlyList<string>? MissingReferences { get; init; }
    public required IReadOnlyList<string> Checks { get; init; }
}

/// <summary>
/// doc_pack: Pack and Go (IModelDocExtension.GetPackAndGo, the target folder, prefix or suffix, then SavePackAndGo). Tier B:
/// every copy exists, the copies of assemblies and drawings reference the copies only (ISldWorks.GetDocumentDependencies2,
/// where the files were last saved) but for files already missing on disk, and the open document keeps its own path.
/// </summary>
public sealed class PackService(SwSession session)
{
    public Task<DocPackResult> PackAsync(DocPackRequest q, CancellationToken ct = default)
    {
        foreach (var (v, name) in new[] { (q.Prefix, "prefix"), (q.Suffix, "suffix") })
            if (v is { Length: > 0 } && (v.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || v.Length > 40))
                throw SwException.InvalidArgument($"'{name}' must be a short piece of a file name (got '{v}').");
        return session.RunAsync("doc_pack", ctx => OnActive(ctx, () => Pack(ctx, q)), RunOptions.Read(q.Doc) with
        {
            Timeout = TimeSpan.FromSeconds(Math.Max(300, session.Options.DefaultTimeout.TotalSeconds)),
        }, ct);
    }

    /// <summary>
    /// Runs <paramref name="run"/> with the document active, then re-activates the previous one: GetPackAndGo works on the
    /// active document (VERIFIED: called through an assembly while its drawing was active, it packed the drawing alone).
    /// </summary>
    private static T OnActive<T>(SwContext ctx, Func<T> run)
    {
        var d = ctx.Doc;
        var previous = ctx.ActiveDocOrNull;
        bool switched = previous is null || !DocLocator.SameDoc(previous, d);
        if (switched)
        {
            int e = ctx.ActivateDoc(d, ctx.Title(d));
            if (ctx.ActiveDocOrNull is not { } now || !DocLocator.SameDoc(now, d))
                throw new SwException(ErrorCodes.VerifyFailed, $"'{ctx.Title(d)}' could not be activated for Pack and Go (error {e}).");
        }
        try
        {
            return run();
        }
        finally
        {
            if (switched && previous is not null)
            {
                int e = 0;
                try { ctx.App.ActivateDoc3(ctx.Title(previous), false, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref e); }
                catch (COMException ex) when (!ComArgs.IsDisconnect(ex)) { ctx.Warn($"'{ctx.Title(previous)}' could not be activated again: {ex.Message}"); }
            }
        }
    }

    private static DocPackResult Pack(SwContext ctx, DocPackRequest q)
    {
        var d = ctx.Doc;
        string src = DocumentRegistry.SafePath(d);
        if (src.Length == 0)
            throw SwException.InvalidArgument($"'{ctx.Title(d)}' has not been saved.", "Save it first (doc_save {mode:'as'}): Pack and Go copies files.");
        // VERIFIED (S18): from a document opened read-only the copies are written but still reference the originals.
        if (OpenService.SafeReadOnly(d))
            throw SwException.InvalidArgument(
                $"'{ctx.Title(d)}' is open read-only: Pack and Go would write copies that still reference the original files.",
                "doc_close it, doc_open it without readOnly, then doc_pack.");
        if (d.GetSaveFlag())
            ctx.Warn($"'{ctx.Title(d)}' has unsaved changes; Pack and Go copies what is saved (doc_save first to include them).");
        string folderArg = q.Folder ?? $"{Path.GetFileNameWithoutExtension(src)}_pack";
        // S328: ForWrite makes the folder, so what was not there before it is told first, and goes again when the call fails.
        var absent = new List<string>();
        string probe = ctx.Paths.ForWrite(Path.Combine(folderArg, "pack.probe"), overwrite: true, out _, "folder", create: false);
        for (var p = Path.GetDirectoryName(probe); p is not null && !Directory.Exists(p); p = Path.GetDirectoryName(p)) absent.Add(p);
        string dir = Path.GetDirectoryName(ctx.Paths.ForWrite(probe, overwrite: true, out _, "folder"))!;
        try
        {
            return PackInto(ctx, q, d, src, dir);
        }
        catch
        {
            RemoveEmpty(absent);
            throw;
        }
    }

    /// <summary>Removes the folders the call made (deepest first) that hold nothing; one with a file in it stays.</summary>
    private static void RemoveEmpty(IReadOnlyList<string> made)
    {
        foreach (var folder in made)
        {
            try { Directory.Delete(folder, recursive: false); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* not empty, or gone: the refusal is told */ }
        }
    }

    private static DocPackResult PackInto(SwContext ctx, DocPackRequest q, IModelDoc2 d, string src, string dir)
    {
        // SOLIDWORKS' own order (its "Pack and Go an Assembly" example): the options, the document list, then the folder,
        // flattening and names, and the targets read again before saving.
        var pg = d.Extension.GetPackAndGo() ?? throw new SwException(ErrorCodes.FeatureFailed, "SOLIDWORKS offered no Pack and Go for this document.");
        _ = pg.GetDocumentNamesCount();
        pg.IncludeDrawings = q.IncludeDrawings;
        pg.IncludeSimulationResults = false;
        pg.GetDocumentNames(out object names);
        pg.GetDocumentSaveToNames(out object _, out object _);
        if (!pg.SetSaveToName(true, dir)) throw new SwException(ErrorCodes.FeatureFailed, $"Pack and Go refused the folder '{dir}'.");
        pg.FlattenToSingleFolder = q.Flatten;
        if (q.Prefix is { Length: > 0 } pre) pg.AddPrefix = pre;
        if (q.Suffix is { Length: > 0 } suf) pg.AddSuffix = suf;
        pg.GetDocumentSaveToNames(out object targets, out object _);
        var from = ComArgs.Strings(names);
        var to = ComArgs.Strings(targets);
        if (from.Length == 0 || from.Length != to.Length)
            throw new SwException(ErrorCodes.FeatureFailed, $"Pack and Go listed {from.Length} documents and {to.Length} targets.");
        // Pack and Go finds a model's drawing only beside it under the same name, and copies none otherwise without a word (S18).
        bool noDrawings = q.IncludeDrawings && !src.EndsWith(".slddrw", StringComparison.OrdinalIgnoreCase) &&
                          !from.Any(f => f.EndsWith(".slddrw", StringComparison.OrdinalIgnoreCase));
        if (noDrawings)
            ctx.Warn("Pack and Go found no drawing to copy: it looks only next to each model, under the model's name. A drawing kept " +
                     "elsewhere is not in the pack (open it and doc_pack it instead).");
        // Pack and Go leaves out some references without a word (VERIFIED: files under the Windows temp folder): compare its
        // list with the file's own dependencies before anything is written. Searched for, as Pack and Go does: the stored path
        // of a suppressed component of a moved project is gone while the file stands beside the assembly.
        var listed = new HashSet<string>(from.Select(Path.GetFullPath), StringComparer.OrdinalIgnoreCase);
        var needed = ComArgs.Strings((object?)ctx.App.GetDocumentDependencies2(src, true, true, false));
        var unlisted = Enumerable.Range(0, needed.Length / 2).Select(i => needed[2 * i + 1])
            .Where(f => f.Length > 0 && !StoredReferences.IsVirtual(f) && !listed.Contains(Path.GetFullPath(f))).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        // S212: a file already missing on disk cannot be copied and is no reason to refuse the rest. A virtual component has no
        // file of its own: it goes with its assembly, never missing and never left out.
        var gone = unlisted.Where(f => !File.Exists(f)).ToList();
        var left = unlisted.Except(gone).ToList();
        if (left.Count > 0)
            throw new SwException(ErrorCodes.InvalidArgument,
                $"Pack and Go would leave out {string.Join(", ", left.Take(5).Select(Path.GetFileName))}{(left.Count > 5 ? ", …" : "")}, so the copies would still reference them.",
                left.Any(f => f.StartsWith(Path.GetTempPath(), StringComparison.OrdinalIgnoreCase))
                    ? "SOLIDWORKS skips files under the Windows temp folder: save the files somewhere else (e.g. Documents\\solidworks-mcp) first."
                    : "Check that they can be found (doc_open the top document), then retry.");
        // S317: Pack and Go lists virtual components among its names and writes no file for them, as each is inside its assembly.
        var within = from.Where(StoredReferences.IsVirtual).ToList();
        if (within.Count > 0)
        {
            var own = Enumerable.Range(0, from.Length).Where(i => !StoredReferences.IsVirtual(from[i])).ToList();
            (from, to) = ([.. own.Select(i => from[i])], [.. own.Select(i => to[i])]);
        }
        // S176 (VERIFIED on 2023 SP3): into the Windows temp folder Pack and Go copies the files as they are, without a word, so an
        // assembly there opens the originals.
        if (from.Length > 1 && to.Any(t => StoredReferences.Beneath(Path.GetFullPath(t), Path.GetFullPath(Path.GetTempPath()))))
            throw SwException.InvalidArgument(
                $"'{dir}' is under the Windows temp folder, where Pack and Go writes copies that still reference the original files. No file was written.",
                "Give a 'folder' somewhere else, e.g. a relative one (it goes under Documents\\solidworks-mcp).");
        // Every target goes through the path policy; one that exists needs overwrite (and is backed up unless this server wrote it).
        var backups = new string?[to.Length];
        for (int i = 0; i < to.Length; i++)
        {
            ctx.Paths.ForWrite(to[i], q.Overwrite, out var b, "folder");
            backups[i] = b;
        }
        var status = ComArgs.Ints((object?)d.Extension.SavePackAndGo(pg));
        if (status.Length == 0 || status.Any(s => s != (int)swPackAndGoSaveStatus_e.swPackAndGoSaveStatus_Succeed))
            throw new SwException(ErrorCodes.FeatureFailed,
                $"Pack and Go reported {(status.Length == 0 ? "nothing" : string.Join(", ", status.Distinct().Select(s => Enum.GetName(typeof(swPackAndGoSaveStatus_e), s) ?? s.ToString())))}.");
        foreach (var t in to) ctx.Paths.RecordWritten(t);

        var checks = new List<string>();
        var missing = to.Where(t => !File.Exists(t)).ToList();
        if (missing.Count > 0)
            throw new SwException(ErrorCodes.VerifyFailed, $"Pack and Go did not write {string.Join(", ", missing.Take(5).Select(Path.GetFileName))}.");
        checks.Add($"{to.Length} file(s) written to {dir}");
        if (within.Count > 0)
            checks.Add($"{within.Count} virtual component(s) are saved inside the copied assembly, with no file of their own" +
                       (within.Any(f => f.EndsWith(".sldasm", StringComparison.OrdinalIgnoreCase)) ? "; what a virtual subassembly references was not checked" : ""));
        // The copies point at the copies: every reference of a copy is one of the copies, or was missing before. What its own file
        // stores decides where SOLIDWORKS names an original that is open under the copy's name (S176).
        var copies = new HashSet<string>(to.Select(Path.GetFullPath), StringComparer.OrdinalIgnoreCase);
        var goneSet = new HashSet<string>(gone.Select(Path.GetFullPath), StringComparer.OrdinalIgnoreCase);
        var stray = new List<string>();
        int checkedFiles = 0, checkedParts = 0;
        foreach (var t in to)
        {
            bool part = !t.EndsWith(".sldasm", StringComparison.OrdinalIgnoreCase) && !t.EndsWith(".slddrw", StringComparison.OrdinalIgnoreCase);
            var stored = StoredReferences.Read(t);
            if (part && stored is { Count: 0 }) continue; // built on no other file
            var deps = ComArgs.Strings((object?)ctx.App.GetDocumentDependencies2(t, false, false, false)).Where((_, i) => i % 2 == 1).ToList();
            if (part && deps.Count == 0) continue;
            stray.AddRange(StoredReferences.Strays(deps, stored, copies, goneSet)
                .Select(f => $"{Path.GetFileName(t)} → {f}{(stored is null ? " (as SOLIDWORKS reads it; the paths in the file itself could not be read)" : "")}"));
            if (part) checkedParts++;
            else checkedFiles++;
        }
        if (stray.Count > 0)
            throw new SwException(ErrorCodes.VerifyFailed,
                $"Some copies still reference other files: {string.Join("; ", stray.Take(5))} (Pack and Go listed {string.Join(", ", from.Select(Path.GetFileName))}).",
                $"The copies in '{dir}' are not usable: they open the files named after the arrows, so an edit through them would change those. " +
                "Delete them, close the other documents, then doc_pack again with a prefix or suffix.");
        string but = gone.Count > 0 ? ", but for the missing files" : "";
        if (checkedFiles > 0) checks.Add($"the {checkedFiles} copied assembl(ies)/drawing(s) reference the copies only{but}");
        if (checkedParts > 0) checks.Add($"the {checkedParts} copied part(s) built on another file reference the copies only{but}");
        if (gone.Count > 0)
            ctx.Warn($"{gone.Count} referenced file(s) were already missing on disk before the copy (see missingReferences): they are not in the pack, " +
                     "and the copies still reference them at their old paths.");
        if (!string.Equals(DocumentRegistry.SafePath(d), src, StringComparison.OrdinalIgnoreCase))
            ctx.Warn($"'{ctx.Title(d)}' is now '{DocumentRegistry.SafePath(d)}' (it was '{src}').");
        else checks.Add("the open document still has its own file");
        return new DocPackResult
        {
            Doc = ctx.Title(d),
            Folder = dir,
            Files = from.Select((f, i) => new PackedFile
            {
                From = f, To = to[i], SizeBytes = new FileInfo(to[i]).Length, BackupPath = backups[i],
            }).ToList(),
            NoDrawingsFound = noDrawings ? true : null,
            MissingReferences = gone.Count > 0 ? gone : null,
            Checks = checks,
        };
    }
}
