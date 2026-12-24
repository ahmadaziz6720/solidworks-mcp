using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;

namespace SolidWorksMcp.Core.Services;

/// <summary>Input of model_export_all: a release package of a part or an assembly in one folder.</summary>
public sealed record ExportAllRequest
{
    public string? Doc { get; init; }
    /// <summary>step | iges | parasolid | stl | 3mf (each model file), pdf (each model's drawing), dxf (each sheet-metal blank), bom.</summary>
    public IReadOnlyList<string>? Formats { get; init; }
    /// <summary>The folder (relative paths go under the output folder); default "&lt;name&gt;_release".</summary>
    public string? Folder { get; init; }
    public bool Overwrite { get; init; }
    public int StepAp { get; init; } = 214;
}

public sealed class ReleaseFile
{
    public required string Path { get; init; }
    public required string Format { get; init; }
    /// <summary>The model or drawing it came from (file name).</summary>
    public required string Source { get; init; }
    public long SizeBytes { get; init; }
    public string? Header { get; init; }
    /// <summary>True when a line of the result's warnings is about this file: it may not be good (S344).</summary>
    public bool? Warned { get; init; }
    /// <summary>Copy of the replaced file when this server hadn't written it.</summary>
    public string? BackupPath { get; init; }
}

public sealed class ReleaseSkip
{
    public required string Source { get; init; }
    public required string Format { get; init; }
    public required string Why { get; init; }
}

public sealed class ExportAllResult : ToolResult
{
    public required string Folder { get; init; }
    public required IReadOnlyList<ReleaseFile> Files { get; init; }
    public IReadOnlyList<ReleaseSkip>? Skipped { get; init; }
    public required IReadOnlyList<string> Checks { get; init; }
}

/// <summary>
/// model_export_all: every file a release needs from one call. Each export goes through the same code and file checks as
/// model_export / sheetmetal_export_flat / asm_bom, and what those say of a file is in the result with the file named
/// (S344); what can't be exported (no drawing next to a model, not sheet metal, unsaved) is listed with the reason instead of
/// failing the rest.
/// </summary>
public sealed class ReleaseService(SwSession session)
{
    private static readonly string[] ModelFormats = ["step", "iges", "parasolid", "stl", "3mf"];
    private static readonly string[] DefaultFormats = ["step", "pdf", "dxf", "bom"];

    private static readonly Dictionary<string, string> Extensions = new()
    {
        ["step"] = ".step", ["iges"] = ".igs", ["parasolid"] = ".x_t", ["stl"] = ".stl", ["3mf"] = ".3mf", ["pdf"] = ".pdf",
    };

    public Task<ExportAllResult> ExportAllAsync(ExportAllRequest q, CancellationToken ct = default)
    {
        var formats = new List<string>();
        foreach (var f in q.Formats is { Count: > 0 } ? q.Formats : DefaultFormats)
        {
            string n = (f ?? "").Trim().ToLowerInvariant() switch
            {
                "stp" => "step",
                "igs" => "iges",
                "x_t" => "parasolid",
                "flat" or "flat_pattern" => "dxf",
                "drawing" or "drawings" => "pdf",
                var x => x,
            };
            if (!ModelFormats.Contains(n) && n is not ("pdf" or "dxf" or "bom"))
                throw SwException.InvalidArgument($"Unknown format '{f}'.", "Use step, iges, parasolid, stl, 3mf (each model), pdf (each drawing), dxf (each sheet-metal blank) or bom.");
            if (!formats.Contains(n)) formats.Add(n);
        }
        if (q.StepAp is not (203 or 214 or 242)) throw SwException.InvalidArgument($"stepAp must be 203, 214 or 242 (got {q.StepAp}).");
        var timeout = TimeSpan.FromSeconds(Math.Max(900, session.Options.DefaultTimeout.TotalSeconds));
        return session.RunAsync("model_export_all", ctx => Run(ctx, q, formats), RunOptions.Read(q.Doc) with { Timeout = timeout, SwitchesView = formats.Contains("dxf") }, ct);
    }

    private sealed record Model(IModelDoc2 Doc, string Path, bool IsPart)
    {
        public string Name => System.IO.Path.GetFileNameWithoutExtension(Path);
        public string FileName => System.IO.Path.GetFileName(Path);
        /// <summary>The base name of its files in the package, no other model's (S348, <see cref="PackageNames"/>).</summary>
        public string As { get; init; } = System.IO.Path.GetFileNameWithoutExtension(Path);
    }

    /// <summary>The files written, what was skipped, and what each export said of its file (S344).</summary>
    private sealed class Package(SwContext ctx)
    {
        public List<ReleaseFile> Files { get; } = [];
        public List<ReleaseSkip> Skipped { get; } = [];
        private readonly List<(string File, string Text)> _checks = [], _warnings = [];

        public void Skip(string source, string format, string why) => Skipped.Add(new ReleaseSkip { Source = source, Format = format, Why = why });

        /// <summary>One export to <paramref name="target"/>: a refusal is listed, the warnings it gave are kept for the file.</summary>
        public void Add(string source, string format, string target, Func<(string Path, string? Header, IReadOnlyList<string>? Checks, string? Backup)> export)
        {
            int before = ctx.Op.Warnings.Count;
            string name = System.IO.Path.GetFileName(target);
            try
            {
                var r = export();
                name = System.IO.Path.GetFileName(r.Path);
                var fi = new FileInfo(r.Path);
                Files.Add(new ReleaseFile
                {
                    Path = r.Path, Format = format, Source = source, SizeBytes = fi.Exists ? fi.Length : 0, Header = r.Header,
                    Warned = ctx.Op.Warnings.Count > before ? true : null, BackupPath = r.Backup,
                });
                _checks.AddRange((r.Checks ?? []).Select(c => (name, c)));
            }
            catch (SwException e)
            {
                Skip(source, format, e.Message);
            }
            _warnings.AddRange(ctx.Op.Warnings.Skip(before).Select(w => (name, w)));
            ctx.Op.KeepWarnings(before);
        }

        private List<(string, string)> Written => Files.Select(f => (System.IO.Path.GetFileName(f.Path), f.Format)).ToList();

        public List<string> Checks() => ReleaseNotes.Checks(Written, _checks);

        public void Warn()
        {
            foreach (var w in ReleaseNotes.Warnings(Written, _warnings)) ctx.Warn(w);
        }
    }

    private static ExportAllResult Run(SwContext ctx, ExportAllRequest q, List<string> formats)
    {
        var d = ctx.Doc;
        int type = d.GetType();
        if (type is not ((int)swDocumentTypes_e.swDocPART or (int)swDocumentTypes_e.swDocASSEMBLY))
            throw new SwException(ErrorCodes.WrongDocType, $"'{ctx.Title(d)}' is a {SwContext.TypeName(type)}; release packages are made of parts and assemblies.",
                "Activate the assembly (or part) the drawings belong to; their PDFs come with 'pdf'.");
        string topPath = DocumentRegistry.SafePath(d);
        if (topPath.Length == 0)
            throw SwException.InvalidArgument($"'{ctx.Title(d)}' has not been saved.", "Save it first (doc_save {mode:'as'}), so its files can be found and named.");
        // The folder: created through the path policy (allowed roots, no device names).
        string folderArg = q.Folder ?? $"{System.IO.Path.GetFileNameWithoutExtension(topPath)}_release";
        string dir = System.IO.Path.GetDirectoryName(ctx.Paths.ForWrite(System.IO.Path.Combine(folderArg, "release.probe"), overwrite: true, out _, "folder"))!;

        var pack = new Package(ctx);
        var models = new List<Model> { new(d, topPath, type == (int)swDocumentTypes_e.swDocPART) };
        if (type == (int)swDocumentTypes_e.swDocASSEMBLY) Collect((IAssemblyDoc)d, models, pack.Skipped);
        var names = PackageNames.Of([.. models.Select(m => (m.Name, m.IsPart))]);
        models = [.. models.Select((m, i) => m with { As = names[i] })];
        string topFile = System.IO.Path.GetFileName(topPath);

        foreach (var format in formats)
        {
            if (ModelFormats.Contains(format))
            {
                foreach (var m in models)
                    pack.Add(m.FileName, format, System.IO.Path.Combine(dir, m.As + Extensions[format]), () => Export(ctx, m.Doc, format, dir, m.As, q));
            }
            else if (format == "pdf")
            {
                // A part and an assembly of one name in one folder have the one drawing: one PDF (S348).
                foreach (var of in models.GroupBy(m => System.IO.Path.ChangeExtension(m.Path, ".slddrw"), StringComparer.OrdinalIgnoreCase))
                {
                    string drawing = of.Key, file = System.IO.Path.GetFileName(drawing);
                    if (!File.Exists(drawing))
                    {
                        foreach (var m in of) pack.Skip(m.FileName, "pdf", $"no drawing {file} next to it");
                        continue;
                    }
                    string name = (of.FirstOrDefault(m => m.As == m.Name) ?? of.First()).As;
                    pack.Add(file, "pdf", System.IO.Path.Combine(dir, name + ".pdf"), () => ExportDrawing(ctx, drawing, dir, name, q));
                }
            }
            else if (format == "dxf")
            {
                var plain = new List<string>();
                foreach (var m in models.Where(x => x.IsPart))
                {
                    if (!Tree.Walk(m.Doc).Any(f => f.GetTypeName2() == "SheetMetal"))
                    {
                        plain.Add(m.FileName); // only sheet metal has a blank
                        continue;
                    }
                    string file = System.IO.Path.Combine(dir, m.As + "_flat.dxf");
                    pack.Add(m.FileName, "dxf", file, () =>
                    {
                        var r = SheetMetalService.ExportFlatOf(ctx, (IPartDoc)m.Doc, file, "dxf", true, q.Overwrite);
                        return (r.Path, r.Details.Header, r.Details.Checks, r.BackupPath);
                    });
                }
                if (plain.Count > 0) pack.Skip(SavePlan.Names(plain), "dxf", "not sheet metal: no flat pattern");
            }
            else if (type == (int)swDocumentTypes_e.swDocASSEMBLY)
            {
                string file = System.IO.Path.Combine(dir, System.IO.Path.GetFileNameWithoutExtension(topPath) + "_bom.csv");
                pack.Add(topFile, "bom", file, () =>
                {
                    var bom = AssemblyService.BomOf(ctx, "parts", new AsmBomRequest { Path = file, Overwrite = q.Overwrite });
                    if (bom.Skipped is { Count: > 0 } left) pack.Skip(topFile, "bom", $"left out of it: {SavePlan.Names(left)}");
                    return (bom.File!, null, bom.Checks, bom.BackupPath);
                });
            }
            else pack.Skip(topFile, "bom", "a part has no bill of materials");
        }

        var (files, skipped) = (pack.Files, pack.Skipped);
        var checks = new List<string>
        {
            $"{files.Count} file(s) written to {dir}: {string.Join(", ", files.GroupBy(f => f.Format).Select(g => $"{g.Count()} {g.Key}"))}",
            $"{models.Count} model file(s): {string.Join(", ", models.Take(12).Select(m => m.Name))}{(models.Count > 12 ? ", …" : "")}",
        };
        if (models.Where(m => m.As != m.Name).ToList() is { Count: > 0 } renamed)
            checks.Add($"models of the same name, their files told apart: {SavePlan.Names(renamed.Select(m => $"{m.FileName} as '{m.As}'").ToList())}");
        checks.AddRange(pack.Checks());
        pack.Warn();
        if (files.Count == 0)
            throw new SwException(ErrorCodes.FeatureFailed, $"model_export_all wrote nothing: {string.Join("; ", skipped.Take(6).Select(s => $"{s.Source} {s.Format}: {s.Why}"))}.",
                "Check the formats against the models (pdf needs a drawing with the model's name next to it; dxf needs sheet metal).");
        return new ExportAllResult { Doc = ctx.Title(d), Folder = dir, Files = files, Skipped = skipped.Count == 0 ? null : skipped, Checks = checks };
    }

    private static (string, string?, IReadOnlyList<string>?, string?) Export(SwContext ctx, IModelDoc2 doc, string format, string dir, string name, ExportAllRequest q)
    {
        var req = new ExportRequest { Path = System.IO.Path.Combine(dir, name + Extensions[format]), Format = format, Overwrite = q.Overwrite, StepAp = format == "step" ? q.StepAp : 214 };
        var r = ExportService.ExportDoc(ctx, doc, req, ExportPlan.Parse(req));
        return (r.Path, r.Details.Header, r.Details.Checks, r.BackupPath);
    }

    /// <summary>The assembly's distinct model files at every level (suppressed, envelope and BOM-excluded components left out).</summary>
    private static void Collect(IAssemblyDoc asm, List<Model> models, List<ReleaseSkip> skipped)
    {
        foreach (var c in asm.Components(false))
        {
            string name = Try(() => c.Name2) ?? "?";
            if (Try(() => c.GetSuppression2()) == (int)swComponentSuppressionState_e.swComponentSuppressed || Try(() => c.ExcludeFromBOM) == true ||
                Try(() => c.IsEnvelope()) == true)
                continue;
            string path = Try(() => c.GetPathName()) ?? "";
            if (path.Length == 0 || models.Any(m => string.Equals(m.Path, path, StringComparison.OrdinalIgnoreCase))) continue;
            if ((object?)c.GetModelDoc2() is not IModelDoc2 md)
            {
                skipped.Add(new ReleaseSkip { Source = System.IO.Path.GetFileName(path), Format = "all", Why = $"'{name}' is not loaded (lightweight?); resolve it first" });
                continue;
            }
            if (!File.Exists(path))
            {
                skipped.Add(new ReleaseSkip { Source = System.IO.Path.GetFileName(path), Format = "all", Why = "not saved to its file yet" });
                continue;
            }
            models.Add(new Model(md, path, md.GetType() == (int)swDocumentTypes_e.swDocPART));
        }
    }

    /// <summary>PDF of a drawing file: an open document as it is, else opened silently and read-only, exported and closed again.</summary>
    private static (string, string?, IReadOnlyList<string>?, string?) ExportDrawing(SwContext ctx, string drawing, string dir, string name, ExportAllRequest q)
    {
        string source = System.IO.Path.GetFileName(drawing);
        var open = ctx.App.Documents().FirstOrDefault(x => string.Equals(DocumentRegistry.SafePath(x), drawing, StringComparison.OrdinalIgnoreCase));
        bool opened = false;
        try
        {
            if (open is null)
            {
                int errors = 0, warnings = 0;
                open = ctx.App.OpenDoc6(drawing, (int)swDocumentTypes_e.swDocDRAWING,
                    (int)(swOpenDocOptions_e.swOpenDocOptions_Silent | swOpenDocOptions_e.swOpenDocOptions_ReadOnly), "", ref errors, ref warnings);
                if (open is null) throw new SwException(ErrorCodes.IoError, $"SOLIDWORKS could not open it: {LoadFlags.Describe(errors, warnings)}");
                opened = true;
                // Read-only is how it is opened here; anything else may show in the PDF (a rebuild waiting, a missing configuration).
                if (LoadFlags.Notes(errors, warnings & ~(int)swFileLoadWarning_e.swFileLoadWarning_ReadOnly) is { Count: > 0 } notes)
                    ctx.Warn($"'{source}' opened with: {string.Join("; ", notes)}.");
            }
            return Export(ctx, open, "pdf", dir, name, q);
        }
        finally
        {
            if (opened && open is not null)
            {
                try { ctx.App.CloseDoc(open.GetTitle()); }
                catch (COMException e) when (!ComArgs.IsDisconnect(e)) { ctx.Warn($"'{source}' was opened for its PDF and could not be closed again."); }
            }
        }
    }

    private static T? Try<T>(Func<T> read) where T : struct
    {
        try { return read(); }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return null; }
    }

    private static string? Try(Func<string?> read)
    {
        try { return read(); }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return null; }
    }
}
