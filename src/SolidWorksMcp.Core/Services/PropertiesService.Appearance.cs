using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;

namespace SolidWorksMcp.Core.Services;

public sealed class AppearanceClearResult : ToolResult
{
    /// <summary>"part", or the body, face or component that was cleared.</summary>
    public required string Target { get; init; }
    /// <summary>The appearances (render materials) the target had before, its material's own among them.</summary>
    public int AppearancesBefore { get; init; }
    public int AppearancesAfter { get; init; }
    /// <summary>What was removed: the appearance and what it was on (at most 20).</summary>
    public IReadOnlyList<string>? Removed { get; init; }
    public string? Material { get; init; }
    /// <summary>The appearance of the material the part shows now.</summary>
    public string? MaterialAppearance { get; init; }
    /// <summary>What the target shows now.</summary>
    public AppearanceRow? Shows { get; init; }
    public required IReadOnlyList<string> Checks { get; init; }
    public ResolvedInfo? Resolved { get; init; }
}

public sealed partial class PropertiesService
{
    /// <summary>
    /// S335: takes away the appearances set over the material's, on a part (or one body or face of it) or on a component of
    /// an assembly. The material's own is a render material on the part like the others and goes with them, so it is put
    /// back from its library file; the result is judged by what the part then shows, not by the count.
    /// </summary>
    public Task<AppearanceClearResult> AppearanceClearAsync(string? doc, EntityRef? target = null, CancellationToken ct = default) =>
        session.RunAsync("appearance_set", ctx =>
        {
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            var r = d is IAssemblyDoc ? ClearComponent(ctx, d, target) : ClearPart(ctx, d, target);
            ctx.NoUndoStep(); // S79 (b): an appearance is no SOLIDWORKS undo step
            return r;
        }, RunOptions.Write(doc), ct);

    private static AppearanceClearResult ClearPart(SwContext ctx, IModelDoc2 d, EntityRef? target)
    {
        var part = (IPartDoc)d;
        var r = target is null ? null : EntityResolver.Resolve(ctx, d, BodyByName(target), "target", EntityKind.Body, EntityKind.Face);
        string material = part.GetMaterialPropertyName2("", out string db) ?? "";
        var cat = LoadCatalog(ctx);
        string? file = AppearanceFile(ctx, cat, material, db);
        bool applies = AppliesMaterialAppearance(part);
        var bodies = part.AllBodies(visibleOnly: false);
        // A body with a material of its own shows that one's appearance, whose file is looked up the same way.
        var bodyFiles = new List<(IBody2 Body, string File)>();
        foreach (var b in bodies)
            if ((b.GetMaterialPropertyName("", out string bodyDb) ?? "") is { Length: > 0 } own && AppearanceFile(ctx, cat, own, bodyDb) is { } f)
                bodyFiles.Add((b, f));

        bool IsMaterials(RenderMaterials.Item x) => applies && x.Entities.Count == 1 && x.Entities[0] switch
        {
            IModelDoc2 => material.Length > 0 && (file is null || LooksLike(x, file)),
            IBody2 b => bodyFiles.Any(m => SameBody(m.Body, b) && LooksLike(x, m.File)),
            _ => false,
        };
        // The target's own: everything on the part, a body with its faces, or the face.
        bool Targeted(RenderMaterials.Item x) => r is null || x.Entities.Any(e => Mine(r.Obj, e));

        var all = RenderMaterials.Read(d);
        var before = all.Where(Targeted).ToList();
        var over = before.Where(x => !IsMaterials(x)).ToList();
        bool gone = r is null && applies && material.Length > 0 && !before.Any(x => x.OnDocument);
        // Without a file of its own the material's appearance can't be told from a colour set over it: it is applied again.
        bool unsure = r is null && file is null && material.Length > 0 && before.Any(x => x.OnDocument);
        var checks = new List<string>();
        var after = before;
        if (over.Count == 0 && !gone && !unsure) checks.Add("nothing is set over it: nothing changed");
        else
        {
            if (r is null)
            {
                RenderMaterials.Delete(d, all);
                foreach (var b in bodies.Where(b => b.HasMaterialPropertyValues())) RenderMaterials.RemoveFrom(b);
                for (var f = d.FirstFeat(); f is not null; f = f.Next())
                    if (f.HasMaterialPropertyValues()) RenderMaterials.RemoveFrom(f);
            }
            else foreach (var e in over.SelectMany(x => x.Entities).Where(e => Mine(r.Obj, e))) RenderMaterials.RemoveFrom(e);
            var left = RenderMaterials.Read(d).Where(x => Targeted(x) && (r is null || !IsMaterials(x))).ToList();
            if (left.Count > 0)
            {
                foreach (var e in left.SelectMany(x => x.Entities).Where(e => r is null || Mine(r.Obj, e))) RenderMaterials.RemoveFrom(e);
                left = RenderMaterials.Read(d).Where(x => Targeted(x) && (r is null || !IsMaterials(x))).ToList();
            }

            var mended = false;
            if (applies)
            {
                if (r is null && file is not null) mended |= RenderMaterials.Apply(d, d, file).Mended;
                else if (r is null && material.Length > 0) SetMaterialIn(ctx, d, ActiveConfig(d), db ?? "", material); // no file: SOLIDWORKS gives it one again
                foreach (var m in bodyFiles.Where(m => r is null || r.Obj is IBody2 b && SameBody(b, m.Body)))
                    mended |= RenderMaterials.Apply(d, m.Body, m.File).Mended;
            }
            d.SetSaveFlag();
            d.GraphicsRedraw2();
            if (mended) checks.Add(MendedNote);
            after = [.. RenderMaterials.Read(d).Where(Targeted)];
            if (left.Count > 0)
                throw new SwException(ErrorCodes.VerifyFailed,
                    $"SOLIDWORKS kept {left.Count} of {before.Count} appearance(s): {string.Join("; ", left.Take(6).Select(Described))}. The others are gone.",
                    "Remove those in the window (DisplayManager > Appearances).");
        }

        if (r is null && material.Length == 0) checks.Add("no material is set: the part shows SOLIDWORKS' default color");
        else if (r is null && !applies) checks.Add($"'{material}' does not give this part its appearance (an option of its material)");
        else if (r is null)
        {
            var shown = after.FirstOrDefault(x => x.OnDocument);
            if (shown is null || (file is not null && !LooksLike(shown, file)))
                throw new SwException(ErrorCodes.VerifyFailed,
                    $"The appearances are gone, but the part does not show the one of '{material}': " +
                    (shown is null ? "it has none." : $"it shows '{shown.Name}' [{string.Join(", ", shown.Rgb)}]."),
                    "Set the material again with material_set.");
            checks.Add($"the part shows the appearance of '{material}' ('{shown.Name}')");
        }
        WarnOtherConfigurations(ctx, d);

        return new AppearanceClearResult
        {
            Doc = ctx.Title(d),
            Target = r?.Label ?? "part",
            AppearancesBefore = before.Count,
            AppearancesAfter = after.Count,
            Removed = over.Count == 0 ? null : [.. over.Take(20).Select(Described)],
            Material = material.Length == 0 ? null : material,
            MaterialAppearance = r is null && material.Length > 0 ? after.FirstOrDefault(x => x.OnDocument)?.Name : null,
            Shows = Look(RenderMaterials.ReadShown(d), r?.Obj, Shown(d, r?.Obj)),
            Checks = checks,
            Resolved = r?.Info("target"),
        };
    }

    /// <summary>A component's colors are the assembly's: its own document, and what it shows by itself, stay as they are.</summary>
    private static AppearanceClearResult ClearComponent(SwContext ctx, IModelDoc2 d, EntityRef? target)
    {
        if (target is null)
            throw SwException.InvalidArgument("In an assembly 'clear' takes a component as 'target'.",
                "Pass {name:\"<component>\"} from asm_component_list, or the part itself as 'doc'.");
        var r = EntityResolver.Resolve(ctx, d, target, "target", EntityKind.Component);
        var comp = (IComponent2)r.Obj;
        string name = comp.Name2;
        // Its own, or (set in the window) on a face, body or feature of it.
        bool Is(object e) => (e is IComponent2 c ? c : e is IModelDoc2 ? null : (object?)((IEntity)e).GetComponent() as IComponent2)?.Name2 == name;

        var before = RenderMaterials.Read(d).Where(x => x.Entities.Any(Is)).ToList();
        if (before.Count > 0)
        {
            RenderMaterials.RemoveFrom(comp);
            // Those on its faces: by id, where nothing else has them (written through the face they would change the part).
            RenderMaterials.Delete(d, RenderMaterials.Read(d).Where(x => x.Entities.Any(Is) && x.Entities.All(Is)));
            d.SetSaveFlag();
            d.GraphicsRedraw2();
        }
        var now = RenderMaterials.Read(d);
        var after = now.Where(x => x.Entities.Any(Is)).ToList();
        if (after.Count > 0)
            throw new SwException(ErrorCodes.VerifyFailed,
                $"SOLIDWORKS kept {after.Count} of {before.Count} appearance(s) of {r.Label}: {string.Join("; ", after.Take(6).Select(Described))}.",
                "Remove those in the window (DisplayManager > Appearances).");
        var inside = now.SelectMany(x => x.Entities).OfType<IComponent2>().Select(c => c.Name2)
            .Where(n => n.StartsWith(name + "/", StringComparison.Ordinal)).Distinct().ToList();
        if (inside.Count > 0)
            ctx.Warn($"Components inside it have appearances of their own: {string.Join(", ", inside.Take(10))}{(inside.Count > 10 ? ", …" : "")}. Clear each.");
        WarnOtherConfigurations(ctx, d);
        return new AppearanceClearResult
        {
            Doc = ctx.Title(d),
            Target = r.Label,
            AppearancesBefore = before.Count,
            AppearancesAfter = 0,
            Removed = before.Count == 0 ? null : [.. before.Take(20).Select(x => $"'{x.Name}' [{string.Join(", ", x.Rgb)}]")],
            Shows = Look(RenderMaterials.ReadShown(comp), null, ComArgs.Doubles((object?)comp.GetModelMaterialPropertyValues(""))),
            Checks = [before.Count == 0 ? "nothing is set over it in this assembly: nothing changed" : "it shows its own document's appearance"],
            Resolved = r.Info("target"),
        };
    }

    private static void WarnOtherConfigurations(SwContext ctx, IModelDoc2 d)
    {
        string active = ActiveConfig(d);
        var others = ConfigNames(d).Where(n => !n.Equals(active, StringComparison.OrdinalIgnoreCase)).ToList();
        if (others.Count > 0)
            ctx.Warn($"Only '{active}' and its display states were looked at; {string.Join(", ", others.Take(5).Select(n => $"'{n}'"))}" +
                     $"{(others.Count > 5 ? $" and {others.Count - 5} more" : "")} can have appearances of their own (config_activate, then clear there).");
    }

    private const string MendedNote =
        "SOLIDWORKS read the appearance file's decimals cut (its process does after a STEP export), so its colors and finish were written from the file";

    private static string Described(RenderMaterials.Item x) => $"'{x.Name}' [{string.Join(", ", x.Rgb)}] on {RenderMaterials.On(x)}";

    /// <summary>A bare name means a body: faces have none, and it would otherwise match the feature of the same name.</summary>
    private static EntityRef BodyByName(EntityRef target) =>
        target is { Name: not null, Type: null, Id: null, At: null, Where: null } ? new EntityRef { Name = target.Name, Type = "body" } : target;

    /// <summary>The entity is the target itself, or a face of the target body.</summary>
    private static bool Mine(object target, object entity) => (target, entity) switch
    {
        (IBody2 b, IBody2 e) => SameBody(b, e),
        (IBody2 b, IFace2 e) => e.Body() is { } of && SameBody(b, of),
        (IFace2 f, IFace2 e) => f.IsSame(e),
        _ => false,
    };

    private static bool SameBody(IBody2 a, IBody2 b) => a.Name == b.Name;

    /// <summary>What a body or face shows: its own appearance, else the feature's, the body's, the part's.</summary>
    private static double[] Shown(IModelDoc2 d, object? target)
    {
        var chain = new List<double[]>();
        if (target is IFace2 f)
        {
            chain.Add(Appearance.Read(d, f));
            if (f.Feature() is { } of && of.HasMaterialPropertyValues())
                chain.Add(ComArgs.Doubles((object?)of.GetMaterialPropertyValues2((int)swInConfigurationOpts_e.swThisConfiguration, null)));
            if (f.Body() is { } b) chain.Add(Appearance.Read(d, b));
        }
        else if (target is not null) chain.Add(Appearance.Read(d, target));
        return chain.FirstOrDefault(Appearance.Valid) ?? Appearance.Read(d, null);
    }

    /// <summary>
    /// S345: a row for the legacy material values, in the colour the part shows: that of the appearance whose second colour
    /// they are (the target's own first), else the values' own.
    /// </summary>
    private static AppearanceRow? Look(IReadOnlyList<RenderMaterials.Item> rows, object? target, double[] values, string? name = null)
    {
        if (Appearance.Row(values, name) is not { } row) return null;
        var on = rows.Where(x => x.Rgb2.Zip(row.ColorRgb).All(c => Math.Abs(c.First - c.Second) <= 1))
            .OrderByDescending(x => x.Entities.Any(e => SameTarget(target, e))).ThenByDescending(x => x.OnDocument).FirstOrDefault();
        return on is null ? row : new AppearanceRow { ColorRgb = on.Rgb, Transparency = row.Transparency, Name = name };
    }

    // ---- the material's appearance

    /// <summary>The part's material gives it its appearance (on unless turned off in the material's dialog).</summary>
    private static bool AppliesMaterialAppearance(IPartDoc part) =>
        (object?)part.GetMaterialVisualProperties() is not IMaterialVisualPropertiesData v || v.ApplyAppearance;

    /// <summary>The library appearance (.p2m) a material's database names for it; null when it names none or it is not installed.</summary>
    private static string? AppearanceFile(SwContext ctx, MaterialCatalog.Catalog cat, string material, string? database)
    {
        if (material.Length == 0) return null;
        var hits = cat.Materials.Where(m => m.Name == material).ToList();
        var entry = hits.FirstOrDefault(m => !string.IsNullOrEmpty(database) && MaterialCatalog.SameDatabase(database, m.Database)) ?? (hits.Count == 1 ? hits[0] : null);
        if (entry?.Appearance is not { Length: > 0 } path || InstallFolder(ctx.App) is not { } dir) return null;
        string root = Path.Combine(dir, "data", "graphics", "materials");
        string file = Path.GetFullPath(Path.Combine(root, path.TrimStart('\\', '/')));
        return file.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) && File.Exists(file) ? file : null;
    }

    private static bool SameFile(RenderMaterials.Item x, string file) =>
        Path.GetFileName(x.File).Equals(Path.GetFileName(file), StringComparison.OrdinalIgnoreCase);

    /// <summary>The appearance is the file's, in the file's own colors.</summary>
    private static bool LooksLike(RenderMaterials.Item x, string file) =>
        SameFile(x, file) && (P2mFile.Load(file) is not { } look || look.HasColors(x.Rgb, x.Rgb2));

    /// <summary>The appearance is the one the material came with, whatever SOLIDWORKS made of it since: not a color set over it.</summary>
    private static bool CameWith(RenderMaterials.Item x, string file) =>
        SameFile(x, file) && (P2mFile.Load(file) is not { } look || look.HasFirstColor(x.Rgb) || look.ReadCut(x.Rgb, x.Reflectivity));

    /// <summary>
    /// S335, after a material was set in the active configuration: the part shows that material's appearance. SOLIDWORKS
    /// leaves the previous material's color on the new one's, and the default color where the appearance had been removed;
    /// both are put right. A color set over the material's stays, and is told, as are those on bodies, features and faces.
    /// </summary>
    /// <returns>The part's appearance now, and whether this put it there.</returns>
    private static (RenderMaterials.Item? Now, bool Applied) ShowMaterial(SwContext ctx, IModelDoc2 d, string material, string? file,
        RenderMaterials.Item? before, string? previousFile, List<string> checks)
    {
        var rows = RenderMaterials.Read(d);
        var now = rows.FirstOrDefault(x => x.OnDocument);
        bool applied = false;
        if (file is not null && (now is null || !LooksLike(now, file)))
        {
            bool notSetOver = before is null || (previousFile is not null && CameWith(before, previousFile)) || (now is not null && now.Id != before.Id && CameWith(now, file));
            if (now is null || notSetOver)
            {
                var (_, mended) = RenderMaterials.Apply(d, d, file);
                d.GraphicsRedraw2();
                rows = RenderMaterials.Read(d);
                now = rows.FirstOrDefault(x => x.OnDocument);
                applied = now is not null && LooksLike(now, file);
                if (!applied) ctx.Warn($"The part does not show the appearance of '{material}' ('{Path.GetFileNameWithoutExtension(file)}'): SOLIDWORKS did not apply it.");
                else if (mended) checks.Add(MendedNote);
            }
            else
                ctx.Warn($"The part still shows a color set over the material's appearance, [{string.Join(", ", now.Rgb)}]: appearance_set {{clear:true}} removes it.");
        }
        if (now is not null && file is not null && LooksLike(now, file)) checks.Add($"the part has the appearance of '{material}' ('{now.Name}')");
        var over = rows.Where(x => !x.OnDocument && !x.Entities.All(e => e is IBody2 b && (b.GetMaterialPropertyName("", out _) ?? "").Length > 0)).ToList();
        if (over.Count > 0)
            ctx.Warn($"{over.Count} appearance(s) set on it hide the material's: {string.Join("; ", over.Take(4).Select(Described))}" +
                     $"{(over.Count > 4 ? "; …" : "")}. appearance_set {{clear:true}} removes them.");
        return (now, applied);
    }
}
